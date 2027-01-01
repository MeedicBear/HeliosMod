using HeliosMod.Core.Bridge;
using HeliosMod.Core.Commands;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Events;
using HeliosMod.Core.Logging;
using HeliosMod.Core.Ops;
using HeliosMod.Core.Permissions;
using HeliosMod.Core.Plugins;
using HeliosMod.Core.Rcon;
using HeliosMod.Core.Services;
using HeliosMod.Protocol.Models;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using HeliosMod.Sdk.Permissions;
using HeliosMod.Sdk.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

var bridgeLoggerProvider = new BridgeConsoleLoggerProvider();
builder.Services.AddSingleton(bridgeLoggerProvider);
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options =>
{
    options.SingleLine = true;
    options.TimestampFormat = "HH:mm:ss ";
    options.IncludeScopes = false;
});
builder.Logging.AddProvider(bridgeLoggerProvider);

builder.Services.Configure<DaemonConfig>(builder.Configuration.GetSection(DaemonConfig.SectionName));
builder.Services.AddSingleton<IEventBus, EventBus>();
builder.Services.AddSingleton<IPermissionService, JsonPermissionService>();
builder.Services.AddSingleton<AuditLogService>();
builder.Services.AddSingleton<ICooldownService, CooldownService>();
builder.Services.AddSingleton<IServiceRegistry, ServiceRegistry>();
builder.Services.AddSingleton<PakItemCatalogService>();
builder.Services.AddSingleton<IItemCatalogService>(sp => sp.GetRequiredService<PakItemCatalogService>());
builder.Services.AddSingleton<ICommandService, CommandService>();
builder.Services.AddSingleton<IBridgeConnection, WebSocketBridgeClient>();
builder.Services.AddSingleton<ProspectBackupService>();
builder.Services.AddSingleton<UpdateService>();
builder.Services.AddSingleton<IHeliosServer, HeliosServerProxy>();
builder.Services.AddSingleton<ScheduledOpsService>();
builder.Services.AddSingleton<IScheduledOpsController>(sp => sp.GetRequiredService<ScheduledOpsService>());
builder.Services.AddSingleton<PluginManager>();
builder.Services.AddSingleton<AdminApiServer>();
builder.Services.AddHostedService<DaemonHostedService>();

var host = builder.Build();
await host.RunAsync();

