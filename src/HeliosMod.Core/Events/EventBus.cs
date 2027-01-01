using System.Collections.Concurrent;
using HeliosMod.Sdk.Events;
using Microsoft.Extensions.Logging;

namespace HeliosMod.Core.Events;

public sealed class EventBus(ILogger<EventBus> logger) : IEventBus
{
    private sealed record Subscription(Guid Id, Func<object, CancellationToken, Task> Handler);

    private readonly ConcurrentDictionary<Type, List<Subscription>> _handlers = new();

    public IDisposable Subscribe<TEvent>(Func<TEvent, CancellationToken, Task> handler) where TEvent : class
    {
        ArgumentNullException.ThrowIfNull(handler);
        var eventType = typeof(TEvent);
        var sub = new Subscription(Guid.NewGuid(), (evt, ct) => handler((TEvent)evt, ct));

        var list = _handlers.GetOrAdd(eventType, _ => []);
        lock (list)
        {
            list.Add(sub);
        }

        return new Unsubscriber(_handlers, eventType, sub.Id);
    }

    public async Task PublishAsync<TEvent>(TEvent evt, CancellationToken cancellationToken = default) where TEvent : class
    {
        ArgumentNullException.ThrowIfNull(evt);
        if (!_handlers.TryGetValue(typeof(TEvent), out var list))
        {
            return;
        }

        Subscription[] snapshot;
        lock (list)
        {
            snapshot = [.. list];
        }

        foreach (var sub in snapshot)
        {
            try
            {
                await sub.Handler(evt, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception in event handler for {EventType}.", typeof(TEvent).Name);
            }
        }
    }

    private sealed class Unsubscriber(
        ConcurrentDictionary<Type, List<Subscription>> handlers,
        Type eventType,
        Guid id) : IDisposable
    {
        private int _disposed;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
            {
                return;
            }

            if (handlers.TryGetValue(eventType, out var list))
            {
                lock (list)
                {
                    list.RemoveAll(s => s.Id == id);
                }
            }
        }
    }
}
