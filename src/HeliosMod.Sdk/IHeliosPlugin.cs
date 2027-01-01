using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using HeliosMod.Sdk.Permissions;
using HeliosMod.Sdk.Services;
using HeliosMod.Sdk.Storage;
using Microsoft.Extensions.Logging;

namespace HeliosMod.Sdk;

public interface IHeliosPlugin
{
    PluginManifest Manifest { get; }
    Task LoadAsync(IHeliosPluginContext context, CancellationToken cancellationToken = default);
    Task UnloadAsync(CancellationToken cancellationToken = default);
}

public interface IHeliosPluginContext
{
    PluginManifest Manifest { get; }
    IHeliosServer Server { get; }
    IEventBus Events { get; }
    ICommandService Commands { get; }
    IPermissionService Permissions { get; }
    IPluginDataStore DataStore { get; }
    ISqlDataStore SqlStore { get; }
    ISchedulerService Scheduler { get; }
    ICooldownService Cooldowns { get; }
    IServiceRegistry Services { get; }
    IItemCatalogService Items { get; }
    ILogger Logger { get; }
    IDisposable TrackSubscription(IDisposable subscription);
}

/// <summary>
/// Convenience base class modeled after OpenMod plugins. Automatically tracks event
/// subscriptions and owned command registrations for clean hot-reload teardown.
/// </summary>
public abstract class HeliosPluginBase : IHeliosPlugin
{
    private IHeliosPluginContext? _context;

    public abstract PluginManifest Manifest { get; }

    protected IHeliosPluginContext Context =>
        _context ?? throw new InvalidOperationException($"Plugin '{Manifest.Id}' has not been loaded yet.");

    protected IHeliosServer Server => Context.Server;
    protected IEventBus Events => Context.Events;
    protected ICommandService Commands => Context.Commands;
    protected IPermissionService Permissions => Context.Permissions;
    protected IPluginDataStore DataStore => Context.DataStore;
    protected ISqlDataStore SqlStore => Context.SqlStore;
    protected ISchedulerService Scheduler => Context.Scheduler;
    protected ICooldownService Cooldowns => Context.Cooldowns;
    protected IServiceRegistry Services => Context.Services;
    protected IItemCatalogService Items => Context.Items;
    protected ILogger Logger => Context.Logger;

    public async Task LoadAsync(IHeliosPluginContext context, CancellationToken cancellationToken = default)
    {
        _context = context;
        await OnLoadAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UnloadAsync(CancellationToken cancellationToken = default)
    {
        await OnUnloadAsync(cancellationToken).ConfigureAwait(false);
        _context = null;
    }

    protected virtual Task OnLoadAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    protected virtual Task OnUnloadAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    protected void Subscribe<TEvent>(Func<TEvent, CancellationToken, Task> handler) where TEvent : class
    {
        Context.TrackSubscription(Events.Subscribe(handler));
    }

    protected void RegisterCommand(ICommand command)
    {
        Commands.Register(Manifest.Id, command);
    }
}
