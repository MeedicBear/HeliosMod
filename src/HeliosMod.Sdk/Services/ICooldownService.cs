namespace HeliosMod.Sdk.Services;

/// <summary>
/// Thread-safe cooldown tracker shared across plugins, keyed by (scope, key).
/// </summary>
public interface ICooldownService
{
    /// <summary>
    /// Returns true and records a new cooldown window if not currently on cooldown.
    /// Otherwise returns false with the remaining wait time.
    /// </summary>
    bool TryConsume(string scope, string key, TimeSpan duration, out TimeSpan remaining);
    TimeSpan GetRemaining(string scope, string key);
    void Reset(string scope, string key);
    void ClearScope(string scope);
}
