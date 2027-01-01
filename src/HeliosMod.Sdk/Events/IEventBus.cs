namespace HeliosMod.Sdk.Events;

public interface IEventBus
{
    IDisposable Subscribe<TEvent>(Func<TEvent, CancellationToken, Task> handler) where TEvent : class;
    Task PublishAsync<TEvent>(TEvent evt, CancellationToken cancellationToken = default) where TEvent : class;
}
