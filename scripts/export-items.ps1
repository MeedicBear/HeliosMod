param(
    [string]$PakPath = "",
    [string]$ManifestPath = "",
    [string]$OutPath = ""
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($PakPath)) {
    $PakPath = Join-Path $repoRoot "recon\icarus-server\Icarus\Content\Data\data.pak"
}
if ([string]::IsNullOrWhiteSpace($ManifestPath)) {
    $ManifestPath = Join-Path $repoRoot "recon\icarus-server\steamapps\appmanifest_2089300.acf"
}
if ([string]::IsNullOrWhiteSpace($OutPath)) {
    $OutPath = Join-Path $repoRoot "docs\items.md"
}

if (-not (Test-Path -LiteralPath $PakPath)) {
    throw "data.pak not found at: $PakPath"
}

$buildId = "unknown"
if (Test-Path -LiteralPath $ManifestPath) {
    $manifestText = Get-Content -LiteralPath $ManifestPath -Raw
    if ($manifestText -match '"buildid"\s+"(\d+)"') {
        $buildId = $Matches[1]
    }
}

$csharp = @'
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

public static class IcarusItemExporter
{
    private static readonly string[] CategoryOrder = new[]
    {
        "Weapons",
        "Ammunition & Projectiles",
        "Armor & Suits",
        "Tools & Utility Gear",
        "Attachments & Modules",
        "Consumables, Food & Medicine",
        "Resources & Materials",
        "Building Pieces & Trim",
        "Crafting Benches & Stations",
        "Deployables & Defenses",
        "Decorations, Trophies & Vestiges",
        "Mounts, Creatures & Fish",
        "Quest & Mission Items",
        "Workshop / Orbital Meta Items",
        "Other Inventory Items",
        "Internal / Non-Inventory Entities"
    };

    private sealed class ItemableEntry
    {
        public string DisplayName = "";
        public string Description = "";
        public int MaxStack = 1;
        public int Weight = 0;
    }

    private sealed class ItemRecord
    {
        public string RowId = "";
        public string DisplayName = "";
        public string Description = "";
        public int MaxStack = 1;
        public int Weight = 0;
        public string Category = "";
        public bool HasItemable = false;
    }

    private static string ReadFString(BinaryReader br)
    {
        int len = br.ReadInt32();
        if (len == 0) return "";
        if (len < 0)
        {
            byte[] b = br.ReadBytes((-len) * 2);
            return Encoding.Unicode.GetString(b).TrimEnd('\0');
        }
        return Encoding.UTF8.GetString(br.ReadBytes(len)).TrimEnd('\0');
    }

