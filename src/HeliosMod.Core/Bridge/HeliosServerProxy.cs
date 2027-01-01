using HeliosMod.Core.Configuration;
using HeliosMod.Core.Ops;
using HeliosMod.Protocol;
using HeliosMod.Protocol.Models;
using HeliosMod.Protocol.Rpc;
using HeliosMod.Sdk;
using Microsoft.Extensions.Options;

namespace HeliosMod.Core.Bridge;

public sealed class HeliosServerProxy(
    IBridgeConnection connection,
    IOptions<DaemonConfig>? config = null,
    ProspectBackupService? backupService = null,
    UpdateService? updateService = null) : IHeliosServer
{
    public bool IsConnected => connection.IsConnected;
    public ServerState CurrentState => connection.CurrentState;

    public async Task<IReadOnlyList<PlayerInfo>> GetPlayersAsync(CancellationToken cancellationToken = default)
    {
        var result = await connection.SendRequestAsync<object, ListPlayersResult>(
            ProtocolConstants.Methods.PlayersList,
            new { },
            cancellationToken).ConfigureAwait(false);
        return result.Players;
    }

    public async Task BroadcastAsync(string message, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<BroadcastParams, SimpleAckResult>(
            ProtocolConstants.Methods.ServerBroadcast,
            new BroadcastParams(message),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task SendMessageAsync(string steamId, string message, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<SendMessageParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerSendMessage,
            new SendMessageParams(steamId, message),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task TeleportAsync(string steamId, Vector3 position, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<TeleportParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerTeleport,
            new TeleportParams(steamId, position),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task KickAsync(string steamId, string reason, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<KickParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerKick,
            new KickParams(steamId, reason),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task GiveItemAsync(string steamId, string itemRowName, int count = 1, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<GiveItemParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerGiveItem,
            new GiveItemParams(steamId, itemRowName, count),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task SetAdminFlagAsync(string steamId, string flag, bool enabled, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<SetAdminFlagParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerSetAdminFlag,
            new SetAdminFlagParams(steamId, flag, enabled),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<JumpResult> JumpAsync(string steamId, float? distanceMeters = null, CancellationToken cancellationToken = default)
    {
        return await connection.SendRequestAsync<JumpParams, JumpResult>(
            ProtocolConstants.Methods.PlayerJump,
            new JumpParams(steamId, distanceMeters),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task SetHealthAsync(string steamId, string action, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<SetHealthParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerSetHealth,
            new SetHealthParams(steamId, action),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task SetSpeedAsync(string steamId, float multiplier, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<SetSpeedParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerSetSpeed,
            new SetSpeedParams(steamId, multiplier),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<InventoryResult> GetInventoryAsync(string steamId, CancellationToken cancellationToken = default)
    {
        return await connection.SendRequestAsync<GetInventoryParams, InventoryResult>(
            ProtocolConstants.Methods.PlayerGetInventory,
            new GetInventoryParams(steamId),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<int> ClearInventoryAsync(string steamId, CancellationToken cancellationToken = default)
    {
        var res = await connection.SendRequestAsync<ClearInventoryParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerClearInventory,
            new ClearInventoryParams(steamId),
            cancellationToken).ConfigureAwait(false);
        return res.Count ?? 0;
    }

    public async Task BanAsync(string steamId, string reason, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<BanParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerBan,
            new BanParams(steamId, reason),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task UnbanAsync(string steamId, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<UnbanParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerUnban,
            new UnbanParams(steamId),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<TimeOfDayResult> SetTimeOfDayAsync(float hours, CancellationToken cancellationToken = default)
    {
        return await connection.SendRequestAsync<SetTimeParams, TimeOfDayResult>(
            ProtocolConstants.Methods.ServerSetTime,
            new SetTimeParams(hours),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetWeatherResult> SetWeatherAsync(string weather, string? steamId = null, CancellationToken cancellationToken = default)
    {
        return await connection.SendRequestAsync<SetWeatherParams, SetWeatherResult>(
            ProtocolConstants.Methods.ServerSetWeather,
            new SetWeatherParams(weather, steamId),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<int> ButcherAsync(string? steamId = null, float radiusMeters = 0f, CancellationToken cancellationToken = default)
    {
        var res = await connection.SendRequestAsync<ButcherParams, SimpleAckResult>(
            ProtocolConstants.Methods.ServerButcher,
            new ButcherParams(steamId, radiusMeters),
            cancellationToken).ConfigureAwait(false);
        return res.Count ?? 0;
    }

    public async Task<SpawnCreatureResult> SpawnCreatureAsync(string steamId, string creature, int count = 1, CancellationToken cancellationToken = default)
    {
        return await connection.SendRequestAsync<SpawnCreatureParams, SpawnCreatureResult>(
            ProtocolConstants.Methods.ServerSpawnCreature,
            new SpawnCreatureParams(steamId, creature, count),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task ReviveAsync(string steamId, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<PlayerTargetParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerRevive,
            new PlayerTargetParams(steamId),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<int> RepairAsync(string steamId, CancellationToken cancellationToken = default)
    {
        var res = await connection.SendRequestAsync<PlayerTargetParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerRepair,
            new PlayerTargetParams(steamId),
            cancellationToken).ConfigureAwait(false);
        return res.Count ?? 0;
    }

    public async Task RefillAsync(string steamId, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<PlayerTargetParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerRefill,
            new PlayerTargetParams(steamId),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<string> SpectateAsync(string steamId, string? targetSteamId, CancellationToken cancellationToken = default)
    {
        var res = await connection.SendRequestAsync<SpectateParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerSpectate,
            new SpectateParams(steamId, targetSteamId),
            cancellationToken).ConfigureAwait(false);
        return res.ResultJson ?? (string.IsNullOrEmpty(targetSteamId) ? "self" : targetSteamId);
    }

    public async Task<int> AddXpAsync(string steamId, int amount, CancellationToken cancellationToken = default)
    {
        var res = await connection.SendRequestAsync<AddXpParams, SimpleAckResult>(
            ProtocolConstants.Methods.PlayerAddXp,
            new AddXpParams(steamId, amount),
            cancellationToken).ConfigureAwait(false);
        return res.Count ?? 0;
    }

    public async Task<PlayerDetailsResult> GetPlayerDetailsAsync(string steamId, CancellationToken cancellationToken = default)
    {
        return await connection.SendRequestAsync<PlayerTargetParams, PlayerDetailsResult>(
            ProtocolConstants.Methods.PlayerGetDetails,
            new PlayerTargetParams(steamId),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<BackupSnapshotResult> CreateBackupAsync(string? label = null, CancellationToken cancellationToken = default)
    {
        var savedFirst = false;
        if (connection.IsConnected)
        {
            try
            {
                var saveRes = await connection.SendRequestAsync<object, SimpleAckResult>(
                    ProtocolConstants.Methods.ServerSaveProspect,
                    new { },
                    cancellationToken).ConfigureAwait(false);
                savedFirst = saveRes.Ok;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Proceed with filesystem snapshot even if live save RPC is unavailable (e.g. lobby).
            }
        }

        var cfg = config?.Value ?? new DaemonConfig();
        var sourceDir = ResolveProspectsDirectory(cfg.ProspectsDirectory);
        var backupDir = string.IsNullOrWhiteSpace(cfg.BackupsDirectory) ? "backups" : cfg.BackupsDirectory;
        var maxKeep = string.Equals(label, "auto", StringComparison.OrdinalIgnoreCase) &&
                      cfg.ScheduledBackups.MaxBackupsToKeep > 0
            ? cfg.ScheduledBackups.MaxBackupsToKeep
            : (cfg.MaxBackupsToKeep > 0 ? cfg.MaxBackupsToKeep : 15);
        var svc = backupService ?? new ProspectBackupService();

        var result = await Task.Run(() => svc.CreateBackup(sourceDir, backupDir, maxKeep, label), cancellationToken).ConfigureAwait(false);
        return new BackupSnapshotResult(Path.GetFileName(result.BackupPath), result.BackupPath, result.FileSizeBytes, result.PrunedCount, savedFirst);
    }

    private static string ResolveProspectsDirectory(string configured)
    {
        if (!string.IsNullOrWhiteSpace(configured) && Directory.Exists(configured))
        {
            return configured;
        }

        // Probe relative to working directory (helios/ -> ../../../Saved/...) and base directory.
        string[] roots = [Directory.GetCurrentDirectory(), AppContext.BaseDirectory];
        string[] suffixes =
        [
            Path.Combine("..", "..", "..", "Saved", "PlayerData", "DedicatedServer", "Prospects"),
            Path.Combine("..", "..", "..", "..", "Saved", "PlayerData", "DedicatedServer", "Prospects"),
            Path.Combine("..", "..", "..", "Saved", "Prospects"),
            Path.Combine("Icarus", "Saved", "PlayerData", "DedicatedServer", "Prospects"),
            Path.Combine("Saved", "PlayerData", "DedicatedServer", "Prospects")
        ];

        foreach (var root in roots)
        {
            foreach (var suffix in suffixes)
            {
                var candidate = Path.GetFullPath(Path.Combine(root, suffix));
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        throw new DirectoryNotFoundException("Could not auto-locate Icarus Prospects directory. Set Helios:ProspectsDirectory in appsettings.json.");
    }

    public Task<UpdateStatusInfo> GetUpdateStatusAsync(CancellationToken cancellationToken = default)
    {
        if (updateService is null)
        {
            return Task.FromResult(new UpdateStatusInfo("1.0.0", "Off", "stable", "", null, null, false, null, "UpdateService not configured."));
        }
        return Task.FromResult(updateService.GetStatus());
    }

    public Task<UpdateCheckResult> CheckForUpdatesAsync(CancellationToken cancellationToken = default)
    {
        if (updateService is null)
        {
            return Task.FromResult(new UpdateCheckResult(false, false, false, "1.0.0", null, null, "UpdateService not configured."));
        }
        return updateService.CheckForUpdatesAsync(cancellationToken);
    }

    public Task<UpdateStageResult> StageUpdateAsync(bool signaturesOnly = false, CancellationToken cancellationToken = default)
    {
        if (updateService is null)
        {
            return Task.FromResult(new UpdateStageResult(false, false, null, "UpdateService not configured."));
        }
        return updateService.StageUpdateAsync(signaturesOnly, cancellationToken);
    }

    public Task<bool> RequestRollbackAsync(CancellationToken cancellationToken = default)
    {
        return updateService is null ? Task.FromResult(false) : updateService.RequestRollbackAsync(cancellationToken);
    }

    public async Task SetInterceptRulesAsync(IReadOnlyList<InterceptRule> rules, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<SetInterceptRulesParams, SimpleAckResult>(
            ProtocolConstants.Methods.BridgeSetInterceptRules,
            new SetInterceptRulesParams(rules),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task RequestShutdownAsync(bool saveProspect = true, string? reason = null, CancellationToken cancellationToken = default)
    {
        await connection.SendRequestAsync<ShutdownParams, SimpleAckResult>(
            ProtocolConstants.Methods.ServerShutdown,
            new ShutdownParams(saveProspect, reason),
            cancellationToken).ConfigureAwait(false);
    }
}
