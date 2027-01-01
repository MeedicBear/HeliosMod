namespace HeliosMod.Sdk.Services;

/// <summary>
/// Plugin-scoped scheduler backed by timers. All scheduled callbacks are automatically
/// cancelled when the owning plugin is unloaded or reloaded.
/// </summary>
public interface ISchedulerService
{
    IDisposable ScheduleOnce(TimeSpan delay, Func<CancellationToken, Task> callback);
    IDisposable ScheduleRepeating(TimeSpan interval, Func<CancellationToken, Task> callback, bool runImmediately = false);
}