    private static byte[] ExtractFileFromPak(string pakPath, string targetName)
    {
        using var fs = File.OpenRead(pakPath);
        using var br = new BinaryReader(fs);

        // UE4 Pak v11 footer is located at EOF - 204
        fs.Seek(-204, SeekOrigin.End);
        uint magic = br.ReadUInt32();
        if (magic != 0x5A6F12E1)
            throw new InvalidDataException($"Unexpected UE4 pak magic: 0x{magic:X8}");

        int version = br.ReadInt32();
        if (version != 11)
            throw new InvalidDataException($"Unsupported UE4 pak version: {version} (expected 11)");

        long indexOff = br.ReadInt64();
        br.ReadInt64(); // indexSize

        fs.Seek(indexOff, SeekOrigin.Begin);
        ReadFString(br); // mountPoint
        br.ReadInt32();  // numEntries
        br.ReadUInt64(); // pathHashSeed

        if (br.ReadInt32() != 0) // hasPathHashIndex
        {
            br.ReadInt64();
            br.ReadInt64();
            br.ReadBytes(20);
        }

        long fullDirOff = 0;
        if (br.ReadInt32() != 0) // hasFullDirectoryIndex
        {
            fullDirOff = br.ReadInt64();
            br.ReadInt64();
            br.ReadBytes(20);
        }
        else
        {
            throw new InvalidDataException("Pak does not contain a FullDirectoryIndex.");
        }

        int encodedSize = br.ReadInt32();
        byte[] encoded = br.ReadBytes(encodedSize);

        fs.Seek(fullDirOff, SeekOrigin.Begin);
        int dirCount = br.ReadInt32();
        using var ems = new MemoryStream(encoded);
        using var ebr = new BinaryReader(ems);

        for (int d = 0; d < dirCount; d++)
        {
            string dirName = ReadFString(br);
            int fileCount = br.ReadInt32();
            for (int f = 0; f < fileCount; f++)
            {
                string fileName = ReadFString(br);
                int encodedOffset = br.ReadInt32();
                if (!string.Equals(dirName + fileName, targetName, StringComparison.OrdinalIgnoreCase))
                    continue;

                ems.Seek(encodedOffset, SeekOrigin.Begin);
                uint flags = ebr.ReadUInt32();
                if ((flags & 0x3F) == 0x3F)
                    ebr.ReadUInt32();

                bool isOffset32 = ((flags >> 31) & 1) != 0;
                long offset = isOffset32 ? ebr.ReadUInt32() : ebr.ReadInt64();

                fs.Seek(offset, SeekOrigin.Begin);
                br.ReadInt64(); // pos
                br.ReadInt64(); // size
                long entryUncomp = br.ReadInt64();
                uint entryComp = br.ReadUInt32();
                br.ReadBytes(20); // sha1

                var blocks = new List<(long start, long end)>();
                if (entryComp != 0)
                {
                    int blockCount = br.ReadInt32();
                    for (int i = 0; i < blockCount; i++)
                        blocks.Add((br.ReadInt64(), br.ReadInt64()));
                }

                br.ReadByte();   // flags
                br.ReadUInt32(); // compressionBlockSize

                if (entryComp == 0)
                    return br.ReadBytes((int)entryUncomp);

                using var outMs = new MemoryStream((int)entryUncomp);
                foreach (var (s, e) in blocks)
                {
                    fs.Seek(offset + s, SeekOrigin.Begin);
                    byte[] comp = br.ReadBytes((int)(e - s));
                    using var zms = new MemoryStream(comp);
                    using var zs = new ZLibStream(zms, CompressionMode.Decompress);
                    zs.CopyTo(outMs);
                }
                return outMs.ToArray();
            }
        }

        throw new FileNotFoundException($"File '{targetName}' not found inside pak.");
    }

    private static string UnescapeQuotedString(string s)
    {
        var sb = new StringBuilder(s.Length);
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == '\\' && i + 1 < s.Length)
            {
                char next = s[++i];
                switch (next)
                {
                    case '"': sb.Append('"'); break;
                    case '\'': sb.Append('\''); break;
                    case '\\': sb.Append('\\'); break;
                    case 'n': sb.Append(' '); break;
                    case 'r': sb.Append(' '); break;
                    case 't': sb.Append(' '); break;
                    default: sb.Append(next); break;
                }
            }
            else
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    private static string UnwrapNsloctext(string raw)
    {
        if (string.IsNullOrEmpty(raw))
            return "";

        string trimmed = raw.Trim();
        if (trimmed.StartsWith("NSLOCTEXT(", StringComparison.Ordinal))
        {
            // Extract 3 quoted arguments respecting backslash escapes
            var args = new List<string>(3);
            int idx = "NSLOCTEXT(".Length;
            while (idx < trimmed.Length && args.Count < 3)
            {
                while (idx < trimmed.Length && char.IsWhiteSpace(trimmed[idx])) idx++;
                if (idx >= trimmed.Length || trimmed[idx] != '"') break;
                idx++; // skip opening quote
                var argSb = new StringBuilder();
                while (idx < trimmed.Length)
                {
                    char c = trimmed[idx++];
                    if (c == '\\' && idx < trimmed.Length)
                    {
                        argSb.Append('\\').Append(trimmed[idx++]);
                    }
                    else if (c == '"')
                    {
                        break;
                    }
                    else
                    {
                        argSb.Append(c);
                    }
                }
                args.Add(argSb.ToString());
                while (idx < trimmed.Length && trimmed[idx] != ',') idx++;
                if (idx < trimmed.Length && trimmed[idx] == ',') idx++;
            }

            if (args.Count == 3)
                trimmed = UnescapeQuotedString(args[2]);
        }
        else if (trimmed.StartsWith("INVTEXT(", StringComparison.Ordinal))
        {
            int firstQuote = trimmed.IndexOf('"');
            int lastQuote = trimmed.LastIndexOf('"');
            if (firstQuote >= 0 && lastQuote > firstQuote)
                trimmed = UnescapeQuotedString(trimmed.Substring(firstQuote + 1, lastQuote - firstQuote - 1));
        }

        // Sanitize for Markdown table cell
        trimmed = trimmed.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
        trimmed = Regex.Replace(trimmed, @"\s{2,}", " ").Trim();
        trimmed = trimmed.Replace("|", "\\|");
        return trimmed;
    }

