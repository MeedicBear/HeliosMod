using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using HeliosMod.Core.Configuration;
using HeliosMod.Protocol;
using HeliosMod.Protocol.Events;
using HeliosMod.Protocol.Models;
using HeliosMod.Protocol.Rpc;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HeliosMod.Core.Bridge;

public sealed class WebSocketBridgeClient : IBridgeConnection
{
    private readonly DaemonConfig _config;
    private readonly IEventBus _events;
    private readonly ICommandService _commands;
    private readonly ILogger<WebSocketBridgeClient> _logger;
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly ConcurrentDictionary<string, TaskCompletionSource<JsonRpcResponse>> _pending = new();

    private ClientWebSocket? _socket;
    private CancellationTokenSource? _cts;
    private Task? _loopTask;
    private long _nextId;

    private volatile bool _isConnected;
    private ServerState _currentState = ServerState.Disconnected;
    private string _serverBuild = "unknown";
    private (string Mode, string Build)? _lastAnnouncedHello;
    private IReadOnlyDictionary<string, bool> _symbolsResolved = new Dictionary<string, bool>();

    public WebSocketBridgeClient(
        IOptions<DaemonConfig> config,
        IEventBus events,
        ICommandService commands,
        ILogger<WebSocketBridgeClient> logger)
    {
        _config = config.Value;
        _events = events;
        _commands = commands;
        _logger = logger;
    }

    public bool IsConnected => _isConnected;
    public ServerState CurrentState => _currentState;
    public string ServerBuild => _serverBuild;
    public IReadOnlyDictionary<string, bool> SymbolsResolved => _symbolsResolved;

    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (_loopTask is not null)
        {
            return Task.CompletedTask;
        }

        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _loopTask = Task.Run(() => RunSupervisorLoopAsync(_cts.Token), _cts.Token);
        return Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (_cts is null)
        {
            return;
        }

        await _cts.CancelAsync().ConfigureAwait(false);
        if (_loopTask is not null)
        {
            try
            {
                await _loopTask.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // Expected during shutdown.
            }
        }

