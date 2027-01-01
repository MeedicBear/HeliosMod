using HeliosMod.Sdk.Services;
using Microsoft.Extensions.Logging;

namespace HeliosMod.Core.Services;

/// <summary>
/// Plugin-scoped scheduler backed by timers. Disposing cancels all owned callbacks.
/// </summary>
public sealed class ScopedSchedulerService(ILogger logger, string ownerId) : ISchedulerService, IDisposable
{
    private readonly CancellationTokenSource _ownerCts = new();
    private readonly object _lock = new();
    private readonly List<CancellationTokenSource> _active = [];
    private int _disposed;

    public IDisposable ScheduleOnce(TimeSpan delay, Func<CancellationToken, Task> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        if (delay < TimeSpan.Zero) delay = TimeSpan.Zero;
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        var jobCts = CreateJobCts();
        _ = Task.Run(async () =>
        {
            try
            {
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, jobCts.Token).ConfigureAwait(false);
                }
                if (!jobCts.IsCancellationRequested)
                {
                    await callback(jobCts.Token).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) when (jobCts.IsCancellationRequested)
            {
                // Expected on cancel or plugin unload.
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Scheduled one-shot task failed for plugin '{PluginId}'.", ownerId);
            }
            finally
            {
                RemoveJob(jobCts);
            }
        });

        return new JobHandle(this, jobCts);
    }

    public IDisposable ScheduleRepeating(TimeSpan interval, Func<CancellationToken, Task> callback, bool runImmediately = false)
    {
        ArgumentNullException.ThrowIfNull(callback);
        if (interval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(interval), "Interval must be positive.");
        }
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        var jobCts = CreateJobCts();
        _ = Task.Run(async () =>
        {
            try
            {
                if (runImmediately && !jobCts.IsCancellationRequested)
                {
                    await callback(jobCts.Token).ConfigureAwait(false);
                }

                using var timer = new PeriodicTimer(interval);
                while (await timer.WaitForNextTickAsync(jobCts.Token).ConfigureAwait(false))
                {
                    await callback(jobCts.Token).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) when (jobCts.IsCancellationRequested)
            {
                // Expected on cancel or plugin unload.
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Scheduled repeating task failed for plugin '{PluginId}'.", ownerId);
            }
            finally
            {
                RemoveJob(jobCts);
            }
        });

        return new JobHandle(this, jobCts);
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0) return;

        CancellationTokenSource[] snapshot;
        lock (_lock)
        {
            snapshot = [.. _active];
            _active.Clear();
        }

        _ownerCts.Cancel();
        foreach (var job in snapshot)
        {
            try { job.Cancel(); } catch { }
            try { job.Dispose(); } catch { }
        }
        _ownerCts.Dispose();
    }

    private CancellationTokenSource CreateJobCts()
    {
        var cts = CancellationTokenSource.CreateLinkedTokenSource(_ownerCts.Token);
        lock (_lock)
        {
            _active.Add(cts);
        }
        return cts;
    }

    private void RemoveJob(CancellationTokenSource cts)
    {
        bool removed;
        lock (_lock)
        {
            removed = _active.Remove(cts);
        }
        if (removed)
        {
            try { cts.Dispose(); } catch { }
        }
    }

    private sealed class JobHandle(ScopedSchedulerService owner, CancellationTokenSource cts) : IDisposable
    {
        private int _cancelled;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _cancelled, 1) != 0) return;
            try { cts.Cancel(); } catch (ObjectDisposedException) { }
            owner.RemoveJob(cts);
        }
    }
}
