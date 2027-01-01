using System.Net.Http.Headers;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using Microsoft.Extensions.Logging;

namespace HeliosMod.Plugin.DiscordBridge;

public sealed class DiscordBridgePlugin : HeliosPluginBase
{
    private sealed class DiscordConfig
    {
        // Outbound webhook mode
        public string WebhookUrl { get; set; } = string.Empty;
        public string Username { get; set; } = "HeliosMod";
        public bool RelayChat { get; set; } = true;
        public bool RelayJoinLeave { get; set; } = true;
        public bool RelayDeaths { get; set; } = true;

        // Optional two-way Discord Bot Gateway v10 mode
        public string BotToken { get; set; } = string.Empty;
        public string ChannelId { get; set; } = string.Empty;
        public string AdminChannelId { get; set; } = string.Empty;
        public string CommandPrefix { get; set; } = "!";
        public bool RelayDiscordChatToGame { get; set; } = true;
        public bool AllowDiscordCommands { get; set; } = true;
        public List<string> AllowedAdminUserIds { get; set; } = [];
        public List<string> AllowedAdminRoleIds { get; set; } = [];
    }

    private static readonly Uri GatewayUri = new("wss://gateway.discord.gg/?v=10&encoding=json");
    // Guilds (1 << 0) | GuildMessages (1 << 9) | MessageContent (1 << 15)
    private const int GatewayIntents = (1 << 0) | (1 << 9) | (1 << 15);

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };
    private readonly Channel<string> _queue = Channel.CreateBounded<string>(new BoundedChannelOptions(256)
    {
        FullMode = BoundedChannelFullMode.DropOldest,
        SingleReader = true,
        SingleWriter = false
    });
    private readonly CancellationTokenSource _workerCts = new();
    private Task? _workerTask;
    private Task? _gatewayTask;
    private DiscordConfig _config = new();
    private volatile bool _gatewayConnected;
    private string? _botUserId;
    private long _eventsRelayed;
    private long _eventsSkipped;
    private long _eventsFailed;
    private long _discordMessagesRelayed;
    private long _discordCommandsExecuted;

    public override PluginManifest Manifest { get; } = new(
        Id: "helios.discord-bridge",
        Name: "DiscordBridge",
        Version: "0.2.0",
        Author: "HeliosMod",
        Description: "Two-way Discord bridge supporting outbound webhooks and optional Bot Gateway chat relay + commands.",
        EntryAssembly: "HeliosMod.Plugin.DiscordBridge.dll");

    protected override async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var configPath = Path.Combine(DataStore.DataDirectory, "config.json");
        _config = await DataStore.LoadAsync("config", new DiscordConfig(), cancellationToken).ConfigureAwait(false);
        if (!File.Exists(configPath))
        {
            await DataStore.SaveAsync("config", _config, cancellationToken).ConfigureAwait(false);
        }

        _workerTask = Task.Run(() => RunRelayWorkerAsync(_workerCts.Token), _workerCts.Token);

        if (!string.IsNullOrWhiteSpace(_config.BotToken))
        {
            _gatewayTask = Task.Run(() => RunGatewayLoopAsync(_workerCts.Token), _workerCts.Token);
        }

        RegisterCommand(new DiscordStatusCommand(this));

        Subscribe<BridgeConnectedEvent>((evt, _) => EnqueueRelay($"**Bridge connected** (`{evt.Mode}`, build `{evt.ServerBuild}`)."));
        Subscribe<BridgeDisconnectedEvent>((evt, _) => EnqueueRelay($"**Bridge disconnected**: {evt.Reason}"));
        Subscribe<PlayerJoinedEvent>((evt, _) => _config.RelayJoinLeave ? EnqueueRelay($"**+** {evt.Player.Name} joined.") : Task.CompletedTask);
        Subscribe<PlayerLeftEvent>((evt, _) => _config.RelayJoinLeave ? EnqueueRelay($"**-** {evt.Name} left ({evt.Reason}).") : Task.CompletedTask);
        Subscribe<PlayerChatEvent>((evt, _) => _config.RelayChat ? EnqueueRelay($"**{evt.Player.Name}**: {evt.Message}") : Task.CompletedTask);
        Subscribe<PlayerDiedEvent>((evt, _) => _config.RelayDeaths ? EnqueueRelay($"**{evt.Name}** died ({evt.Cause}).") : Task.CompletedTask);

        Logger.LogInformation("DiscordBridge loaded (webhook={Webhook}, bot={Bot}).",
            !string.IsNullOrWhiteSpace(_config.WebhookUrl),
            !string.IsNullOrWhiteSpace(_config.BotToken));
    }

    protected override async Task OnUnloadAsync(CancellationToken cancellationToken)
    {
        _queue.Writer.TryComplete();
        await _workerCts.CancelAsync().ConfigureAwait(false);
        if (_workerTask is not null)
        {
            try { await _workerTask.WaitAsync(TimeSpan.FromSeconds(2), cancellationToken).ConfigureAwait(false); } catch { }
        }
        if (_gatewayTask is not null)
        {
            try { await _gatewayTask.WaitAsync(TimeSpan.FromSeconds(2), cancellationToken).ConfigureAwait(false); } catch { }
        }
        _workerCts.Dispose();
        _http.Dispose();
    }

    private Task EnqueueRelay(string content)
    {
        var hasWebhook = !string.IsNullOrWhiteSpace(_config.WebhookUrl);
        var hasBotOut = !string.IsNullOrWhiteSpace(_config.BotToken) && !string.IsNullOrWhiteSpace(_config.ChannelId);
        if (!hasWebhook && !hasBotOut)
        {
            Interlocked.Increment(ref _eventsSkipped);
            return Task.CompletedTask;
        }
        _queue.Writer.TryWrite(content);
        return Task.CompletedTask;
    }

    private async Task RunRelayWorkerAsync(CancellationToken ct)
    {
        try
        {
            await foreach (var content in _queue.Reader.ReadAllAsync(ct).ConfigureAwait(false))
            {
                if (!string.IsNullOrWhiteSpace(_config.WebhookUrl))
                {
                    await PostWebhookAsync(content, ct).ConfigureAwait(false);
                }
                else if (!string.IsNullOrWhiteSpace(_config.BotToken) && !string.IsNullOrWhiteSpace(_config.ChannelId))
                {
                    await SendChannelMessageAsync(_config.ChannelId, content, ct).ConfigureAwait(false);
                }
            }
        }
        catch (OperationCanceledException) { }
    }

    private async Task PostWebhookAsync(string content, CancellationToken ct)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { username = _config.Username, content });
            using var body = new StringContent(payload, Encoding.UTF8, "application/json");
            using var resp = await _http.PostAsync(_config.WebhookUrl, body, ct).ConfigureAwait(false);
            if (resp.IsSuccessStatusCode)
            {
                Interlocked.Increment(ref _eventsRelayed);
            }
            else
            {
                Interlocked.Increment(ref _eventsFailed);
                Logger.LogWarning("Discord webhook returned HTTP {StatusCode}.", (int)resp.StatusCode);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _eventsFailed);
            Logger.LogWarning("Discord webhook relay failed: {Message}", ex.Message);
        }
    }

    private async Task SendChannelMessageAsync(string channelId, string content, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(channelId) || string.IsNullOrWhiteSpace(_config.BotToken)) return;
        if (content.Length > 1950) content = content[..1950] + "…";

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, $"https://discord.com/api/v10/channels/{channelId}/messages");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bot", _config.BotToken);
            var payload = JsonSerializer.Serialize(new { content });
            req.Content = new StringContent(payload, Encoding.UTF8, "application/json");
            using var resp = await _http.SendAsync(req, ct).ConfigureAwait(false);
            if (resp.IsSuccessStatusCode)
            {
                Interlocked.Increment(ref _eventsRelayed);
            }
            else
            {
                Interlocked.Increment(ref _eventsFailed);
                Logger.LogWarning("Discord REST send returned HTTP {StatusCode}.", (int)resp.StatusCode);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _eventsFailed);
            Logger.LogWarning("Discord REST send failed: {Message}", ex.Message);
        }
    }

    private async Task RunGatewayLoopAsync(CancellationToken ct)
    {
        var backoffMs = 2000;
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await RunGatewaySessionAsync(ct).ConfigureAwait(false);
                backoffMs = 2000;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                Logger.LogWarning("Discord Gateway disconnected ({Message}). Reconnecting in {Delay}ms...", ex.Message, backoffMs);
            }
            finally
            {
                _gatewayConnected = false;
            }

            try { await Task.Delay(backoffMs, ct).ConfigureAwait(false); } catch (OperationCanceledException) { break; }
            backoffMs = Math.Min(backoffMs * 2, 60000);
        }
    }

    private async Task RunGatewaySessionAsync(CancellationToken ct)
    {
        using var ws = new ClientWebSocket();
        await ws.ConnectAsync(GatewayUri, ct).ConfigureAwait(false);

        using var sessionCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        using var sendLock = new SemaphoreSlim(1, 1);
        Task? heartbeatTask = null;
        long? lastSeq = null;

        async Task SendJsonAsync(object payload)
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(payload);
            await sendLock.WaitAsync(sessionCts.Token).ConfigureAwait(false);
            try
            {
                await ws.SendAsync(bytes, WebSocketMessageType.Text, endOfMessage: true, sessionCts.Token).ConfigureAwait(false);
            }
            finally
            {
                sendLock.Release();
            }
        }

        try
        {
            var buffer = new byte[16 * 1024];
            using var ms = new MemoryStream();
            while (!sessionCts.IsCancellationRequested && ws.State == WebSocketState.Open)
            {
                ms.SetLength(0);
                WebSocketReceiveResult res;
                do
                {
                    res = await ws.ReceiveAsync(buffer, sessionCts.Token).ConfigureAwait(false);
                    if (res.MessageType == WebSocketMessageType.Close) return;
                    ms.Write(buffer, 0, res.Count);
                } while (!res.EndOfMessage);

                if (ms.Length == 0) continue;
                using var doc = JsonDocument.Parse(ms.ToArray());
                var root = doc.RootElement;
                if (root.TryGetProperty("s", out var seqProp) && seqProp.ValueKind == JsonValueKind.Number)
                {
                    lastSeq = seqProp.GetInt64();
                }

                if (!root.TryGetProperty("op", out var opProp)) continue;
                var op = opProp.GetInt32();

                switch (op)
                {
                    case 10: // Hello
                    {
                        var intervalMs = root.GetProperty("d").GetProperty("heartbeat_interval").GetInt32();
                        await SendJsonAsync(new
                        {
                            op = 2,
                            d = new
                            {
                                token = _config.BotToken,
                                intents = GatewayIntents,
                                properties = new { os = "windows", browser = "HeliosMod", device = "HeliosMod" }
                            }
                        }).ConfigureAwait(false);

                        heartbeatTask = Task.Run(async () =>
                        {
                            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(Math.Max(5000, intervalMs)));
                            while (await timer.WaitForNextTickAsync(sessionCts.Token).ConfigureAwait(false))
                            {
                                await SendJsonAsync(new { op = 1, d = lastSeq }).ConfigureAwait(false);
                            }
                        }, sessionCts.Token);
                        break;
                    }
                    case 7: // Reconnect
                    case 9: // Invalid session
                        return;
                    case 0: // Dispatch
                    {
                        var eventName = root.TryGetProperty("t", out var tProp) ? tProp.GetString() : null;
                        if (eventName == "READY")
                        {
                            _gatewayConnected = true;
                            if (root.TryGetProperty("d", out var d) &&
                                d.TryGetProperty("user", out var u) &&
                                u.TryGetProperty("id", out var idProp))
                            {
                                _botUserId = idProp.GetString();
                            }
                            Logger.LogInformation("Discord Gateway connected.");
                        }
                        else if (eventName == "MESSAGE_CREATE" && root.TryGetProperty("d", out var msg))
                        {
                            await HandleDiscordMessageAsync(msg, sessionCts.Token).ConfigureAwait(false);
                        }
                        break;
                    }
                }
            }
        }
        finally
        {
            await sessionCts.CancelAsync().ConfigureAwait(false);
            if (heartbeatTask is not null)
            {
                try { await heartbeatTask.ConfigureAwait(false); } catch { }
            }
        }
    }

    private async Task HandleDiscordMessageAsync(JsonElement msg, CancellationToken ct)
    {
        if (!msg.TryGetProperty("author", out var author)) return;
        if (author.TryGetProperty("bot", out var isBot) && isBot.ValueKind == JsonValueKind.True) return;

        var authorId = author.TryGetProperty("id", out var aid) ? aid.GetString() ?? "" : "";
        if (!string.IsNullOrEmpty(_botUserId) && authorId == _botUserId) return;

        var channelId = msg.TryGetProperty("channel_id", out var cid) ? cid.GetString() ?? "" : "";
        var content = msg.TryGetProperty("content", out var cProp) ? cProp.GetString() ?? "" : "";
        if (string.IsNullOrWhiteSpace(content)) return;

        var authorName = author.TryGetProperty("global_name", out var gn) && gn.ValueKind == JsonValueKind.String
            ? gn.GetString() ?? "Discord"
            : (author.TryGetProperty("username", out var un) ? un.GetString() ?? "Discord" : "Discord");

        var adminChannel = string.IsNullOrWhiteSpace(_config.AdminChannelId) ? _config.ChannelId : _config.AdminChannelId;
        var prefix = string.IsNullOrWhiteSpace(_config.CommandPrefix) ? "!" : _config.CommandPrefix;

        // 1. Optional Discord admin commands (!players, !status, !say, !kick, !backup, ...)
        if (_config.AllowDiscordCommands &&
            !string.IsNullOrWhiteSpace(adminChannel) &&
            channelId == adminChannel &&
            content.StartsWith(prefix, StringComparison.Ordinal))
        {
            if (!IsDiscordAdmin(authorId, msg))
            {
                await SendChannelMessageAsync(channelId, "You are not authorized to run server commands.", ct).ConfigureAwait(false);
                return;
            }

            var rawCmd = content[prefix.Length..].Trim();
            if (rawCmd.Length == 0) return;

            var replies = new List<string>();
            await Commands.ExecuteAsync(
                CommandSender.Console,
                rawCmd,
                (reply, _) => { replies.Add(reply); return Task.CompletedTask; },
                ct).ConfigureAwait(false);

            Interlocked.Increment(ref _discordCommandsExecuted);
            var combined = replies.Count > 0 ? string.Join("\n", replies) : "Done.";
            await SendChannelMessageAsync(channelId, combined, ct).ConfigureAwait(false);
            return;
        }

        // 2. Two-way chat relay from Discord -> in-game
        if (_config.RelayDiscordChatToGame &&
            !string.IsNullOrWhiteSpace(_config.ChannelId) &&
            channelId == _config.ChannelId &&
            Server.IsConnected)
        {
            try
            {
                await Server.BroadcastAsync($"[Discord] {authorName}: {content}", ct).ConfigureAwait(false);
                Interlocked.Increment(ref _discordMessagesRelayed);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Logger.LogDebug("Failed to relay Discord message to game: {Message}", ex.Message);
            }
        }
    }

    private bool IsDiscordAdmin(string authorId, JsonElement msg)
    {
        if (_config.AllowedAdminUserIds.Contains(authorId, StringComparer.OrdinalIgnoreCase))
        {
            return true;
        }
        if (_config.AllowedAdminRoleIds.Count > 0 &&
            msg.TryGetProperty("member", out var member) &&
            member.TryGetProperty("roles", out var roles) &&
            roles.ValueKind == JsonValueKind.Array)
        {
            foreach (var r in roles.EnumerateArray())
            {
                var roleId = r.GetString();
                if (!string.IsNullOrEmpty(roleId) &&
                    _config.AllowedAdminRoleIds.Contains(roleId, StringComparer.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }
        return false;
    }

    [Command("discord", Permission = "discord.admin", Description = "Shows Discord webhook and Bot Gateway bridge status.", Usage = "/discord [status]")]
    private sealed class DiscordStatusCommand(DiscordBridgePlugin plugin) : ICommand
    {
        public Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var webhook = !string.IsNullOrWhiteSpace(plugin._config.WebhookUrl) ? "active" : "off";
            var bot = string.IsNullOrWhiteSpace(plugin._config.BotToken)
                ? "off"
                : (plugin._gatewayConnected ? "connected" : "connecting");
            var relayed = Interlocked.Read(ref plugin._eventsRelayed);
            var skipped = Interlocked.Read(ref plugin._eventsSkipped);
            var failed = Interlocked.Read(ref plugin._eventsFailed);
            var inChat = Interlocked.Read(ref plugin._discordMessagesRelayed);
            var cmds = Interlocked.Read(ref plugin._discordCommandsExecuted);
            return context.ReplyAsync(
                $"DiscordBridge: webhook={webhook} | bot={bot} | out={relayed} skip={skipped} fail={failed} | inChat={inChat} cmds={cmds}",
                cancellationToken);
        }
    }
}
