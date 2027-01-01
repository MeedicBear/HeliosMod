namespace HeliosMod.Sdk;

public sealed record PluginManifest(
    string Id,
    string Name,
    string Version,
    string Author,
    string Description,
    string EntryAssembly,
    IReadOnlyList<string>? Dependencies = null);
