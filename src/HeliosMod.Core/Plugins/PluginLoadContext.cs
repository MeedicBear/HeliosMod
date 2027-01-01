using System.Reflection;
using System.Runtime.Loader;

namespace HeliosMod.Core.Plugins;

/// <summary>
/// Collectible AssemblyLoadContext for plugin isolation and hot-reload.
/// Shared contract assemblies MUST return null so they resolve from AssemblyLoadContext.Default.
/// </summary>
public sealed class PluginLoadContext(string pluginAssemblyPath) : AssemblyLoadContext(isCollectible: true)
{
    private static readonly HashSet<string> SharedAssemblies = new(StringComparer.OrdinalIgnoreCase)
    {
        "HeliosMod.Sdk",
        "HeliosMod.Protocol",
        "Microsoft.Data.Sqlite",
        "SQLitePCLRaw.core",
        "SQLitePCLRaw.batteries_v2",
        "Microsoft.Extensions.Logging.Abstractions",
        "Microsoft.Extensions.DependencyInjection.Abstractions",
        "Microsoft.Extensions.Options"
    };

    private readonly AssemblyDependencyResolver _resolver = new(pluginAssemblyPath);

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        if (assemblyName.Name is not null &&
            (SharedAssemblies.Contains(assemblyName.Name) ||
             assemblyName.Name.StartsWith("Microsoft.Extensions.", StringComparison.OrdinalIgnoreCase)))
        {
            return null;
        }

        var path = _resolver.ResolveAssemblyToPath(assemblyName);
        return path is not null ? LoadFromAssemblyPath(path) : null;
    }
}
