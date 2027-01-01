using System.Collections.Concurrent;
using System.Globalization;
using HeliosMod.Protocol.Models;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using HeliosMod.Sdk.Permissions;
using HeliosMod.Sdk.Services;
using Microsoft.Extensions.Logging;

namespace HeliosMod.Plugin.CoreAdmin;

public sealed partial class CoreAdminPlugin : HeliosPluginBase
{
    private readonly ConcurrentDictionary<string, bool> _god = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _vanish = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _noclip = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _fly = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _freecraft = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _mapjump = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _freeze = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _mute = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _nointegrity = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _noshelter = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, string> _spectating = new(StringComparer.OrdinalIgnoreCase);

    public override PluginManifest Manifest { get; } = new(
        Id: "helios.core-admin",
        Name: "CoreAdmin",
        Version: "0.5.0",
        Author: "HeliosMod",
        Description: "Essential moderation, player info, RBAC permissions, world/player/server ops, warps, jail, MOTD, and scheduled announcements.",
        EntryAssembly: "HeliosMod.Plugin.CoreAdmin.dll");

    protected override async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        RegisterCommand(new HelpCommand(Commands));
        RegisterCommand(new PlayersCommand(Server));
        RegisterCommand(new SayCommand(Server));
        RegisterCommand(new KickCommand(Server));
        RegisterCommand(new PermCommand(Permissions));
        RegisterCommand(new PluginsInfoCommand(Server));

        // Admin utility suite
        RegisterCommand(new GodCommand(this));
        RegisterCommand(new VanishCommand(this));
        RegisterCommand(new NoclipCommand(this));
        RegisterCommand(new FlyCommand(this));
        RegisterCommand(new JumpCommand(Server));
        RegisterCommand(new TpCommand(Server));
        RegisterCommand(new TpHereCommand(Server));
        RegisterCommand(new HealCommand(Server));
        RegisterCommand(new SlayCommand(Server));
        RegisterCommand(new GiveCommand(this));
        RegisterCommand(new SpeedCommand(Server));
        RegisterCommand(new FreeCraftCommand(this));
        RegisterCommand(new MapJumpCommand(this));
        RegisterCommand(new InvSeeCommand(Server));
        RegisterCommand(new ClearInvCommand(Server));
        RegisterCommand(new TimeCommand(Server));
        RegisterCommand(new BanCommand(Server));
        RegisterCommand(new UnbanCommand(Server));
        RegisterCommand(new FreezeCommand(this));
        RegisterCommand(new MuteCommand(this));
        RegisterCommand(new PosCommand(Server));
        RegisterCommand(new NoIntegrityCommand(this));
        RegisterCommand(new NoShelterCommand(this));

        await LoadWave3Async(cancellationToken).ConfigureAwait(false);

        Subscribe<PlayerJoinedEvent>(async (evt, ct) =>
        {
            Logger.LogInformation("Player joined: {Name} ({SteamId})", evt.Player.Name, evt.Player.SteamId);
            try
            {
                await Server.BroadcastAsync($"{evt.Player.Name} joined the server.", ct).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Logger.LogDebug("Skipped join broadcast: {Message}", ex.Message);
            }
            await HandleWave3PlayerJoinedAsync(evt, ct).ConfigureAwait(false);
        });

        Subscribe<PlayerLeftEvent>(async (evt, ct) =>
        {
            Logger.LogInformation("Player left: {Name} ({Reason})", evt.Name, evt.Reason);
            ClearPlayerFlags(evt.SteamId);
            try
            {
                await Server.BroadcastAsync($"{evt.Name} left the server ({evt.Reason}).", ct).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Logger.LogDebug("Skipped leave broadcast: {Message}", ex.Message);
            }
        });

