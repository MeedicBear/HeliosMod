using System.IO.Compression;
using HeliosMod.Core.Commands;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Events;
using HeliosMod.Core.Ops;
using HeliosMod.Core.Permissions;
using HeliosMod.Core.Plugins;
using HeliosMod.Protocol.Models;
using HeliosMod.Protocol.Rpc;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace HeliosMod.Core.Tests;

public sealed class StarterPluginsTests
{
    private sealed class FakeServer : IHeliosServer
    {
        public bool IsConnected => true;
        public ServerState CurrentState { get; } = new(ServerMode.InProspect, "Olympus", 2, 8, 100, "test");
        public List<PlayerInfo> Players { get; } =
        [
            new("76561198000000001", "Alice", new Vector3(10, 20, 30), false, DateTimeOffset.UtcNow),
            new("76561198000000002", "Bob", new Vector3(100, 200, 300), false, DateTimeOffset.UtcNow)
        ];
        public List<(string SteamId, Vector3 Position)> Teleports { get; } = [];
        public List<(string SteamId, string Item, int Count)> GivenItems { get; } = [];
        public List<(string SteamId, string Message)> Messages { get; } = [];

        public Task<IReadOnlyList<PlayerInfo>> GetPlayersAsync(CancellationToken ct = default) => Task.FromResult<IReadOnlyList<PlayerInfo>>(Players);
        public Task BroadcastAsync(string message, CancellationToken ct = default) => Task.CompletedTask;
        public Task SendMessageAsync(string steamId, string message, CancellationToken ct = default) { Messages.Add((steamId, message)); return Task.CompletedTask; }
        public Task TeleportAsync(string steamId, Vector3 position, CancellationToken ct = default) { Teleports.Add((steamId, position)); return Task.CompletedTask; }
        public Task KickAsync(string steamId, string reason, CancellationToken ct = default) => Task.CompletedTask;
        public Task GiveItemAsync(string steamId, string itemRowName, int count = 1, CancellationToken ct = default) { GivenItems.Add((steamId, itemRowName, count)); return Task.CompletedTask; }
        public Task SetAdminFlagAsync(string steamId, string flag, bool enabled, CancellationToken ct = default) => Task.CompletedTask;
        public Task<JumpResult> JumpAsync(string steamId, float? distanceMeters = null, CancellationToken ct = default) => Task.FromResult(new JumpResult(true, false, distanceMeters ?? 30f, Vector3.Zero));
        public Task SetHealthAsync(string steamId, string action, CancellationToken ct = default) => Task.CompletedTask;
        public Task SetSpeedAsync(string steamId, float multiplier, CancellationToken ct = default) => Task.CompletedTask;
        public Task<InventoryResult> GetInventoryAsync(string steamId, CancellationToken ct = default) => Task.FromResult(new InventoryResult(steamId, 0, []));
        public Task<int> ClearInventoryAsync(string steamId, CancellationToken ct = default) => Task.FromResult(0);
        public Task BanAsync(string steamId, string reason, CancellationToken ct = default) => Task.CompletedTask;
        public Task UnbanAsync(string steamId, CancellationToken ct = default) => Task.CompletedTask;
        public Task<TimeOfDayResult> SetTimeOfDayAsync(float hours, CancellationToken ct = default) => Task.FromResult(new TimeOfDayResult(true, hours >= 0 ? hours : 12f, 0f, 0f));
        public Task<SetWeatherResult> SetWeatherAsync(string weather, string? steamId = null, CancellationToken ct = default) => Task.FromResult(new SetWeatherResult(true, weather));
        public Task<int> ButcherAsync(string? steamId = null, float radiusMeters = 0f, CancellationToken ct = default) => Task.FromResult(0);
        public Task<SpawnCreatureResult> SpawnCreatureAsync(string steamId, string creature, int count = 1, CancellationToken ct = default) => Task.FromResult(new SpawnCreatureResult(true, count, creature));
        public Task ReviveAsync(string steamId, CancellationToken ct = default) => Task.CompletedTask;
        public Task<int> RepairAsync(string steamId, CancellationToken ct = default) => Task.FromResult(0);
        public Task RefillAsync(string steamId, CancellationToken ct = default) => Task.CompletedTask;
        public Task<string> SpectateAsync(string steamId, string? targetSteamId, CancellationToken ct = default) => Task.FromResult(targetSteamId ?? "self");
        public Task<int> AddXpAsync(string steamId, int amount, CancellationToken ct = default) => Task.FromResult(amount);
        public Task<PlayerDetailsResult> GetPlayerDetailsAsync(string steamId, CancellationToken ct = default) => Task.FromResult(new PlayerDetailsResult(steamId, steamId, Vector3.Zero, false, DateTimeOffset.UtcNow, 0, true, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 0));
        public Task<BackupSnapshotResult> CreateBackupAsync(string? label = null, CancellationToken ct = default) => Task.FromResult(new BackupSnapshotResult("prospects-test.zip", "prospects-test.zip", 10, 0, true));
        public Task<UpdateStatusInfo> GetUpdateStatusAsync(CancellationToken ct = default) => Task.FromResult(new UpdateStatusInfo("1.0.0", "Notify", "stable", "", null, null, false, null, "ok"));
        public Task<UpdateCheckResult> CheckForUpdatesAsync(CancellationToken ct = default) => Task.FromResult(new UpdateCheckResult(true, false, false, "1.0.0", "1.0.0", null, "up to date"));
        public Task<UpdateStageResult> StageUpdateAsync(bool signaturesOnly = false, CancellationToken ct = default) => Task.FromResult(new UpdateStageResult(true, true, "1.0.0", "staged"));
        public Task<bool> RequestRollbackAsync(CancellationToken ct = default) => Task.FromResult(false);
        public Task SetInterceptRulesAsync(IReadOnlyList<InterceptRule> rules, CancellationToken ct = default) => Task.CompletedTask;
        public Task RequestShutdownAsync(bool saveProspect = true, string? reason = null, CancellationToken ct = default) => Task.CompletedTask;
    }

