using HeliosMod.Core.Commands;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Events;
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

public sealed class AdminSuiteTests
{
    private sealed class RecordingServer : IHeliosServer
    {
        public bool IsConnected => true;
        public ServerState CurrentState { get; } = new(ServerMode.InProspect, "Olympus", 2, 8, 50, "test");
        public List<PlayerInfo> Players { get; } =
        [
            new("76561198000000001", "Alice", new Vector3(10, 20, 30), true, DateTimeOffset.UtcNow),
            new("76561198000000002", "Bob", new Vector3(100, 200, 300), false, DateTimeOffset.UtcNow)
        ];

        public List<(string SteamId, string Flag, bool Enabled)> Flags { get; } = [];
        public List<(string SteamId, float? Distance)> Jumps { get; } = [];
        public List<(string SteamId, string Action)> HealthActions { get; } = [];
        public List<(string SteamId, float Mult)> Speeds { get; } = [];
        public List<(string SteamId, Vector3 Pos)> Teleports { get; } = [];
        public List<(string SteamId, string Item, int Count)> Given { get; } = [];
        public List<string> ClearedInventories { get; } = [];
        public List<(string SteamId, string Reason)> Bans { get; } = [];
        public List<string> Unbans { get; } = [];
        public List<float> TimeSets { get; } = [];
        public List<string> Weathers { get; } = [];
        public List<float> ButcherRadii { get; } = [];
        public List<(string SteamId, string Creature, int Count)> Spawns { get; } = [];
        public List<string> Revived { get; } = [];
        public List<string> Repaired { get; } = [];
        public List<string> Refilled { get; } = [];
        public List<(string SteamId, string? Target)> Spectates { get; } = [];
        public List<(string SteamId, int Amount)> XpGrants { get; } = [];
        public List<string?> Backups { get; } = [];
        public List<string> Broadcasts { get; } = [];
        public List<(string SteamId, string Message)> Messages { get; } = [];

        public Task<IReadOnlyList<PlayerInfo>> GetPlayersAsync(CancellationToken ct = default) => Task.FromResult<IReadOnlyList<PlayerInfo>>(Players);
        public Task BroadcastAsync(string message, CancellationToken ct = default) { Broadcasts.Add(message); return Task.CompletedTask; }
        public Task SendMessageAsync(string steamId, string message, CancellationToken ct = default) { Messages.Add((steamId, message)); return Task.CompletedTask; }
        public Task KickAsync(string steamId, string reason, CancellationToken ct = default) => Task.CompletedTask;
        public Task SetInterceptRulesAsync(IReadOnlyList<InterceptRule> rules, CancellationToken ct = default) => Task.CompletedTask;
        public Task RequestShutdownAsync(bool saveProspect = true, string? reason = null, CancellationToken ct = default) => Task.CompletedTask;

        public Task TeleportAsync(string steamId, Vector3 position, CancellationToken ct = default)
        {
            Teleports.Add((steamId, position));
            return Task.CompletedTask;
        }

        public Task GiveItemAsync(string steamId, string itemRowName, int count = 1, CancellationToken ct = default)
        {
            Given.Add((steamId, itemRowName, count));
            return Task.CompletedTask;
        }

        public Task SetAdminFlagAsync(string steamId, string flag, bool enabled, CancellationToken ct = default)
        {
            Flags.Add((steamId, flag, enabled));
            return Task.CompletedTask;
        }

        public Task<JumpResult> JumpAsync(string steamId, float? distanceMeters = null, CancellationToken ct = default)
        {
            Jumps.Add((steamId, distanceMeters));
            var dist = distanceMeters ?? 30f;
            return Task.FromResult(new JumpResult(true, true, dist, new Vector3(dist * 100f, 0, 110)));
        }

        public Task SetHealthAsync(string steamId, string action, CancellationToken ct = default)
        {
            HealthActions.Add((steamId, action));
            return Task.CompletedTask;
        }

        public Task SetSpeedAsync(string steamId, float multiplier, CancellationToken ct = default)
        {
            Speeds.Add((steamId, multiplier));
            return Task.CompletedTask;
        }

        public Task<InventoryResult> GetInventoryAsync(string steamId, CancellationToken ct = default)
            => Task.FromResult(new InventoryResult("Bob", 2,
            [
                new InventoryItemEntry("Inventory_0", 0, "Stone_Axe", 1),
                new InventoryItemEntry("Inventory_0", 1, "Bandage", 5)
            ]));

