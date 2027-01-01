using System.Collections.Concurrent;
using System.Text.Json;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Services;
using HeliosMod.Core.Storage;
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using HeliosMod.Sdk.Permissions;
using HeliosMod.Sdk.Services;
using HeliosMod.Sdk.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HeliosMod.Core.Plugins;

public sealed record LoadedPluginInfo(PluginManifest Manifest, string DirectoryPath, DateTimeOffset LoadedAtUtc);

public sealed class PluginManager : IDisposable
{
    private sealed class PluginInstance(
        PluginManifest manifest,
        string directory,
        string shadowDirectory,
        PluginLoadContext loadContext,
        IHeliosPlugin instance,
        PluginContextImpl context)
    {
        public PluginManifest Manifest { get; } = manifest;
        public string Directory { get; } = directory;
        public string ShadowDirectory { get; } = shadowDirectory;
        public PluginLoadContext LoadContext { get; } = loadContext;
        public IHeliosPlugin Instance { get; } = instance;
        public PluginContextImpl Context { get; } = context;
        public DateTimeOffset LoadedAtUtc { get; } = DateTimeOffset.UtcNow;
    }

    private sealed class PluginContextImpl(
        PluginManifest manifest,
        IHeliosServer server,
        IEventBus events,
        ICommandService commands,
        IPermissionService permissions,
        IPluginDataStore dataStore,
        SqlitePluginDataStore sqlStore,
        ScopedSchedulerService scheduler,
        ICooldownService cooldowns,
        ScopedServiceRegistry services,
        IItemCatalogService items,
        ILogger logger) : IHeliosPluginContext
    {
        private readonly List<IDisposable> _subscriptions = [];

        public PluginManifest Manifest { get; } = manifest;
        public IHeliosServer Server { get; } = server;
        public IEventBus Events { get; } = events;
        public ICommandService Commands { get; } = commands;
        public IPermissionService Permissions { get; } = permissions;
        public IPluginDataStore DataStore { get; } = dataStore;
        public ISqlDataStore SqlStore { get; } = sqlStore;
        public ISchedulerService Scheduler { get; } = scheduler;
        public ICooldownService Cooldowns { get; } = cooldowns;
        public IServiceRegistry Services { get; } = services;
        public IItemCatalogService Items { get; } = items;
        public ILogger Logger { get; } = logger;

        public IDisposable TrackSubscription(IDisposable subscription)
        {
            lock (_subscriptions)
            {
                _subscriptions.Add(subscription);
            }
            return subscription;
        }

        public void DisposeOwnedResources()
        {
            lock (_subscriptions)
            {
                foreach (var sub in _subscriptions)
                {
                    try { sub.Dispose(); } catch { }
                }
                _subscriptions.Clear();
            }
            scheduler.Dispose();
            services.Dispose();
            sqlStore.Dispose();
        }
    }

    private static readonly JsonSerializerOptions ManifestJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly string ShadowBaseRoot = Path.Combine(Path.GetTempPath(), "HeliosMod", "shadow");
    private readonly string _instanceShadowRoot = Path.Combine(ShadowBaseRoot, $"{Environment.ProcessId}-{Guid.NewGuid():N}");

    private readonly DaemonConfig _config;
    private readonly IHeliosServer _server;
    private readonly IEventBus _events;
    private readonly ICommandService _commands;
    private readonly IPermissionService _permissions;
    private readonly ICooldownService _cooldowns;
    private readonly IServiceRegistry _services;
    private readonly IItemCatalogService _items;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<PluginManager> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly object _snapshotLock = new();
    private readonly Dictionary<string, PluginInstance> _loaded = new(StringComparer.OrdinalIgnoreCase);

    private FileSystemWatcher? _pluginWatcher;
    private FileSystemWatcher? _configWatcher;
    private readonly ConcurrentDictionary<string, CancellationTokenSource> _reloadDebounce = new(StringComparer.OrdinalIgnoreCase);

    public PluginManager(
        IOptions<DaemonConfig> config,
        IHeliosServer server,
        IEventBus events,
        ICommandService commands,
        IPermissionService permissions,
        ILoggerFactory loggerFactory,
        ICooldownService? cooldowns = null,
        IServiceRegistry? services = null,
        IItemCatalogService? items = null)
    {
        _config = config.Value;
        _server = server;
        _events = events;
        _commands = commands;
        _permissions = permissions;
        _loggerFactory = loggerFactory;
        _logger = loggerFactory.CreateLogger<PluginManager>();
        _cooldowns = cooldowns ?? new CooldownService();
        _services = services ?? new ServiceRegistry();
        _items = items ?? new EmptyItemCatalogService();
    }

    public IReadOnlyList<LoadedPluginInfo> GetLoadedPlugins()
    {
        lock (_snapshotLock)
        {
            return _loaded.Values.Select(p => new LoadedPluginInfo(p.Manifest, p.Directory, p.LoadedAtUtc)).ToList();
        }
    }

