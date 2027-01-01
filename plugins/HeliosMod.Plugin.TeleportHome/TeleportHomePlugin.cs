using System.Collections.Concurrent;
using HeliosMod.Protocol.Models;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using Microsoft.Extensions.Logging;

namespace HeliosMod.Plugin.TeleportHome;

public sealed class TeleportHomePlugin : HeliosPluginBase
{
    private sealed record HomeEntry(string Name, Vector3 Position);
    private sealed record TpaRequest(string RequesterSteamId, string RequesterName, DateTimeOffset ExpiresAtUtc);
    private sealed class TeleportConfig
    {
        public int HomeCooldownSeconds { get; set; } = 10;
        public int TpaExpirySeconds { get; set; } = 60;
        public int MaxHomesPerPlayer { get; set; } = 5;
    }

    private const string CooldownScope = "teleport-home";

    private readonly SemaphoreSlim _homesLock = new(1, 1);
    private readonly ConcurrentDictionary<string, TpaRequest> _pendingTpa = new(StringComparer.OrdinalIgnoreCase);

    private TeleportConfig _config = new();
    private Dictionary<string, Dictionary<string, HomeEntry>> _homes = new(StringComparer.OrdinalIgnoreCase);

    public override PluginManifest Manifest { get; } = new(
        Id: "helios.teleport-home",
        Name: "TeleportHome",
        Version: "0.1.0",
        Author: "HeliosMod",
        Description: "Player homes (/sethome, /home, /homes, /delhome) and teleport requests (/tpa, /tpaccept).",
        EntryAssembly: "HeliosMod.Plugin.TeleportHome.dll");

    protected override async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var configPath = Path.Combine(DataStore.DataDirectory, "config.json");
        _config = await DataStore.LoadAsync("config", new TeleportConfig(), cancellationToken).ConfigureAwait(false);
        if (!File.Exists(configPath))
        {
            await DataStore.SaveAsync("config", _config, cancellationToken).ConfigureAwait(false);
        }

