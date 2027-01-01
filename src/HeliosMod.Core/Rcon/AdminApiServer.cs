using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HeliosMod.Core.Bridge;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Plugins;
using HeliosMod.Protocol;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HeliosMod.Core.Rcon;

public sealed class AdminApiServer : IAsyncDisposable
{
    private const int MaxCommandBodyBytes = 64 * 1024;

    private readonly DaemonConfig _config;
    private readonly IBridgeConnection _bridge;
    private readonly IHeliosServer _server;
    private readonly ICommandService _commands;
    private readonly PluginManager _plugins;
    private readonly ILogger<AdminApiServer> _logger;

    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _loopTask;

    public AdminApiServer(
        IOptions<DaemonConfig> config,
        IBridgeConnection bridge,
        IHeliosServer server,
        ICommandService commands,
        PluginManager plugins,
        ILogger<AdminApiServer> logger)
    {
        _config = config.Value;
        _bridge = bridge;
        _server = server;
        _commands = commands;
        _plugins = plugins;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (!_config.AdminApiEnabled || _listener is not null)
        {
            return Task.CompletedTask;
        }

        _listener = new HttpListener();
        var prefix = _config.AdminApiUrl.EndsWith('/') ? _config.AdminApiUrl : $"{_config.AdminApiUrl}/";
        _listener.Prefixes.Add(prefix);
        _listener.Start();

        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _loopTask = Task.Run(() => AcceptLoopAsync(_cts.Token), _cts.Token);
        _logger.LogInformation("Admin HTTP API listening on {Url}.", prefix);
        return Task.CompletedTask;
    }

    public async Task StopAsync()
    {
        if (_cts is null) return;
        await _cts.CancelAsync().ConfigureAwait(false);
        _listener?.Stop();
        if (_loopTask is not null)
        {
            try { await _loopTask.ConfigureAwait(false); } catch (OperationCanceledException) { }
        }
        _listener?.Close();
        _listener = null;
        _cts.Dispose();
        _cts = null;
    }

    private async Task AcceptLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && _listener is { IsListening: true })
        {
            HttpListenerContext ctx;
            try
            {
                ctx = await _listener.GetContextAsync().ConfigureAwait(false);
            }
            catch (HttpListenerException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }

            _ = Task.Run(() => HandleRequestAsync(ctx, ct), ct);
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext ctx, CancellationToken ct)
    {
        var req = ctx.Request;
        var res = ctx.Response;
        var path = req.Url?.AbsolutePath.TrimEnd('/') ?? string.Empty;

        try
        {
            if (path == "/health" && req.HttpMethod == "GET")
            {
                await WriteJsonAsync(res, 200, new { ok = true, bridgeConnected = _bridge.IsConnected }).ConfigureAwait(false);
                return;
            }

            if (!IsAuthorized(req))
            {
                await WriteJsonAsync(res, 401, new { error = "Unauthorized" }).ConfigureAwait(false);
                return;
            }

            if (path == "/api/state" && req.HttpMethod == "GET")
            {
                await WriteJsonAsync(res, 200, new
                {
                    bridgeConnected = _bridge.IsConnected,
                    serverBuild = _bridge.ServerBuild,
                    symbolsResolved = _bridge.SymbolsResolved,
                    state = _bridge.CurrentState
                }).ConfigureAwait(false);
                return;
            }

            if (path == "/api/players" && req.HttpMethod == "GET")
            {
                var players = _server.IsConnected ? await _server.GetPlayersAsync(ct).ConfigureAwait(false) : [];
                await WriteJsonAsync(res, 200, new { players }).ConfigureAwait(false);
                return;
            }

            if (path == "/api/plugins" && req.HttpMethod == "GET")
            {
                await WriteJsonAsync(res, 200, new { plugins = _plugins.GetLoadedPlugins() }).ConfigureAwait(false);
                return;
            }

            if (path == "/api/command" && req.HttpMethod == "POST")
            {
                if (req.ContentLength64 > MaxCommandBodyBytes)
                {
                    await WriteJsonAsync(res, 413, new { error = "Payload too large (max 64 KB)." }).ConfigureAwait(false);
                    return;
                }

                using var ms = new MemoryStream();
                var buffer = new byte[4096];
                int read;
                while ((read = await req.InputStream.ReadAsync(buffer, ct).ConfigureAwait(false)) > 0)
                {
                    if (ms.Length + read > MaxCommandBodyBytes)
                    {
                        await WriteJsonAsync(res, 413, new { error = "Payload too large (max 64 KB)." }).ConfigureAwait(false);
                        return;
                    }
                    ms.Write(buffer, 0, read);
                }

                JsonDocument doc;
                try
                {
                    doc = JsonDocument.Parse(ms.GetBuffer().AsMemory(0, (int)ms.Length));
                }
                catch (JsonException)
                {
                    await WriteJsonAsync(res, 400, new { error = "Invalid JSON payload." }).ConfigureAwait(false);
                    return;
                }

                using (doc)
                {
                    var cmd = doc.RootElement.TryGetProperty("command", out var p) ? p.GetString() : null;
                    if (string.IsNullOrWhiteSpace(cmd))
                    {
                        await WriteJsonAsync(res, 400, new { error = "Missing 'command' field." }).ConfigureAwait(false);
                        return;
                    }

                    var replies = new List<string>();
                    var result = await _commands.ExecuteAsync(
                        CommandSender.Rcon(),
                        cmd,
                        (msg, _) => { replies.Add(msg); return Task.CompletedTask; },
                        ct).ConfigureAwait(false);
                    await WriteJsonAsync(res, 200, new { result, replies }).ConfigureAwait(false);
                    return;
                }
            }

            await WriteJsonAsync(res, 404, new { error = "Not Found" }).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Admin API request error for {Method} {Path}", req.HttpMethod, path);
            try
            {
                await WriteJsonAsync(res, 500, new { error = ex.Message }).ConfigureAwait(false);
            }
            catch
            {
                try { res.Abort(); } catch { }
            }
        }
    }

    private bool IsAuthorized(HttpListenerRequest req)
    {
        if (string.IsNullOrWhiteSpace(_config.AdminApiToken))
        {
            return true;
        }
        var header = req.Headers["Authorization"];
        if (string.IsNullOrEmpty(header))
        {
            return false;
        }
        var actual = Encoding.UTF8.GetBytes(header);
        var expected = Encoding.UTF8.GetBytes($"Bearer {_config.AdminApiToken}");
        return actual.Length == expected.Length && CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static async Task WriteJsonAsync(HttpListenerResponse res, int statusCode, object payload)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(payload, ProtocolJson.Options);
        res.StatusCode = statusCode;
        res.ContentType = "application/json; charset=utf-8";
        res.ContentLength64 = bytes.Length;
        await res.OutputStream.WriteAsync(bytes).ConfigureAwait(false);
        res.Close();
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync().ConfigureAwait(false);
    }
}