        public Task<int> ClearInventoryAsync(string steamId, CancellationToken ct = default)
        {
            ClearedInventories.Add(steamId);
            return Task.FromResult(2);
        }

        public Task BanAsync(string steamId, string reason, CancellationToken ct = default)
        {
            Bans.Add((steamId, reason));
            return Task.CompletedTask;
        }

        public Task UnbanAsync(string steamId, CancellationToken ct = default)
        {
            Unbans.Add(steamId);
            return Task.CompletedTask;
        }

        public Task<TimeOfDayResult> SetTimeOfDayAsync(float hours, CancellationToken ct = default)
        {
            TimeSets.Add(hours);
            var h = hours >= 0f ? hours : 12f;
            return Task.FromResult(new TimeOfDayResult(true, MathF.Floor(h), (h - MathF.Floor(h)) * 60f, 0f));
        }

        public Task<SetWeatherResult> SetWeatherAsync(string weather, string? steamId = null, CancellationToken ct = default)
        {
            Weathers.Add(weather);
            return Task.FromResult(new SetWeatherResult(true, weather));
        }

        public Task<int> ButcherAsync(string? steamId = null, float radiusMeters = 0f, CancellationToken ct = default)
        {
            ButcherRadii.Add(radiusMeters);
            return Task.FromResult(4);
        }

        public Task<SpawnCreatureResult> SpawnCreatureAsync(string steamId, string creature, int count = 1, CancellationToken ct = default)
        {
            Spawns.Add((steamId, creature, count));
            return Task.FromResult(new SpawnCreatureResult(true, count, $"BP_{creature}_C"));
        }

        public Task ReviveAsync(string steamId, CancellationToken ct = default)
        {
            Revived.Add(steamId);
            return Task.CompletedTask;
        }

        public Task<int> RepairAsync(string steamId, CancellationToken ct = default)
        {
            Repaired.Add(steamId);
            return Task.FromResult(3);
        }

        public Task RefillAsync(string steamId, CancellationToken ct = default)
        {
            Refilled.Add(steamId);
            return Task.CompletedTask;
        }

        public Task<string> SpectateAsync(string steamId, string? targetSteamId, CancellationToken ct = default)
        {
            Spectates.Add((steamId, targetSteamId));
            return Task.FromResult(string.IsNullOrEmpty(targetSteamId) ? "self" : "Bob");
        }

        public Task<int> AddXpAsync(string steamId, int amount, CancellationToken ct = default)
        {
            XpGrants.Add((steamId, amount));
            return Task.FromResult(1500 + amount);
        }

        public Task<PlayerDetailsResult> GetPlayerDetailsAsync(string steamId, CancellationToken ct = default)
            => Task.FromResult(new PlayerDetailsResult(steamId, "Bob", new Vector3(100, 200, 300), false, DateTimeOffset.UtcNow, 48, true, 90, 100, 80, 100, 75, 100, 60, 100, 50, 100, 2500));

        public Task<BackupSnapshotResult> CreateBackupAsync(string? label = null, CancellationToken ct = default)
        {
            Backups.Add(label);
            return Task.FromResult(new BackupSnapshotResult($"prospects-20261231-{label ?? "snap"}.zip", "/tmp/snap.zip", 2048, 0, true));
        }

        public List<string> UpdateOps { get; } = [];
        public Task<UpdateStatusInfo> GetUpdateStatusAsync(CancellationToken ct = default)
        {
            UpdateOps.Add("status");
            return Task.FromResult(new UpdateStatusInfo("1.0.0", "Notify", "stable", "file:///m.json", "1.1.0", null, true, DateTimeOffset.UtcNow, "Update v1.1.0 available"));
        }
        public Task<UpdateCheckResult> CheckForUpdatesAsync(CancellationToken ct = default)
        {
            UpdateOps.Add("check");
            return Task.FromResult(new UpdateCheckResult(true, true, false, "1.0.0", "1.1.0", "notes", "Update v1.1.0 available"));
        }
        public Task<UpdateStageResult> StageUpdateAsync(bool signaturesOnly = false, CancellationToken ct = default)
        {
            UpdateOps.Add(signaturesOnly ? "sigs" : "download");
            return Task.FromResult(new UpdateStageResult(true, true, signaturesOnly ? "sigs-1" : "1.1.0", "Staged OK"));
        }
        public Task<bool> RequestRollbackAsync(CancellationToken ct = default)
        {
            UpdateOps.Add("rollback");
            return Task.FromResult(true);
        }
    }

