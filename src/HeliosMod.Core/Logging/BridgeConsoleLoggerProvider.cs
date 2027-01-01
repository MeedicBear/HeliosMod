using System.Threading.Channels;
using HeliosMod.Core.Bridge;
using HeliosMod.Protocol;
using HeliosMod.Protocol.Rpc;
using Microsoft.Extensions.Logging;

namespace HeliosMod.Core.Logging;

/// <summary>
/// Forwards HeliosMod commands, plugin logs, warnings, and errors to the Icarus Dedicated Server
/// console &amp; Icarus.log via the bridge's fire-and-forget <c>server.log</c> notification.
/// </summary>
public sealed class BridgeConsoleLoggerProvider : ILoggerProvider
{
    private readonly Channel<ServerLogParams> _channel = Channel.CreateBounded<ServerLogParams>(
        new BoundedChannelOptions(256)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        });

    private readonly CancellationTokenSource _cts = new();
    private readonly Task _workerTask;
    private volatile IBridgeConnection? _bridge;
    private int _disposed;

    public BridgeConsoleLoggerProvider()
    {
        _workerTask = Task.Run(() => DrainLoopAsync(_cts.Token), _cts.Token);
    }

    public void AttachBridge(IBridgeConnection bridge)
    {
        ArgumentNullException.ThrowIfNull(bridge);
        _bridge = bridge;
    }

    public ILogger CreateLogger(string categoryName) => new BridgeConsoleLogger(this, categoryName, ShortenCategory(categoryName));

    private void Enqueue(string level, string category, string message)
    {
        if (Volatile.Read(ref _disposed) != 0 || string.IsNullOrWhiteSpace(message))
        {
            return;
        }
        _channel.Writer.TryWrite(new ServerLogParams(level, category, message));
    }

    private async Task DrainLoopAsync(CancellationToken ct)
    {
        try
        {
            await foreach (var entry in _channel.Reader.ReadAllAsync(ct).ConfigureAwait(false))
            {
                // Buffer early startup logs until the bridge connects so plugin load lines reach the server console.
                while (!ct.IsCancellationRequested)
                {
                    var bridge = _bridge;
                    if (bridge is { IsConnected: true })
                    {
                        await bridge.SendNotificationAsync(ProtocolConstants.Methods.ServerLog, entry, ct).ConfigureAwait(false);
                        break;
                    }
                    await Task.Delay(250, ct).ConfigureAwait(false);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown.
        }
        catch
        {
            // Never allow logging worker failures to propagate or recursively log.
        }
    }

    private static string ShortenCategory(string fullCategory)
    {
        if (string.IsNullOrWhiteSpace(fullCategory))
        {
            return "Helios";
        }
        if (fullCategory.StartsWith("Plugin.", StringComparison.OrdinalIgnoreCase))
        {
            var id = fullCategory[7..];
            var dot = id.LastIndexOf('.');
            var shortId = dot >= 0 && dot + 1 < id.Length ? id[(dot + 1)..] : id;
            return shortId switch
            {
                "core-admin" => "CoreAdmin",
                "teleport-home" => "TeleportHome",
                "starter-kits" => "StarterKits",
                "discord-bridge" => "DiscordBridge",
                _ => shortId
            };
        }

        return fullCategory switch
        {
            "HeliosMod.Banner" => "",
            "HeliosMod.Core.Commands.CommandService" => "Commands",
            "HeliosMod.Core.Plugins.PluginManager" => "Plugins",
            "HeliosMod.Core.Bridge.WebSocketBridgeClient" => "Bridge",
            "HeliosMod.Core.Rcon.AdminApiServer" => "AdminAPI",
            "HeliosMod.Core.Events.EventBus" => "Events",
            "HeliosMod.Core.Ops.UpdateService" => "Updater",
            "HeliosMod.Core.Ops.ScheduledOpsService" => "Ops",
            "HeliosMod.Daemon" => "Daemon",
            "HeliosMod.Console" => "Console",
            _ => fullCategory.Contains('.') ? fullCategory[(fullCategory.LastIndexOf('.') + 1)..] : fullCategory
        };
    }

    private static bool ShouldForward(string rawCategory, LogLevel level)
    {
        if (level is LogLevel.Warning or LogLevel.Error or LogLevel.Critical)
        {
            return true;
        }
        if (level != LogLevel.Information)
        {
            return false;
        }
        // Keep the live game server console clean: forward only banner, console replies, command audits,
        // and updater status at Information level (all other Info lines still go to helios_daemon.log).
        return string.Equals(rawCategory, "HeliosMod.Banner", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(rawCategory, "HeliosMod.Console", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(rawCategory, "HeliosMod.Core.Commands.CommandService", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(rawCategory, "HeliosMod.Core.Ops.UpdateService", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(rawCategory, "HeliosMod.Core.Ops.ScheduledOpsService", StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }
        _channel.Writer.TryComplete();
        _cts.Cancel();
        try
        {
            _workerTask.Wait(TimeSpan.FromMilliseconds(500));
        }
        catch
        {
            // Ignore cancellation/timeout during shutdown.
        }
        _cts.Dispose();
    }

    private sealed class BridgeConsoleLogger(BridgeConsoleLoggerProvider provider, string rawCategory, string shortCategory) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => ShouldForward(rawCategory, logLevel);

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!ShouldForward(rawCategory, logLevel))
            {
                return;
            }

            var message = formatter(state, exception);
            if (string.IsNullOrWhiteSpace(message) && exception is null)
            {
                return;
            }
            if (exception is not null)
            {
                message = string.IsNullOrWhiteSpace(message)
                    ? $"{exception.GetType().Name}: {exception.Message}"
                    : $"{message} | {exception.GetType().Name}: {exception.Message}";
            }

            var level = logLevel switch
            {
                LogLevel.Error or LogLevel.Critical => "error",
                LogLevel.Warning => "warning",
                _ => "info"
            };
            provider.Enqueue(level, shortCategory, message);
        }
    }
}
