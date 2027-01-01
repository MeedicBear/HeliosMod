using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using Microsoft.Extensions.Logging;

namespace HeliosMod.Plugin.StarterKits;

public sealed class StarterKitsPlugin : HeliosPluginBase
{
    private sealed record KitItem(string ItemRowName, int Count = 1);
    private sealed record KitDefinition(string Name, int CooldownSeconds, List<KitItem> Items);

    private readonly SemaphoreSlim _claimsLock = new(1, 1);
    private List<KitDefinition> _kits = [];
    private Dictionary<string, Dictionary<string, DateTimeOffset>> _claims = new(StringComparer.OrdinalIgnoreCase);

    public override PluginManifest Manifest { get; } = new(
        Id: "helios.starter-kits",
        Name: "StarterKits",
        Version: "0.1.0",
        Author: "HeliosMod",
        Description: "Configurable item kits with persisted per-player cooldowns (/kits, /kit).",
        EntryAssembly: "HeliosMod.Plugin.StarterKits.dll");

    protected override async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var defaults = new List<KitDefinition>
        {
            new("starter", 3600, [new("Stone_Axe", 1), new("Stone_Pickaxe", 1), new("Bandage", 5)]),
            new("builder", 1800, [new("Wood_Hammer", 1), new("Torch", 2)])
        };
        var kitsPath = Path.Combine(DataStore.DataDirectory, "kits.json");
        _kits = await DataStore.LoadAsync("kits", defaults, cancellationToken).ConfigureAwait(false);
        if (!File.Exists(kitsPath))
        {
            await DataStore.SaveAsync("kits", _kits, cancellationToken).ConfigureAwait(false);
        }

        var loadedClaims = await DataStore.LoadAsync("claims", new Dictionary<string, Dictionary<string, DateTimeOffset>>(), cancellationToken).ConfigureAwait(false);
        _claims = new Dictionary<string, Dictionary<string, DateTimeOffset>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (steamId, map) in loadedClaims)
        {
            _claims[steamId] = new Dictionary<string, DateTimeOffset>(map, StringComparer.OrdinalIgnoreCase);
        }

        RegisterCommand(new KitsListCommand(this));
        RegisterCommand(new KitClaimCommand(this));

        Logger.LogInformation("StarterKits loaded with {Count} kits.", _kits.Count);
    }

    protected override Task OnUnloadAsync(CancellationToken cancellationToken)
    {
        _claimsLock.Dispose();
        return Task.CompletedTask;
    }

    [Command("kits", Permission = "kits.list", Description = "Lists available item kits.", Usage = "/kits")]
    private sealed class KitsListCommand(StarterKitsPlugin plugin) : ICommand
    {
        public Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (plugin._kits.Count == 0)
            {
                return context.ReplyAsync("No kits configured.", cancellationToken);
            }
            var summary = string.Join(", ", plugin._kits.Select(k => $"{k.Name} ({k.Items.Count} items, {k.CooldownSeconds}s cooldown)"));
            return context.ReplyAsync($"Kits ({plugin._kits.Count}): {summary}", cancellationToken);
        }
    }

    [Command("kit", Permission = "kits.use", Description = "Claims a kit if off cooldown.", Usage = "/kit <name>")]
    private sealed class KitClaimCommand(StarterKitsPlugin plugin) : ICommand
    {
        public async Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
        {
            if (context.Sender.IsConsole)
            {
                await context.ReplyAsync("Only in-game players can claim kits.", cancellationToken).ConfigureAwait(false);
                return;
            }
            if (context.Args.Count == 0)
            {
                await context.ReplyAsync("Usage: /kit <name>", cancellationToken).ConfigureAwait(false);
                return;
            }

            var kitName = context.Args[0];
            var kit = plugin._kits.FirstOrDefault(k => string.Equals(k.Name, kitName, StringComparison.OrdinalIgnoreCase));
            if (kit is null)
            {
                await context.ReplyAsync($"Kit '{kitName}' not found. Try /kits.", cancellationToken).ConfigureAwait(false);
                return;
            }

            var now = DateTimeOffset.UtcNow;
            DateTimeOffset? previousClaim = null;
            await plugin._claimsLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (plugin._claims.TryGetValue(context.Sender.Id, out var map) &&
                    map.TryGetValue(kit.Name, out var lastClaimed))
                {
                    var nextAllowed = lastClaimed.AddSeconds(kit.CooldownSeconds);
                    if (now < nextAllowed)
                    {
                        var remaining = Math.Ceiling((nextAllowed - now).TotalSeconds);
                        await context.ReplyAsync($"Kit '{kit.Name}' is on cooldown ({remaining}s remaining).", cancellationToken).ConfigureAwait(false);
                        return;
                    }
                    previousClaim = lastClaimed;
                }

                // Reserve & persist cooldown BEFORE issuing item RPCs so partial failures cannot be abused to dupe items,
                // and release _claimsLock before awaiting network RPCs so other players aren't blocked.
                if (!plugin._claims.TryGetValue(context.Sender.Id, out var playerMap))
                {
                    playerMap = new Dictionary<string, DateTimeOffset>(StringComparer.OrdinalIgnoreCase);
                    plugin._claims[context.Sender.Id] = playerMap;
                }
                playerMap[kit.Name] = now;
                await plugin.DataStore.SaveAsync("claims", plugin._claims, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                plugin._claimsLock.Release();
            }

            var delivered = 0;
            try
            {
                foreach (var item in kit.Items)
                {
                    await plugin.Server.GiveItemAsync(context.Sender.Id, item.ItemRowName, item.Count, cancellationToken).ConfigureAwait(false);
                    delivered++;
                }
            }
            catch
            {
                // Roll back cooldown only if zero items were delivered.
                if (delivered == 0)
                {
                    await plugin._claimsLock.WaitAsync(CancellationToken.None).ConfigureAwait(false);
                    try
                    {
                        if (plugin._claims.TryGetValue(context.Sender.Id, out var playerMap))
                        {
                            if (previousClaim.HasValue)
                            {
                                playerMap[kit.Name] = previousClaim.Value;
                            }
                            else
                            {
                                playerMap.Remove(kit.Name);
                            }
                            await plugin.DataStore.SaveAsync("claims", plugin._claims, CancellationToken.None).ConfigureAwait(false);
                        }
                    }
                    finally
                    {
                        plugin._claimsLock.Release();
                    }
                }
                throw;
            }

            await context.ReplyAsync($"Claimed kit '{kit.Name}' ({kit.Items.Count} item stacks).", cancellationToken).ConfigureAwait(false);
        }
    }
}