    [Fact]
    public async Task CoreAdminSuite_AllCommandsDispatchExpectedRpcsAndConfirmations()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"helios-admin-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempRoot);
        try
        {
            var cfg = Options.Create(new DaemonConfig
            {
                DataDirectory = Path.Combine(tempRoot, "data"),
                PermissionsFile = Path.Combine(tempRoot, "permissions.json"),
                CommandPrefix = "/"
            });
            var server = new RecordingServer();
            var events = new EventBus(NullLogger<EventBus>.Instance);
            var perms = new JsonPermissionService(cfg);
            var commands = new CommandService(perms, cfg, NullLogger<CommandService>.Instance);
            var manager = new PluginManager(cfg, server, events, commands, perms, NullLoggerFactory.Instance);

            var alice = server.Players[0];
            var bob = server.Players[1];
            await perms.AddPlayerToRoleAsync(alice.SteamId, "admin");
            await manager.LoadFromDirectoryAsync(FindCoreAdminOutputDir());

            var replies = new List<string>();
            Task Reply(string m, CancellationToken _) { replies.Add(m); return Task.CompletedTask; }

            // Toggle commands
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/god", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/god", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/v on Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/noclip", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/fly on", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/freecraft on", Reply);

            Assert.Contains(server.Flags, f => f == (alice.SteamId, "god", true));
            Assert.Contains(server.Flags, f => f == (alice.SteamId, "god", false));
            Assert.Contains(server.Flags, f => f == (bob.SteamId, "vanish", true));
            Assert.Contains(server.Flags, f => f == (alice.SteamId, "noclip", true));
            Assert.Contains(server.Flags, f => f == (alice.SteamId, "fly", true));
            Assert.Contains(server.Flags, f => f == (alice.SteamId, "freecraft", true));

            // Jump & Teleport
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/jump 45", Reply);
            Assert.Equal((alice.SteamId, 45f), server.Jumps[0]);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/tp Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/tp 1 2 3", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/tphere Bob", Reply);
            Assert.Equal(3, server.Teleports.Count);
            Assert.Equal((alice.SteamId, bob.Position), server.Teleports[0]);
            Assert.Equal((alice.SteamId, new Vector3(1, 2, 3)), server.Teleports[1]);
            Assert.Equal((bob.SteamId, alice.Position), server.Teleports[2]);

            // Heal, Slay, Give, Speed
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/heal Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/slay Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/give Stone_Axe 3 Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/speed 2.5", Reply);

            Assert.Contains((bob.SteamId, "heal"), server.HealthActions);
            Assert.Contains((bob.SteamId, "slay"), server.HealthActions);
            Assert.Single(server.Given, (bob.SteamId, "Stone_Axe", 3));
            Assert.Single(server.Speeds, (alice.SteamId, 2.5f));

