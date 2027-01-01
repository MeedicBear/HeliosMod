using System.Collections.Concurrent;
using System.Globalization;
using HeliosMod.Protocol.Models;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using Microsoft.Extensions.Logging;

namespace HeliosMod.Plugin.CoreAdmin;

public sealed partial class CoreAdminPlugin
{
    public sealed record WarpEntry(string Name, float X, float Y, float Z);

    public sealed class JailState
    {
        public Vector3? Location { get; set; }
        public Dictionary<string, string> JailedPlayers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, Vector3> ReturnLocations { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    public sealed class MotdConfig
    {
        public string Motd { get; set; } = "Welcome to the server! Type /help for commands.";
        public int AnnouncementIntervalSeconds { get; set; } = 0;
        public List<string> Announcements { get; set; } = [];
    }

    private readonly SemaphoreSlim _opsLock = new(1, 1);
    private readonly ConcurrentDictionary<string, bool> _jailedIds = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, WarpEntry> _warps = new(StringComparer.OrdinalIgnoreCase);
    private JailState _jail = new();
    private MotdConfig _motdConfig = new();
    private int _announcementIndex;
    private CancellationTokenSource? _announceCts;
    private Task? _announceTask;

    private async Task LoadWave3Async(CancellationToken ct)
    {
        _warps = new Dictionary<string, WarpEntry>(
            await DataStore.LoadAsync("warps", new Dictionary<string, WarpEntry>(), ct).ConfigureAwait(false),
            StringComparer.OrdinalIgnoreCase);

        var loadedJail = await DataStore.LoadAsync("jail", new JailState(), ct).ConfigureAwait(false);
        _jail = new JailState
        {
            Location = loadedJail.Location,
            JailedPlayers = new Dictionary<string, string>(
                loadedJail.JailedPlayers ?? new Dictionary<string, string>(),
                StringComparer.OrdinalIgnoreCase),
            ReturnLocations = new Dictionary<string, Vector3>(
                loadedJail.ReturnLocations ?? new Dictionary<string, Vector3>(),
                StringComparer.OrdinalIgnoreCase)
        };
        _jailedIds.Clear();
        foreach (var id in _jail.JailedPlayers.Keys)
        {
            _jailedIds[id] = true;
        }

        _motdConfig = await DataStore.LoadAsync("motd", new MotdConfig(), ct).ConfigureAwait(false);
        // Ensure motd.json exists on disk so server admins can discover and edit it easily.
        await DataStore.SaveAsync("motd", _motdConfig, ct).ConfigureAwait(false);

        // World / Environment
        RegisterCommand(new WeatherCommand(Server));
        RegisterCommand(new ButcherCommand(Server));
        RegisterCommand(new SpawnCommand(Server));

        // Player Ops
        RegisterCommand(new ReviveCommand(Server));
        RegisterCommand(new RepairCommand(Server));
        RegisterCommand(new RefillCommand(Server));
        RegisterCommand(new SpectateCommand(this));
        RegisterCommand(new XpCommand(Server));
        RegisterCommand(new WhoisCommand(this));

        // Server Ops
        RegisterCommand(new BackupCommand(Server));
        RegisterCommand(new SetWarpCommand(this));
        RegisterCommand(new WarpCommand(this));
        RegisterCommand(new WarpsCommand(this));
        RegisterCommand(new DelWarpCommand(this));
        RegisterCommand(new SetJailCommand(this));
        RegisterCommand(new JailCommand(this));
        RegisterCommand(new UnjailCommand(this));
        RegisterCommand(new MotdCommand(this));
        RegisterCommand(new AnnounceCommand(this));
        RegisterCommand(new UpdateCommand(Server));
        RegisterCommand(new FindItemCommand(this));
        RegisterCommand(new RestartCommand(this));

        RestartAnnouncementLoop();
    }

    private async Task UnloadWave3Async()
    {
        var cts = Interlocked.Exchange(ref _announceCts, null);
        if (cts is not null)
        {
            await cts.CancelAsync().ConfigureAwait(false);
            if (_announceTask is not null)
            {
                try { await _announceTask.ConfigureAwait(false); } catch (OperationCanceledException) { }
            }
        }
        _opsLock.Dispose();
    }

    private void RestartAnnouncementLoop()
    {
        // Let RunAnnouncementsAsync dispose its own CancellationTokenSource in finally to avoid races.
        var oldCts = Interlocked.Exchange(ref _announceCts, null);
        if (oldCts is not null)
        {
            try { oldCts.Cancel(); } catch (ObjectDisposedException) { }
        }

        if (_motdConfig.AnnouncementIntervalSeconds <= 0 || _motdConfig.Announcements.Count == 0)
        {
            return;
        }

        var intervalSec = Math.Max(30, _motdConfig.AnnouncementIntervalSeconds);
        var cts = new CancellationTokenSource();
        _announceCts = cts;
        _announceTask = Task.Run(() => RunAnnouncementsAsync(TimeSpan.FromSeconds(intervalSec), cts), cts.Token);
    }

    private async Task RunAnnouncementsAsync(TimeSpan interval, CancellationTokenSource cts)
    {
        var ct = cts.Token;
        try
        {
            using var timer = new PeriodicTimer(interval);
            while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false))
            {
                string? msg = null;
                await _opsLock.WaitAsync(ct).ConfigureAwait(false);
                try
                {
                    if (_motdConfig.Announcements.Count > 0)
                    {
                        var idx = _announcementIndex % _motdConfig.Announcements.Count;
                        _announcementIndex = (idx + 1) % _motdConfig.Announcements.Count;
                        msg = _motdConfig.Announcements[idx];
                    }
                }
                finally
                {
                    _opsLock.Release();
                }

                if (!string.IsNullOrWhiteSpace(msg) && Server.IsConnected)
                {
                    try
                    {
                        await Server.BroadcastAsync($"[Announcement] {msg}", ct).ConfigureAwait(false);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        Logger.LogDebug("Skipped scheduled announcement: {Message}", ex.Message);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Normal stop/restart.
        }
        finally
        {
            cts.Dispose();
        }
    }

    private async Task HandleWave3PlayerJoinedAsync(PlayerJoinedEvent evt, CancellationToken ct)
    {
        string? motd;
        Vector3? jailLoc = null;
        string? jailReason = null;

        await _opsLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            motd = _motdConfig.Motd;
            if (_jail.Location is not null &&
                _jail.JailedPlayers.TryGetValue(evt.Player.SteamId, out var reason))
            {
                jailLoc = _jail.Location;
                jailReason = reason;
            }
        }
        finally
        {
            _opsLock.Release();
        }

        if (!string.IsNullOrWhiteSpace(motd))
        {
            try
            {
                await Server.SendMessageAsync(evt.Player.SteamId, motd, ct).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Logger.LogDebug("Skipped MOTD send: {Message}", ex.Message);
            }
        }

        if (jailLoc is not null)
        {
            try
            {
                await Server.TeleportAsync(evt.Player.SteamId, jailLoc, ct).ConfigureAwait(false);
                await Server.SetAdminFlagAsync(evt.Player.SteamId, "freeze", true, ct).ConfigureAwait(false);
                await Server.SendMessageAsync(evt.Player.SteamId, $"You remain jailed: {jailReason}", ct).ConfigureAwait(false);
                _freeze[evt.Player.SteamId] = true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Logger.LogWarning("Failed to re-jail {Player}: {Message}", evt.Player.Name, ex.Message);
            }
        }
    }

    private List<string> CollectActiveFlags(string steamId)
    {
        var flags = new List<string>();
        if (_god.GetValueOrDefault(steamId)) flags.Add("god");
        if (_vanish.GetValueOrDefault(steamId)) flags.Add("vanish");
        if (_noclip.GetValueOrDefault(steamId)) flags.Add("noclip");
        if (_fly.GetValueOrDefault(steamId)) flags.Add("fly");
        if (_freecraft.GetValueOrDefault(steamId)) flags.Add("freecraft");
        if (_mapjump.GetValueOrDefault(steamId)) flags.Add("mapjump");
        if (_freeze.GetValueOrDefault(steamId)) flags.Add("freeze");
        if (_mute.GetValueOrDefault(steamId)) flags.Add("mute");
        if (_nointegrity.GetValueOrDefault(steamId)) flags.Add("nointegrity");
        if (_noshelter.GetValueOrDefault(steamId)) flags.Add("noshelter");
        if (_jailedIds.ContainsKey(steamId)) flags.Add("jailed");
        if (_spectating.TryGetValue(steamId, out var specTarget)) flags.Add($"spectating:{specTarget}");
        return flags;
    }

    private static string FormatBytes(long bytes)
    {
        if (bytes >= 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):0.00} MB";
        if (bytes >= 1024) return $"{bytes / 1024.0:0.0} KB";
        return $"{bytes} B";
    }

