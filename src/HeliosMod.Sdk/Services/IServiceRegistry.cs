namespace HeliosMod.Sdk.Services;

/// <summary>
/// Shared inter-plugin service registry. Registrations made through a plugin's context
/// are automatically removed when that plugin is unloaded or reloaded.
/// </summary>
public interface IServiceRegistry
{
    IDisposable Register<TService>(TService instance) where TService : class;
    TService Get<TService>() where TService : class;
    bool TryGet<TService>(out TService? service) where TService : class;
}