            // Wave-2 admin utility commands
            replies.Clear();
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/mapjump on", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/invsee Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/clearinv Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/time noon", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/ban Bob griefing", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/unban 76561198000000002", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/freeze Bob on", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/mute Bob on", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/pos Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/nointegrity on", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/noshelter on", Reply);

            Assert.Contains(server.Flags, f => f == (alice.SteamId, "mapjump", true));
            Assert.Contains(replies, r => r.Contains("Stone_Axe x1") && r.Contains("Bandage x5"));
            Assert.Single(server.ClearedInventories, bob.SteamId);
            Assert.Single(server.TimeSets, 12f);
            Assert.Single(server.Bans, (bob.SteamId, "griefing"));
            Assert.Single(server.Unbans, bob.SteamId);
            Assert.Contains(server.Flags, f => f == (bob.SteamId, "freeze", true));
            Assert.Contains(server.Flags, f => f == (bob.SteamId, "mute", true));
            Assert.Contains(replies, r => r.Contains("Bob pos: X=100.0 Y=200.0 Z=300.0"));
            Assert.Contains(server.Flags, f => f == (alice.SteamId, "nointegrity", true));
            Assert.Contains(server.Flags, f => f == (alice.SteamId, "noshelter", true));

            // Wave-3 commands (World, Player Ops, Server Ops)
            replies.Clear();
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/weather storm", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/butcher 75", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/spawn Wolf 3", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/revive Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/repair Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/refill Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/spectate Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/xp 500 Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/whois Bob", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/spectate off", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/backup pre-event", Reply);

            Assert.Contains("storm", server.Weathers);
            Assert.Contains(75f, server.ButcherRadii);
            Assert.Single(server.Spawns, (alice.SteamId, "Wolf", 3));
            Assert.Single(server.Revived, bob.SteamId);
            Assert.Single(server.Repaired, bob.SteamId);
            Assert.Single(server.Refilled, bob.SteamId);
            Assert.Equal((alice.SteamId, bob.SteamId), server.Spectates[0]);
            Assert.Equal((alice.SteamId, null), server.Spectates[1]);
            Assert.Single(server.XpGrants, (bob.SteamId, 500));
            Assert.Contains(replies, r => r.Contains("Ping 48ms") && r.Contains("HP 90/100") && r.Contains("XP 2,500"));
            Assert.Single(server.Backups, "pre-event");

            // Warps (setwarp -> warps -> warp -> delwarp)
            replies.Clear();
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/setwarp hub", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(bob), "/warps", Reply);
            Assert.Contains(replies, r => r.Contains("hub"));
            server.Teleports.Clear();
            await commands.ExecuteAsync(CommandSender.FromPlayer(bob), "/warp hub", Reply);
            Assert.Single(server.Teleports, (bob.SteamId, alice.Position));
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/delwarp hub", Reply);

            // Jail (setjail -> jail -> block /warp -> rejoin re-jail -> unjail returns to pre-jail position)
            replies.Clear();
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/setwarp hub", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/setjail", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/jail bo griefing", Reply); // also tests partial name lookup!
            Assert.Contains(server.Flags, f => f == (bob.SteamId, "freeze", true));
            server.Teleports.Clear();
            await commands.ExecuteAsync(CommandSender.FromPlayer(bob), "/warp hub", Reply);
            Assert.Empty(server.Teleports);
            Assert.Contains(replies, r => r.Contains("jailed"));
            await events.PublishAsync(new PlayerJoinedEvent(bob));
            Assert.Contains(server.Teleports, t => t.SteamId == bob.SteamId && t.Pos == alice.Position);
            server.Teleports.Clear();
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/unjail bo", Reply);
            Assert.Contains(server.Flags, f => f == (bob.SteamId, "freeze", false));
            Assert.Contains(server.Teleports, t => t.SteamId == bob.SteamId && t.Pos == bob.Position);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/delwarp hub", Reply);

            // MOTD & Announcements
            replies.Clear();
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/motd set Welcome hunters!", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(bob), "/motd", Reply);
            Assert.Contains(replies, r => r.Contains("Welcome hunters!"));
            var deniedMotdSet = await commands.ExecuteAsync(CommandSender.FromPlayer(bob), "/motd set Hacked", Reply);
            Assert.Contains(replies, r => r.Contains("admin.motd"));
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/announce add Event starts in 5m", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/announce list", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/announce interval 60", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/announce now", Reply);
            Assert.Contains(server.Broadcasts, b => b.Contains("Event starts in 5m"));
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/announce remove 1", Reply);
            Assert.True(deniedMotdSet.Found);

            // /update command suite
            replies.Clear();
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/update status", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/update check", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/update sigs", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/update download", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/update rollback", Reply);
            Assert.Equal(["status", "check", "sigs", "download", "rollback"], server.UpdateOps);
            Assert.Contains(replies, r => r.Contains("Rollback armed"));

            // Paginated /help and command lookup
            replies.Clear();
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/help", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/help 2", Reply);
            await commands.ExecuteAsync(CommandSender.FromPlayer(alice), "/help god", Reply);
            Assert.Contains(replies, r => r.Contains("page 1/"));
            Assert.Contains(replies, r => r.Contains("page 2/"));
            Assert.Contains(replies, r => r.Contains("/god [on|off] [player]"));

            // Non-admin Bob is denied /god
            replies.Clear();
            var denied = await commands.ExecuteAsync(CommandSender.FromPlayer(bob), "/god", Reply);
            Assert.False(denied.Permitted);
            Assert.Contains(replies, r => r.Contains("permission"));

            await manager.UnloadAllAsync();
        }
        finally
        {
            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
        }
    }

    private static string FindCoreAdminOutputDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "HeliosMod.sln")))
        {
            dir = dir.Parent;
        }
        Assert.NotNull(dir);
        var config = AppContext.BaseDirectory.Contains("Release", StringComparison.OrdinalIgnoreCase) ? "Release" : "Debug";
        var path = Path.Combine(dir!.FullName, "plugins", "HeliosMod.Plugin.CoreAdmin", "bin", config, "net9.0");
        Assert.True(Directory.Exists(path), $"Expected compiled CoreAdmin plugin at {path}");
        return path;
    }
}
