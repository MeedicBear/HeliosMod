using System.Text;

namespace HeliosMod.Core.Ops;

/// <summary>
/// Parses and updates Icarus ServerSettings.ini ([/Script/Icarus.DedicatedServerSettings])
/// while preserving unknown keys, sections, and comments.
/// </summary>
public sealed class ServerSettingsIni
{
    public const string DedicatedServerSection = "/Script/Icarus.DedicatedServerSettings";

    private sealed record IniLine(string Raw, string? Section, string? Key);

    private readonly List<IniLine> _lines = [];

    public static ServerSettingsIni Parse(string content)
    {
        var ini = new ServerSettingsIni();
        string? currentSection = null;

        foreach (var rawLine in content.Replace("\r\n", "\n").Split('\n'))
        {
            var trimmed = rawLine.Trim();
            if (trimmed.StartsWith('[') && trimmed.EndsWith(']'))
            {
                currentSection = trimmed[1..^1].Trim();
                ini._lines.Add(new IniLine(rawLine, currentSection, null));
                continue;
            }

            if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith(';') || trimmed.StartsWith('#'))
            {
                ini._lines.Add(new IniLine(rawLine, currentSection, null));
                continue;
            }

            var eq = rawLine.IndexOf('=');
            if (eq > 0)
            {
                var key = rawLine[..eq].Trim();
                ini._lines.Add(new IniLine(rawLine, currentSection, key));
                continue;
            }

            ini._lines.Add(new IniLine(rawLine, currentSection, null));
        }

        return ini;
    }

    public string? Get(string key, string section = DedicatedServerSection)
    {
        var line = _lines.FirstOrDefault(l =>
            string.Equals(l.Section, section, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(l.Key, key, StringComparison.OrdinalIgnoreCase));
        if (line is null) return null;
        var eq = line.Raw.IndexOf('=');
        return eq >= 0 ? line.Raw[(eq + 1)..] : string.Empty;
    }

    public void Set(string key, string value, string section = DedicatedServerSection)
    {
        var idx = _lines.FindIndex(l =>
            string.Equals(l.Section, section, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(l.Key, key, StringComparison.OrdinalIgnoreCase));

        if (idx >= 0)
        {
            _lines[idx] = new IniLine($"{key}={value}", section, key);
            return;
        }

        var lastSectionIdx = _lines.FindLastIndex(l =>
            string.Equals(l.Section, section, StringComparison.OrdinalIgnoreCase));
        if (lastSectionIdx >= 0)
        {
            _lines.Insert(lastSectionIdx + 1, new IniLine($"{key}={value}", section, key));
            return;
        }

        if (_lines.Count > 0 && !string.IsNullOrEmpty(_lines[^1].Raw))
        {
            _lines.Add(new IniLine(string.Empty, null, null));
        }
        _lines.Add(new IniLine($"[{section}]", section, null));
        _lines.Add(new IniLine($"{key}={value}", section, key));
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        for (var i = 0; i < _lines.Count; i++)
        {
            sb.Append(_lines[i].Raw);
            if (i < _lines.Count - 1)
            {
                sb.AppendLine();
            }
        }
        return sb.ToString();
    }
}
