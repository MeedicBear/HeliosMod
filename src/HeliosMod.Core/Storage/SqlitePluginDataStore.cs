using HeliosMod.Sdk.Services;
using Microsoft.Data.Sqlite;

namespace HeliosMod.Core.Storage;

/// <summary>
/// Lazy-initialized per-plugin SQLite store using WAL mode and parameterized queries.
/// </summary>
public sealed class SqlitePluginDataStore(string dataDirectory, string pluginId) : ISqlDataStore, IDisposable
{
    private readonly SemaphoreSlim _initGate = new(1, 1);
    private volatile bool _initialized;

    public string DatabasePath { get; } = Path.Combine(dataDirectory, SanitizeSegment(pluginId), "data.db");

    public async Task ExecuteAsync(
        string sql,
        IReadOnlyDictionary<string, object?>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken).ConfigureAwait(false);
        await using var conn = OpenConnection();
        await conn.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = BuildCommand(conn, sql, parameters);
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<T?> ExecuteScalarAsync<T>(
        string sql,
        IReadOnlyDictionary<string, object?>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken).ConfigureAwait(false);
        await using var conn = OpenConnection();
        await conn.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = BuildCommand(conn, sql, parameters);
        var raw = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        if (raw is null or DBNull) return default;
        if (raw is T typed) return typed;
        return (T)Convert.ChangeType(raw, typeof(T), System.Globalization.CultureInfo.InvariantCulture);
    }

    public async Task<IReadOnlyList<Dictionary<string, object?>>> QueryAsync(
        string sql,
        IReadOnlyDictionary<string, object?>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken).ConfigureAwait(false);
        await using var conn = OpenConnection();
        await conn.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = BuildCommand(conn, sql, parameters);
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

        var rows = new List<Dictionary<string, object?>>();
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            var row = new Dictionary<string, object?>(reader.FieldCount, StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            rows.Add(row);
        }
        return rows;
    }

    public void Dispose()
    {
        if (_initialized)
        {
            using var conn = OpenConnection();
            SqliteConnection.ClearPool(conn);
        }
        _initGate.Dispose();
    }

    private async Task EnsureInitializedAsync(CancellationToken ct)
    {
        if (_initialized) return;
        await _initGate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (_initialized) return;
            var dir = Path.GetDirectoryName(DatabasePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            await using var conn = OpenConnection();
            await conn.OpenAsync(ct).ConfigureAwait(false);
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;";
            await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
            _initialized = true;
        }
        finally
        {
            _initGate.Release();
        }
    }

    private SqliteConnection OpenConnection() => new(new SqliteConnectionStringBuilder
    {
        DataSource = DatabasePath,
        Mode = SqliteOpenMode.ReadWriteCreate,
        Cache = SqliteCacheMode.Shared
    }.ToString());

    private static SqliteCommand BuildCommand(SqliteConnection conn, string sql, IReadOnlyDictionary<string, object?>? parameters)
    {
        var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        if (parameters is not null)
        {
            foreach (var (key, value) in parameters)
            {
                var paramName = key.StartsWith('@') || key.StartsWith('$') || key.StartsWith(':') ? key : "@" + key;
                cmd.Parameters.AddWithValue(paramName, value ?? DBNull.Value);
            }
        }
        return cmd;
    }

    private static string SanitizeSegment(string value)
    {
        var chars = value.Trim().Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray();
        return new string(chars);
    }
}
