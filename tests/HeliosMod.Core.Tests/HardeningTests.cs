using System.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using HeliosMod.Core.Bridge;
using HeliosMod.Core.Commands;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Events;
using HeliosMod.Core.Logging;
using HeliosMod.Core.Permissions;
using HeliosMod.Core.Plugins;
using HeliosMod.Core.Rcon;
using HeliosMod.Core.Storage;
using HeliosMod.Protocol.Models;
using HeliosMod.Protocol.Rpc;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace HeliosMod.Core.Tests;

public sealed class HardeningTests
{
    private sealed class DummyBridgeConnection : IBridgeConnection
    {
        public bool IsConnected => false;
        public ServerState CurrentState => ServerState.Disconnected;
        public string ServerBuild => "test";
        public IReadOnlyDictionary<string, bool> SymbolsResolved { get; } = new Dictionary<string, bool>();
        public Task StartAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task StopAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<TResult> SendRequestAsync<TParams, TResult>(string method, TParams parameters, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("Not connected");
        public Task SendNotificationAsync<TParams>(string method, TParams parameters, CancellationToken cancellationToken = default)
            => Task.CompletedTask;
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class RecordingBridgeConnection : IBridgeConnection
    {
        public bool IsConnected { get; set; } = true;
        public ServerState CurrentState => ServerState.Disconnected;
        public string ServerBuild => "test";
        public IReadOnlyDictionary<string, bool> SymbolsResolved { get; } = new Dictionary<string, bool>();
        public List<ServerLogParams> Logs { get; } = [];
        public Task StartAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task StopAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<TResult> SendRequestAsync<TParams, TResult>(string method, TParams parameters, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("Not used");
        public Task SendNotificationAsync<TParams>(string method, TParams parameters, CancellationToken cancellationToken = default)
        {
            if (parameters is ServerLogParams p)
            {
                lock (Logs) Logs.Add(p);
            }
            return Task.CompletedTask;
        }
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class ThrowingGiveServer : IHeliosServer
    {
        public bool IsConnected => true;
        public ServerState CurrentState => ServerState.Disconnected;
        public int Calls { get; private set; }
        public bool ThrowOnCallNumber { get; set; } = true;
        public int FailAtCall { get; set; } = 1;

        public Task<IReadOnlyList<PlayerInfo>> GetPlayersAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<PlayerInfo>>([]);
        public Task BroadcastAsync(string message, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task SendMessageAsync(string steamId, string message, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task TeleportAsync(string steamId, Vector3 position, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task KickAsync(string steamId, string reason, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task SetAdminFlagAsync(string steamId, string flag, bool enabled, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<JumpResult> JumpAsync(string steamId, float? distanceMeters = null, CancellationToken cancellationToken = default) => Task.FromResult(new JumpResult(true, false, distanceMeters ?? 30f, Vector3.Zero));
        public Task SetHealthAsync(string steamId, string action, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task SetSpeedAsync(string steamId, float multiplier, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<InventoryResult> GetInventoryAsync(string steamId, CancellationToken cancellationToken = default) => Task.FromResult(new InventoryResult(steamId, 0, []));
        public Task<int> ClearInventoryAsync(string steamId, CancellationToken cancellationToken = default) => Task.FromResult(0);
        public Task BanAsync(string steamId, string reason, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task UnbanAsync(string steamId, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<TimeOfDayResult> SetTimeOfDayAsync(float hours, CancellationToken cancellationToken = default) => Task.FromResult(new TimeOfDayResult(true, hours >= 0 ? hours : 12f, 0f, 0f));
        public Task<SetWeatherResult> SetWeatherAsync(string weather, string? steamId = null, CancellationToken cancellationToken = default) => Task.FromResult(new SetWeatherResult(true, weather));
        public Task<int> ButcherAsync(string? steamId = null, float radiusMeters = 0f, CancellationToken cancellationToken = default) => Task.FromResult(0);
        public Task<SpawnCreatureResult> SpawnCreatureAsync(string steamId, string creature, int count = 1, CancellationToken cancellationToken = default) => Task.FromResult(new SpawnCreatureResult(true, count, creature));
        public Task ReviveAsync(string steamId, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<int> RepairAsync(string steamId, CancellationToken cancellationToken = default) => Task.FromResult(0);
        public Task RefillAsync(string steamId, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<string> SpectateAsync(string steamId, string? targetSteamId, CancellationToken cancellationToken = default) => Task.FromResult(targetSteamId ?? "self");
        public Task<int> AddXpAsync(string steamId, int amount, CancellationToken cancellationToken = default) => Task.FromResult(amount);
        public Task<PlayerDetailsResult> GetPlayerDetailsAsync(string steamId, CancellationToken cancellationToken = default) => Task.FromResult(new PlayerDetailsResult(steamId, steamId, Vector3.Zero, false, DateTimeOffset.UtcNow, 0, true, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 0));
        public Task<BackupSnapshotResult> CreateBackupAsync(string? label = null, CancellationToken cancellationToken = default) => Task.FromResult(new BackupSnapshotResult("prospects-test.zip", "prospects-test.zip", 10, 0, true));
        public Task<UpdateStatusInfo> GetUpdateStatusAsync(CancellationToken cancellationToken = default) => Task.FromResult(new UpdateStatusInfo("1.0.0", "Notify", "stable", "", null, null, false, null, "ok"));
        public Task<UpdateCheckResult> CheckForUpdatesAsync(CancellationToken cancellationToken = default) => Task.FromResult(new UpdateCheckResult(true, false, false, "1.0.0", "1.0.0", null, "up to date"));
        public Task<UpdateStageResult> StageUpdateAsync(bool signaturesOnly = false, CancellationToken cancellationToken = default) => Task.FromResult(new UpdateStageResult(true, true, "1.0.0", "staged"));
        public Task<bool> RequestRollbackAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);
        public Task SetInterceptRulesAsync(IReadOnlyList<InterceptRule> rules, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RequestShutdownAsync(bool saveProspect = true, string? reason = null, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task GiveItemAsync(string steamId, string itemRowName, int count = 1, CancellationToken cancellationToken = default)
        {
            Calls++;
            if (ThrowOnCallNumber && Calls == FailAtCall)
            {
                throw new InvalidOperationException("Simulated RPC failure");
            }
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task AdminApiServer_EnforcesAuthJsonValidationAndBodyLimit()
    {
        var port = GetFreePort();
        var tempRoot = Path.Combine(Path.GetTempPath(), $"helios-api-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempRoot);
        try
        {
            var cfg = Options.Create(new DaemonConfig
            {
                AdminApiEnabled = true,
                AdminApiUrl = $"http://127.0.0.1:{port}/",
                AdminApiToken = "super-secret-token",
                PluginsDirectory = Path.Combine(tempRoot, "plugins"),
                DataDirectory = Path.Combine(tempRoot, "data"),
                PermissionsFile = Path.Combine(tempRoot, "permissions.json")
            });

            var bridge = new DummyBridgeConnection();
            var server = new HeliosServerProxy(bridge);
            var events = new EventBus(NullLogger<EventBus>.Instance);
            var perms = new JsonPermissionService(cfg);
            var commands = new CommandService(perms, cfg, NullLogger<CommandService>.Instance);
            var plugins = new PluginManager(cfg, server, events, commands, perms, NullLoggerFactory.Instance);
            await using var api = new AdminApiServer(cfg, bridge, server, commands, plugins, NullLogger<AdminApiServer>.Instance);
            await api.StartAsync();

            using var http = new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:{port}") };

            // 1. Wrong bearer token -> 401
            using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/state"))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "wrong-token");
                using var resp = await http.SendAsync(req);
                Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
            }

            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "super-secret-token");

            // 2. Malformed JSON -> 400
            using (var resp = await http.PostAsync("/api/command", new StringContent("{not valid json", Encoding.UTF8, "application/json")))
            {
                Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
            }

            // 3. Oversized body (> 64 KB) -> 413
            var bigBody = "{\"command\":\"" + new string('a', 70 * 1024) + "\"}";
            using (var resp = await http.PostAsync("/api/command", new StringContent(bigBody, Encoding.UTF8, "application/json")))
            {
                Assert.Equal(HttpStatusCode.RequestEntityTooLarge, resp.StatusCode);
            }
        }
        finally
        {
            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
        }
    }

    [Fact]
    public async Task PluginManager_IsolatesBrokenPluginDirectory()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"helios-pm-{Guid.NewGuid():N}");
        var pluginsDir = Path.Combine(tempRoot, "plugins");
        var badDir = Path.Combine(pluginsDir, "bad-plugin");
        var goodDir = Path.Combine(pluginsDir, "core-admin");
        Directory.CreateDirectory(badDir);
        Directory.CreateDirectory(goodDir);

        try
        {
            // Broken plugin with invalid JSON manifest
            await File.WriteAllTextAsync(Path.Combine(badDir, "plugin.json"), "{broken");
            // Copy real CoreAdmin output into goodDir
            var srcDir = FindPluginOutputDir("HeliosMod.Plugin.CoreAdmin");
            foreach (var f in Directory.EnumerateFiles(srcDir))
            {
                File.Copy(f, Path.Combine(goodDir, Path.GetFileName(f)), overwrite: true);
            }

            var cfg = Options.Create(new DaemonConfig
            {
                PluginsDirectory = pluginsDir,
                DataDirectory = Path.Combine(tempRoot, "data"),
                PermissionsFile = Path.Combine(tempRoot, "permissions.json")
            });
            var bridge = new DummyBridgeConnection();
            var server = new HeliosServerProxy(bridge);
            var events = new EventBus(NullLogger<EventBus>.Instance);
            var perms = new JsonPermissionService(cfg);
            var commands = new CommandService(perms, cfg, NullLogger<CommandService>.Instance);
            var manager = new PluginManager(cfg, server, events, commands, perms, NullLoggerFactory.Instance);

            await manager.LoadAllAsync();
            var loaded = manager.GetLoadedPlugins();
            Assert.Single(loaded);
            Assert.Equal("helios.core-admin", loaded[0].Manifest.Id);
            await manager.UnloadAllAsync();
        }
        finally
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            if (Directory.Exists(tempRoot))
            {
                try { Directory.Delete(tempRoot, recursive: true); } catch (UnauthorizedAccessException) { }
            }
        }
    }

    [Fact]
    public async Task FilePluginDataStore_HandlesConcurrentWritesSafely()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"helios-store-{Guid.NewGuid():N}");
        try
        {
            var store = new FilePluginDataStore(tempRoot);
            var tasks = Enumerable.Range(0, 20)
                .Select(i => store.SaveAsync("shared", new Dictionary<string, int> { ["v"] = i }));
            await Task.WhenAll(tasks);

            var loaded = await store.LoadAsync("shared", new Dictionary<string, int>());
            Assert.Single(loaded);
            Assert.InRange(loaded["v"], 0, 19);
            Assert.Empty(Directory.EnumerateFiles(tempRoot, "*.tmp"));
        }
        finally
        {
            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
        }
    }

    [Fact]
    public async Task StarterKits_RollsBackWhenZeroDelivered_AndKeepsCooldownOnPartialDelivery()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"helios-kits-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempRoot);
        try
        {
            var cfg = Options.Create(new DaemonConfig
            {
                DataDirectory = Path.Combine(tempRoot, "data"),
                PermissionsFile = Path.Combine(tempRoot, "permissions.json"),
                CommandPrefix = "/"
            });
            var server = new ThrowingGiveServer { FailAtCall = 1 };
            var events = new EventBus(NullLogger<EventBus>.Instance);
            var perms = new JsonPermissionService(cfg);
            var commands = new CommandService(perms, cfg, NullLogger<CommandService>.Instance);
            var manager = new PluginManager(cfg, server, events, commands, perms, NullLoggerFactory.Instance);

            var alice = new PlayerInfo("76561198000000001", "Alice", new Vector3(0, 0, 0), false, DateTimeOffset.UtcNow);
            await perms.AddPlayerToRoleAsync(alice.SteamId, "admin");
            await manager.LoadFromDirectoryAsync(FindPluginOutputDir("HeliosMod.Plugin.StarterKits"));

            var replies = new List<string>();
            Task Reply(string m, CancellationToken _) { replies.Add(m); return Task.CompletedTask; }

            // Fail on item 1 (0 delivered) -> cooldown must be rolled back so retry is allowed
            var r1 = await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/kit starter", Reply);
            Assert.False(r1.Succeeded);

            // Fail on item 2 (1 delivered) -> retry must NOT be on cooldown from r1, and SHOULD keep cooldown after r2
            server.FailAtCall = 3; // call 2 succeeds (item 1), call 3 fails (item 2)
            var r2 = await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/kit starter", Reply);
            Assert.False(r2.Succeeded);

            // Next attempt must be blocked by cooldown (no dupe of item 1)
            replies.Clear();
            server.ThrowOnCallNumber = false;
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/kit starter", Reply);
            Assert.Contains(replies, r => r.Contains("cooldown"));

            await manager.UnloadAllAsync();
        }
        finally
        {
            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
        }
    }

    [Fact]
    public async Task BridgeConsoleLoggerProvider_FiltersNoiseAndFlushesBufferedLogs()
    {
        using var provider = new BridgeConsoleLoggerProvider();
        var cmdLogger = provider.CreateLogger("HeliosMod.Core.Commands.CommandService");
        var consoleLogger = provider.CreateLogger("HeliosMod.Console");
        var msLogger = provider.CreateLogger("Microsoft.Hosting.Lifetime");
        var pluginLogger = provider.CreateLogger("Plugin.helios.core-admin");

        // Log BEFORE bridge connects (must buffer and flush on attach)
        cmdLogger.LogInformation("Alice ran: /status");
        consoleLogger.LogInformation("Online: 0 players");
        msLogger.LogInformation("Application started (should be ignored)");
        msLogger.LogWarning("Host warning (should be forwarded)");
        pluginLogger.LogError(new InvalidOperationException("boom"), "Command failed");

        var recorder = new RecordingBridgeConnection();
        provider.AttachBridge(recorder);

        var deadline = DateTimeOffset.UtcNow.AddSeconds(3);
        while (DateTimeOffset.UtcNow < deadline)
        {
            lock (recorder.Logs)
            {
                if (recorder.Logs.Count >= 4) break;
            }
            await Task.Delay(25);
        }

        lock (recorder.Logs)
        {
            Assert.Equal(4, recorder.Logs.Count);
            Assert.Contains(recorder.Logs, l => l.Level == "info" && l.Category == "Commands" && l.Message.Contains("Alice ran: /status"));
            Assert.Contains(recorder.Logs, l => l.Level == "info" && l.Category == "Console" && l.Message.Contains("Online: 0 players"));
            Assert.Contains(recorder.Logs, l => l.Level == "warning" && l.Message.Contains("Host warning"));
            Assert.Contains(recorder.Logs, l => l.Level == "error" && l.Category == "CoreAdmin" && l.Message.Contains("InvalidOperationException: boom"));
            Assert.DoesNotContain(recorder.Logs, l => l.Message.Contains("Application started"));
        }
    }

    private static string FindPluginOutputDir(string pluginProjectName)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "HeliosMod.sln")))
        {
            dir = dir.Parent;
        }
        Assert.NotNull(dir);
        var config = AppContext.BaseDirectory.Contains("Release", StringComparison.OrdinalIgnoreCase) ? "Release" : "Debug";
        var path = Path.Combine(dir!.FullName, "plugins", pluginProjectName, "bin", config, "net9.0");
        Assert.True(Directory.Exists(path), $"Expected compiled plugin at {path}");
        return path;
    }

    private static int GetFreePort()
    {
        using var tcp = new TcpListener(IPAddress.Loopback, 0);
        tcp.Start();
        return ((IPEndPoint)tcp.LocalEndpoint).Port;
    }
}
