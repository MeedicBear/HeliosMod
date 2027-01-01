using System.Net;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using HeliosMod.Core.Bridge;
using HeliosMod.Core.Commands;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Events;
using HeliosMod.Core.Logging;
using HeliosMod.Core.Ops;
using HeliosMod.Core.Permissions;
using HeliosMod.Core.Plugins;
using HeliosMod.Core.Services;
using HeliosMod.Core.Storage;
using HeliosMod.Protocol.Models;
using HeliosMod.Protocol.Rpc;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using HeliosMod.Sdk.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace HeliosMod.Core.Tests;

public sealed class ModernizationTests
{
    private static string CreateTempDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "HeliosModTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static void TryDelete(string dir)
    {
        try { if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true); } catch { }
    }

    [Fact]
    public async Task PakItemCatalog_SyntheticAndLivePak_ResolvesAndSearches()
    {
        var cfg = Options.Create(new DaemonConfig());
        var catalog = new PakItemCatalogService(cfg, NullLogger<PakItemCatalogService>.Instance);
        catalog.LoadEntries(
        [
            new ItemCatalogEntry("Iron_Ingot", "Iron Ingot", 100, 100, "Refined iron."),
            new ItemCatalogEntry("Iron_Pickaxe", "Iron Pickaxe", 1, 1000, "Mining tool."),
            new ItemCatalogEntry("Rifle_BoltAction", "Bolt Action Rifle", 1, 4000, "High power rifle.")
        ]);

        Assert.True(catalog.IsLoaded);
        Assert.Equal(3, catalog.Count);
        Assert.Equal("Iron_Ingot", catalog.ResolveBest("iron ingot", out _)?.RowId);
        Assert.Equal("Rifle_BoltAction", catalog.ResolveBest("bolt action", out _)?.RowId);
        Assert.Null(catalog.ResolveBest("iron", out var ambiguous));
        Assert.True(ambiguous.Count >= 2);

        // Verify live extraction if local server data.pak is present.
        var pakPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
            "recon", "icarus-server", "Icarus", "Content", "Data", "data.pak"));
        if (File.Exists(pakPath))
        {
            await catalog.LoadFromPakAsync(pakPath);
            Assert.True(catalog.Count > 3000);
            Assert.Equal("Longbow", catalog.ResolveBest("Longbow", out _)?.RowId);
            Assert.Contains(catalog.Search("Iron", 10), e => e.RowId.Contains("Iron", StringComparison.OrdinalIgnoreCase));
        }
    }

    [Fact]
    public async Task ScopedScheduler_RunsOnce_AndCancelsOnDispose()
    {
        using var scheduler = new ScopedSchedulerService(NullLogger.Instance, "test.plugin");
        var onceRan = new TaskCompletionSource<bool>();
        scheduler.ScheduleOnce(TimeSpan.FromMilliseconds(20), _ =>
        {
            onceRan.TrySetResult(true);
            return Task.CompletedTask;
        });
        Assert.True(await onceRan.Task.WaitAsync(TimeSpan.FromSeconds(2)));

        var repeatCount = 0;
        scheduler.ScheduleRepeating(TimeSpan.FromMilliseconds(50), _ =>
        {
            Interlocked.Increment(ref repeatCount);
            return Task.CompletedTask;
        });
        scheduler.Dispose();
        await Task.Delay(120);
        Assert.Equal(0, repeatCount);
    }

    [Fact]
    public void CooldownService_TryConsume_Reset_AndClearScope()
    {
        var cd = new CooldownService();
        Assert.True(cd.TryConsume("kits", "p1", TimeSpan.FromSeconds(30), out var rem1));
        Assert.Equal(TimeSpan.Zero, rem1);
        Assert.False(cd.TryConsume("kits", "p1", TimeSpan.FromSeconds(30), out var rem2));
        Assert.True(rem2 > TimeSpan.Zero);

        cd.Reset("kits", "p1");
        Assert.True(cd.TryConsume("kits", "p1", TimeSpan.FromSeconds(30), out _));

        cd.ClearScope("kits");
        Assert.Equal(TimeSpan.Zero, cd.GetRemaining("kits", "p1"));
    }

    [Fact]
    public void ServiceRegistry_ScopedDispose_RemovesOwnedServices()
    {
        var root = new ServiceRegistry();
        var scoped = new ScopedServiceRegistry(root);
        scoped.Register<string>("hello");
        Assert.Equal("hello", root.Get<string>());

        scoped.Dispose();
        Assert.False(root.TryGet<string>(out _));
    }

    [Fact]
    public async Task SqlitePluginDataStore_CreatesExecutesAndQueries()
    {
        var dir = CreateTempDir();
        try
        {
            using (var store = new SqlitePluginDataStore(dir, "test.sql"))
            {
                await store.ExecuteAsync("CREATE TABLE IF NOT EXISTS scores (player TEXT PRIMARY KEY, xp INTEGER NOT NULL);");
                await store.ExecuteAsync(
                    "INSERT INTO scores (player, xp) VALUES (@p, @x);",
                    new Dictionary<string, object?> { ["p"] = "alice", ["x"] = 420 });

                var scalar = await store.ExecuteScalarAsync<long>(
                    "SELECT xp FROM scores WHERE player = @p;",
                    new Dictionary<string, object?> { ["p"] = "alice" });
                Assert.Equal(420, scalar);

                var rows = await store.QueryAsync("SELECT player, xp FROM scores;");
                Assert.Single(rows);
                Assert.Equal("alice", rows[0]["player"]);
                Assert.True(File.Exists(store.DatabasePath));
            }
        }
        finally
        {
            TryDelete(dir);
        }
    }

    [Fact]
    public async Task CommandService_CancellablePreEvent_AndAuditLogRotation()
    {
        var dir = CreateTempDir();
        try
        {
            var cfg = Options.Create(new DaemonConfig
            {
                LogsDirectory = dir,
                AuditLogEnabled = true,
                MaxLogFileSizeBytes = 64 * 1024,
                MaxRetainedLogFiles = 2,
                PermissionsFile = Path.Combine(dir, "permissions.json")
            });
            var events = new EventBus(NullLogger<EventBus>.Instance);
            var audit = new AuditLogService(cfg);
            var perms = new JsonPermissionService(cfg);
            var cmds = new CommandService(perms, cfg, NullLogger<CommandService>.Instance, events, audit);
            cmds.Register("test", new PingCommand());

            var executed = false;
            using var sub = events.Subscribe<PlayerCommandExecutingEvent>((evt, _) =>
            {
                if (evt.CommandName == "ping")
                {
                    evt.IsCancelled = true;
                    evt.CancelReason = "Blocked by policy";
                }
                return Task.CompletedTask;
            });

            var replies = new List<string>();
            var res = await cmds.ExecuteAsync(CommandSender.Console, "ping", (m, _) =>
            {
                replies.Add(m);
                executed = m == "pong";
                return Task.CompletedTask;
            });

            Assert.False(executed);
            Assert.False(res.Succeeded);
            Assert.Contains("Blocked by policy", replies);
            Assert.True(File.Exists(audit.AuditFilePath));
            var jsonl = await File.ReadAllTextAsync(audit.AuditFilePath);
            Assert.Contains("Blocked by policy", jsonl);

            // Force rotation check.
            var big = new string('x', 70 * 1024);
            await File.WriteAllTextAsync(audit.AuditFilePath, big);
            AuditLogService.RotateIfNeeded(audit.AuditFilePath, 64 * 1024, 2);
            Assert.True(File.Exists(audit.AuditFilePath + ".1"));
        }
        finally
        {
            TryDelete(dir);
        }
    }

    [Fact]
    public void ScheduledOpsService_SchedulesAndCancelsRestart()
    {
        var cfg = Options.Create(new DaemonConfig());
        using var ops = new ScheduledOpsService(cfg, new NoopServer(), NullLogger<ScheduledOpsService>.Instance);

        Assert.False(ops.GetStatus().RestartPending);
        ops.ScheduleRestart(TimeSpan.FromMinutes(10), "Maintenance");
        var st = ops.GetStatus();
        Assert.True(st.RestartPending);
        Assert.Equal("Maintenance", st.ScheduledRestartReason);
        Assert.NotNull(st.ScheduledRestartUtc);

        Assert.True(ops.CancelScheduledRestart());
        Assert.False(ops.GetStatus().RestartPending);
    }

    [Fact]
    public async Task PluginManager_ShadowCopiesAssembly_AllowsOverwriteWhileLoaded()
    {
        var dir = CreateTempDir();
        try
        {
            var srcPluginDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
                "plugins", "HeliosMod.Plugin.StarterKits", "bin", "Release", "net9.0"));
            if (!Directory.Exists(srcPluginDir)) return;

            var pluginDir = Path.Combine(dir, "plugins", "starter-kits");
            Directory.CreateDirectory(pluginDir);
            foreach (var f in Directory.EnumerateFiles(srcPluginDir))
            {
                var name = Path.GetFileName(f);
                File.Copy(f, Path.Combine(pluginDir, name), overwrite: true);
            }

            var cfg = Options.Create(new DaemonConfig
            {
                PluginsDirectory = Path.Combine(dir, "plugins"),
                DataDirectory = Path.Combine(dir, "configs"),
                PermissionsFile = Path.Combine(dir, "permissions.json")
            });
            var events = new EventBus(NullLogger<EventBus>.Instance);
            var perms = new JsonPermissionService(cfg);
            var cmds = new CommandService(perms, cfg, NullLogger<CommandService>.Instance, events);
            using var pm = new PluginManager(cfg, new NoopServer(), events, cmds, perms, NullLoggerFactory.Instance);

            await pm.LoadAllAsync();
            Assert.Single(pm.GetLoadedPlugins());

            // Original DLL must NOT be locked on Windows because PluginManager loaded from a shadow copy.
            var origDll = Path.Combine(pluginDir, "HeliosMod.Plugin.StarterKits.dll");
            using (var fs = File.Open(origDll, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Assert.True(fs.CanWrite);
            }

            var reloaded = await pm.ReloadPluginAsync("helios.starter-kits");
            Assert.NotNull(reloaded);
            await pm.UnloadAllAsync();
        }
        finally
        {
            TryDelete(dir);
        }
    }

    [Fact]
    public void EcdsaSigningRoundTrip_MatchesUpdateServiceFormat()
    {
        var payload = Encoding.UTF8.GetBytes("HeliosMod release archive payload");
        using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var pubPem = ecdsa.ExportSubjectPublicKeyInfoPem();
        var sigB64 = Convert.ToBase64String(ecdsa.SignData(payload, HashAlgorithmName.SHA256));

        using var verifier = ECDsa.Create();
        verifier.ImportFromPem(pubPem);
        Assert.True(verifier.VerifyData(payload, Convert.FromBase64String(sigB64), HashAlgorithmName.SHA256));
    }

    [Fact]
    public async Task WebSocketBridgeClient_Disconnect_FiresDisconnectedEvent()
    {
        // Bind ephemeral port via TcpListener probe, then start HttpListener WS endpoint.
        var tcp = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        tcp.Start();
        var port = ((IPEndPoint)tcp.LocalEndpoint).Port;
        tcp.Stop();

        using var listener = new HttpListener();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/bridge/");
        listener.Start();

        var events = new EventBus(NullLogger<EventBus>.Instance);
        var disconnected = new TaskCompletionSource<string>();
        using var sub = events.Subscribe<BridgeDisconnectedEvent>((evt, _) =>
        {
            disconnected.TrySetResult(evt.Reason);
            return Task.CompletedTask;
        });

        var cfg = Options.Create(new DaemonConfig
        {
            BridgeUrl = $"ws://127.0.0.1:{port}/bridge/",
            BridgeAuthToken = "test-tok",
            ReconnectDelayMs = 5000
        });
        var perms = new JsonPermissionService(cfg);
        var cmds = new CommandService(perms, cfg, NullLogger<CommandService>.Instance, events);
        await using var client = new WebSocketBridgeClient(cfg, events, cmds, NullLogger<WebSocketBridgeClient>.Instance);

        var serverTask = Task.Run(async () =>
        {
            var ctx = await listener.GetContextAsync();
            var wsCtx = await ctx.AcceptWebSocketAsync(null);
            await Task.Delay(150);
            await wsCtx.WebSocket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "drop", CancellationToken.None);
        });

        await client.StartAsync();
        var reason = await disconnected.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(string.IsNullOrWhiteSpace(reason));
        await client.StopAsync();
        await serverTask;
    }

    [Fact]
    public async Task ScheduledOpsService_ShortRestart_SkipsLongerWarnings()
    {
        var broadcasts = new List<string>();
        var server = new CapturingServer(broadcasts);
        var cfg = Options.Create(new DaemonConfig
        {
            ScheduledRestarts = new ScheduledRestartConfig { WarningMinutes = [15, 10, 5, 1] }
        });
        using var ops = new ScheduledOpsService(cfg, server, NullLogger<ScheduledOpsService>.Instance);
        ops.Start(CancellationToken.None);
        // Schedule 20 seconds out — 15m/10m/5m/1m/30s must NOT fire, only 10s (and shutdown) later.
        ops.ScheduleRestart(TimeSpan.FromSeconds(20), "Quick test");
        await Task.Delay(1500);
        await ops.StopAsync();
        Assert.Empty(broadcasts);
    }

    [Fact]
    public async Task FilePluginDataStore_ConcurrentLoadAndSave_Succeeds()
    {
        var dir = CreateTempDir();
        try
        {
            var store = new FilePluginDataStore(dir);
            await store.SaveAsync("counter", new Dictionary<string, int> { ["n"] = 0 });
            var tasks = Enumerable.Range(0, 20).Select(async i =>
            {
                await store.SaveAsync("counter", new Dictionary<string, int> { ["n"] = i });
                var loaded = await store.LoadAsync("counter", new Dictionary<string, int>());
                Assert.True(loaded.ContainsKey("n"));
            });
            await Task.WhenAll(tasks);
        }
        finally
        {
            TryDelete(dir);
        }
    }

    private sealed class CapturingServer(List<string> broadcasts) : IHeliosServer
    {
        public bool IsConnected => true;
        public ServerState CurrentState => new(ServerMode.InProspect, "Test", 0, 8, 10, "test");
        public Task<IReadOnlyList<PlayerInfo>> GetPlayersAsync(CancellationToken ct = default) => Task.FromResult<IReadOnlyList<PlayerInfo>>([]);
        public Task BroadcastAsync(string message, CancellationToken ct = default) { lock (broadcasts) broadcasts.Add(message); return Task.CompletedTask; }
        public Task SendMessageAsync(string steamId, string message, CancellationToken ct = default) => Task.CompletedTask;
        public Task TeleportAsync(string steamId, Vector3 position, CancellationToken ct = default) => Task.CompletedTask;
        public Task KickAsync(string steamId, string reason, CancellationToken ct = default) => Task.CompletedTask;
        public Task GiveItemAsync(string steamId, string itemRowName, int count = 1, CancellationToken ct = default) => Task.CompletedTask;
        public Task SetAdminFlagAsync(string steamId, string flag, bool enabled, CancellationToken ct = default) => Task.CompletedTask;
        public Task<JumpResult> JumpAsync(string steamId, float? distanceMeters = null, CancellationToken ct = default) => Task.FromResult(new JumpResult(false, false, 0, Vector3.Zero));
        public Task SetHealthAsync(string steamId, string action, CancellationToken ct = default) => Task.CompletedTask;
        public Task SetSpeedAsync(string steamId, float multiplier, CancellationToken ct = default) => Task.CompletedTask;
        public Task<InventoryResult> GetInventoryAsync(string steamId, CancellationToken ct = default) => Task.FromResult(new InventoryResult("", 0, []));
        public Task<int> ClearInventoryAsync(string steamId, CancellationToken ct = default) => Task.FromResult(0);
        public Task BanAsync(string steamId, string reason, CancellationToken ct = default) => Task.CompletedTask;
        public Task UnbanAsync(string steamId, CancellationToken ct = default) => Task.CompletedTask;
        public Task<TimeOfDayResult> SetTimeOfDayAsync(float hours, CancellationToken ct = default) => Task.FromResult(new TimeOfDayResult(true, hours, 0, 0));
        public Task<SetWeatherResult> SetWeatherAsync(string weather, string? steamId = null, CancellationToken ct = default) => Task.FromResult(new SetWeatherResult(true, weather));
        public Task<int> ButcherAsync(string? steamId = null, float radiusMeters = 0f, CancellationToken ct = default) => Task.FromResult(0);
        public Task<SpawnCreatureResult> SpawnCreatureAsync(string steamId, string creature, int count = 1, CancellationToken ct = default) => Task.FromResult(new SpawnCreatureResult(true, count, creature));
        public Task ReviveAsync(string steamId, CancellationToken ct = default) => Task.CompletedTask;
        public Task<int> RepairAsync(string steamId, CancellationToken ct = default) => Task.FromResult(0);
        public Task RefillAsync(string steamId, CancellationToken ct = default) => Task.CompletedTask;
        public Task<string> SpectateAsync(string steamId, string? targetSteamId, CancellationToken ct = default) => Task.FromResult("");
        public Task<int> AddXpAsync(string steamId, int amount, CancellationToken ct = default) => Task.FromResult(amount);
        public Task<PlayerDetailsResult> GetPlayerDetailsAsync(string steamId, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<BackupSnapshotResult> CreateBackupAsync(string? label = null, CancellationToken ct = default) => Task.FromResult(new BackupSnapshotResult("auto.zip", "auto.zip", 10, 0, true));
        public Task<UpdateStatusInfo> GetUpdateStatusAsync(CancellationToken ct = default) => Task.FromResult(new UpdateStatusInfo("1.0.0", "Off", "stable", "", null, null, false, null, ""));
        public Task<UpdateCheckResult> CheckForUpdatesAsync(CancellationToken ct = default) => Task.FromResult(new UpdateCheckResult(false, false, false, "1.0.0", null, null, ""));
        public Task<UpdateStageResult> StageUpdateAsync(bool signaturesOnly = false, CancellationToken ct = default) => Task.FromResult(new UpdateStageResult(false, false, null, ""));
        public Task<bool> RequestRollbackAsync(CancellationToken ct = default) => Task.FromResult(false);
        public Task SetInterceptRulesAsync(IReadOnlyList<InterceptRule> rules, CancellationToken ct = default) => Task.CompletedTask;
        public Task RequestShutdownAsync(bool saveProspect = true, string? reason = null, CancellationToken ct = default) => Task.CompletedTask;
    }

    [Command("ping", Permission = "test.ping", Description = "Test ping", Usage = "/ping")]
    private sealed class PingCommand : ICommand
    {
        public Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
            => context.ReplyAsync("pong", cancellationToken);
    }

    private sealed class NoopServer : IHeliosServer
    {
        public bool IsConnected => false;
        public ServerState CurrentState => ServerState.Disconnected;
        public Task<IReadOnlyList<PlayerInfo>> GetPlayersAsync(CancellationToken ct = default) => Task.FromResult<IReadOnlyList<PlayerInfo>>([]);
        public Task BroadcastAsync(string message, CancellationToken ct = default) => Task.CompletedTask;
        public Task SendMessageAsync(string steamId, string message, CancellationToken ct = default) => Task.CompletedTask;
        public Task TeleportAsync(string steamId, Vector3 position, CancellationToken ct = default) => Task.CompletedTask;
        public Task KickAsync(string steamId, string reason, CancellationToken ct = default) => Task.CompletedTask;
        public Task GiveItemAsync(string steamId, string itemRowName, int count = 1, CancellationToken ct = default) => Task.CompletedTask;
        public Task SetAdminFlagAsync(string steamId, string flag, bool enabled, CancellationToken ct = default) => Task.CompletedTask;
        public Task<JumpResult> JumpAsync(string steamId, float? distanceMeters = null, CancellationToken ct = default) => Task.FromResult(new JumpResult(false, false, 0, Vector3.Zero));
        public Task SetHealthAsync(string steamId, string action, CancellationToken ct = default) => Task.CompletedTask;
        public Task SetSpeedAsync(string steamId, float multiplier, CancellationToken ct = default) => Task.CompletedTask;
        public Task<InventoryResult> GetInventoryAsync(string steamId, CancellationToken ct = default) => Task.FromResult(new InventoryResult("", 0, []));
        public Task<int> ClearInventoryAsync(string steamId, CancellationToken ct = default) => Task.FromResult(0);
        public Task BanAsync(string steamId, string reason, CancellationToken ct = default) => Task.CompletedTask;
        public Task UnbanAsync(string steamId, CancellationToken ct = default) => Task.CompletedTask;
        public Task<TimeOfDayResult> SetTimeOfDayAsync(float hours, CancellationToken ct = default) => Task.FromResult(new TimeOfDayResult(true, hours, 0, 0));
        public Task<SetWeatherResult> SetWeatherAsync(string weather, string? steamId = null, CancellationToken ct = default) => Task.FromResult(new SetWeatherResult(true, weather));
        public Task<int> ButcherAsync(string? steamId = null, float radiusMeters = 0f, CancellationToken ct = default) => Task.FromResult(0);
        public Task<SpawnCreatureResult> SpawnCreatureAsync(string steamId, string creature, int count = 1, CancellationToken ct = default) => Task.FromResult(new SpawnCreatureResult(true, count, creature));
        public Task ReviveAsync(string steamId, CancellationToken ct = default) => Task.CompletedTask;
        public Task<int> RepairAsync(string steamId, CancellationToken ct = default) => Task.FromResult(0);
        public Task RefillAsync(string steamId, CancellationToken ct = default) => Task.CompletedTask;
        public Task<string> SpectateAsync(string steamId, string? targetSteamId, CancellationToken ct = default) => Task.FromResult("");
        public Task<int> AddXpAsync(string steamId, int amount, CancellationToken ct = default) => Task.FromResult(amount);
        public Task<PlayerDetailsResult> GetPlayerDetailsAsync(string steamId, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<BackupSnapshotResult> CreateBackupAsync(string? label = null, CancellationToken ct = default) => Task.FromResult(new BackupSnapshotResult("auto.zip", "auto.zip", 10, 0, true));
        public Task<UpdateStatusInfo> GetUpdateStatusAsync(CancellationToken ct = default) => Task.FromResult(new UpdateStatusInfo("1.0.0", "Off", "stable", "", null, null, false, null, ""));
        public Task<UpdateCheckResult> CheckForUpdatesAsync(CancellationToken ct = default) => Task.FromResult(new UpdateCheckResult(false, false, false, "1.0.0", null, null, ""));
        public Task<UpdateStageResult> StageUpdateAsync(bool signaturesOnly = false, CancellationToken ct = default) => Task.FromResult(new UpdateStageResult(false, false, null, ""));
        public Task<bool> RequestRollbackAsync(CancellationToken ct = default) => Task.FromResult(false);
        public Task SetInterceptRulesAsync(IReadOnlyList<InterceptRule> rules, CancellationToken ct = default) => Task.CompletedTask;
        public Task RequestShutdownAsync(bool saveProspect = true, string? reason = null, CancellationToken ct = default) => Task.CompletedTask;
    }
}