file sealed class DaemonHostedService(
    IBridgeConnection bridge,
    BridgeConsoleLoggerProvider bridgeLogger,
    IEventBus events,
    PluginManager plugins,
    AdminApiServer adminApi,
    ICommandService commands,
    UpdateService updater,
    PakItemCatalogService itemCatalog,
    IServiceRegistry serviceRegistry,
    ScheduledOpsService scheduledOps,
    IOptions<DaemonConfig> daemonConfig,
    IHostApplicationLifetime lifetime,
    ILoggerFactory loggerFactory) : IHostedService
{
    private readonly ILogger _logger = loggerFactory.CreateLogger("HeliosMod.Daemon");
    private readonly ILogger _consoleLogger = loggerFactory.CreateLogger("HeliosMod.Console");
    private readonly ILogger _bannerLogger = loggerFactory.CreateLogger("HeliosMod.Banner");
    private CancellationTokenSource? _consoleCts;
    private Task? _consoleTask;
    private CancellationTokenSource? _updateCts;
    private Task? _updateTask;
    private IDisposable? _consoleCmdSub;
    private IDisposable? _connectedSub;
    private IDisposable? _disconnectedSub;
    private IDisposable? _heartbeatSub;
    private int _bannerPrinted;
    private int _prospectReadyPrinted;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        bridgeLogger.AttachBridge(bridge);
        _consoleCmdSub = events.Subscribe<ConsoleCommandEvent>(async (evt, ct) =>
        {
            await ExecuteConsoleLineAsync(
                evt.RawCommand,
                msg => _consoleLogger.LogInformation("{Reply}", msg),
                allowQuit: false,
                ct).ConfigureAwait(false);
        });

        _connectedSub = events.Subscribe<BridgeConnectedEvent>((evt, _) =>
        {
            if (Interlocked.Exchange(ref _bannerPrinted, 1) != 0)
            {
                return Task.CompletedTask;
            }
            var totalSyms = evt.SymbolsResolved.Count;
            var okSyms = evt.SymbolsResolved.Values.Count(v => v);
            var shortBuild = evt.ServerBuild.Split(' ', 2)[0];
            var loaded = plugins.GetLoadedPlugins();
            var pluginNames = loaded.Count > 0
                ? string.Join(", ", loaded.OrderBy(p => p.Manifest.Name).Select(p => $"{p.Manifest.Name} v{p.Manifest.Version}"))
                : "none";
            var cmdCount = commands.GetCommands().Count;
            var apiUrl = daemonConfig.Value.AdminApiEnabled ? daemonConfig.Value.AdminApiUrl : "disabled";
            var modeLabel = string.Equals(evt.Mode, "live", StringComparison.OrdinalIgnoreCase) ? "LIVE" : evt.Mode.ToUpperInvariant();

            _bannerLogger.LogInformation("============================================================");
            _bannerLogger.LogInformation("  HeliosMod v{Version} - {Mode} ({Ok}/{Total} symbols | Build {Build})", updater.CurrentVersion, modeLabel, okSyms, totalSyms, shortBuild);
            _bannerLogger.LogInformation("  Plugins ({Count}): {List}", loaded.Count, pluginNames);
            _bannerLogger.LogInformation("  Commands   : {CmdCount} | Admin API: {ApiUrl}", cmdCount, apiUrl);
            _bannerLogger.LogInformation("  Console    : help, players, plugins, reload <id>, update");
            _bannerLogger.LogInformation("============================================================");
            return Task.CompletedTask;
        });

        _disconnectedSub = events.Subscribe<BridgeDisconnectedEvent>((_, _) =>
        {
            Interlocked.Exchange(ref _bannerPrinted, 0);
            Interlocked.Exchange(ref _prospectReadyPrinted, 0);
            return Task.CompletedTask;
        });

        _heartbeatSub = events.Subscribe<ServerHeartbeatEvent>((evt, _) =>
        {
            if (evt.State == ServerMode.InProspect && Interlocked.Exchange(ref _prospectReadyPrinted, 1) == 0)
            {
                var pCount = plugins.GetLoadedPlugins().Count;
                var cCount = commands.GetCommands().Count;
                _bannerLogger.LogInformation("Prospect loaded - HeliosMod ready ({Plugins} plugins, {Commands} commands). Type 'help' for commands.", pCount, cCount);
            }
            return Task.CompletedTask;
        });

        _logger.LogInformation("Starting HeliosMod Daemon...");
        serviceRegistry.Register<IScheduledOpsController>(scheduledOps);
        _ = Task.Run(() => itemCatalog.LoadAsync(lifetime.ApplicationStopping), lifetime.ApplicationStopping);
        await plugins.LoadAllAsync(cancellationToken).ConfigureAwait(false);
        plugins.StartFileWatcher();
        scheduledOps.Start(lifetime.ApplicationStopping);
        await adminApi.StartAsync(cancellationToken).ConfigureAwait(false);
        await bridge.StartAsync(cancellationToken).ConfigureAwait(false);

        if (!Console.IsInputRedirected)
        {
            _consoleCts = CancellationTokenSource.CreateLinkedTokenSource(lifetime.ApplicationStopping);
            _consoleTask = Task.Run(() => RunConsoleLoopAsync(_consoleCts.Token), _consoleCts.Token);
        }

        var updCfg = daemonConfig.Value.AutoUpdate;
        if (updCfg is not null &&
            !string.Equals(updCfg.Mode, "Off", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(updCfg.ManifestUrl))
        {
            _updateCts = CancellationTokenSource.CreateLinkedTokenSource(lifetime.ApplicationStopping);
            _updateTask = Task.Run(() => RunAutoUpdateLoopAsync(updCfg, _updateCts.Token), _updateCts.Token);
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping HeliosMod Daemon...");
        _consoleCmdSub?.Dispose();
        _consoleCmdSub = null;
        _connectedSub?.Dispose();
        _connectedSub = null;
        _disconnectedSub?.Dispose();
        _disconnectedSub = null;
        _heartbeatSub?.Dispose();
        _heartbeatSub = null;
        if (_consoleCts is not null)
        {
            await _consoleCts.CancelAsync().ConfigureAwait(false);
        }
        if (_updateCts is not null)
        {
            await _updateCts.CancelAsync().ConfigureAwait(false);
            if (_updateTask is not null)
            {
                try { await _updateTask.ConfigureAwait(false); } catch (OperationCanceledException) { }
            }
            _updateCts.Dispose();
            _updateCts = null;
        }
        await scheduledOps.StopAsync().ConfigureAwait(false);
        await bridge.StopAsync(cancellationToken).ConfigureAwait(false);
        await adminApi.StopAsync().ConfigureAwait(false);
        await plugins.UnloadAllAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task RunAutoUpdateLoopAsync(AutoUpdateConfig cfg, CancellationToken ct)
    {
        async Task RunOnceAsync()
        {
            var check = await updater.CheckForUpdatesAsync(ct).ConfigureAwait(false);
            if (!check.Checked) return;

            if (string.Equals(cfg.Mode, "Full", StringComparison.OrdinalIgnoreCase) && check.UpdateAvailable)
            {
                var staged = await updater.StageUpdateAsync(signaturesOnly: false, ct).ConfigureAwait(false);
                _logger.LogInformation("{Message}", staged.Message);
            }
            else if (string.Equals(cfg.Mode, "SignaturesOnly", StringComparison.OrdinalIgnoreCase) && check.SignaturesUpdateAvailable)
            {
                var sigRes = await updater.StageUpdateAsync(signaturesOnly: true, ct).ConfigureAwait(false);
                _logger.LogInformation("{Message}", sigRes.Message);
            }
            else if (check.UpdateAvailable || check.SignaturesUpdateAvailable)
            {
                _logger.LogInformation("[AutoUpdate] {Message}", check.Message);
            }
        }

        if (cfg.CheckOnStartup)
        {
            try { await RunOnceAsync().ConfigureAwait(false); } catch (OperationCanceledException) { return; }
        }

        var intervalMin = Math.Max(15, cfg.CheckIntervalMinutes);
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(intervalMin));
        while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false))
        {
            try { await RunOnceAsync().ConfigureAwait(false); } catch (OperationCanceledException) { return; }
        }
    }

    private async Task ExecuteConsoleLineAsync(string rawLine, Action<string> output, bool allowQuit, CancellationToken ct)
    {
        var trimmed = rawLine.Trim();
        if (trimmed.Length == 0) return;

        var normalized = trimmed.TrimStart('/').TrimStart();
        if (normalized.Length == 0) return;

        if (string.Equals(normalized, "quit", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "exit", StringComparison.OrdinalIgnoreCase))
        {
            if (allowQuit)
            {
                lifetime.StopApplication();
            }
            else
            {
                output("Use your server stop button or .\\scripts\\stop-local-server.ps1 to stop the Icarus server cleanly.");
            }
            return;
        }

        if (string.Equals(normalized, "plugins", StringComparison.OrdinalIgnoreCase))
        {
            var list = plugins.GetLoadedPlugins();
            output($"Plugins ({list.Count}): {string.Join(", ", list.Select(p => $"{p.Manifest.Id} v{p.Manifest.Version}"))}");
            return;
        }

        if (normalized.StartsWith("reload ", StringComparison.OrdinalIgnoreCase))
        {
            var id = normalized[7..].Trim();
            var reloaded = await plugins.ReloadPluginAsync(id, ct).ConfigureAwait(false);
            output(reloaded is not null
                ? $"Reloaded plugin '{reloaded.Manifest.Id}' v{reloaded.Manifest.Version}."
                : $"Plugin '{id}' is not loaded.");
            return;
        }

        await commands.ExecuteAsync(
            CommandSender.Console,
            trimmed,
            (msg, _) => { output(msg); return Task.CompletedTask; },
            ct).ConfigureAwait(false);
    }

    private async Task RunConsoleLoopAsync(CancellationToken ct)
    {
        Console.WriteLine("HeliosMod console ready. Type 'help', 'plugins', 'reload <id>', or 'quit'.");
        while (!ct.IsCancellationRequested)
        {
            var line = await Task.Run(Console.ReadLine, ct).ConfigureAwait(false);
            if (line is null) break;
            await ExecuteConsoleLineAsync(line, Console.WriteLine, allowQuit: true, ct).ConfigureAwait(false);
        }
    }
}
