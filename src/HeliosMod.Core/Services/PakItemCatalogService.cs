using System.IO.Compression;
using System.Text;
using System.Text.Json;
using HeliosMod.Core.Configuration;
using HeliosMod.Sdk.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HeliosMod.Core.Services;

/// <summary>
/// Loads Icarus D_ItemsStatic + D_Itemable directly from data.pak (UE4 pak v11)
/// to power /finditem and fuzzy /give item resolution without external databases.
/// </summary>
public sealed class PakItemCatalogService(
    IOptions<DaemonConfig> config,
    ILogger<PakItemCatalogService> logger) : IItemCatalogService
{
    private sealed record SearchEntry(ItemCatalogEntry Entry, string Haystack);

    private volatile SearchEntry[] _entries = [];
    private volatile Dictionary<string, ItemCatalogEntry> _byRowId = new(StringComparer.OrdinalIgnoreCase);
    private volatile Dictionary<string, ItemCatalogEntry> _byDisplayName = new(StringComparer.OrdinalIgnoreCase);

    public int Count => _entries.Length;
    public bool IsLoaded => _entries.Length > 0;

    public Task LoadAsync(CancellationToken cancellationToken = default)
    {
        return Task.Run(() => LoadInternal(ResolvePakPath()), cancellationToken);
    }

    public Task LoadFromPakAsync(string pakPath, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => LoadInternal(pakPath), cancellationToken);
    }

    /// <summary>Test/helper hook to populate entries without a .pak archive.</summary>
    public void LoadEntries(IEnumerable<ItemCatalogEntry> entries)
    {
        var list = new List<SearchEntry>();
        var byRow = new Dictionary<string, ItemCatalogEntry>(StringComparer.OrdinalIgnoreCase);
        var byName = new Dictionary<string, ItemCatalogEntry>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in entries)
        {
            byRow[e.RowId] = e;
            if (!string.IsNullOrWhiteSpace(e.DisplayName) && !byName.ContainsKey(e.DisplayName))
            {
                byName[e.DisplayName] = e;
            }
            var haystack = $"{e.RowId.Replace('_', ' ')} {e.DisplayName}";
            list.Add(new SearchEntry(e, haystack));
        }
        _byRowId = byRow;
        _byDisplayName = byName;
        _entries = [.. list];
    }

    public ItemCatalogEntry? FindExact(string rowIdOrName)
    {
        if (string.IsNullOrWhiteSpace(rowIdOrName)) return null;
        var key = rowIdOrName.Trim();
        if (_byRowId.TryGetValue(key, out var byId)) return byId;
        if (_byDisplayName.TryGetValue(key, out var byName)) return byName;
        return null;
    }

    public IReadOnlyList<ItemCatalogEntry> Search(string query, int limit = 15)
    {
        if (_entries.Length == 0 || string.IsNullOrWhiteSpace(query)) return [];
        limit = Math.Clamp(limit, 1, 50);

        var q = query.Trim();
        var qNorm = q.Replace('_', ' ');
        var tokens = qNorm.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var scored = new List<(int Score, ItemCatalogEntry Entry)>();
        foreach (var item in _entries)
        {
            var score = ComputeScore(item, q, qNorm, tokens);
            if (score > 0)
            {
                scored.Add((score, item.Entry));
            }
        }

        return scored
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Entry.DisplayName.Length == 0 ? int.MaxValue : x.Entry.DisplayName.Length)
            .ThenBy(x => x.Entry.RowId, StringComparer.OrdinalIgnoreCase)
            .Take(limit)
            .Select(x => x.Entry)
            .ToList();
    }

    public ItemCatalogEntry? ResolveBest(string query, out IReadOnlyList<ItemCatalogEntry> ambiguousMatches)
    {
        ambiguousMatches = [];
        if (_entries.Length == 0 || string.IsNullOrWhiteSpace(query)) return null;

        var key = query.Trim();
        if (_byRowId.TryGetValue(key, out var exactId)) return exactId;
        if (_byDisplayName.TryGetValue(key, out var exactName)) return exactName;

        var candidates = Search(key, limit: 8);
        if (candidates.Count == 0) return null;
        if (candidates.Count == 1) return candidates[0];

        var qNorm = key.Replace('_', ' ');
        var prefixMatches = candidates
            .Where(c => c.RowId.StartsWith(key, StringComparison.OrdinalIgnoreCase) ||
                        (!string.IsNullOrEmpty(c.DisplayName) && c.DisplayName.StartsWith(qNorm, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        if (prefixMatches.Count == 1) return prefixMatches[0];

        ambiguousMatches = candidates.Take(5).ToList();
        return null;
    }

    private static int ComputeScore(SearchEntry item, string q, string qNorm, string[] tokens)
    {
        var e = item.Entry;
        if (string.Equals(e.RowId, q, StringComparison.OrdinalIgnoreCase)) return 1000;
        if (!string.IsNullOrEmpty(e.DisplayName) && string.Equals(e.DisplayName, qNorm, StringComparison.OrdinalIgnoreCase)) return 950;
        if (e.RowId.StartsWith(q, StringComparison.OrdinalIgnoreCase)) return 700;
        if (!string.IsNullOrEmpty(e.DisplayName) && e.DisplayName.StartsWith(qNorm, StringComparison.OrdinalIgnoreCase)) return 650;
        if (e.RowId.Contains(q, StringComparison.OrdinalIgnoreCase)) return 400;
        if (!string.IsNullOrEmpty(e.DisplayName) && e.DisplayName.Contains(qNorm, StringComparison.OrdinalIgnoreCase)) return 350;

        // Multi-word AND match across pre-computed normalized rowId + displayName
        if (tokens.Length > 1 && tokens.All(t => item.Haystack.Contains(t, StringComparison.OrdinalIgnoreCase)))
        {
            return 250;
        }
        return 0;
    }

    private string? ResolvePakPath()
    {
        var configured = config.Value.DataPakPath;
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return File.Exists(configured) ? configured : null;
        }

        // Common layouts relative to daemon working dir (Icarus/Binaries/Win64/helios) or exe dir
        string[] candidates =
        [
            Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "Content", "Data", "data.pak"),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Content", "Data", "data.pak"),
            Path.Combine(AppContext.BaseDirectory, "data.pak")
        ];
        foreach (var path in candidates)
        {
            var full = Path.GetFullPath(path);
            if (File.Exists(full)) return full;
        }
        return null;
    }

    private void LoadInternal(string? pakPath)
    {
        if (string.IsNullOrWhiteSpace(pakPath) || !File.Exists(pakPath))
        {
            logger.LogDebug("Item catalog disabled: data.pak not found.");
            return;
        }

        try
        {
            var itemsBytes = ExtractFileFromPak(pakPath, "Items/D_ItemsStatic.json");
            var itemableBytes = ExtractFileFromPak(pakPath, "Traits/D_Itemable.json");

            using var itemsDoc = JsonDocument.Parse(itemsBytes);
            using var itemableDoc = JsonDocument.Parse(itemableBytes);

            var defaultMaxStack = 1;
            var defaultWeight = 0;
            if (itemableDoc.RootElement.TryGetProperty("Defaults", out var defs))
            {
                if (defs.TryGetProperty("MaxStack", out var dms) && dms.ValueKind == JsonValueKind.Number)
                    defaultMaxStack = dms.GetInt32();
                if (defs.TryGetProperty("Weight", out var dw) && dw.ValueKind == JsonValueKind.Number)
                    defaultWeight = dw.GetInt32();
            }

            var itemableMap = new Dictionary<string, (string Name, string Desc, int Stack, int Weight)>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in itemableDoc.RootElement.GetProperty("Rows").EnumerateArray())
            {
                var name = r.GetProperty("Name").GetString() ?? string.Empty;
                var display = r.TryGetProperty("DisplayName", out var dn) && dn.ValueKind == JsonValueKind.String
                    ? UnwrapNsloctext(dn.GetString() ?? string.Empty) : string.Empty;
                var desc = r.TryGetProperty("Description", out var ds) && ds.ValueKind == JsonValueKind.String
                    ? UnwrapNsloctext(ds.GetString() ?? string.Empty) : string.Empty;
                var stack = r.TryGetProperty("MaxStack", out var ms) && ms.ValueKind == JsonValueKind.Number
                    ? ms.GetInt32() : defaultMaxStack;
                var weight = r.TryGetProperty("Weight", out var w) && w.ValueKind == JsonValueKind.Number
                    ? w.GetInt32() : defaultWeight;
                itemableMap[name] = (display, desc, stack, weight);
            }

            var entries = new List<ItemCatalogEntry>(3400);
            foreach (var r in itemsDoc.RootElement.GetProperty("Rows").EnumerateArray())
            {
                var rowId = r.GetProperty("Name").GetString() ?? string.Empty;
                if (string.IsNullOrEmpty(rowId)) continue;

                string display = string.Empty, desc = string.Empty;
                int stack = defaultMaxStack, weight = defaultWeight;
                if (r.TryGetProperty("Itemable", out var itProp) &&
                    itProp.TryGetProperty("RowName", out var rnProp) &&
                    rnProp.ValueKind == JsonValueKind.String &&
                    itemableMap.TryGetValue(rnProp.GetString() ?? string.Empty, out var meta))
                {
                    display = meta.Name;
                    desc = meta.Desc;
                    stack = meta.Stack;
                    weight = meta.Weight;
                }
                entries.Add(new ItemCatalogEntry(rowId, display, stack, weight, desc));
            }

            LoadEntries(entries);
            logger.LogInformation("Loaded {Count} items from {Pak}.", entries.Count, Path.GetFileName(pakPath));
        }
        catch (Exception ex)
        {
            logger.LogWarning("Failed to load item catalog from {Pak}: {Message}", pakPath, ex.Message);
        }
    }

    private static string ReadFString(BinaryReader br)
    {
        var len = br.ReadInt32();
        if (len == 0) return string.Empty;
        if (len < 0) return Encoding.Unicode.GetString(br.ReadBytes(-len * 2)).TrimEnd('\0');
        return Encoding.UTF8.GetString(br.ReadBytes(len)).TrimEnd('\0');
    }

    private static byte[] ExtractFileFromPak(string pakPath, string targetName)
    {
        using var fs = File.OpenRead(pakPath);
        using var br = new BinaryReader(fs);

        fs.Seek(-204, SeekOrigin.End);
        var magic = br.ReadUInt32();
        if (magic != 0x5A6F12E1)
            throw new InvalidDataException($"Unexpected UE4 pak magic: 0x{magic:X8}");

        var version = br.ReadInt32();
        if (version != 11)
            throw new InvalidDataException($"Unsupported UE4 pak version: {version}");

        var indexOff = br.ReadInt64();
        br.ReadInt64();

        fs.Seek(indexOff, SeekOrigin.Begin);
        ReadFString(br);
        br.ReadInt32();
        br.ReadUInt64();

        if (br.ReadInt32() != 0)
        {
            br.ReadInt64();
            br.ReadInt64();
            br.ReadBytes(20);
        }

        if (br.ReadInt32() == 0)
            throw new InvalidDataException("Pak does not contain a FullDirectoryIndex.");

        var fullDirOff = br.ReadInt64();
        br.ReadInt64();
        br.ReadBytes(20);

        var encodedSize = br.ReadInt32();
        var encoded = br.ReadBytes(encodedSize);

        fs.Seek(fullDirOff, SeekOrigin.Begin);
        var dirCount = br.ReadInt32();
        using var ems = new MemoryStream(encoded);
        using var ebr = new BinaryReader(ems);

        for (var d = 0; d < dirCount; d++)
        {
            var dirName = ReadFString(br);
            var fileCount = br.ReadInt32();
            for (var f = 0; f < fileCount; f++)
            {
                var fileName = ReadFString(br);
                var encodedOffset = br.ReadInt32();
                if (!string.Equals(dirName + fileName, targetName, StringComparison.OrdinalIgnoreCase))
                    continue;

                ems.Seek(encodedOffset, SeekOrigin.Begin);
                var flags = ebr.ReadUInt32();
                if ((flags & 0x3F) == 0x3F) ebr.ReadUInt32();
                var offset = ((flags >> 31) & 1) != 0 ? (long)ebr.ReadUInt32() : ebr.ReadInt64();

                fs.Seek(offset, SeekOrigin.Begin);
                br.ReadInt64();
                br.ReadInt64();
                var entryUncomp = br.ReadInt64();
                var entryComp = br.ReadUInt32();
                br.ReadBytes(20);

                var blocks = new List<(long Start, long End)>();
                if (entryComp != 0)
                {
                    var blockCount = br.ReadInt32();
                    for (var i = 0; i < blockCount; i++)
                        blocks.Add((br.ReadInt64(), br.ReadInt64()));
                }

                br.ReadByte();
                br.ReadUInt32();

                if (entryComp == 0) return br.ReadBytes((int)entryUncomp);

                using var outMs = new MemoryStream((int)entryUncomp);
                foreach (var (s, e) in blocks)
                {
                    fs.Seek(offset + s, SeekOrigin.Begin);
                    using var zms = new MemoryStream(br.ReadBytes((int)(e - s)));
                    using var zs = new ZLibStream(zms, CompressionMode.Decompress);
                    zs.CopyTo(outMs);
                }
                return outMs.ToArray();
            }
        }

        throw new FileNotFoundException($"File '{targetName}' not found inside pak.");
    }

    private static string UnwrapNsloctext(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return string.Empty;
        var trimmed = raw.Trim();
        if (trimmed.StartsWith("NSLOCTEXT(", StringComparison.Ordinal))
        {
            var idx = "NSLOCTEXT(".Length;
            string? third = null;
            for (var arg = 0; arg < 3 && idx < trimmed.Length; arg++)
            {
                while (idx < trimmed.Length && char.IsWhiteSpace(trimmed[idx])) idx++;
                if (idx >= trimmed.Length || trimmed[idx] != '"') break;
                idx++;
                var sb = new StringBuilder();
                while (idx < trimmed.Length)
                {
                    var c = trimmed[idx++];
                    if (c == '\\' && idx < trimmed.Length)
                    {
                        var next = trimmed[idx++];
                        sb.Append(next switch { 'n' or 'r' or 't' => ' ', _ => next });
                    }
                    else if (c == '"')
                    {
                        break;
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
                if (arg == 2) third = sb.ToString();
                while (idx < trimmed.Length && trimmed[idx] != ',') idx++;
                if (idx < trimmed.Length && trimmed[idx] == ',') idx++;
            }
            if (third is not null) trimmed = third;
        }
        return CollapseWhitespace(trimmed);
    }

    private static string CollapseWhitespace(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        var sb = new StringBuilder(input.Length);
        var prevSpace = true;
        foreach (var c in input)
        {
            if (char.IsWhiteSpace(c))
            {
                if (!prevSpace)
                {
                    sb.Append(' ');
                    prevSpace = true;
                }
            }
            else
            {
                sb.Append(c);
                prevSpace = false;
            }
        }
        if (sb.Length > 0 && sb[^1] == ' ') sb.Length--;
        return sb.ToString();
    }
}