    private static string FormatWeight(int grams)
    {
        if (grams <= 0) return "—";
        double kg = grams / 1000.0;
        return kg.ToString("0.##", CultureInfo.InvariantCulture) + " kg";
    }

    private static string ToGithubAnchor(string heading)
    {
        string lower = heading.ToLowerInvariant();
        string cleaned = Regex.Replace(lower, @"[^a-z0-9 \-]", "");
        return Regex.Replace(cleaned, @"\s", "-");
    }

    private static bool HasAnyTag(List<string> tags, params string[] exactOrPrefixes)
    {
        foreach (var tag in tags)
        {
            foreach (var p in exactOrPrefixes)
            {
                if (p.EndsWith(".", StringComparison.Ordinal))
                {
                    if (tag.StartsWith(p, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
                else
                {
                    if (string.Equals(tag, p, StringComparison.OrdinalIgnoreCase) ||
                        tag.StartsWith(p + ".", StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
        }
        return false;
    }

    private static string Classify(JsonElement row, string rowId, bool hasItemable, List<string> tags)
    {
        if (!hasItemable)
            return "Internal / Non-Inventory Entities";

        if (HasAnyTag(tags, "Item.Meta") || rowId.StartsWith("Meta_", StringComparison.OrdinalIgnoreCase))
            return "Workshop / Orbital Meta Items";

        bool isAmmo = HasAnyTag(tags, "Item.Ammo");
        if (HasAnyTag(tags, "Item.Weapon") && !isAmmo)
            return "Weapons";

        if (isAmmo || row.TryGetProperty("Ballistic", out _))
            return "Ammunition & Projectiles";

        if (row.TryGetProperty("Armour", out _) || HasAnyTag(tags, "Item.Armor"))
            return "Armor & Suits";

        if (HasAnyTag(tags, "Item.Tool", "Item.Utility", "Item.Equip", "Harvest.") || row.TryGetProperty("Equippable", out _))
            return "Tools & Utility Gear";

        if (HasAnyTag(tags, "Item.Attachment", "Item.Slot"))
            return "Attachments & Modules";

        if (HasAnyTag(tags, "Item.Medicine", "Item.Consumable") || row.TryGetProperty("Consumable", out _))
            return "Consumables, Food & Medicine";

        if (HasAnyTag(tags, "Item.Resource") || row.TryGetProperty("Resource", out _))
            return "Resources & Materials";

        if (row.TryGetProperty("Buildable", out _) || HasAnyTag(tags, "FieldGuide.Building", "Item.BuildingTrim"))
            return "Building Pieces & Trim";

        bool hasDeployable = row.TryGetProperty("Deployable", out _);
        bool hasProcessingOrGen = row.TryGetProperty("Processing", out _) || row.TryGetProperty("Generator", out _);
        if (HasAnyTag(tags, "Item.Bench") || (hasDeployable && hasProcessingOrGen))
            return "Crafting Benches & Stations";

        if (HasAnyTag(tags, "Item.Decoration", "Item.Vestige"))
            return "Decorations, Trophies & Vestiges";

        if (hasDeployable || HasAnyTag(tags, "Item.Deployable", "FieldGuide.Defense"))
            return "Deployables & Defenses";

        if (HasAnyTag(tags, "Item.Mount", "Item.Creature", "NPC.Fish"))
            return "Mounts, Creatures & Fish";

        if (HasAnyTag(tags, "Item.Quest", "FactionMission.Item"))
            return "Quest & Mission Items";

        return "Other Inventory Items";
    }

    public static string Export(string pakPath, string buildId, string outPath)
    {
        byte[] itemsBytes = ExtractFileFromPak(pakPath, "Items/D_ItemsStatic.json");
        byte[] itemableBytes = ExtractFileFromPak(pakPath, "Traits/D_Itemable.json");

        using var itemsDoc = JsonDocument.Parse(itemsBytes);
        using var itemableDoc = JsonDocument.Parse(itemableBytes);

        int defaultMaxStack = 1;
        int defaultWeight = 0;
        if (itemableDoc.RootElement.TryGetProperty("Defaults", out var defs))
        {
            if (defs.TryGetProperty("MaxStack", out var dms) && dms.ValueKind == JsonValueKind.Number)
                defaultMaxStack = dms.GetInt32();
            if (defs.TryGetProperty("Weight", out var dw) && dw.ValueKind == JsonValueKind.Number)
                defaultWeight = dw.GetInt32();
        }

        var itemableMap = new Dictionary<string, ItemableEntry>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in itemableDoc.RootElement.GetProperty("Rows").EnumerateArray())
        {
            string name = r.GetProperty("Name").GetString() ?? "";
            var entry = new ItemableEntry
            {
                MaxStack = defaultMaxStack,
                Weight = defaultWeight
            };
            if (r.TryGetProperty("DisplayName", out var dn) && dn.ValueKind == JsonValueKind.String)
                entry.DisplayName = UnwrapNsloctext(dn.GetString() ?? "");
            if (r.TryGetProperty("Description", out var desc) && desc.ValueKind == JsonValueKind.String)
                entry.Description = UnwrapNsloctext(desc.GetString() ?? "");
            if (r.TryGetProperty("MaxStack", out var ms) && ms.ValueKind == JsonValueKind.Number)
                entry.MaxStack = ms.GetInt32();
            if (r.TryGetProperty("Weight", out var w) && w.ValueKind == JsonValueKind.Number)
                entry.Weight = w.GetInt32();

            itemableMap[name] = entry;
        }

        var allItems = new List<ItemRecord>();
        var tagsBuf = new List<string>();
        foreach (var r in itemsDoc.RootElement.GetProperty("Rows").EnumerateArray())
        {
            string rowId = r.GetProperty("Name").GetString() ?? "";
            bool hasItemable = false;
            ItemableEntry ie = null;
            if (r.TryGetProperty("Itemable", out var itProp) &&
                itProp.TryGetProperty("RowName", out var rnProp) &&
                rnProp.ValueKind == JsonValueKind.String)
            {
                string rn = rnProp.GetString() ?? "";
                if (!string.IsNullOrEmpty(rn) && !string.Equals(rn, "None", StringComparison.OrdinalIgnoreCase))
                {
                    hasItemable = true;
                    itemableMap.TryGetValue(rn, out ie);
                }
            }

            tagsBuf.Clear();
            if (r.TryGetProperty("Manual_Tags", out var mt) &&
                mt.TryGetProperty("GameplayTags", out var gts) &&
                gts.ValueKind == JsonValueKind.Array)
            {
                foreach (var gt in gts.EnumerateArray())
                {
                    if (gt.TryGetProperty("TagName", out var tn) && tn.ValueKind == JsonValueKind.String)
                    {
                        var t = tn.GetString();
                        if (!string.IsNullOrEmpty(t)) tagsBuf.Add(t);
                    }
                }
            }

            string category = Classify(r, rowId, hasItemable, tagsBuf);
            allItems.Add(new ItemRecord
            {
                RowId = rowId,
                DisplayName = ie?.DisplayName ?? "",
                Description = ie?.Description ?? "",
                MaxStack = hasItemable ? (ie?.MaxStack ?? defaultMaxStack) : 0,
                Weight = hasItemable ? (ie?.Weight ?? defaultWeight) : 0,
                Category = category,
                HasItemable = hasItemable
            });
        }

        int totalCount = allItems.Count;
        int invCount = allItems.Count(x => x.HasItemable);
        int internalCount = totalCount - invCount;

        var grouped = allItems
            .GroupBy(x => x.Category)
            .ToDictionary(g => g.Key, g => g
                .OrderBy(i => string.IsNullOrEmpty(i.DisplayName) ? i.RowId : i.DisplayName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(i => i.RowId, StringComparer.OrdinalIgnoreCase)
                .ToList());

        var sb = new StringBuilder(totalCount * 110);
        sb.AppendLine("# Icarus Complete Item Reference");
        sb.AppendLine();
        sb.AppendLine($"> Extracted directly from **Icarus Dedicated Server** (`D_ItemsStatic` / `D_Itemable`, Steam App ID `2089300`, Build ID `{buildId}`).");
        sb.AppendLine($"> **Total items:** `{totalCount:N0}` (`{invCount:N0}` inventory items + `{internalCount:N0}` internal/non-inventory entities).");
        sb.AppendLine();
        sb.AppendLine("## How to Use");
        sb.AppendLine();
        sb.AppendLine("### In-Game / Console (`/give`)");
        sb.AppendLine();
        sb.AppendLine("```text");
        sb.AppendLine("/give <RowID> [count] [player]");
        sb.AppendLine("```");
        sb.AppendLine();
        sb.AppendLine("- **Row IDs** are the exact backticked identifiers in the first column below (for example: `/give Iron_Ingot 50` or `/give Longbow 1`).");
        sb.AppendLine("- `count` is clamped to **1–100** per command invocation.");
        sb.AppendLine();
        sb.AppendLine("### Starter Kits (`helios\\configs\\helios.starter-kits\\kits.json`)");
        sb.AppendLine();
        sb.AppendLine("```json");
        sb.AppendLine("[");
        sb.AppendLine("  {");
        sb.AppendLine("    \"name\": \"starter\",");
        sb.AppendLine("    \"cooldownSeconds\": 3600,");
        sb.AppendLine("    \"items\": [");
        sb.AppendLine("      { \"itemRowName\": \"Stone_Axe\", \"count\": 1 },");
        sb.AppendLine("      { \"itemRowName\": \"Stone_Pickaxe\", \"count\": 1 },");
        sb.AppendLine("      { \"itemRowName\": \"Bandage\", \"count\": 5 }");
        sb.AppendLine("    ]");
        sb.AppendLine("  }");
        sb.AppendLine("]");
        sb.AppendLine("```");
        sb.AppendLine();
        sb.AppendLine("## Table of Contents");
        sb.AppendLine();
        foreach (var cat in CategoryOrder)
        {
            if (!grouped.TryGetValue(cat, out var items) || items.Count == 0)
                continue;
            sb.AppendLine($"- [{cat}](#{ToGithubAnchor(cat)}) ({items.Count:N0})");
        }
        sb.AppendLine();

        foreach (var cat in CategoryOrder)
        {
            if (!grouped.TryGetValue(cat, out var items) || items.Count == 0)
                continue;

            sb.AppendLine($"## {cat}");
            sb.AppendLine();
            if (cat == "Internal / Non-Inventory Entities")
            {
                sb.AppendLine("> These rows have no `Itemable` trait (internal projectiles, test/dev entries, dropships, or structural placeholders without standard inventory UI).");
                sb.AppendLine();
            }

            sb.AppendLine("| Row ID | Display Name | Max Stack | Weight | Description |");
            sb.AppendLine("| --- | --- | ---: | ---: | --- |");

            foreach (var item in items)
            {
                string displayName = string.IsNullOrEmpty(item.DisplayName) ? "—" : item.DisplayName;
                string maxStack = item.HasItemable ? item.MaxStack.ToString(CultureInfo.InvariantCulture) : "—";
                string weight = item.HasItemable ? FormatWeight(item.Weight) : "—";
                string desc = string.IsNullOrEmpty(item.Description) ? "—" : item.Description;
                sb.AppendLine($"| `{item.RowId}` | {displayName} | {maxStack} | {weight} | {desc} |");
            }
            sb.AppendLine();
        }

        string dir = Path.GetDirectoryName(outPath) ?? "";
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));

        var summary = new StringBuilder();
        summary.AppendLine($"Exported {totalCount} items ({invCount} inventory, {internalCount} internal) to {outPath}");
        foreach (var cat in CategoryOrder)
        {
            if (grouped.TryGetValue(cat, out var items) && items.Count > 0)
                summary.AppendLine($"  {cat,-36} {items.Count,5}");
        }
        return summary.ToString();
    }
}
'@

Add-Type -TypeDefinition $csharp
$result = [IcarusItemExporter]::Export($PakPath, $buildId, $OutPath)
Write-Output $result
