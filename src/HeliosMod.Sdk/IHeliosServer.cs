using HeliosMod.Protocol.Models;
using HeliosMod.Protocol.Rpc;

namespace HeliosMod.Sdk;

public interface IHeliosServer
{
    bool IsConnected { get; }
    ServerState CurrentState { get; }

    Task<IReadOnlyList<PlayerInfo>> GetPlayersAsync(CancellationToken cancellationToken = default);
    Task BroadcastAsync(string message, CancellationToken cancellationToken = default);
    Task SendMessageAsync(string steamId, string message, CancellationToken cancellationToken = default);
    Task TeleportAsync(string steamId, Vector3 position, CancellationToken cancellationToken = default);
    Task KickAsync(string steamId, string reason, CancellationToken cancellationToken = default);
    Task GiveItemAsync(string steamId, string itemRowName, int count = 1, CancellationToken cancellationToken = default);
    Task SetAdminFlagAsync(string steamId, string flag, bool enabled, CancellationToken cancellationToken = default);
    Task<JumpResult> JumpAsync(string steamId, float? distanceMeters = null, CancellationToken cancellationToken = default);
    Task SetHealthAsync(string steamId, string action, CancellationToken cancellationToken = default);
    Task SetSpeedAsync(string steamId, float multiplier, CancellationToken cancellationToken = default);
    Task<InventoryResult> GetInventoryAsync(string steamId, CancellationToken cancellationToken = default);
    Task<int> ClearInventoryAsync(string steamId, CancellationToken cancellationToken = default);
    Task BanAsync(string steamId, string reason, CancellationToken cancellationToken = default);
    Task UnbanAsync(string steamId, CancellationToken cancellationToken = default);
    Task<TimeOfDayResult> SetTimeOfDayAsync(float hours, CancellationToken cancellationToken = default);
    Task<SetWeatherResult> SetWeatherAsync(string weather, string? steamId = null, CancellationToken cancellationToken = default);
    Task<int> ButcherAsync(string? steamId = null, float radiusMeters = 0f, CancellationToken cancellationToken = default);
    Task<SpawnCreatureResult> SpawnCreatureAsync(string steamId, string creature, int count = 1, CancellationToken cancellationToken = default);
    Task ReviveAsync(string steamId, CancellationToken cancellationToken = default);
    Task<int> RepairAsync(string steamId, CancellationToken cancellationToken = default);
    Task RefillAsync(string steamId, CancellationToken cancellationToken = default);
    Task<string> SpectateAsync(string steamId, string? targetSteamId, CancellationToken cancellationToken = default);
    Task<int> AddXpAsync(string steamId, int amount, CancellationToken cancellationToken = default);
    Task<PlayerDetailsResult> GetPlayerDetailsAsync(string steamId, CancellationToken cancellationToken = default);
    Task<BackupSnapshotResult> CreateBackupAsync(string? label = null, CancellationToken cancellationToken = default);
    Task<UpdateStatusInfo> GetUpdateStatusAsync(CancellationToken cancellationToken = default);
    Task<UpdateCheckResult> CheckForUpdatesAsync(CancellationToken cancellationToken = default);
    Task<UpdateStageResult> StageUpdateAsync(bool signaturesOnly = false, CancellationToken cancellationToken = default);
    Task<bool> RequestRollbackAsync(CancellationToken cancellationToken = default);
    Task SetInterceptRulesAsync(IReadOnlyList<InterceptRule> rules, CancellationToken cancellationToken = default);
    Task RequestShutdownAsync(bool saveProspect = true, string? reason = null, CancellationToken cancellationToken = default);
}
