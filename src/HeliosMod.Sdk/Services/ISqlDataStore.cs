namespace HeliosMod.Sdk.Services;

/// <summary>
/// Lightweight per-plugin SQLite storage helper (lazy-creates data.db in the plugin's config folder).
/// </summary>
public interface ISqlDataStore
{
    string DatabasePath { get; }
    Task ExecuteAsync(string sql, IReadOnlyDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default);
    Task<T?> ExecuteScalarAsync<T>(string sql, IReadOnlyDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dictionary<string, object?>>> QueryAsync(string sql, IReadOnlyDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default);
}
