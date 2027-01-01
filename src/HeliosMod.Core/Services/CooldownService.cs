using System.Collections.Concurrent;
using HeliosMod.Sdk.Services;

namespace HeliosMod.Core.Services;

public sealed class CooldownService : ICooldownService
{
    private readonly ConcurrentDictionary<(string Scope, string Key), DateTimeOffset> _expiries = new(new TupleComparer());
    private long _operationCount;

    public bool TryConsume(string scope, string key, TimeSpan duration, out TimeSpan remaining)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scope);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        if (duration <= TimeSpan.Zero)
        {
            remaining = TimeSpan.Zero;
            return true;
        }

        var now = DateTimeOffset.UtcNow;
        var tuple = (scope, key);
        var nextExpiry = now.Add(duration);

        // Opportunistic stale-entry eviction every 256 calls to bound memory.
        if ((Interlocked.Increment(ref _operationCount) & 0xFF) == 0)
        {
            PruneExpired(now);
        }

        while (true)
        {
            if (_expiries.TryGetValue(tuple, out var existing))
            {
                if (existing > now)
                {
                    remaining = existing - now;
                    return false;
                }
                if (_expiries.TryUpdate(tuple, nextExpiry, existing))
                {
                    remaining = TimeSpan.Zero;
                    return true;
                }
            }
            else if (_expiries.TryAdd(tuple, nextExpiry))
            {
                remaining = TimeSpan.Zero;
                return true;
            }
        }
    }

    public TimeSpan GetRemaining(string scope, string key)
    {
        var now = DateTimeOffset.UtcNow;
        if (_expiries.TryGetValue((scope, key), out var expiry) && expiry > now)
        {
            return expiry - now;
        }
        return TimeSpan.Zero;
    }

    public void Reset(string scope, string key)
    {
        _expiries.TryRemove((scope, key), out _);
    }

    public void ClearScope(string scope)
    {
        foreach (var k in _expiries.Keys)
        {
            if (string.Equals(k.Scope, scope, StringComparison.OrdinalIgnoreCase))
            {
                _expiries.TryRemove(k, out _);
            }
        }
    }

    private void PruneExpired(DateTimeOffset now)
    {
        foreach (var kv in _expiries)
        {
            if (kv.Value <= now)
            {
                _expiries.TryRemove(kv.Key, out _);
            }
        }
    }

    private sealed class TupleComparer : IEqualityComparer<(string Scope, string Key)>
    {
        public bool Equals((string Scope, string Key) x, (string Scope, string Key) y) =>
            StringComparer.OrdinalIgnoreCase.Equals(x.Scope, y.Scope) &&
            StringComparer.OrdinalIgnoreCase.Equals(x.Key, y.Key);

        public int GetHashCode((string Scope, string Key) obj) =>
            HashCode.Combine(
                StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Scope),
                StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Key));
    }
}
