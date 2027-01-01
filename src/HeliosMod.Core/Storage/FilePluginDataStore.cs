using System.Collections.Concurrent;
using System.Text.Json;
using HeliosMod.Sdk.Storage;

namespace HeliosMod.Core.Storage;

public sealed class FilePluginDataStore : IPluginDataStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly ConcurrentDictionary<string, SemaphoreSlim> _keyLocks = new(StringComparer.OrdinalIgnoreCase);

    public FilePluginDataStore(string dataDirectory)
    {
        DataDirectory = dataDirectory;
        Directory.CreateDirectory(dataDirectory);
    }

    public string DataDirectory { get; }

    public async Task<T> LoadAsync<T>(string key, T defaultValue, CancellationToken cancellationToken = default)
    {
        var path = GetSafePath(key);
        var gate = _keyLocks.GetOrAdd(path, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!File.Exists(path))
            {
                return defaultValue;
            }
            var json = await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false);
            return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? defaultValue;
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task SaveAsync<T>(string key, T value, CancellationToken cancellationToken = default)
    {
        var path = GetSafePath(key);
        var gate = _keyLocks.GetOrAdd(path, _ => new SemaphoreSlim(1, 1));
        var json = JsonSerializer.Serialize(value, JsonOptions);
        await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        var temp = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            await File.WriteAllTextAsync(temp, json, cancellationToken).ConfigureAwait(false);
            File.Move(temp, path, overwrite: true);
        }
        catch
        {
            try { if (File.Exists(temp)) File.Delete(temp); } catch { }
            throw;
        }
        finally
        {
            gate.Release();
        }
    }

    private string GetSafePath(string key)
    {
        var sanitized = string.Concat(key.Select(c => char.IsLetterOrDigit(c) || c is '-' or '_' ? c : '_'));
        return Path.Combine(DataDirectory, $"{sanitized}.json");
    }
}
