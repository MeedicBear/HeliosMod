namespace HeliosMod.Sdk.Services;

public sealed record ItemCatalogEntry(
    string RowId,
    string DisplayName,
    int MaxStack,
    int WeightGrams,
    string Description);

/// <summary>
/// Read-only index of Icarus D_ItemsStatic / D_Itemable items extracted from data.pak.
/// </summary>
public interface IItemCatalogService
{
    int Count { get; }
    bool IsLoaded { get; }
    ItemCatalogEntry? FindExact(string rowIdOrName);
    IReadOnlyList<ItemCatalogEntry> Search(string query, int limit = 15);
    ItemCatalogEntry? ResolveBest(string query, out IReadOnlyList<ItemCatalogEntry> ambiguousMatches);
}