    public void StartFileWatcher()
    {
        if (!_config.WatchPluginsForChanges) return;

        if (_pluginWatcher is null && Directory.Exists(_config.PluginsDirectory))
        {
            _pluginWatcher = new FileSystemWatcher(Path.GetFullPath(_config.PluginsDirectory), "*.dll")
            {
                IncludeSubdirectories = true,
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.Size,
                EnableRaisingEvents = true
            };
            _pluginWatcher.Changed += OnPluginFileChanged;
            _pluginWatcher.Created += OnPluginFileChanged;
            _pluginWatcher.Renamed += OnPluginFileChanged;
        }

        if (_configWatcher is null && Directory.Exists(_config.DataDirectory))
        {
            _configWatcher = new FileSystemWatcher(Path.GetFullPath(_config.DataDirectory), "*.json")
            {
                IncludeSubdirectories = true,
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName,
                EnableRaisingEvents = true
            };
            _configWatcher.Changed += OnConfigFileChanged;
            _configWatcher.Created += OnConfigFileChanged;
        }

        _logger.LogInformation("Plugin/config FileSystemWatcher enabled (1500ms debounce).");
    }

    public void StopFileWatcher()
    {
        _pluginWatcher?.Dispose();
        _pluginWatcher = null;
        _configWatcher?.Dispose();
        _configWatcher = null;
        foreach (var kv in _reloadDebounce)
        {
            if (_reloadDebounce.TryRemove(kv.Key, out var cts))
            {
                try { cts.Cancel(); cts.Dispose(); } catch { }
            }
        }
    }

