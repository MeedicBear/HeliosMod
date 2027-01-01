using HeliosMod.Core.Configuration;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HeliosMod.Core.Ops;

/// <summary>
/// Manages scheduled/interval prospect auto-backups and scheduled/ad-hoc graceful restarts
/// with player countdown broadcasts.
/// </summary>
public sealed class ScheduledOpsService(
    IOptions<DaemonConfig> config,
    IHeliosServer server,
    ILogger<ScheduledOpsService> logger) : IScheduledOpsController, IDisposable
{
    private readonly object _lock = new();
    private CancellationTokenSource? _loopCts;
    private Task? _backupTask;
    private Task? _restartTask;
    private DateTimeOffset? _lastAutoBackupUtc;
    private DateTimeOffset? _scheduledRestartUtc;
    private string? _scheduledRestartReason;
    private HashSet<int> _firedWarningsSeconds = [];

    public void Start(CancellationToken applicationStopping)
    {
        if (_loopCts is not null) return;
        _loopCts = CancellationTokenSource.CreateLinkedTokenSource(applicationStopping);

        var cfg = config.Value;
        if (cfg.ScheduledBackups.Enabled && cfg.ScheduledBackups.IntervalMinutes > 0)
        {
            _backupTask = Task.Run(() => RunAutoBackupLoopAsync(_loopCts.Token), _loopCts.Token);
            logger.LogInformation("Scheduled auto-backups enabled (every {Minutes}m, keep {Keep}).",
                cfg.ScheduledBackups.IntervalMinutes, cfg.ScheduledBackups.MaxBackupsToKeep);
        }

        InitializeConfiguredRestartSchedule();
        _restartTask = Task.Run(() => RunRestartWatchdogLoopAsync(_loopCts.Token), _loopCts.Token);
    }

    public async Task StopAsync()
    {
        if (_loopCts is null) return;
        await _loopCts.CancelAsync().ConfigureAwait(false);
        if (_backupTask is not null)
        {
            try { await _backupTask.ConfigureAwait(false); } catch (OperationCanceledException) { }
        }
        if (_restartTask is not null)
        {
            try { await _restartTask.ConfigureAwait(false); } catch (OperationCanceledException) { }
        }
        _loopCts.Dispose();
        _loopCts = null;
    }

    public void ScheduleRestart(TimeSpan delay, string reason)
    {
        if (delay < TimeSpan.FromSeconds(5))
        {
            delay = TimeSpan.FromSeconds(5);
        }
        var fired = BuildSkippedThresholds(delay.TotalSeconds);
        lock (_lock)
        {
            _scheduledRestartUtc = DateTimeOffset.UtcNow.Add(delay);
            _scheduledRestartReason = string.IsNullOrWhiteSpace(reason) ? "Scheduled server restart" : reason.Trim();
            _firedWarningsSeconds = fired;
        }
        logger.LogInformation("Graceful restart scheduled for {WhenUtc:O} ({Reason}).", _scheduledRestartUtc, _scheduledRestartReason);
    }

    public bool CancelScheduledRestart()
    {
        lock (_lock)
        {
            if (_scheduledRestartUtc is null) return false;
            _scheduledRestartUtc = null;
            _scheduledRestartReason = null;
            _firedWarningsSeconds = [];
            return true;
        }
    }

    public ScheduledOpsStatus GetStatus()
    {
        var cfg = config.Value;
        lock (_lock)
        {
            return new ScheduledOpsStatus(
                cfg.ScheduledBackups.Enabled,
                cfg.ScheduledBackups.IntervalMinutes,
                _lastAutoBackupUtc,
                _scheduledRestartUtc is not null,
                _scheduledRestartUtc,
                _scheduledRestartReason);
        }
    }

    public void Dispose()
    {
        _loopCts?.Cancel();
        _loopCts?.Dispose();
        _loopCts = null;
    }

    private void InitializeConfiguredRestartSchedule()
    {
        var rCfg = config.Value.ScheduledRestarts;
        if (!rCfg.Enabled) return;

        var now = DateTimeOffset.UtcNow;
        DateTimeOffset? next = null;

        if (rCfg.IntervalHours > 0)
        {
            next = now.AddHours(rCfg.IntervalHours);
        }

        foreach (var raw in rCfg.DailyUtcTimes)
        {
            if (!TimeSpan.TryParse(raw, System.Globalization.CultureInfo.InvariantCulture, out var tod)) continue;
            var candidate = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.Zero).Add(tod);
            if (candidate <= now.AddMinutes(1)) candidate = candidate.AddDays(1);
            if (next is null || candidate < next) next = candidate;
        }

        if (next is not null)
        {
            var fired = BuildSkippedThresholds((next.Value - now).TotalSeconds);
            lock (_lock)
            {
                _scheduledRestartUtc = next;
                _scheduledRestartReason = string.IsNullOrWhiteSpace(rCfg.Reason) ? "Scheduled server restart" : rCfg.Reason;
                _firedWarningsSeconds = fired;
            }
            logger.LogInformation("Next scheduled restart set for {WhenUtc:O}.", next);
        }
    }

    private HashSet<int> BuildSkippedThresholds(double delaySeconds)
    {
        var skipped = new HashSet<int>();
        foreach (var t in BuildWarningThresholdsSeconds(config.Value.ScheduledRestarts.WarningMinutes))
        {
            if (t > delaySeconds + 1.0)
            {
                skipped.Add(t);
            }
        }
        return skipped;
    }

    private async Task RunAutoBackupLoopAsync(CancellationToken ct)
    {
        var interval = TimeSpan.FromMinutes(Math.Max(5, config.Value.ScheduledBackups.IntervalMinutes));
        using var timer = new PeriodicTimer(interval);
        while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false))
        {
            if (!server.IsConnected) continue;
            try
            {
                if (config.Value.ScheduledBackups.NotifyPlayers)
                {
                    await SafeBroadcastAsync("[Helios] Creating automatic world backup...", ct).ConfigureAwait(false);
                }

                var snap = await server.CreateBackupAsync("auto", ct).ConfigureAwait(false);
                _lastAutoBackupUtc = DateTimeOffset.UtcNow;
                logger.LogInformation("Auto-backup created: {FileName} ({Bytes:N0} bytes, pruned={Pruned}).",
                    snap.FileName, snap.SizeBytes, snap.PrunedCount);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogWarning("Auto-backup failed: {Message}", ex.Message);
            }
        }
    }

    private async Task RunRestartWatchdogLoopAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false))
        {
            DateTimeOffset? target;
            string reason;
            HashSet<int> fired;
            lock (_lock)
            {
                target = _scheduledRestartUtc;
                reason = _scheduledRestartReason ?? "Scheduled server restart";
                fired = _firedWarningsSeconds;
            }

            if (target is null) continue;

            var remainingSec = (target.Value - DateTimeOffset.UtcNow).TotalSeconds;
            if (remainingSec <= 0)
            {
                lock (_lock)
                {
                    _scheduledRestartUtc = null;
                    _scheduledRestartReason = null;
                    _firedWarningsSeconds = [];
                }
                await ExecuteGracefulShutdownAsync(reason, ct).ConfigureAwait(false);
                continue;
            }

            var thresholds = BuildWarningThresholdsSeconds(config.Value.ScheduledRestarts.WarningMinutes);
            foreach (var thresholdSec in thresholds)
            {
                if (remainingSec <= thresholdSec && fired.Add(thresholdSec))
                {
                    var label = thresholdSec >= 60
                        ? $"{thresholdSec / 60} minute(s)"
                        : $"{thresholdSec} second(s)";
                    await SafeBroadcastAsync($"[Helios] Server restarting in {label}: {reason}", ct).ConfigureAwait(false);
                    logger.LogInformation("Restart countdown: {Label} remaining ({Reason}).", label, reason);
                    break;
                }
            }
        }
    }

    private async Task ExecuteGracefulShutdownAsync(string reason, CancellationToken ct)
    {
        logger.LogInformation("Executing graceful shutdown: {Reason}", reason);
        await SafeBroadcastAsync($"[Helios] Server restarting now: {reason}", ct).ConfigureAwait(false);
        try
        {
            await server.RequestShutdownAsync(config.Value.ScheduledRestarts.SaveBeforeRestart, reason, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning("Graceful shutdown RPC failed: {Message}", ex.Message);
        }
    }

    private async Task SafeBroadcastAsync(string message, CancellationToken ct)
    {
        if (!server.IsConnected) return;
        try
        {
            await server.BroadcastAsync(message, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogDebug("Skipped ops broadcast: {Message}", ex.Message);
        }
    }

    private static int[] BuildWarningThresholdsSeconds(IEnumerable<int>? warningMinutes)
    {
        var set = new SortedSet<int>(Comparer<int>.Create((a, b) => b.CompareTo(a))) { 30, 10 };
        if (warningMinutes is not null)
        {
            foreach (var m in warningMinutes)
            {
                if (m > 0) set.Add(m * 60);
            }
        }
        return [.. set];
    }
}