        var loaded = await DataStore.LoadAsync("homes", new Dictionary<string, Dictionary<string, HomeEntry>>(), cancellationToken).ConfigureAwait(false);
        _homes = new Dictionary<string, Dictionary<string, HomeEntry>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (steamId, map) in loaded)
        {
            _homes[steamId] = new Dictionary<string, HomeEntry>(map, StringComparer.OrdinalIgnoreCase);
        }

        RegisterCommand(new SetHomeCommand(this));
        RegisterCommand(new HomeCommand(this));
        RegisterCommand(new HomesCommand(this));
        RegisterCommand(new DelHomeCommand(this));
        RegisterCommand(new TpaCommand(this));
        RegisterCommand(new TpAcceptCommand(this));

        Logger.LogInformation("TeleportHome loaded (cooldown={Cooldown}s, maxHomes={Max}).", _config.HomeCooldownSeconds, _config.MaxHomesPerPlayer);
    }

    protected override Task OnUnloadAsync(CancellationToken cancellationToken)
    {
        Cooldowns.ClearScope(CooldownScope);
        _homesLock.Dispose();
        return Task.CompletedTask;
    }

    private void SweepExpired(DateTimeOffset now)
    {
        foreach (var kv in _pendingTpa)
        {
            if (now > kv.Value.ExpiresAtUtc)
            {
                _pendingTpa.TryRemove(kv.Key, out _);
            }
        }
    }

    [Command("sethome", Permission = "home.set", Description = "Saves your current location as a home.", Usage = "/sethome [name]")]
    private sealed class SetHomeCommand(TeleportHomePlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Only in-game players can set a home.", cancellationToken).ConfigureAwait(false);
                return;
            }
            var homeName = context.Args.Count > 0 ? context.Args[0].ToLowerInvariant() : "home";
            var players = await plugin.Server.GetPlayersAsync(cancellationToken).ConfigureAwait(false);
            var self = players.FirstOrDefault(p => string.Equals(p.SteamId, context.Sender.Id, StringComparison.OrdinalIgnoreCase))
                       ?? context.Sender.Player;
            if (self is null)
            {
                await context.ReplyAsync("Could not determine your live position.", cancellationToken).ConfigureAwait(false);
                return;
            }

            await plugin._homesLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (!plugin._homes.TryGetValue(self.SteamId, out var map))
                {
                    map = new Dictionary<string, HomeEntry>(StringComparer.OrdinalIgnoreCase);
                    plugin._homes[self.SteamId] = map;
                }
                if (!map.ContainsKey(homeName) && map.Count >= plugin._config.MaxHomesPerPlayer)
                {
                    await context.ReplyAsync($"Home limit reached ({plugin._config.MaxHomesPerPlayer}). Delete one with /delhome <name>.", cancellationToken).ConfigureAwait(false);
                    return;
                }
                map[homeName] = new HomeEntry(homeName, self.Position);
                await plugin.DataStore.SaveAsync("homes", plugin._homes, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                plugin._homesLock.Release();
            }

            await context.ReplyAsync($"Saved home '{homeName}' at {self.Position}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("home", Permission = "home.use", Description = "Teleports to a saved home.", Usage = "/home [name]")]
    private sealed class HomeCommand(TeleportHomePlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Only in-game players can teleport home.", cancellationToken).ConfigureAwait(false);
                return;
            }
            var homeName = context.Args.Count > 0 ? context.Args[0].ToLowerInvariant() : "home";
            var now = DateTimeOffset.UtcNow;
            plugin.SweepExpired(now);

            HomeEntry? entry = null;
            await plugin._homesLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (plugin._homes.TryGetValue(context.Sender.Id, out var map))
                {
                    map.TryGetValue(homeName, out entry);
                }
            }
            finally
            {
                plugin._homesLock.Release();
            }

            if (entry is null)
            {
                await context.ReplyAsync($"Home '{homeName}' not found. Use /sethome {homeName}.", cancellationToken).ConfigureAwait(false);
                return;
            }

            // Atomically reserve cooldown via shared SDK ICooldownService before TeleportAsync.
            var duration = TimeSpan.FromSeconds(plugin._config.HomeCooldownSeconds);
            if (!plugin.Cooldowns.TryConsume(CooldownScope, context.Sender.Id, duration, out var remaining))
            {
                await context.ReplyAsync($"Teleport on cooldown ({Math.Ceiling(remaining.TotalSeconds)}s remaining).", cancellationToken).ConfigureAwait(false);
                return;
            }

            try
            {
                await plugin.Server.TeleportAsync(context.Sender.Id, entry.Position, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                plugin.Cooldowns.Reset(CooldownScope, context.Sender.Id);
                throw;
            }

            await context.ReplyAsync($"Teleported to home '{entry.Name}' {entry.Position}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("homes", Permission = "home.use", Description = "Lists your saved homes.", Usage = "/homes")]
    private sealed class HomesCommand(TeleportHomePlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Only in-game players have saved homes.", cancellationToken).ConfigureAwait(false);
                return;
            }

            List<HomeEntry> list;
            await plugin._homesLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                list = plugin._homes.TryGetValue(context.Sender.Id, out var map)
                    ? map.Values.OrderBy(h => h.Name).ToList()
                    : [];
            }
            finally
            {
                plugin._homesLock.Release();
            }

            if (list.Count == 0)
            {
                await context.ReplyAsync("No homes saved. Use /sethome [name].", cancellationToken).ConfigureAwait(false);
                return;
            }
            await context.ReplyAsync($"Homes ({list.Count}): {string.Join(", ", list.Select(h => $"{h.Name} {h.Position}"))}", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("delhome", Permission = "home.set", Description = "Deletes a saved home.", Usage = "/delhome <name>")]
    private sealed class DelHomeCommand(TeleportHomePlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole || context.Args.Count == 0)
            {
                await context.ReplyAsync("Usage: /delhome <name>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var homeName = context.Args[0].ToLowerInvariant();
            bool removed;
            await plugin._homesLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                removed = plugin._homes.TryGetValue(context.Sender.Id, out var map) && map.Remove(homeName);
                if (removed)
                {
                    await plugin.DataStore.SaveAsync("homes", plugin._homes, cancellationToken).ConfigureAwait(false);
                }
            }
            finally
            {
                plugin._homesLock.Release();
            }

            await context.ReplyAsync(removed ? $"Deleted home '{homeName}'." : $"Home '{homeName}' not found.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("tpa", Permission = "home.tpa", Description = "Requests to teleport to another player.", Usage = "/tpa <player>")]
    private sealed class TpaCommand(TeleportHomePlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole || context.Args.Count == 0)
            {
                await context.ReplyAsync("Usage: /tpa <player>", cancellationToken).ConfigureAwait(false);
                return;
            }
            var players = await plugin.Server.GetPlayersAsync(cancellationToken).ConfigureAwait(false);
            var target = players.FirstOrDefault(p =>
                string.Equals(p.Name, context.Args[0], StringComparison.OrdinalIgnoreCase) ||
                string.Equals(p.SteamId, context.Args[0], StringComparison.OrdinalIgnoreCase));
            if (target is null)
            {
                await context.ReplyAsync($"Player '{context.Args[0]}' not found.", cancellationToken).ConfigureAwait(false);
                return;
            }
            if (string.Equals(target.SteamId, context.Sender.Id, StringComparison.OrdinalIgnoreCase))
            {
                await context.ReplyAsync("You cannot send a teleport request to yourself.", cancellationToken).ConfigureAwait(false);
                return;
            }

            var now = DateTimeOffset.UtcNow;
            plugin.SweepExpired(now);
            var req = new TpaRequest(context.Sender.Id, context.Sender.DisplayName, now.AddSeconds(plugin._config.TpaExpirySeconds));
            plugin._pendingTpa[target.SteamId] = req;
            await plugin.Server.SendMessageAsync(target.SteamId, $"{context.Sender.DisplayName} wants to teleport to you. Type /tpaccept within {plugin._config.TpaExpirySeconds}s.", cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Teleport request sent to {target.Name}.", cancellationToken).ConfigureAwait(false);
        }
    }

    [Command("tpaccept", Permission = "home.tpa", Description = "Accepts a pending teleport request.", Usage = "/tpaccept")]
    private sealed class TpAcceptCommand(TeleportHomePlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Only in-game players can accept teleport requests.", cancellationToken).ConfigureAwait(false);
                return;
            }
            if (!plugin._pendingTpa.TryRemove(context.Sender.Id, out var req) || DateTimeOffset.UtcNow > req.ExpiresAtUtc)
            {
                await context.ReplyAsync("No pending teleport request.", cancellationToken).ConfigureAwait(false);
                return;
            }

            var players = await plugin.Server.GetPlayersAsync(cancellationToken).ConfigureAwait(false);
            var accepter = players.FirstOrDefault(p => string.Equals(p.SteamId, context.Sender.Id, StringComparison.OrdinalIgnoreCase))
                           ?? context.Sender.Player;
            if (accepter is null)
            {
                await context.ReplyAsync("Could not determine your live position.", cancellationToken).ConfigureAwait(false);
                return;
            }

            await plugin.Server.TeleportAsync(req.RequesterSteamId, accepter.Position, cancellationToken).ConfigureAwait(false);
            await plugin.Server.SendMessageAsync(req.RequesterSteamId, $"{context.Sender.DisplayName} accepted your teleport request.", cancellationToken).ConfigureAwait(false);
            await context.ReplyAsync($"Accepted teleport request from {req.RequesterName}.", cancellationToken).ConfigureAwait(false);
        }
    }
}