    public async Task LoadAllAsync(CancellationToken cancellationToken = default)
    {
        CleanupStaleShadowDirectories();

        if (!Directory.Exists(_config.PluginsDirectory))
        {
            Directory.CreateDirectory(_config.PluginsDirectory);
            _logger.LogInformation("Created empty plugins directory at {Path}.", Path.GetFullPath(_config.PluginsDirectory));
            return;
        }

        var discovered = new List<(PluginManifest Manifest, string Dir)>();
        foreach (var manifestPath in Directory.EnumerateFiles(_config.PluginsDirectory, "plugin.json", SearchOption.AllDirectories))
        {
            try
            {
                var json = await File.ReadAllTextAsync(manifestPath, cancellationToken).ConfigureAwait(false);
                var manifest = JsonSerializer.Deserialize<PluginManifest>(json, ManifestJsonOptions);
                if (manifest is null || string.IsNullOrWhiteSpace(manifest.Id) || string.IsNullOrWhiteSpace(manifest.EntryAssembly))
                {
                    _logger.LogWarning("Skipping invalid plugin manifest: {Path}", manifestPath);
                    continue;
                }
                discovered.Add((manifest, Path.GetDirectoryName(manifestPath)!));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to read plugin manifest at {Path}; skipping.", manifestPath);
            }
        }

        var ordered = TopologicalSort(discovered, _logger);
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            foreach (var (manifest, dir) in ordered)
            {
                try
                {
                    await LoadFromDirectoryLockedAsync(dir, manifest, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load plugin '{PluginId}' from {Dir}; continuing.", manifest.Id, dir);
                }
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<LoadedPluginInfo> LoadFromDirectoryAsync(string directory, PluginManifest? manifest = null, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await LoadFromDirectoryLockedAsync(directory, manifest, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<LoadedPluginInfo> LoadFromDirectoryLockedAsync(string directory, PluginManifest? manifest, CancellationToken cancellationToken)
    {
        if (manifest is null)
        {
            var manifestPath = Path.Combine(directory, "plugin.json");
            var json = await File.ReadAllTextAsync(manifestPath, cancellationToken).ConfigureAwait(false);
            manifest = JsonSerializer.Deserialize<PluginManifest>(json, ManifestJsonOptions)
                       ?? throw new InvalidOperationException($"Invalid plugin.json at {manifestPath}");
        }

        if (_loaded.ContainsKey(manifest.Id))
        {
            await UnloadPluginLockedAsync(manifest.Id, cancellationToken).ConfigureAwait(false);
        }

        var sourceAssemblyPath = Path.GetFullPath(Path.Combine(directory, manifest.EntryAssembly));
        if (!File.Exists(sourceAssemblyPath))
        {
            throw new FileNotFoundException($"Plugin entry assembly not found: {sourceAssemblyPath}", sourceAssemblyPath);
        }

        // Shadow-copy plugin assemblies to temp so Windows never locks files in helios/plugins/.
        var shadowDir = CreateShadowCopy(directory, manifest.Id, _instanceShadowRoot);
        var assemblyPath = Path.Combine(shadowDir, manifest.EntryAssembly);

        var loadContext = new PluginLoadContext(assemblyPath);
        PluginContextImpl? ctx = null;
        try
        {
            var assembly = loadContext.LoadFromAssemblyPath(assemblyPath);

            var pluginType = assembly.GetTypes()
                .FirstOrDefault(t => typeof(IHeliosPlugin).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface)
                ?? throw new InvalidOperationException($"No IHeliosPlugin implementation found in '{sourceAssemblyPath}'.");

            var instance = (IHeliosPlugin)(Activator.CreateInstance(pluginType)
                           ?? throw new InvalidOperationException($"Failed to instantiate plugin type '{pluginType.FullName}'."));

            var dataStore = new FilePluginDataStore(Path.Combine(_config.DataDirectory, manifest.Id));
            var sqlStore = new SqlitePluginDataStore(_config.DataDirectory, manifest.Id);
            var pluginLogger = _loggerFactory.CreateLogger($"Plugin.{manifest.Id}");
            var scheduler = new ScopedSchedulerService(pluginLogger, manifest.Id);
            var scopedServices = new ScopedServiceRegistry(_services);

            ctx = new PluginContextImpl(
                manifest,
                _server,
                _events,
                _commands,
                _permissions,
                dataStore,
                sqlStore,
                scheduler,
                _cooldowns,
                scopedServices,
                _items,
                pluginLogger);

            await instance.LoadAsync(ctx, cancellationToken).ConfigureAwait(false);

            var entry = new PluginInstance(manifest, directory, shadowDir, loadContext, instance, ctx);
            lock (_snapshotLock)
            {
                _loaded[manifest.Id] = entry;
            }
            _logger.LogInformation("Loaded plugin {Name} v{Version} ({Id}).", manifest.Name, manifest.Version, manifest.Id);
            return new LoadedPluginInfo(manifest, directory, entry.LoadedAtUtc);
        }
        catch
        {
            ctx?.DisposeOwnedResources();
            _commands.UnregisterByOwner(manifest.Id);
            loadContext.Unload();
            TryDeleteDirectory(shadowDir);
            throw;
        }
    }

    public async Task<bool> UnloadPluginAsync(string pluginId, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await UnloadPluginLockedAsync(pluginId, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<bool> UnloadPluginLockedAsync(string pluginId, CancellationToken cancellationToken)
    {
        PluginInstance? entry;
        lock (_snapshotLock)
        {
            if (!_loaded.Remove(pluginId, out entry))
            {
                return false;
            }
        }

        try
        {
            await entry.Instance.UnloadAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during UnloadAsync for plugin '{PluginId}'.", pluginId);
        }

        entry.Context.DisposeOwnedResources();
        _commands.UnregisterByOwner(pluginId);
        entry.LoadContext.Unload();
        TryCleanupShadowLater(entry.ShadowDirectory);
        _logger.LogInformation("Unloaded plugin {Id}.", pluginId);
        return true;
    }

    public async Task<LoadedPluginInfo?> ReloadPluginAsync(string pluginId, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            PluginInstance? entry;
            lock (_snapshotLock)
            {
                if (!_loaded.TryGetValue(pluginId, out entry))
                {
                    return null;
                }
            }
            var dir = entry.Directory;
            await UnloadPluginLockedAsync(pluginId, cancellationToken).ConfigureAwait(false);
            return await LoadFromDirectoryLockedAsync(dir, manifest: null, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task UnloadAllAsync(CancellationToken cancellationToken = default)
    {
        StopFileWatcher();
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            List<string> ids;
            lock (_snapshotLock)
            {
                ids = _loaded.Keys.ToList();
            }
            foreach (var id in ids)
            {
                await UnloadPluginLockedAsync(id, cancellationToken).ConfigureAwait(false);
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    public void Dispose()
    {
        StopFileWatcher();
        _gate.Dispose();
    }

    private void OnPluginFileChanged(object sender, FileSystemEventArgs e)
    {
        var full = Path.GetFullPath(e.FullPath);
        string? matchedId = null;
        lock (_snapshotLock)
        {
            foreach (var (id, inst) in _loaded)
            {
                var pDir = Path.GetFullPath(inst.Directory);
                if (full.StartsWith(pDir, StringComparison.OrdinalIgnoreCase))
                {
                    matchedId = id;
                    break;
                }
            }
        }
        if (matchedId is not null)
        {
            ScheduleDebouncedReload(matchedId);
        }
    }

    private void OnConfigFileChanged(object sender, FileSystemEventArgs e)
    {
        var dataRoot = Path.GetFullPath(_config.DataDirectory);
        var rel = Path.GetRelativePath(dataRoot, Path.GetFullPath(e.FullPath));
        var firstSep = rel.IndexOfAny([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar]);
        if (firstSep <= 0) return;
        var candidateId = rel[..firstSep];
        lock (_snapshotLock)
        {
            if (!_loaded.ContainsKey(candidateId)) return;
        }
        ScheduleDebouncedReload(candidateId);
    }

    private void ScheduleDebouncedReload(string pluginId)
    {
        var cts = new CancellationTokenSource();
        var prev = _reloadDebounce.AddOrUpdate(pluginId, cts, (_, old) =>
        {
            try { old.Cancel(); } catch (ObjectDisposedException) { }
            return cts;
        });
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(1500, cts.Token).ConfigureAwait(false);
                _logger.LogInformation("Auto-reloading plugin '{PluginId}' after file change.", pluginId);
                await ReloadPluginAsync(pluginId, cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Auto-reload failed for plugin '{PluginId}'.", pluginId);
            }
            finally
            {
                _reloadDebounce.TryRemove(new KeyValuePair<string, CancellationTokenSource>(pluginId, cts));
                cts.Dispose();
            }
        });
    }

    private static string CreateShadowCopy(string sourceDirectory, string pluginId, string instanceShadowRoot)
    {
        var safeId = new string(pluginId.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray());
        var shadowDir = Path.Combine(instanceShadowRoot, safeId, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(shadowDir);

        var sourceRoot = Path.GetFullPath(sourceDirectory);
        foreach (var file in Directory.EnumerateFiles(sourceRoot, "*", SearchOption.AllDirectories))
        {
            var ext = Path.GetExtension(file);
            if (!ext.Equals(".dll", StringComparison.OrdinalIgnoreCase) &&
                !ext.Equals(".pdb", StringComparison.OrdinalIgnoreCase) &&
                !ext.Equals(".json", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            var rel = Path.GetRelativePath(sourceRoot, file);
            var dst = Path.Combine(shadowDir, rel);
            var dstParent = Path.GetDirectoryName(dst);
            if (!string.IsNullOrEmpty(dstParent)) Directory.CreateDirectory(dstParent);
            File.Copy(file, dst, overwrite: true);
        }
        return shadowDir;
    }

    private static void CleanupStaleShadowDirectories()
    {
        if (!Directory.Exists(ShadowBaseRoot)) return;
        foreach (var dir in Directory.EnumerateDirectories(ShadowBaseRoot))
        {
            var name = Path.GetFileName(dir);
            var dash = name.IndexOf('-');
            if (dash > 0 && int.TryParse(name[..dash], out var pid))
            {
                // Skip directories owned by currently running processes (prevents races in parallel tests/multi-server hosts).
                try
                {
                    using var proc = System.Diagnostics.Process.GetProcessById(pid);
                    if (!proc.HasExited) continue;
                }
                catch (ArgumentException)
                {
                    // Process no longer exists — safe to clean up.
                }
                catch
                {
                    continue;
                }
            }
            TryDeleteDirectory(dir);
        }
    }

    private static void TryCleanupShadowLater(string shadowDir)
    {
        _ = Task.Run(async () =>
        {
            await Task.Delay(500).ConfigureAwait(false);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            TryDeleteDirectory(shadowDir);
        });
    }

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
        catch
        {
            // Best-effort cleanup of unlocked temp shadow folders.
        }
    }

    private static List<(PluginManifest Manifest, string Dir)> TopologicalSort(
        List<(PluginManifest Manifest, string Dir)> items,
        ILogger logger)
    {
        var byId = new Dictionary<string, (PluginManifest Manifest, string Dir)>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in items)
        {
            if (!byId.TryAdd(item.Manifest.Id, item))
            {
                logger.LogWarning("Duplicate plugin id '{Id}' found at {Dir}; keeping first discovered copy.", item.Manifest.Id, item.Dir);
            }
        }

        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<(PluginManifest Manifest, string Dir)>(byId.Count);

        void Visit((PluginManifest Manifest, string Dir) item)
        {
            if (!visited.Add(item.Manifest.Id))
            {
                return;
            }
            if (item.Manifest.Dependencies is not null)
            {
                foreach (var depId in item.Manifest.Dependencies)
                {
                    if (byId.TryGetValue(depId, out var dep))
                    {
                        Visit(dep);
                    }
                }
            }
            result.Add(item);
        }

        foreach (var item in byId.Values)
        {
            Visit(item);
        }
        return result;
    }

    private sealed class EmptyItemCatalogService : IItemCatalogService
    {
        public int Count => 0;
        public bool IsLoaded => false;
        public ItemCatalogEntry? FindExact(string rowIdOrName) => null;
        public IReadOnlyList<ItemCatalogEntry> Search(string query, int limit = 15) => [];
        public ItemCatalogEntry? ResolveBest(string query, out IReadOnlyList<ItemCatalogEntry> ambiguousMatches)
        {
            ambiguousMatches = [];
            return null;
        }
    }
}