        Logger.LogInformation("CoreAdmin plugin loaded with {Count} commands.", Commands.GetCommands().Count);
    }

    protected override async Task OnUnloadAsync(CancellationToken cancellationToken)
    {
        await UnloadWave3Async().ConfigureAwait(false);
        _opsLock.Dispose();
    }

    private void ClearPlayerFlags(string steamId)
    {
        _god.TryRemove(steamId, out _);
        _vanish.TryRemove(steamId, out _);
        _noclip.TryRemove(steamId, out _);
        _fly.TryRemove(steamId, out _);
        _freecraft.TryRemove(steamId, out _);
        _mapjump.TryRemove(steamId, out _);
        _freeze.TryRemove(steamId, out _);
        _nointegrity.TryRemove(steamId, out _);
        _noshelter.TryRemove(steamId, out _);
        _spectating.TryRemove(steamId, out _);
        // Intentionally preserve _mute across reconnects until explicitly unmuted.
    }

    private static bool? ParseExplicitToggle(string? arg) => arg?.ToLowerInvariant() switch
    {
        "on" or "true" or "1" or "enable" => true,
        "off" or "false" or "0" or "disable" => false,
        _ => null
    };

    private static async Task<PlayerInfo?> FindPlayerAsync(IHeliosServer server, string target, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(target)) return null;
        var players = await server.GetPlayersAsync(ct).ConfigureAwait(false);
        var exact = players.FirstOrDefault(p =>
            string.Equals(p.SteamId, target, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(p.Name, target, StringComparison.OrdinalIgnoreCase));
        if (exact is not null) return exact;

        var prefixMatches = players
            .Where(p => p.Name.StartsWith(target, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (prefixMatches.Count == 1) return prefixMatches[0];
        if (prefixMatches.Count > 1) return null;

        var subMatches = players
            .Where(p => p.Name.Contains(target, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return subMatches.Count == 1 ? subMatches[0] : null;
    }

    private static async Task<(bool Ok, PlayerInfo? Target, bool Enabled, string? Error)> ResolveToggleTargetAsync(
        CommandContext context,
        IHeliosServer server,
        ConcurrentDictionary<string, bool> stateMap,
        bool allowOtherTarget,
        CancellationToken ct)
    {
        bool? explicitState = null;
        string? targetName = null;

        if (context.Args.Count >= 1)
        {
            explicitState = ParseExplicitToggle(context.Args[0]);
            if (explicitState is null && allowOtherTarget)
            {
                targetName = context.Args[0];
            }
            else if (explicitState is not null && allowOtherTarget && context.Args.Count >= 2)
            {
                targetName = context.Args[1];
            }
        }

        PlayerInfo? target;
        if (!string.IsNullOrWhiteSpace(targetName))
        {
            target = await FindPlayerAsync(server, targetName, ct).ConfigureAwait(false);
            if (target is null)
            {
                return (false, null, false, $"Player '{targetName}' not found.");
            }
        }
        else if (context.Sender.IsConsole)
        {
            return (false, null, false, allowOtherTarget ? "Specify a target player from console." : "This command can only be run in-game.");
        }
        else
        {
            target = context.Sender.Player ?? new PlayerInfo(context.Sender.Id, context.Sender.DisplayName, Vector3.Zero, false, DateTimeOffset.UtcNow);
        }

        var next = explicitState ?? !stateMap.GetValueOrDefault(target.SteamId, false);
        return (true, target, next, null);
    }

    [Command("help", Aliases = ["?"], Permission = "core.help", Description = "Lists available commands.", Usage = "/help [page|command]")]
    private sealed class HelpCommand(ICommandService commands) : ICommand
    {
        private const int PageSize = 8;

        public Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var list = commands.GetCommands();
            if (context.Args.Count >= 1)
            {
                var arg = context.Args[0].TrimStart('/');
                if (!int.TryParse(arg, out var page))
                {
                    var match = list.FirstOrDefault(c =>
                        string.Equals(c.Name, arg, StringComparison.OrdinalIgnoreCase) ||
                        c.Aliases.Any(a => string.Equals(a, arg, StringComparison.OrdinalIgnoreCase)));
                    if (match is null)
                    {
                        return context.ReplyAsync($"Command '{arg}' not found.", cancellationToken);
                    }
                    var usage = string.IsNullOrWhiteSpace(match.Usage) ? $"/{match.Name}" : match.Usage;
                    var aliases = match.Aliases.Count > 0 ? $" (aliases: {string.Join(", ", match.Aliases.Select(a => "/" + a))})" : string.Empty;
                    return context.ReplyAsync($"{usage}{aliases} - {match.Description}", cancellationToken);
                }

                var totalPages = Math.Max(1, (int)Math.Ceiling(list.Count / (double)PageSize));
                page = Math.Clamp(page, 1, totalPages);
                var slice = list.Skip((page - 1) * PageSize).Take(PageSize);
                var summary = string.Join(" | ", slice.Select(c => $"/{c.Name}"));
                return context.ReplyAsync($"Commands ({list.Count}, page {page}/{totalPages}): {summary}", cancellationToken);
            }

            var defaultTotalPages = Math.Max(1, (int)Math.Ceiling(list.Count / (double)PageSize));
            var firstPage = string.Join(" | ", list.Take(PageSize).Select(c => $"/{c.Name}"));
            var hint = defaultTotalPages > 1 ? $" (use /help 2 for more or /help <cmd>)" : string.Empty;
            return context.ReplyAsync($"Commands ({list.Count}, page 1/{defaultTotalPages}): {firstPage}{hint}", cancellationToken);
        }
    }

    [Command("players", Aliases = ["who", "list"], Permission = "core.players", Description = "Lists connected players.", Usage = "/players")]
    private sealed class PlayersCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var players = await server.GetPlayersAsync(cancellationToken).ConfigureAwait(false);
            if (players.Count == 0)
            {
                await context.ReplyAsync("No players online.", cancellationToken).ConfigureAwait(false);
                return;
            }
            var summary = string.Join(", ", players.Select(p => $"{p.Name} ({p.SteamId})"));
            await context.ReplyAsync($"Online ({players.Count}): {summary}", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("say", Aliases = ["broadcast"], Permission = "core.say", Description = "Broadcasts a message to all players.", Usage = "/say <message>")]
    private sealed class SayCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count == 0)
            {
                await context.ReplyAsync("Usage: /say <message>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var message = string.Join(' ', context.Args);
            await server.BroadcastAsync($"[Admin] {message}", cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync("Broadcast sent.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("kick", Permission = "core.kick", Description = "Kicks a player by name or SteamID64.", Usage = "/kick <player> [reason]")]
    private sealed class KickCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count == 0)
            {
                await context.ReplyAsync("Usage: /kick <player> [reason]", cancellationToken).ConfigureAwait(false);
                return;
            }
            var target = context.Args[0];
            var reason = context.Args.Count > 1 ? string.Join(' ', context.Args.Skip(1)) : "Kicked by admin";
            var match = await FindPlayerAsync(server, target, cancellationToken).ConfigureAwait(false);

            if (match is null)
            {
                await context.ReplyAsync($"Player '{target}' not found.", cancellationToken).ConfigureAwait(false);
                return;
            }

            await server.KickAsync(match.SteamId, reason, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Kicked {match.Name}: {reason}", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("perm", Permission = "core.perm", Description = "Manages roles and permissions.", Usage = "/perm grant <role> <perm> | /perm role <add|remove> <steamId> <role>")]
    private sealed class PermCommand(IPermissionService permissions) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count == 0 || string.Equals(context.Args[0], "roles", StringComparison.OrdinalIgnoreCase))
            {
                var roles = await permissions.GetRolesAsync(cancellationToken).ConfigureAwait(false);
                await context.ReplyAsync($"Roles: {string.Join(", ", roles.Select(r => $"{r.Id} ({r.Permissions.Count} perms)"))}", cancellationToken).ConfigureAwait(false);
                return;
            }

            if (string.Equals(context.Args[0], "grant", StringComparison.OrdinalIgnoreCase) && context.Args.Count >= 3)
            {
                await permissions.GrantRolePermissionAsync(context.Args[1], context.Args[2], cancellationToken).ConfigureAwait(false);
                await context.ReplyAsync($"Granted '{context.Args[2]}' to role '{context.Args[1]}'.", cancellationToken).ConfigureAwait(false);
                return;
            }

            if (string.Equals(context.Args[0], "role", StringComparison.OrdinalIgnoreCase) && context.Args.Count >= 4)
            {
                var action = context.Args[1].ToLowerInvariant();
                var steamId = context.Args[2];
                var roleId = context.Args[3];
                if (action == "add")
                {
                    await permissions.AddPlayerToRoleAsync(steamId, roleId, cancellationToken).ConfigureAwait(false);
                    await context.ReplyAsync($"Added {steamId} to role '{roleId}'.", cancellationToken).ConfigureAwait(false);
                    return;
                }
                if (action == "remove")
                {
                    await permissions.RemovePlayerFromRoleAsync(steamId, roleId, cancellationToken).ConfigureAwait(false);
                    await context.ReplyAsync($"Removed {steamId} from role '{roleId}'.", cancellationToken).ConfigureAwait(false);
                    return;
                }
            }

            await context.ReplyAsync("Usage: /perm roles | /perm grant <role> <perm> | /perm role <add|remove> <steamId> <role>", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("status", Permission = "core.players", Description = "Displays bridge and server status.", Usage = "/status")]
    private sealed class PluginsInfoCommand(IHeliosServer server) : ICommand
    {
        public Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var s = server.CurrentState;
            return context.ReplyAsync(
                $"Bridge={(server.IsConnected ? "connected" : "offline")} | Mode={s.Mode} | Players={s.PlayerCount}/{s.MaxPlayers} | Build={s.ServerBuild}",
                cancellationToken);
        }
    }

    [Command("god", Permission = "admin.god", Description = "Toggles god mode (invulnerability).", Usage = "/god [on|off] [player]")]
    private sealed class GodCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var (ok, target, enabled, error) = await ResolveToggleTargetAsync(context, plugin.Server, plugin._god, allowOtherTarget: true, cancellationToken).ConfigureAwait(false);
            if (!ok || target is null)
            {
                await context.ReplyAsync(error ?? "Usage: /god [on|off] [player]", cancellationToken).ConfigureAwait(false);
                return;
            }
            await plugin.Server.SetAdminFlagAsync(target.SteamId, "god", enabled, cancellationToken).ConfigureAwait(false);
            plugin._god[target.SteamId] = enabled;
            await context.ReplyAsync($"God mode {(enabled ? "ENABLED" : "DISABLED")} for {target.Name}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("vanish", Aliases = ["v"], Permission = "admin.vanish", Description = "Toggles invisibility to other players.", Usage = "/vanish [on|off] [player]")]
    private sealed class VanishCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var (ok, target, enabled, error) = await ResolveToggleTargetAsync(context, plugin.Server, plugin._vanish, allowOtherTarget: true, cancellationToken).ConfigureAwait(false);
            if (!ok || target is null)
            {
                await context.ReplyAsync(error ?? "Usage: /vanish [on|off] [player]", cancellationToken).ConfigureAwait(false);
                return;
            }
            await plugin.Server.SetAdminFlagAsync(target.SteamId, "vanish", enabled, cancellationToken).ConfigureAwait(false);
            plugin._vanish[target.SteamId] = enabled;
            await context.ReplyAsync($"Vanish {(enabled ? "ENABLED" : "DISABLED")} for {target.Name}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("noclip", Aliases = ["ghost"], Permission = "admin.noclip", Description = "Toggles flying with collision disabled.", Usage = "/noclip [on|off]")]
    private sealed class NoclipCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var (ok, target, enabled, error) = await ResolveToggleTargetAsync(context, plugin.Server, plugin._noclip, allowOtherTarget: false, cancellationToken).ConfigureAwait(false);
            if (!ok || target is null)
            {
                await context.ReplyAsync(error ?? "Usage: /noclip [on|off]", cancellationToken).ConfigureAwait(false);
                return;
            }
            await plugin.Server.SetAdminFlagAsync(target.SteamId, "noclip", enabled, cancellationToken).ConfigureAwait(false);
            plugin._noclip[target.SteamId] = enabled;
            if (enabled) plugin._fly[target.SteamId] = false;
            else plugin._fly[target.SteamId] = false;
            await context.ReplyAsync($"Noclip {(enabled ? "ENABLED" : "DISABLED")}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("fly", Permission = "admin.fly", Description = "Toggles free-flight with collision enabled.", Usage = "/fly [on|off]")]
    private sealed class FlyCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var (ok, target, enabled, error) = await ResolveToggleTargetAsync(context, plugin.Server, plugin._fly, allowOtherTarget: false, cancellationToken).ConfigureAwait(false);
            if (!ok || target is null)
            {
                await context.ReplyAsync(error ?? "Usage: /fly [on|off]", cancellationToken).ConfigureAwait(false);
                return;
            }
            await plugin.Server.SetAdminFlagAsync(target.SteamId, "fly", enabled, cancellationToken).ConfigureAwait(false);
            plugin._fly[target.SteamId] = enabled;
            plugin._noclip[target.SteamId] = false;
            await context.ReplyAsync($"Fly {(enabled ? "ENABLED" : "DISABLED")}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("jump", Aliases = ["j"], Permission = "admin.jump", Description = "Teleports forward to where you are looking.", Usage = "/jump [meters]")]
    private sealed class JumpCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Only in-game players can use /jump.", cancellationToken).ConfigureAwait(false);
                return;
            }

            float? distance = null;
            if (context.Args.Count >= 1)
            {
                if (!float.TryParse(context.Args[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) || parsed <= 0f)
                {
                    await context.ReplyAsync("Usage: /jump [meters]", cancellationToken).ConfigureAwait(false);
                    return;
                }
                distance = Math.Clamp(parsed, 1f, 1000f);
            }

            var res = await server.JumpAsync(context.Sender.Id, distance, cancellationToken).ConfigureAwait(false);
            var mode = res.HitSurface ? "surface" : "air";
            await context.ReplyAsync($"Jumped {res.DistanceMeters:0.#}m ({mode}) to {res.Position}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("tp", Permission = "admin.tp", Description = "Teleports to a player, coordinates, or player to player.", Usage = "/tp <player | x y z | playerA playerB>")]
    private sealed class TpCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count == 1)
            {
                if (context.Sender.IsConsole)
                {
                    await context.ReplyAsync("Usage from console: /tp <playerA> <playerB>", cancellationToken).ConfigureAwait(false);
                    return;
                }
                var target = await FindPlayerAsync(server, context.Args[0], cancellationToken).ConfigureAwait(false);
                if (target is null)
                {
                    await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false);
                    return;
                }
                await server.TeleportAsync(context.Sender.Id, target.Position, cancellationToken).ConfigureAwait(false);
                await context.ReplyAsync($"Teleported to {target.Name} {target.Position}.", cancellationToken).ConfigureAwait(false);
                return;
            }

            if (context.Args.Count == 2)
            {
                var pA = await FindPlayerAsync(server, context.Args[0], cancellationToken).ConfigureAwait(false);
                var pB = await FindPlayerAsync(server, context.Args[1], cancellationToken).ConfigureAwait(false);
                if (pA is null || pB is null)
                {
                    await context.ReplyAsync("Usage: /tp <playerA> <playerB> (both must be online).", cancellationToken).ConfigureAwait(false);
                    return;
                }
                await server.TeleportAsync(pA.SteamId, pB.Position, cancellationToken).ConfigureAwait(false);
                await context.ReplyAsync($"Teleported {pA.Name} to {pB.Name}.", cancellationToken).ConfigureAwait(false);
                return;
            }

            if (context.Args.Count == 3 &&
                float.TryParse(context.Args[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var x) &&
                float.TryParse(context.Args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var y) &&
                float.TryParse(context.Args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var z))
            {
                if (context.Sender.IsConsole)
                {
                    await context.ReplyAsync("Only in-game players can teleport to coordinates.", cancellationToken).ConfigureAwait(false);
                    return;
                }
                var pos = new Vector3(x, y, z);
                await server.TeleportAsync(context.Sender.Id, pos, cancellationToken).ConfigureAwait(false);
                await context.ReplyAsync($"Teleported to {pos}.", cancellationToken).ConfigureAwait(false);
                return;
            }

            await context.ReplyAsync("Usage: /tp <player | x y z | playerA playerB>", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("tphere", Aliases = ["bring"], Permission = "admin.tp", Description = "Teleports another player to your location.", Usage = "/tphere <player>")]
    private sealed class TpHereCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole || context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /tphere <player>", cancellationToken).ConfigureAwait(false);
                return;
            }

            var players = await server.GetPlayersAsync(cancellationToken).ConfigureAwait(false);
            var self = players.FirstOrDefault(p => string.Equals(p.SteamId, context.Sender.Id, StringComparison.OrdinalIgnoreCase))
                       ?? context.Sender.Player;
            var target = players.FirstOrDefault(p =>
                string.Equals(p.SteamId, context.Args[0], StringComparison.OrdinalIgnoreCase) ||
                string.Equals(p.Name, context.Args[0], StringComparison.OrdinalIgnoreCase));

            if (self is null)
            {
                await context.ReplyAsync("Could not determine your live position.", cancellationToken).ConfigureAwait(false);
                return;
            }
            if (target is null)
            {
                await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false);
                return;
            }

            await server.TeleportAsync(target.SteamId, self.Position, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Brought {target.Name} to your location.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("heal", Permission = "admin.heal", Description = "Restores full health to yourself or a player.", Usage = "/heal [player]")]
    private sealed class HealCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            PlayerInfo? target;
            if (context.Args.Count >= 1)
            {
                target = await FindPlayerAsync(server, context.Args[0], cancellationToken).ConfigureAwait(false);
                if (target is null)
                {
                    await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false);
                    return;
                }
            }
            else if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Usage from console: /heal <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            else
            {
                target = context.Sender.Player ?? new PlayerInfo(context.Sender.Id, context.Sender.DisplayName, Vector3.Zero, false, DateTimeOffset.UtcNow);
            }

            await server.SetHealthAsync(target.SteamId, "heal", cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Healed {target.Name} to full health.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("slay", Aliases = ["kill"], Permission = "admin.slay", Description = "Kills a target player immediately.", Usage = "/slay <player>")]
    private sealed class SlayCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /slay <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var target = await FindPlayerAsync(server, context.Args[0], cancellationToken).ConfigureAwait(false);
            if (target is null)
            {
                await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false);
                return;
            }

            await server.SetHealthAsync(target.SteamId, "slay", cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Slayed {target.Name}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("give", Aliases = ["i"], Permission = "admin.give", Description = "Spawns an item by D_ItemsStatic row ID or display name.", Usage = "/give <item> [count] [player]")]
    private sealed class GiveCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /give <item> [count] [player]", cancellationToken).ConfigureAwait(false);
                return;
            }

            var rawQuery = context.Args[0];
            var count = 1;
            if (context.Args.Count >= 2 && int.TryParse(context.Args[1], out var parsedCount))
            {
                count = Math.Clamp(parsedCount, 1, 100);
            }

            PlayerInfo? target;
            if (context.Args.Count >= 3)
            {
                target = await FindPlayerAsync(plugin.Server, context.Args[2], cancellationToken).ConfigureAwait(false);
                if (target is null)
                {
                    await context.ReplyAsync($"Player '{context.Args[2]}' not found.", cancellationToken).ConfigureAwait(false);
                    return;
                }
            }
            else if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Usage from console: /give <item> <count> <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            else
            {
                target = context.Sender.Player ?? new PlayerInfo(context.Sender.Id, context.Sender.DisplayName, Vector3.Zero, false, DateTimeOffset.UtcNow);
            }

            var resolvedRowId = rawQuery;
            string? displayLabel = null;
            if (plugin.Items.IsLoaded)
            {
                var match = plugin.Items.ResolveBest(rawQuery, out var ambiguous);
                if (match is not null)
                {
                    resolvedRowId = match.RowId;
                    if (!string.IsNullOrWhiteSpace(match.DisplayName) &&
                        !string.Equals(match.DisplayName, match.RowId, StringComparison.OrdinalIgnoreCase))
                    {
                        displayLabel = match.DisplayName;
                    }
                }
                else if (ambiguous.Count > 0)
                {
                    var suggestions = string.Join(", ", ambiguous.Take(5).Select(a =>
                        string.IsNullOrWhiteSpace(a.DisplayName) ? a.RowId : $"{a.RowId} ({a.DisplayName})"));
                    await context.ReplyAsync($"Multiple items match '{rawQuery}': {suggestions}. Use /finditem or an exact Row ID.", cancellationToken).ConfigureAwait(false);
                    return;
                }
            }

            await plugin.Server.GiveItemAsync(target.SteamId, resolvedRowId, count, cancellationToken).ConfigureAwait(false);
            var label = displayLabel is not null ? $"{resolvedRowId} ({displayLabel})" : resolvedRowId;
            await context.ReplyAsync($"Gave {count}x {label} to {target.Name}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("speed", Permission = "admin.speed", Description = "Sets movement speed multiplier (0.2 to 10).", Usage = "/speed <multiplier>")]
    private sealed class SpeedCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Only in-game players can use /speed.", cancellationToken).ConfigureAwait(false);
                return;
            }
            if (context.Args.Count < 1 || !float.TryParse(context.Args[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var mult))
            {
                await context.ReplyAsync("Usage: /speed <multiplier> (e.g. /speed 2 or /speed 1)", cancellationToken).ConfigureAwait(false);
                return;
            }

            var clamped = Math.Clamp(mult, 0.2f, 10f);
            await server.SetSpeedAsync(context.Sender.Id, clamped, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Movement speed set to {clamped:0.##}x.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("freecraft", Aliases = ["creative"], Permission = "admin.freecraft", Description = "Toggles unlimited resources and unlocked recipes.", Usage = "/freecraft [on|off]")]
    private sealed class FreeCraftCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var (ok, target, enabled, error) = await ResolveToggleTargetAsync(context, plugin.Server, plugin._freecraft, allowOtherTarget: false, cancellationToken).ConfigureAwait(false);
            if (!ok || target is null)
            {
                await context.ReplyAsync(error ?? "Usage: /freecraft [on|off]", cancellationToken).ConfigureAwait(false);
                return;
            }
            await plugin.Server.SetAdminFlagAsync(target.SteamId, "freecraft", enabled, cancellationToken).ConfigureAwait(false);
            plugin._freecraft[target.SteamId] = enabled;
            await context.ReplyAsync($"FreeCraft {(enabled ? "ENABLED" : "DISABLED")}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("mapjump", Aliases = ["mj"], Permission = "admin.mapjump", Description = "Toggles teleporting whenever you place/move your personal map waypoint.", Usage = "/mapjump [on|off]")]
    private sealed class MapJumpCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var (ok, target, enabled, error) = await ResolveToggleTargetAsync(context, plugin.Server, plugin._mapjump, allowOtherTarget: false, cancellationToken).ConfigureAwait(false);
            if (!ok || target is null)
            {
                await context.ReplyAsync(error ?? "Usage: /mapjump [on|off]", cancellationToken).ConfigureAwait(false);
                return;
            }
            await plugin.Server.SetAdminFlagAsync(target.SteamId, "mapjump", enabled, cancellationToken).ConfigureAwait(false);
            plugin._mapjump[target.SteamId] = enabled;
            await context.ReplyAsync($"MapJump {(enabled ? "ENABLED (place a map waypoint to teleport!)" : "DISABLED")}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("invsee", Aliases = ["inv"], Permission = "admin.invsee", Description = "Inspects a player's live inventory slots.", Usage = "/invsee <player> [page]")]
    private sealed class InvSeeCommand(IHeliosServer server) : ICommand
    {
        private const int PageSize = 10;

        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /invsee <player> [page]", cancellationToken).ConfigureAwait(false);
                return;
            }
            var target = await FindPlayerAsync(server, context.Args[0], cancellationToken).ConfigureAwait(false);
            if (target is null)
            {
                await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false);
                return;
            }

            var page = 1;
            if (context.Args.Count >= 2 && int.TryParse(context.Args[1], out var parsedPage))
            {
                page = Math.Max(1, parsedPage);
            }

            var inv = await server.GetInventoryAsync(target.SteamId, cancellationToken).ConfigureAwait(false);
            if (inv.Items.Count == 0)
            {
                await context.ReplyAsync($"{inv.PlayerName}'s inventory is empty.", cancellationToken).ConfigureAwait(false);
                return;
            }

            var totalPages = Math.Max(1, (int)Math.Ceiling(inv.Items.Count / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var slice = inv.Items.Skip((page - 1) * PageSize).Take(PageSize)
                .Select(i => $"{i.ItemRowName} x{i.Count}");
            var suffix = totalPages > 1 ? $" (use /invsee {target.Name} {Math.Min(totalPages, page + 1)})" : string.Empty;
            await context.ReplyAsync($"{inv.PlayerName} inv ({inv.Items.Count} stacks, p{page}/{totalPages}): {string.Join(", ", slice)}{suffix}", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("clearinv", Aliases = ["ci"], Permission = "admin.clearinv", Description = "Clears all items from a player's inventories.", Usage = "/clearinv <player>")]
    private sealed class ClearInvCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /clearinv <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var target = await FindPlayerAsync(server, context.Args[0], cancellationToken).ConfigureAwait(false);
            if (target is null)
            {
                await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false);
                return;
            }
            var cleared = await server.ClearInventoryAsync(target.SteamId, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Cleared {cleared} inventory container(s) for {target.Name}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("time", Permission = "admin.time", Description = "Gets or sets the prospect time of day.", Usage = "/time [0-24 | dawn | day | noon | sunset | night]")]
    private sealed class TimeCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            float targetHours = -1f;
            if (context.Args.Count >= 1)
            {
                var arg = context.Args[0].ToLowerInvariant();
                targetHours = arg switch
                {
                    "dawn" or "sunrise" => 6f,
                    "day" or "morning" => 8f,
                    "noon" or "midday" => 12f,
                    "sunset" or "dusk" => 18f,
                    "night" or "midnight" => 0f,
                    _ when float.TryParse(arg, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) => Math.Clamp(parsed, 0f, 23.99f),
                    _ => -2f
                };
                if (targetHours < -1.5f)
                {
                    await context.ReplyAsync("Usage: /time [0-24 | dawn | day | noon | sunset | night]", cancellationToken).ConfigureAwait(false);
                    return;
                }
            }

            var res = await server.SetTimeOfDayAsync(targetHours, cancellationToken).ConfigureAwait(false);
            var h = (int)MathF.Floor(res.Hours);
            var m = (int)MathF.Floor(res.Minutes);
            var verb = targetHours >= 0f ? "Time set to" : "Current time:";
            await context.ReplyAsync($"{verb} {h:D2}:{m:D2}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("ban", Permission = "admin.ban", Description = "Bans a player by name or SteamID64.", Usage = "/ban <player> [reason]")]
    private sealed class BanCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /ban <player> [reason]", cancellationToken).ConfigureAwait(false);
                return;
            }
            var targetArg = context.Args[0];
            var reason = context.Args.Count > 1 ? string.Join(' ', context.Args.Skip(1)) : "Banned by admin";
            var match = await FindPlayerAsync(server, targetArg, cancellationToken).ConfigureAwait(false);
            var banId = match?.SteamId ?? targetArg;
            var label = match?.Name ?? targetArg;
            await server.BanAsync(banId, reason, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Banned {label} ({banId}): {reason}", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("unban", Permission = "admin.ban", Description = "Unbans a player by SteamID64.", Usage = "/unban <steamId>")]
    private sealed class UnbanCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /unban <steamId>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var steamId = context.Args[0];
            await server.UnbanAsync(steamId, cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Unbanned {steamId}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("freeze", Permission = "admin.freeze", Description = "Freezes or unfreezes a player in place.", Usage = "/freeze <player> [on|off]")]
    private sealed class FreezeCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /freeze <player> [on|off]", cancellationToken).ConfigureAwait(false);
                return;
            }
            var target = await FindPlayerAsync(plugin.Server, context.Args[0], cancellationToken).ConfigureAwait(false);
            if (target is null)
            {
                await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false);
                return;
            }
            var explicitToggle = context.Args.Count >= 2 ? ParseExplicitToggle(context.Args[1]) : null;
            var enabled = explicitToggle ?? !plugin._freeze.GetValueOrDefault(target.SteamId, false);
            await plugin.Server.SetAdminFlagAsync(target.SteamId, "freeze", enabled, cancellationToken).ConfigureAwait(false);
            plugin._freeze[target.SteamId] = enabled;
            await context.ReplyAsync($"Freeze {(enabled ? "ENABLED" : "DISABLED")} for {target.Name}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("mute", Permission = "admin.mute", Description = "Mutes or unmutes a player from global chat.", Usage = "/mute <player> [on|off]")]
    private sealed class MuteCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Args.Count < 1)
            {
                await context.ReplyAsync("Usage: /mute <player> [on|off]", cancellationToken).ConfigureAwait(false);
                return;
            }
            var target = await FindPlayerAsync(plugin.Server, context.Args[0], cancellationToken).ConfigureAwait(false);
            var id = target?.SteamId ?? context.Args[0];
            var label = target?.Name ?? context.Args[0];
            var explicitToggle = context.Args.Count >= 2 ? ParseExplicitToggle(context.Args[1]) : null;
            var enabled = explicitToggle ?? !plugin._mute.GetValueOrDefault(id, false);
            await plugin.Server.SetAdminFlagAsync(id, "mute", enabled, cancellationToken).ConfigureAwait(false);
            plugin._mute[id] = enabled;
            await context.ReplyAsync($"{label} is now {(enabled ? "MUTED" : "UNMUTED")}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("pos", Aliases = ["coords", "loc"], Permission = "core.players", Description = "Shows your or another player's world coordinates.", Usage = "/pos [player]")]
    private sealed class PosCommand(IHeliosServer server) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var players = await server.GetPlayersAsync(cancellationToken).ConfigureAwait(false);
            PlayerInfo? target;
            if (context.Args.Count >= 1)
            {
                target = players.FirstOrDefault(p =>
                    string.Equals(p.SteamId, context.Args[0], StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(p.Name, context.Args[0], StringComparison.OrdinalIgnoreCase));
            }
            else if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Usage from console: /pos <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            else
            {
                target = players.FirstOrDefault(p => string.Equals(p.SteamId, context.Sender.Id, StringComparison.OrdinalIgnoreCase))
                         ?? context.Sender.Player;
            }

            if (target is null)
            {
                await context.ReplyAsync("Player not found.", cancellationToken).ConfigureAwait(false);
                return;
            }
            await context.ReplyAsync($"{target.Name} pos: X={target.Position.X:0.0} Y={target.Position.Y:0.0} Z={target.Position.Z:0.0}", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("nointegrity", Permission = "admin.nointegrity", Description = "Toggles building structural integrity checks.", Usage = "/nointegrity [on|off]")]
    private sealed class NoIntegrityCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var (ok, target, enabled, error) = await ResolveToggleTargetAsync(context, plugin.Server, plugin._nointegrity, allowOtherTarget: false, cancellationToken).ConfigureAwait(false);
            if (!ok || target is null)
            {
                await context.ReplyAsync(error ?? "Usage: /nointegrity [on|off]", cancellationToken).ConfigureAwait(false);
                return;
            }
            await plugin.Server.SetAdminFlagAsync(target.SteamId, "nointegrity", enabled, cancellationToken).ConfigureAwait(false);
            plugin._nointegrity[target.SteamId] = enabled;
            await context.ReplyAsync($"NoIntegrity {(enabled ? "ENABLED" : "DISABLED")}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("noshelter", Permission = "admin.noshelter", Description = "Toggles shelter requirement checks for crafting.", Usage = "/noshelter [on|off]")]
    private sealed class NoShelterCommand(CoreAdminPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            var (ok, target, enabled, error) = await ResolveToggleTargetAsync(context, plugin.Server, plugin._noshelter, allowOtherTarget: false, cancellationToken).ConfigureAwait(false);
            if (!ok || target is null)
            {
                await context.ReplyAsync(error ?? "Usage: /noshelter [on|off]", cancellationToken).ConfigureAwait(false);
                return;
            }
            await plugin.Server.SetAdminFlagAsync(target.SteamId, "noshelter", enabled, cancellationToken).ConfigureAwait(false);
            plugin._noshelter[target.SteamId] = enabled;
            await context.ReplyAsync($"NoShelter {(enabled ? "ENABLED" : "DISABLED")}.", cancellationToken).ConfigureAwait(false);
        }
    }
}
