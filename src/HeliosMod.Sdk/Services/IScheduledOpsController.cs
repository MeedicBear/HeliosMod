namespace HeliosMod.Sdk.Services;

public sealed record ScheduledOpsStatus(
    bool AutoBackupEnabled,
    int AutoBackupIntervalMinutes,
    DateTimeOffset? LastAutoBackupUtc,
    bool RestartPending,
    DateTimeOffset? ScheduledRestartUtc,
    string? ScheduledRestartReason);

/// <summary>
/// Controls scheduled/ad-hoc graceful restarts and exposes auto-backup status.
/// </summary>
public interface IScheduledOpsController
{
    void ScheduleRestart(TimeSpan delay, string reason);
    bool CancelScheduledRestart();
    ScheduledOpsStatus GetStatus();
}
