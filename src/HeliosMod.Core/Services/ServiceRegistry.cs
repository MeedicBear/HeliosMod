using System.Collections.Concurrent;
using HeliosMod.Sdk.Services;

namespace HeliosMod.Core.Services;

public sealed class ServiceRegistry : IServiceRegistry
{
    private readonly ConcurrentDictionary<Type, object> _services = new();

    public IDisposable Register<TService>(TService instance) where TService : class
    {
        ArgumentNullException.ThrowIfNull(instance);
        var type = typeof(TService);
        _services[type] = instance;
        return new UnregisterHandle(_services, type, instance);
    }

    public TService Get<TService>() where TService : class
    {
        if (TryGet<TService>(out var service) && service is not null)
        {
            return service;
        }
        throw new InvalidOperationException($"Service '{typeof(TService).FullName}' is not registered.");
    }

    public bool TryGet<TService>(out TService? service) where TService : class
    {
        if (_services.TryGetValue(typeof(TService), out var raw) && raw is TService typed)
        {
            service = typed;
            return true;
        }
        service = null;
        return false;
    }

    private sealed class UnregisterHandle(ConcurrentDictionary<Type, object> map, Type type, object instance) : IDisposable
    {
        private int _disposed;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
            map.TryRemove(new KeyValuePair<Type, object>(type, instance));
        }
    }
}

/// <summary>
/// Plugin-scoped view over the shared <see cref="IServiceRegistry"/> that automatically
/// unregisters services published by this plugin upon unload or reload.
/// </summary>
public sealed class ScopedServiceRegistry(IServiceRegistry inner) : IServiceRegistry, IDisposable
{
    private readonly object _lock = new();
    private readonly List<IDisposable> _owned = [];

    public IDisposable Register<TService>(TService instance) where TService : class
    {
        var handle = inner.Register(instance);
        lock (_lock)
        {
            _owned.Add(handle);
        }
        return handle;
    }

    public TService Get<TService>() where TService : class => inner.Get<TService>();

    public bool TryGet<TService>(out TService? service) where TService : class => inner.TryGet(out service);

    public void Dispose()
    {
        IDisposable[] snapshot;
        lock (_lock)
        {
            snapshot = [.. _owned];
            _owned.Clear();
        }
        foreach (var h in snapshot)
        {
            try { h.Dispose(); } catch { }
        }
    }
}