    [Fact]
    public async Task AllStarterPlugins_LoadExecuteAndUnloadCleanly()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"helios-plugins-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempRoot);
        try
        {
            var cfg = Options.Create(new DaemonConfig
            {
                DataDirectory = Path.Combine(tempRoot, "data"),
                PermissionsFile = Path.Combine(tempRoot, "permissions.json"),
                CommandPrefix = "/"
            });

            var server = new FakeServer();
            var events = new EventBus(NullLogger<EventBus>.Instance);
            var perms = new JsonPermissionService(cfg);
            var commands = new CommandService(perms, cfg, NullLogger<CommandService>.Instance);
            var manager = new PluginManager(cfg, server, events, commands, perms, NullLoggerFactory.Instance);

            var alice = server.Players[0];
            var bob = server.Players[1];
            await perms.AddPlayerToRoleAsync(alice.SteamId, "admin");
            await perms.AddPlayerToRoleAsync(bob.SteamId, "admin");

            await manager.LoadFromDirectoryAsync(FindPluginOutputDir("HeliosMod.Plugin.TeleportHome"));
            await manager.LoadFromDirectoryAsync(FindPluginOutputDir("HeliosMod.Plugin.StarterKits"));
            await manager.LoadFromDirectoryAsync(FindPluginOutputDir("HeliosMod.Plugin.DiscordBridge"));
            Assert.Equal(3, manager.GetLoadedPlugins().Count);

            var replies = new List<string>();
            Task Reply(string m, CancellationToken _) { replies.Add(m); return Task.CompletedTask; }

            // TeleportHome: sethome -> homes -> home -> delhome
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/sethome base", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/homes", Reply);
            Assert.Contains(replies, r => r.Contains("base"));
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/home base", Reply);
            Assert.Single(server.Teleports);
            Assert.Equal(alice.Position, server.Teleports[0].Position);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/delhome base", Reply);

            // TPA: Alice -> Bob, Bob accepts
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/tpa Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(bob), "/tpaccept", Reply);
            Assert.Equal(2, server.Teleports.Count);
            Assert.Equal(alice.SteamId, server.Teleports[1].SteamId);
            Assert.Equal(bob.Position, server.Teleports[1].Position);

            // StarterKits: /kits, /kit starter succeeds once, second blocked by cooldown
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/kits", Reply);
            Assert.Contains(replies, r => r.Contains("starter"));
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/kit starter", Reply);
            Assert.Equal(3, server.GivenItems.Count);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/kit starter", Reply);
            Assert.Contains(replies, r => r.Contains("cooldown"));
            Assert.Equal(3, server.GivenItems.Count);

            // DiscordBridge dry-run safety
            await events.PublishAsync(new PlayerJoinedEvent(alice));
            await commands.ExecuteAsync(CommandSender.Console, "/discord status", Reply);
            Assert.Contains(replies, r => r.Contains("webhook=off") && r.Contains("bot=off") && r.Contains("out=0") && r.Contains("skip=1"));

            await manager.UnloadAllAsync();
            Assert.Empty(commands.GetCommands());
        }
        finally
        {
            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
        }
    }

    [Fact]
    public async Task ProspectBackupService_ZipsAndPrunesOldestArchives()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"helios-backup-{Guid.NewGuid():N}");
        var srcDir = Path.Combine(tempRoot, "prospects");
        var bakDir = Path.Combine(tempRoot, "backups");
        Directory.CreateDirectory(srcDir);
        await File.WriteAllTextAsync(Path.Combine(srcDir, "olympus.json"), "{\"name\":\"Olympus\"}");

        try
        {
            var svc = new ProspectBackupService();
            var r1 = svc.CreateBackup(srcDir, bakDir, maxBackupsToKeep: 2);
            await Task.Delay(25);
            var r2 = svc.CreateBackup(srcDir, bakDir, maxBackupsToKeep: 2);
            await Task.Delay(25);
            var r3 = svc.CreateBackup(srcDir, bakDir, maxBackupsToKeep: 2);

            Assert.True(r3.FileSizeBytes > 0);
            Assert.Equal(1, r3.PrunedCount);
            Assert.False(File.Exists(r1.BackupPath));
            Assert.True(File.Exists(r2.BackupPath));
            Assert.True(File.Exists(r3.BackupPath));

            using var zip = ZipFile.OpenRead(r3.BackupPath);
            Assert.Single(zip.Entries);
            Assert.Equal("olympus.json", zip.Entries[0].FullName);
        }
        finally
        {
            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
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
}