    // --- World / Environment ---

    [Command("weather", Permission = "admin.weather", Description = "Changes or clears active weather.", Usage = "/weather <clear|storm|rain|lightrain|snow|blizzard|wind|sandstorm|row>")]
    private sealed class WeatherCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /weather <clear|storm|rain|lightrain|snow|blizzard|wind|sandstorm|row>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var res = await server.SetWeatherAsync(context.Args[0], context.Sender.IsConsole ? null : context.Sender.Id, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Weather set to: {res.Applied}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("butcher", Aliases = ["killall"], Permission = "admin.butcher", Description = "Kills wild hostile/NPC creatures (skips mounts).", Usage = "/butcher [radiusMeters]")]
    private sealed class ButcherCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var radius = 0f;
            if (context.Args.Count >= 1)
            {
                if (!float.TryParse(context.Args[0], NumberStyles.Float, CultureInfo.InvariantCulture, out radius) || radius <= 0f)
                {
                    await context.ReplyAsync("Usage: /butcher [radiusMeters]", cancellationToken).ConfigureAwait(false);
                    return;
                }
            }
            var killed = await server.ButcherAsync(context.Sender.IsConsole ? null : context.Sender.Id, radius, cancellationToken).ConfigureAwait(false);
            var scope = radius > 0f ? $" within {radius:0.#}m" : string.Empty;
            await context.ReplyAsync($"Butchered {killed} creature(s){scope}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("spawn", Aliases = ["summon"], Permission = "admin.spawn", Description = "Spawns creatures in front of you.", Usage = "/spawn <creature> [count]")]
    private sealed class SpawnCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Run /spawn in-game so creatures spawn near your position.", cancellationToken).ConfigureAwait(false);
                return;
            }
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /spawn <creature> [count]", cancellationToken).ConfigureAwait(false);
                return;
            }
            var creature = context.Args[0];
            var count = 1;
            if (context.Args.Count >= 2 && (!int.TryParse(context.Args[1], out count) || count < 1))
            {
                await context.ReplyAsync("Count must be a positive integer (1-20).", cancellationToken).ConfigureAwait(false);
                return;
            }
            count = Math.Clamp(count, 1, 20);
            var res = await server.SpawnCreatureAsync(context.Sender.Id, creature, count, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Spawned {res.Count}x {res.ClassName}.", cancellationToken).ConfigureAwait(false);
        }
    }

    // --- Player Ops ---

    [Command("revive", Permission = "admin.revive", Description = "Revives a downed/dead player and refills vitals.", Usage = "/revive [player]")]
    private sealed class ReviveCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            PlayerInfo? target;
            if (context.Args.Count >= 1)
            {
                target = await FindPlayerAsync(server, context.Args[0], cancellationToken).ConfigureAwait(false);
                if (target is null) { await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false); return; }
            }
            else if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Usage from console: /revive <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            else
            {
                target = context.Sender.Player ?? new PlayerInfo(context.Sender.Id, context.Sender.DisplayName, Vector3.Zero, false, DateTimeOffset.UtcNow);
            }

            await server.ReviveAsync(target.SteamId, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Revived {target.Name} and restored vitals.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("repair", Permission = "admin.repair", Description = "Repairs all durable gear in a player's inventories.", Usage = "/repair [player]")]
    private sealed class RepairCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            PlayerInfo? target;
            if (context.Args.Count >= 1)
            {
                target = await FindPlayerAsync(server, context.Args[0], cancellationToken).ConfigureAwait(false);
                if (target is null) { await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false); return; }
            }
            else if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Usage from console: /repair <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            else
            {
                target = context.Sender.Player ?? new PlayerInfo(context.Sender.Id, context.Sender.DisplayName, Vector3.Zero, false, DateTimeOffset.UtcNow);
            }

            var count = await server.RepairAsync(target.SteamId, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Repaired {count} item(s) for {target.Name}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("refill", Aliases = ["feed", "vitals"], Permission = "admin.refill", Description = "Refills health, stamina, oxygen, water, and food.", Usage = "/refill [player]")]
    private sealed class RefillCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            PlayerInfo? target;
            if (context.Args.Count >= 1)
            {
                target = await FindPlayerAsync(server, context.Args[0], cancellationToken).ConfigureAwait(false);
                if (target is null) { await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false); return; }
            }
            else if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Usage from console: /refill <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            else
            {
                target = context.Sender.Player ?? new PlayerInfo(context.Sender.Id, context.Sender.DisplayName, Vector3.Zero, false, DateTimeOffset.UtcNow);
            }

            await server.RefillAsync(target.SteamId, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Refilled all vitals for {target.Name}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("spectate", Aliases = ["spec"], Permission = "admin.spectate", Description = "Attaches your camera to another player (or returns to self).", Usage = "/spectate [player|off]")]
    private sealed class SpectateCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Run /spectate in-game.", cancellationToken).ConfigureAwait(false);
                return;
            }

            string? targetId = null;
            if (context.Args.Count >= 1)
            {
                var arg = context.Args[0];
                if (!string.Equals(arg, "off", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(arg, "stop", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(arg, "self", StringComparison.OrdinalIgnoreCase))
                {
                    var target = await FindPlayerAsync(plugin.Server, arg, cancellationToken).ConfigureAwait(false);
                    if (target is null) { await context.ReplyAsync($"Player '{arg}' not found.", cancellationToken).ConfigureAwait(false); return; }
                    targetId = target.SteamId;
                }
            }

            var label = await plugin.Server.SpectateAsync(context.Sender.Id, targetId, cancellationToken).ConfigureAwait(false);
            if (targetId is null)
            {
                plugin._spectating.TryRemove(context.Sender.Id, out _);
                await context.ReplyAsync("Stopped spectating (returned to your camera).", cancellationToken).ConfigureAwait(false);
            }
            else
            {
                plugin._spectating[context.Sender.Id] = label;
                await context.ReplyAsync($"Spectating {label} (type /spectate off to return).", cancellationToken).ConfigureAwait(false);
            }
        }
    }

    [Command("xp", Aliases = ["givexp"], Permission = "admin.xp", Description = "Grants character experience (XP).", Usage = "/xp <amount> [player]")]
    private sealed class XpCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1 || !int.TryParse(context.Args[0], out var amount) || amount <= 0)
            {
                await context.ReplyAsync("Usage: /xp <amount> [player]", cancellationToken).ConfigureAwait(false);
                return;
            }
            PlayerInfo? target;
            if (context.Args.Count >= 2)
            {
                target = await FindPlayerAsync(server, context.Args[1], cancellationToken).ConfigureAwait(false);
                if (target is null) { await context.ReplyAsync($"Player '{context.Args[1]}' not found.", cancellationToken).ConfigureAwait(false); return; }
            }
            else if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Usage from console: /xp <amount> <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            else
            {
                target = context.Sender.Player ?? new PlayerInfo(context.Sender.Id, context.Sender.DisplayName, Vector3.Zero, false, DateTimeOffset.UtcNow);
            }

            var total = await server.AddXpAsync(target.SteamId, amount, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Granted {amount:N0} XP to {target.Name} (total: {total:N0}).", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("whois", Aliases = ["info"], Permission = "admin.whois", Description = "Shows detailed player status, roles, vitals, and flags.", Usage = "/whois <player>")]
    private sealed class WhoisCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /whois <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var match = await FindPlayerAsync(plugin.Server, context.Args[0], cancellationToken).ConfigureAwait(false);
            if (match is null)
            {
                await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false);
                return;
            }

            var d = await plugin.Server.GetPlayerDetailsAsync(match.SteamId, cancellationToken).ConfigureAwait(false);
            var roles = await plugin.Permissions.GetPlayerRolesAsync(match.SteamId, cancellationToken).ConfigureAwait(false);
            var flags = plugin.CollectActiveFlags(match.SteamId);
            var flagText = flags.Count > 0 ? string.Join(",", flags) : "none";
            var life = d.IsAlive ? "Alive" : "Down/Dead";
            await context.ReplyAsync(
                $"{d.Name} ({d.SteamId}) | {life} | Ping {d.PingMs}ms | Roles: {string.Join(",", roles)} | Pos ({d.Position.X:0},{d.Position.Y:0},{d.Position.Z:0}) | HP {d.Health}/{d.MaxHealth} ST {d.Stamina}/{d.MaxStamina} O2 {d.Oxygen}/{d.MaxOxygen} H2O {d.Water}/{d.MaxWater} Food {d.Food}/{d.MaxFood} | XP {d.Experience:N0} | Flags: {flagText}",
                cancellationToken).ConfigureAwait(false);
        }
    }

    // --- Server Ops ---

    [Command("backup", Permission = "admin.backup", Description = "Saves prospect and creates a zip backup snapshot.", Usage = "/backup [label]")]
    private sealed class BackupCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var label = context.Args.Count >= 1 ? context.Args[0] : null;
            var res = await server.CreateBackupAsync(label, cancellationToken).ConfigureAwait(false);
            var saveNote = res.SavedProspectFirst ? "saved + " : string.Empty;
            var prunedNote = res.PrunedCount > 0 ? $", pruned {res.PrunedCount} old" : string.Empty;
            await context.ReplyAsync($"Backup created ({saveNote}{FormatBytes(res.SizeBytes)}{prunedNote}): {res.FileName}", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("setwarp", Permission = "admin.setwarp", Description = "Sets a shared server warp at your current location.", Usage = "/setwarp <name>")]
    private sealed class SetWarpCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Run /setwarp in-game.", cancellationToken).ConfigureAwait(false);
                return;
            }
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /setwarp <name>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var name = context.Args[0];
            var players = await plugin.Server.GetPlayersAsync(cancellationToken).ConfigureAwait(false);
            var pos = players.FirstOrDefault(p => string.Equals(p.SteamId, context.Sender.Id, StringComparison.OrdinalIgnoreCase))?.Position
                      ?? context.Sender.Player?.Position ?? Vector3.Zero;

            await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                plugin._warps[name] = new WarpEntry(name, pos.X, pos.Y, pos.Z);
                await plugin.DataStore.SaveAsync("warps", plugin._warps, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                plugin._opsLock.Release();
            }
            await context.ReplyAsync($"Warp '{name}' set at ({pos.X:0.0}, {pos.Y:0.0}, {pos.Z:0.0}).", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("warp", Permission = "core.warp", Description = "Teleports you to a shared server warp.", Usage = "/warp <name>")]
    private sealed class WarpCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Run /warp in-game.", cancellationToken).ConfigureAwait(false);
                return;
            }
            if (plugin._jailedIds.ContainsKey(context.Sender.Id))
            {
                await context.ReplyAsync("You cannot warp while jailed.", cancellationToken).ConfigureAwait(false);
                return;
            }
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /warp <name>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var name = context.Args[0];
            WarpEntry? entry;
            await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                plugin._warps.TryGetValue(name, out entry);
            }
            finally
            {
                plugin._opsLock.Release();
            }
            if (entry is null)
            {
                await context.ReplyAsync($"Warp '{name}' not found. Use /warps to list.", cancellationToken).ConfigureAwait(false);
                return;
            }
            await plugin.Server.TeleportAsync(context.Sender.Id, new Vector3(entry.X, entry.Y, entry.Z), cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Warped to '{entry.Name}'.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("warps", Permission = "core.warp", Description = "Lists all shared server warps.", Usage = "/warps")]
    private sealed class WarpsCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            List<string> names;
            await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                names = plugin._warps.Values.OrderBy(w => w.Name, StringComparer.OrdinalIgnoreCase).Select(w => w.Name).ToList();
            }
            finally
            {
                plugin._opsLock.Release();
            }
            if (names.Count == 0)
            {
                await context.ReplyAsync("No warps set yet.", cancellationToken).ConfigureAwait(false);
                return;
            }
            await context.ReplyAsync($"Warps ({names.Count}): {string.Join(", ", names)}", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("delwarp", Permission = "admin.delwarp", Description = "Deletes a shared server warp.", Usage = "/delwarp <name>")]
    private sealed class DelWarpCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /delwarp <name>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var name = context.Args[0];
            bool removed;
            await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                removed = plugin._warps.Remove(name);
                if (removed)
                {
                    await plugin.DataStore.SaveAsync("warps", plugin._warps, cancellationToken).ConfigureAwait(false);
                }
            }
            finally
            {
                plugin._opsLock.Release();
            }
            await context.ReplyAsync(removed ? $"Deleted warp '{name}'." : $"Warp '{name}' not found.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("setjail", Permission = "admin.jail", Description = "Sets the server jail location at your current position.", Usage = "/setjail")]
    private sealed class SetJailCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Run /setjail in-game.", cancellationToken).ConfigureAwait(false);
                return;
            }
            var players = await plugin.Server.GetPlayersAsync(cancellationToken).ConfigureAwait(false);
            var pos = players.FirstOrDefault(p => string.Equals(p.SteamId, context.Sender.Id, StringComparison.OrdinalIgnoreCase))?.Position
                      ?? context.Sender.Player?.Position ?? Vector3.Zero;

            await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                plugin._jail.Location = pos;
                await plugin.DataStore.SaveAsync("jail", plugin._jail, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                plugin._opsLock.Release();
            }
            await context.ReplyAsync($"Jail location set at ({pos.X:0.0}, {pos.Y:0.0}, {pos.Z:0.0}).", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("jail", Permission = "admin.jail", Description = "Sends a player to jail and freezes them.", Usage = "/jail <player> [reason]")]
    private sealed class JailCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /jail <player> [reason]", cancellationToken).ConfigureAwait(false);
                return;
            }
            var target = await FindPlayerAsync(plugin.Server, context.Args[0], cancellationToken).ConfigureAwait(false);
            if (target is null)
            {
                await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false);
                return;
            }
            var reason = context.Args.Count > 1 ? string.Join(' ', context.Args.Skip(1)) : "Jailed by admin";

            Vector3? loc;
            await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                loc = plugin._jail.Location;
                if (loc is null)
                {
                    await context.ReplyAsync("No jail set yet. Use /setjail first.", cancellationToken).ConfigureAwait(false);
                    return;
                }
                plugin._jail.JailedPlayers[target.SteamId] = reason;
                plugin._jail.ReturnLocations[target.SteamId] = target.Position;
                plugin._jailedIds[target.SteamId] = true;
                await plugin.DataStore.SaveAsync("jail", plugin._jail, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                plugin._opsLock.Release();
            }

            await plugin.Server.TeleportAsync(target.SteamId, loc, cancellationToken).ConfigureAwait(false);
            await plugin.Server.SetAdminFlagAsync(target.SteamId, "freeze", true, cancellationToken).ConfigureAwait(false);
            plugin._freeze[target.SteamId] = true;
            await plugin.Server.SendMessageAsync(target.SteamId, $"You have been jailed: {reason}", cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Jailed {target.Name}: {reason}", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("unjail", Permission = "admin.jail", Description = "Releases a player from jail.", Usage = "/unjail <player>")]
    private sealed class UnjailCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /unjail <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var target = await FindPlayerAsync(plugin.Server, context.Args[0], cancellationToken).ConfigureAwait(false);
            var id = target?.SteamId ?? context.Args[0];
            var label = target?.Name ?? context.Args[0];

            bool removed;
            Vector3? returnLoc = null;
            await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                removed = plugin._jail.JailedPlayers.Remove(id);
                if (removed)
                {
                    plugin._jailedIds.TryRemove(id, out _);
                    if (plugin._jail.ReturnLocations.Remove(id, out var savedPos))
                    {
                        returnLoc = savedPos;
                    }
                    await plugin.DataStore.SaveAsync("jail", plugin._jail, cancellationToken).ConfigureAwait(false);
                }
            }
            finally
            {
                plugin._opsLock.Release();
            }

            if (removed)
            {
                plugin._freeze[id] = false;
                try { await plugin.Server.SetAdminFlagAsync(id, "freeze", false, cancellationToken).ConfigureAwait(false); } catch { }
                if (returnLoc is not null && target is not null)
                {
                    try { await plugin.Server.TeleportAsync(id, returnLoc, cancellationToken).ConfigureAwait(false); } catch { }
                }
                try { await plugin.Server.SendMessageAsync(id, "You have been released from jail.", cancellationToken).ConfigureAwait(false); } catch { }
                await context.ReplyAsync(returnLoc is not null && target is not null
                    ? $"Unjailed {label} and returned them to their previous location."
                    : $"Unjailed {label}.", cancellationToken).ConfigureAwait(false);
            }
            else
            {
                await context.ReplyAsync($"{label} is not jailed.", cancellationToken).ConfigureAwait(false);
            }
        }
    }

    [Command("motd", Permission = "core.motd", Description = "Shows or updates the Message of the Day.", Usage = "/motd [set <message>]")]
    private sealed class MotdCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count >= 1 && string.Equals(context.Args[0], "set", StringComparison.OrdinalIgnoreCase))
            {
                var canSet = context.Sender.IsConsole ||
                             await plugin.Permissions.HasPermissionAsync(context.Sender.Id, "admin.motd", cancellationToken).ConfigureAwait(false);
                if (!canSet)
                {
                    await context.ReplyAsync("You do not have permission (admin.motd) to change the MOTD.", cancellationToken).ConfigureAwait(false);
                    return;
                }
                if (context.Args.Count < 2)
                {
                    await context.ReplyAsync("Usage: /motd set <message>", cancellationToken).ConfigureAwait(false);
                    return;
                }
                var newMotd = string.Join(' ', context.Args.Skip(1));
                await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
                try
                {
                    plugin._motdConfig.Motd = newMotd;
                    await plugin.DataStore.SaveAsync("motd", plugin._motdConfig, cancellationToken).ConfigureAwait(false);
                }
                finally
                {
                    plugin._opsLock.Release();
                }
                await context.ReplyAsync($"MOTD updated: {newMotd}", cancellationToken).ConfigureAwait(false);
                return;
            }

            string current;
            await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                current = plugin._motdConfig.Motd;
            }
            finally
            {
                plugin._opsLock.Release();
            }
            await context.ReplyAsync(string.IsNullOrWhiteSpace(current) ? "No MOTD configured." : $"MOTD: {current}", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("announce", Permission = "admin.announce", Description = "Manages scheduled server announcements.", Usage = "/announce <add <msg>|list|remove <#>|interval <sec>|now>")]
    private sealed class AnnounceCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /announce <add <msg>|list|remove <#>|interval <sec>|now>", cancellationToken).ConfigureAwait(false);
                return;
            }

            var sub = context.Args[0].ToLowerInvariant();
            switch (sub)
            {
                case "add":
                    if (context.Args.Count < 2)
                    {
                        await context.ReplyAsync("Usage: /announce add <message>", cancellationToken).ConfigureAwait(false);
                        return;
                    }
                    var msg = string.Join(' ', context.Args.Skip(1));
                    await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
                    try
                    {
                        plugin._motdConfig.Announcements.Add(msg);
                        await plugin.DataStore.SaveAsync("motd", plugin._motdConfig, cancellationToken).ConfigureAwait(false);
                        plugin.RestartAnnouncementLoop();
                    }
                    finally
                    {
                        plugin._opsLock.Release();
                    }
                    await context.ReplyAsync($"Added announcement #{plugin._motdConfig.Announcements.Count}.", cancellationToken).ConfigureAwait(false);
                    break;

                case "list":
                    string summary;
                    int interval;
                    await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
                    try
                    {
                        interval = plugin._motdConfig.AnnouncementIntervalSeconds;
                        summary = plugin._motdConfig.Announcements.Count == 0
                            ? "none"
                            : string.Join(" | ", plugin._motdConfig.Announcements.Select((a, i) => $"{i + 1}: {a}"));
                    }
                    finally
                    {
                        plugin._opsLock.Release();
                    }
                    await context.ReplyAsync($"Announcements (interval={interval}s): {summary}", cancellationToken).ConfigureAwait(false);
                    break;

                case "remove":
                    if (context.Args.Count < 2 || !int.TryParse(context.Args[1], out var idx) || idx < 1)
                    {
                        await context.ReplyAsync("Usage: /announce remove <number>", cancellationToken).ConfigureAwait(false);
                        return;
                    }
                    bool removed = false;
                    await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
                    try
                    {
                        if (idx <= plugin._motdConfig.Announcements.Count)
                        {
                            plugin._motdConfig.Announcements.RemoveAt(idx - 1);
                            await plugin.DataStore.SaveAsync("motd", plugin._motdConfig, cancellationToken).ConfigureAwait(false);
                            plugin.RestartAnnouncementLoop();
                            removed = true;
                        }
                    }
                    finally
                    {
                        plugin._opsLock.Release();
                    }
                    await context.ReplyAsync(removed ? $"Removed announcement #{idx}." : $"Invalid announcement number #{idx}.", cancellationToken).ConfigureAwait(false);
                    break;

                case "interval":
                    if (context.Args.Count < 2 || !int.TryParse(context.Args[1], out var sec) || sec < 0)
                    {
                        await context.ReplyAsync("Usage: /announce interval <seconds (0=off)>", cancellationToken).ConfigureAwait(false);
                        return;
                    }
                    await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
                    try
                    {
                        plugin._motdConfig.AnnouncementIntervalSeconds = sec == 0 ? 0 : Math.Max(30, sec);
                        await plugin.DataStore.SaveAsync("motd", plugin._motdConfig, cancellationToken).ConfigureAwait(false);
                        plugin.RestartAnnouncementLoop();
                    }
                    finally
                    {
                        plugin._opsLock.Release();
                    }
                    await context.ReplyAsync(sec == 0 ? "Scheduled announcements disabled." : $"Announcement interval set to {Math.Max(30, sec)}s.", cancellationToken).ConfigureAwait(false);
                    break;

                case "now":
                    string? nextMsg = null;
                    await plugin._opsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
                    try
                    {
                        if (plugin._motdConfig.Announcements.Count > 0)
                        {
                            var nextIdx = plugin._announcementIndex % plugin._motdConfig.Announcements.Count;
                            plugin._announcementIndex = (nextIdx + 1) % plugin._motdConfig.Announcements.Count;
                            nextMsg = plugin._motdConfig.Announcements[nextIdx];
                        }
                    }
                    finally
                    {
                        plugin._opsLock.Release();
                    }
                    if (string.IsNullOrWhiteSpace(nextMsg))
                    {
                        await context.ReplyAsync("No announcements configured. Use /announce add <msg>.", cancellationToken).ConfigureAwait(false);
                        return;
                    }
                    await plugin.Server.BroadcastAsync($"[Announcement] {nextMsg}", cancellationToken).ConfigureAwait(false);
                    await context.ReplyAsync($"Broadcasted: {nextMsg}", cancellationToken).ConfigureAwait(false);
                    break;

                default:
                    await context.ReplyAsync("Usage: /announce <add <msg>|list|remove <#>|interval <sec>|now>", cancellationToken).ConfigureAwait(false);
                    break;
            }
        }
    }

    [Command("update", Permission = "admin.update", Description = "Checks, stages, or rolls back HeliosMod updates.", Usage = "/update [status|check|download|sigs|rollback]")]
    private sealed class UpdateCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var action = context.Args.Count >= 1 ? context.Args[0].ToLowerInvariant() : "status";
            switch (action)
            {
                case "status":
                    var st = await server.GetUpdateStatusAsync(cancellationToken).ConfigureAwait(false);
                    var pending = st.PendingVersion is not null ? st.PendingVersion : "none";
                    var rb = st.RollbackAvailable ? "yes" : "no";
                    await context.ReplyAsync($"HeliosMod v{st.CurrentVersion} | Mode: {st.Mode} ({st.Channel}) | Latest: {st.LatestVersion ?? "unknown"} | Pending: {pending} | Rollback: {rb} | {st.LastMessage}", cancellationToken).ConfigureAwait(false);
                    break;

                case "check":
                    var chk = await server.CheckForUpdatesAsync(cancellationToken).ConfigureAwait(false);
                    await context.ReplyAsync(chk.Message, cancellationToken).ConfigureAwait(false);
                    break;

                case "sigs" or "signatures":
                    var sigRes = await server.StageUpdateAsync(signaturesOnly: true, cancellationToken).ConfigureAwait(false);
                    await context.ReplyAsync(sigRes.Message, cancellationToken).ConfigureAwait(false);
                    break;

                case "download" or "stage" or "apply":
                    var dlRes = await server.StageUpdateAsync(signaturesOnly: false, cancellationToken).ConfigureAwait(false);
                    await context.ReplyAsync(dlRes.Message, cancellationToken).ConfigureAwait(false);
                    break;

                case "rollback":
                    var armed = await server.RequestRollbackAsync(cancellationToken).ConfigureAwait(false);
                    await context.ReplyAsync(
                        armed ? "Rollback armed. Restart the server to revert to the previous HeliosMod version."
                              : "No rollback snapshot is available.",
                        cancellationToken).ConfigureAwait(false);
                    break;

                default:
                    await context.ReplyAsync("Usage: /update [status|check|download|sigs|rollback]", cancellationToken).ConfigureAwait(false);
                    break;
            }
        }
    }

    [Command("finditem", Aliases = ["item", "items", "searchitem"], Permission = "admin.give", Description = "Searches the Icarus item catalog by name or Row ID.", Usage = "/finditem <query> [limit]")]
    private sealed class FindItemCommand(CoreAdminPlugin plugin) : ICommand
    {
        public Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (!plugin.Items.IsLoaded)
            {
                return context.ReplyAsync("Item catalog is not loaded (data.pak not found).", cancellationToken);
            }
            if (context.Args.Count < 1)
            {
                return context.ReplyAsync("Usage: /finditem <query> [limit]", cancellationToken);
            }

            var limit = 8;
            var queryParts = context.Args;
            if (context.Args.Count >= 2 && int.TryParse(context.Args[^1], out var parsedLimit))
            {
                limit = Math.Clamp(parsedLimit, 1, 20);
                queryParts = context.Args.Take(context.Args.Count - 1).ToList();
            }

            var query = string.Join(' ', queryParts);
            var matches = plugin.Items.Search(query, limit);
            if (matches.Count == 0)
            {
                return context.ReplyAsync($"No items matched '{query}'.", cancellationToken);
            }

            var formatted = string.Join(", ", matches.Select(m =>
                string.IsNullOrWhiteSpace(m.DisplayName) ? m.RowId : $"{m.RowId} ({m.DisplayName})"));
            return context.ReplyAsync($"Matches ({matches.Count}): {formatted}", cancellationToken);
        }
    }

    [Command("restart", Permission = "admin.restart", Description = "Schedules, checks, or cancels a graceful server restart.", Usage = "/restart <minutes|cancel|status> [reason]")]
    private sealed class RestartCommand(CoreAdminPlugin plugin) : ICommand
    {
        public Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (!plugin.Services.TryGet<HeliosMod.Sdk.Services.IScheduledOpsController>(out var ops) || ops is null)
            {
                return context.ReplyAsync("Scheduled restart service is unavailable.", cancellationToken);
            }

            if (context.Args.Count == 0 || string.Equals(context.Args[0], "status", StringComparison.OrdinalIgnoreCase))
            {
                var st = ops.GetStatus();
                var backupMsg = st.AutoBackupEnabled
                    ? $"auto-backup every {st.AutoBackupIntervalMinutes}m" + (st.LastAutoBackupUtc is not null ? $" (last {st.LastAutoBackupUtc:HH:mm}Z)" : "")
                    : "auto-backup off";
                if (!st.RestartPending || st.ScheduledRestartUtc is null)
                {
                    return context.ReplyAsync($"No restart scheduled. | {backupMsg}", cancellationToken);
                }
                var mins = Math.Max(0, (st.ScheduledRestartUtc.Value - DateTimeOffset.UtcNow).TotalMinutes);
                return context.ReplyAsync($"Restart in {mins:0.#}m ({st.ScheduledRestartUtc:HH:mm:ss}Z): {st.ScheduledRestartReason} | {backupMsg}", cancellationToken);
            }

            if (string.Equals(context.Args[0], "cancel", StringComparison.OrdinalIgnoreCase))
            {
                var cancelled = ops.CancelScheduledRestart();
                return context.ReplyAsync(cancelled ? "Scheduled restart cancelled." : "No restart was scheduled.", cancellationToken);
            }

            if (!double.TryParse(context.Args[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var minutes) || minutes < 0)
            {
                return context.ReplyAsync("Usage: /restart <minutes|cancel|status> [reason]", cancellationToken);
            }

            var reason = context.Args.Count > 1 ? string.Join(' ', context.Args.Skip(1)) : "Admin-initiated restart";
            var delay = minutes <= 0 ? TimeSpan.FromSeconds(10) : TimeSpan.FromMinutes(minutes);
            ops.ScheduleRestart(delay, reason);
            return context.ReplyAsync($"Graceful restart scheduled in {(minutes <= 0 ? "10 seconds" : $"{minutes:0.#} minute(s)")}: {reason}", cancellationToken);
        }
    }
}
