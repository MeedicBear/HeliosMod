namespace HeliosMod.Sdk.Storage;

public interface IPluginDataStore
{
    string DataDirectory { get; }
    Task<T> LoadAsync<T>(string key, T defaultValue, CancellationToken cancellationToken = default);
    Task SaveAsync<T>(string key, T value, CancellationToken cancellationToken = default);
}
