using HeliosMod.Protocol.Models;

namespace HeliosMod.Protocol.Rpc;

public sealed record BroadcastParams(string Message);
public sealed record ServerLogParams(string Level, string Category, string Message);
public sealed record SendMessageParams(string SteamId, string Message);
public sealed record TeleportParams(string SteamId, Vector3 Position);
public sealed record KickParams(string SteamId, string Reason);
public sealed record GiveItemParams(string SteamId, string ItemRowName, int Count = 1);
public sealed record SetAdminFlagParams(string SteamId, string Flag, bool Enabled);
public sealed record JumpParams(string SteamId, float? DistanceMeters = null);
public sealed record JumpResult(bool Ok, bool HitSurface, float DistanceMeters, Vector3 Position);
public sealed record SetHealthParams(string SteamId, string Action);
public sealed record SetSpeedParams(string SteamId, float Multiplier);
public sealed record GetInventoryParams(string SteamId);
public sealed record InventoryItemEntry(string Container, int Slot, string ItemRowName, int Count);
public sealed record InventoryResult(string PlayerName, int TotalSlotsUsed, IReadOnlyList<InventoryItemEntry> Items);
public sealed record ClearInventoryParams(string SteamId);
public sealed record BanParams(string SteamId, string Reason);
public sealed record UnbanParams(string SteamId);
public sealed record SetTimeParams(float Hours);
public sealed record TimeOfDayResult(bool Ok, float Hours, float Minutes, float Seconds);
public sealed record SetWeatherParams(string Weather, string? SteamId = null);
public sealed record SetWeatherResult(bool Ok, string Applied);
public sealed record ButcherParams(string? SteamId = null, float RadiusMeters = 0f);
public sealed record SpawnCreatureParams(string SteamId, string Creature, int Count = 1);
public sealed record SpawnCreatureResult(bool Ok, int Count, string ClassName);
public sealed record PlayerTargetParams(string SteamId);
public sealed record SpectateParams(string SteamId, string? TargetSteamId);
public sealed record AddXpParams(string SteamId, int Amount);
public sealed record PlayerDetailsResult(
    string SteamId,
    string Name,
    Vector3 Position,
    bool IsAdmin,
    DateTimeOffset ConnectedAtUtc,
    int PingMs,
    bool IsAlive,
    int Health,
    int MaxHealth,
    int Stamina,
    int MaxStamina,
    int Oxygen,
    int MaxOxygen,
    int Water,
    int MaxWater,
    int Food,
    int MaxFood,
    int Experience);
public sealed record BackupSnapshotResult(
    string FileName,
    string FullPath,
    long SizeBytes,
    int PrunedCount,
    bool SavedProspectFirst);
public sealed record UpdateStatusInfo(
    string CurrentVersion,
    string Mode,
    string Channel,
    string ManifestUrl,
    string? LatestVersion,
    string? PendingVersion,
    bool RollbackAvailable,
    DateTimeOffset? LastCheckedUtc,
    string LastMessage);
public sealed record UpdateCheckResult(
    bool Checked,
    bool UpdateAvailable,
    bool SignaturesUpdateAvailable,
    string CurrentVersion,
    string? LatestVersion,
    string? ReleaseNotes,
    string Message);
public sealed record UpdateStageResult(
    bool Succeeded,
    bool RestartRequired,
    string? StagedVersion,
    string Message);
public sealed record SetInterceptRulesParams(IReadOnlyList<InterceptRule> Rules);
public sealed record CallUFunctionParams(string ObjectPath, string FunctionName, string ArgsJson);
public sealed record ShutdownParams(bool SaveProspect = true, string? Reason = null);

public sealed record ListPlayersResult(IReadOnlyList<PlayerInfo> Players);
public sealed record SimpleAckResult(bool Ok, int? Count = null, string? ResultJson = null);