        FailAllPending("Bridge client stopped.");
        _socket?.Dispose();
        _socket = null;
        _cts.Dispose();
        _cts = null;
        _loopTask = null;
        _isConnected = false;
    }

    public async Task<TResult> SendRequestAsync<TParams, TResult>(
        string method,
        TParams parameters,
        CancellationToken cancellationToken = default)
    {
        var socket = _socket;
        if (!_isConnected || socket is null || socket.State != WebSocketState.Open)
        {
            throw new InvalidOperationException($"Cannot send RPC '{method}': bridge is not connected.");
        }

        var id = Interlocked.Increment(ref _nextId).ToString();
        var bytes = JsonSerializer.SerializeToUtf8Bytes(
            new { jsonrpc = "2.0", id, method, @params = parameters },
            ProtocolJson.Options);

        var tcs = new TaskCompletionSource<JsonRpcResponse>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[id] = tcs;

        try
        {
            await SendRawBytesAsync(socket, bytes, cancellationToken).ConfigureAwait(false);

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(Math.Max(500, _config.RpcTimeoutMs));
            using var reg = timeoutCts.Token.Register(() => tcs.TrySetCanceled(timeoutCts.Token));

            var response = await tcs.Task.ConfigureAwait(false);
            if (response.Error is not null)
            {
                throw new BridgeRpcException(response.Error.Code, response.Error.Message);
            }

            if (response.Result is null)
            {
                throw new InvalidOperationException($"Bridge RPC '{method}' returned an empty result.");
            }

            return response.Result.Value.Deserialize<TResult>(ProtocolJson.Options)
                   ?? throw new InvalidOperationException($"Failed to deserialize result for RPC '{method}'.");
        }
        finally
        {
            _pending.TryRemove(id, out _);
        }
    }

    public async Task SendNotificationAsync<TParams>(
        string method,
        TParams parameters,
        CancellationToken cancellationToken = default)
    {
        var socket = _socket;
        if (!_isConnected || socket is null || socket.State != WebSocketState.Open)
        {
            return;
        }

        try
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(
                new { jsonrpc = "2.0", method, @params = parameters },
                ProtocolJson.Options);
            await SendRawBytesAsync(socket, bytes, cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            // Never throw or log inside notification send (prevents recursive logging loops).
        }
    }

    private async Task RunSupervisorLoopAsync(CancellationToken ct)
    {
        var delayMs = Math.Clamp(_config.ReconnectDelayMs, 100, 10000);
        while (!ct.IsCancellationRequested)
        {
            var wasConnected = false;
            try
            {
                await ConnectAndReceiveAsync(() => wasConnected = true, ct).ConfigureAwait(false);
                delayMs = Math.Clamp(_config.ReconnectDelayMs, 100, 10000);
                if (wasConnected)
                {
                    await HandleDisconnectAsync("Bridge closed connection.", ct).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                if (wasConnected)
                {
                    await HandleDisconnectAsync("Daemon stopping.", CancellationToken.None).ConfigureAwait(false);
                }
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Bridge connection lost ({Message}). Retrying in {DelayMs}ms...", ex.Message, delayMs);
                if (wasConnected)
                {
                    await HandleDisconnectAsync(ex.Message, ct).ConfigureAwait(false);
                }

                try
                {
                    await Task.Delay(delayMs, ct).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                delayMs = Math.Min(delayMs * 2, 15000);
            }
        }
    }

    private async Task HandleDisconnectAsync(string reason, CancellationToken ct)
    {
        _isConnected = false;
        _lastAnnouncedHello = null;
        _currentState = ServerState.Disconnected;
        FailAllPending("Bridge disconnected.");
        await _events.PublishAsync(new BridgeDisconnectedEvent(reason), ct).ConfigureAwait(false);
    }

    private async Task ConnectAndReceiveAsync(Action onConnected, CancellationToken ct)
    {
        using var socket = new ClientWebSocket();
        if (!string.IsNullOrWhiteSpace(_config.BridgeAuthToken))
        {
            socket.Options.SetRequestHeader("Authorization", $"Bearer {_config.BridgeAuthToken}");
        }

        _logger.LogDebug("Connecting to HeliosMod bridge at {Url}...", _config.BridgeUrl);
        await socket.ConnectAsync(new Uri(_config.BridgeUrl), ct).ConfigureAwait(false);
        _socket = socket;
        _isConnected = true;
        onConnected();
        _logger.LogDebug("Connected to HeliosMod bridge.");

        try
        {
            // Push default declarative intercept rules and fetch initial server state immediately on connect.
            _ = Task.Run(() => InitializeSessionOnConnectAsync(ct), ct);

            var buffer = new byte[16 * 1024];
            using var ms = new MemoryStream();

            while (!ct.IsCancellationRequested && socket.State == WebSocketState.Open)
            {
                ms.SetLength(0);
                WebSocketReceiveResult result;
                do
                {
                    result = await socket.ReceiveAsync(buffer, ct).ConfigureAwait(false);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "bye", ct).ConfigureAwait(false);
                        throw new IOException("Bridge closed the WebSocket connection.");
                    }
                    ms.Write(buffer, 0, result.Count);
                }
                while (!result.EndOfMessage);

                if (result.MessageType != WebSocketMessageType.Text)
                {
                    continue;
                }

                HandleIncomingFrame(ms.GetBuffer().AsMemory(0, (int)ms.Length), ct);
            }
        }
        finally
        {
            _isConnected = false;
            _lastAnnouncedHello = null;
            _socket = null;
        }
    }

    private async Task RefreshServerStateAsync(CancellationToken ct)
    {
        try
        {
            var state = await SendRequestAsync<object, ServerState>(
                ProtocolConstants.Methods.ServerGetState,
                new { },
                ct).ConfigureAwait(false);
            _currentState = state;
        }
        catch (Exception ex)
        {
            _logger.LogDebug("Could not refresh server state: {Message}", ex.Message);
        }
    }

    private async Task InitializeSessionOnConnectAsync(CancellationToken ct)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(_config.CommandPrefix))
            {
                var rules = new[]
                {
                    new InterceptRule("default-commands", ProtocolConstants.Events.PlayerChat, _config.CommandPrefix, SuppressOriginal: true)
                };
                await SendRequestAsync<SetInterceptRulesParams, SimpleAckResult>(
                    ProtocolConstants.Methods.BridgeSetInterceptRules,
                    new SetInterceptRulesParams(rules),
                    ct).ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Could not push default intercept rules: {Message}", ex.Message);
        }

        await RefreshServerStateAsync(ct).ConfigureAwait(false);
    }

    private void HandleIncomingFrame(ReadOnlyMemory<byte> utf8Json, CancellationToken ct)
    {
        using var doc = JsonDocument.Parse(utf8Json);
        var root = doc.RootElement;

        if (root.TryGetProperty("id", out var idProp) && idProp.ValueKind != JsonValueKind.Null)
        {
            var response = root.Deserialize<JsonRpcResponse>(ProtocolJson.Options);
            if (response is not null && _pending.TryGetValue(response.Id, out var tcs))
            {
                tcs.TrySetResult(response);
            }
            return;
        }

        if (!root.TryGetProperty("method", out var methodProp))
        {
            return;
        }

        var method = methodProp.GetString();
        if (string.IsNullOrEmpty(method))
        {
            return;
        }

        var hasParams = root.TryGetProperty("params", out var paramsEl);
        DispatchNotification(method, hasParams ? paramsEl : default, ct);
    }

    private void DispatchNotification(string method, JsonElement payload, CancellationToken ct)
    {
        switch (method)
        {
            case ProtocolConstants.Events.BridgeHello:
            {
                var hello = payload.Deserialize<BridgeHelloEvent>(ProtocolJson.Options);
                if (hello is not null)
                {
                    _serverBuild = hello.ServerBuild;
                    _symbolsResolved = hello.SymbolsResolved;
                    _currentState = _currentState with { ServerBuild = hello.ServerBuild };
                    _logger.LogDebug(
                        "Bridge hello received (protocol {Protocol}, mode={Mode}, build={Build}).",
                        hello.ProtocolVersion,
                        hello.Mode,
                        hello.ServerBuild);
                    if (string.Equals(hello.Mode, "live", StringComparison.OrdinalIgnoreCase) &&
                        _currentState.Mode == ServerMode.Offline)
                    {
                        _ = Task.Run(() => RefreshServerStateAsync(ct), ct);
                    }
                    // In live mode, skip the initial pre-reflection hello (sent before ResolveGameplaySymbols)
                    // so listeners like the startup banner and DiscordBridge fire once with full symbols.
                    var awaitingSymbols = string.Equals(hello.Mode, "live", StringComparison.OrdinalIgnoreCase) &&
                                          hello.SymbolsResolved.TryGetValue("K2_PostLogin", out var hasPostLogin) &&
                                          !hasPostLogin;
                    var helloKey = (hello.Mode, hello.ServerBuild);
                    if (!awaitingSymbols && _lastAnnouncedHello != helloKey)
                    {
                        _lastAnnouncedHello = helloKey;
                        PublishOffReceiveLoop(new BridgeConnectedEvent(hello.ServerBuild, hello.Mode, hello.SymbolsResolved), ct);
                    }
                }
                break;
            }
            case ProtocolConstants.Events.PlayerJoined:
            {
                var data = payload.Deserialize<PlayerJoinedPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    _ = Task.Run(async () =>
                    {
                        var pre = new PlayerConnectingEvent(data.Player);
                        await _events.PublishAsync(pre, ct).ConfigureAwait(false);
                        if (pre.IsCancelled)
                        {
                            try
                            {
                                await SendRequestAsync<KickParams, SimpleAckResult>(
                                    ProtocolConstants.Methods.PlayerKick,
                                    new KickParams(data.Player.SteamId, pre.CancelReason ?? "Connection rejected."),
                                    ct).ConfigureAwait(false);
                            }
                            catch (Exception ex) when (ex is not OperationCanceledException)
                            {
                                _logger.LogWarning("Failed to kick rejected player {SteamId}: {Message}", data.Player.SteamId, ex.Message);
                            }
                            return;
                        }
                        await _events.PublishAsync(new PlayerJoinedEvent(data.Player), ct).ConfigureAwait(false);
                    }, ct);
                }
                break;
            }
            case ProtocolConstants.Events.PlayerLeft:
            {
                var data = payload.Deserialize<PlayerLeftPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    PublishOffReceiveLoop(new PlayerLeftEvent(data.SteamId, data.Name, data.Reason), ct);
                }
                break;
            }
            case ProtocolConstants.Events.PlayerChat:
            {
                var data = payload.Deserialize<PlayerChatPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    _ = Task.Run(async () =>
                    {
                        var pre = new PlayerChattingEvent(data.Player, data.Message, data.Channel);
                        await _events.PublishAsync(pre, ct).ConfigureAwait(false);
                        if (pre.IsCancelled) return;
                        await _events.PublishAsync(new PlayerChatEvent(data.Player, pre.Message, data.Channel), ct).ConfigureAwait(false);
                    }, ct);
                }
                break;
            }
            case ProtocolConstants.Events.PlayerCommand:
            {
                var data = payload.Deserialize<PlayerCommandPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    // Dispatch asynchronously so receive loop stays responsive to RPC replies made by the command.
                    _ = Task.Run(() => ExecutePlayerCommandAsync(data, ct), ct);
                }
                break;
            }
            case ProtocolConstants.Events.ConsoleCommand:
            {
                var data = payload.Deserialize<ConsoleCommandPayload>(ProtocolJson.Options);
                if (data is not null && !string.IsNullOrWhiteSpace(data.RawCommand))
                {
                    PublishOffReceiveLoop(new ConsoleCommandEvent(data.RawCommand), ct);
                }
                break;
            }
            case ProtocolConstants.Events.PlayerDied:
            {
                var data = payload.Deserialize<PlayerDiedPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    PublishOffReceiveLoop(new PlayerDiedEvent(data.SteamId, data.Name, data.Cause, data.Position), ct);
                }
                break;
            }
            case ProtocolConstants.Events.ProspectStateChanged:
            {
                var data = payload.Deserialize<ProspectStateChangedPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    _currentState = _currentState with { Mode = data.State, ProspectName = data.ProspectName };
                    PublishOffReceiveLoop(new ProspectStateChangedEvent(data.State, data.ProspectName), ct);
                }
                break;
            }
            case ProtocolConstants.Events.ServerHeartbeat:
            {
                var data = payload.Deserialize<ServerHeartbeatPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    _currentState = new ServerState(
                        data.State,
                        _currentState.ProspectName,
                        data.PlayerCount,
                        data.MaxPlayers,
                        data.UptimeSeconds,
                        _serverBuild);
                    PublishOffReceiveLoop(
                        new ServerHeartbeatEvent(data.State, data.PlayerCount, data.MaxPlayers, data.UptimeSeconds, data.TickRate), ct);
                }
                break;
            }
            case ProtocolConstants.Events.CreatureKilled:
            {
                var data = payload.Deserialize<CreatureKilledPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    PublishOffReceiveLoop(new CreatureKilledEvent(data.CreatureClass, data.CreatureName, data.Position), ct);
                }
                break;
            }
            case ProtocolConstants.Events.ItemCrafted:
            {
                var data = payload.Deserialize<ItemCraftedPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    PublishOffReceiveLoop(new ItemCraftedEvent(data.ItemRowName, data.Count, data.CrafterSteamId), ct);
                }
                break;
            }
            case ProtocolConstants.Events.StructurePlaced:
            {
                var data = payload.Deserialize<StructureEventPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    PublishOffReceiveLoop(new StructurePlacedEvent(data.StructureType, data.Position), ct);
                }
                break;
            }
            case ProtocolConstants.Events.StructureRemoved:
            {
                var data = payload.Deserialize<StructureEventPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    PublishOffReceiveLoop(new StructureRemovedEvent(data.StructureType, data.Position), ct);
                }
                break;
            }
            case ProtocolConstants.Events.WeatherChanged:
            {
                var data = payload.Deserialize<WeatherChangedPayload>(ProtocolJson.Options);
                if (data is not null)
                {
                    PublishOffReceiveLoop(new WeatherChangedEvent(data.WeatherEvent, data.Source), ct);
                }
                break;
            }
        }
    }

    // Never block the WebSocket receive loop on plugin handlers that may issue RPC calls back to the bridge.
    private void PublishOffReceiveLoop<TEvent>(TEvent evt, CancellationToken ct) where TEvent : class
    {
        _ = Task.Run(() => _events.PublishAsync(evt, ct), ct);
    }

    private async Task ExecutePlayerCommandAsync(PlayerCommandPayload payload, CancellationToken ct)
    {
        var sender = CommandSender.FromPlayer(payload.Player);
        await _commands.ExecuteAsync(
            sender,
            payload.RawMessage,
            (msg, token) =>
            {
                var formatted = msg.StartsWith("[Helios]", StringComparison.OrdinalIgnoreCase)
                    ? msg
                    : $"[Helios] {msg}";
                return SendRequestAsync<SendMessageParams, SimpleAckResult>(
                    ProtocolConstants.Methods.PlayerSendMessage,
                    new SendMessageParams(payload.Player.SteamId, formatted),
                    token);
            },
            ct).ConfigureAwait(false);
    }

    private async Task SendRawBytesAsync(ClientWebSocket socket, byte[] utf8Bytes, CancellationToken ct)
    {
        await _sendLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            await socket.SendAsync(utf8Bytes, WebSocketMessageType.Text, endOfMessage: true, ct).ConfigureAwait(false);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    private void FailAllPending(string reason)
    {
        foreach (var kv in _pending)
        {
            kv.Value.TrySetException(new IOException(reason));
        }
        _pending.Clear();
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync().ConfigureAwait(false);
        _sendLock.Dispose();
    }
}
