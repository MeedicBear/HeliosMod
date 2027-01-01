using System.Text.Json;
using HeliosMod.Core.Configuration;
using HeliosMod.Sdk.Permissions;
using Microsoft.Extensions.Options;

namespace HeliosMod.Core.Permissions;

public sealed class JsonPermissionService : IPermissionService
{
    private sealed class PermissionDocument
    {
        public Dictionary<string, RoleEntry> Roles { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, List<string>> PlayerRoles { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    private sealed class RoleEntry
    {
        public List<string> Parents { get; set; } = [];
        public List<string> Permissions { get; set; } = [];
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly Dictionary<string, HashSet<string>> _effectiveCache = new(StringComparer.OrdinalIgnoreCase);
    private PermissionDocument _doc;

    public JsonPermissionService(IOptions<DaemonConfig> config)
        : this(config.Value.PermissionsFile)
    {
    }

    public JsonPermissionService(string filePath)
    {
        _filePath = filePath;
        _doc = LoadOrCreateDefault(filePath);
    }

    public async Task<bool> HasPermissionAsync(string subjectId, string permission, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(permission))
        {
            return true;
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!_effectiveCache.TryGetValue(subjectId, out var effective))
            {
                effective = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                CollectRolePermissions("default", visited, effective);
                if (_doc.PlayerRoles.TryGetValue(subjectId, out var assigned))
                {
                    foreach (var roleId in assigned)
                    {
                        CollectRolePermissions(roleId, visited, effective);
                    }
                }

                _effectiveCache[subjectId] = effective;
            }

            if (effective.Contains(permission) || effective.Contains("*"))
            {
                return true;
            }

            foreach (var granted in effective)
            {
                if (MatchesPermission(granted, permission))
                {
                    return true;
                }
            }
            return false;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task AddPlayerToRoleAsync(string steamId, string roleId, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!_doc.PlayerRoles.TryGetValue(steamId, out var roles))
            {
                roles = [];
                _doc.PlayerRoles[steamId] = roles;
            }
            if (!roles.Contains(roleId, StringComparer.OrdinalIgnoreCase))
            {
                roles.Add(roleId);
            }
            _effectiveCache.Remove(steamId);
            await SaveLockedAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task RemovePlayerFromRoleAsync(string steamId, string roleId, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_doc.PlayerRoles.TryGetValue(steamId, out var roles))
            {
                roles.RemoveAll(r => string.Equals(r, roleId, StringComparison.OrdinalIgnoreCase));
                _effectiveCache.Remove(steamId);
                await SaveLockedAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task GrantRolePermissionAsync(string roleId, string permission, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!_doc.Roles.TryGetValue(roleId, out var role))
            {
                role = new RoleEntry();
                _doc.Roles[roleId] = role;
            }
            if (!role.Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase))
            {
                role.Permissions.Add(permission);
            }
            _effectiveCache.Clear();
            await SaveLockedAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IReadOnlyList<RoleDefinition>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return _doc.Roles
                .Select(kv => new RoleDefinition(kv.Key, [.. kv.Value.Parents], [.. kv.Value.Permissions]))
                .OrderBy(r => r.Id)
                .ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IReadOnlyList<string>> GetPlayerRolesAsync(string steamId, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var result = new List<string> { "default" };
            if (_doc.PlayerRoles.TryGetValue(steamId, out var assigned))
            {
                foreach (var roleId in assigned)
                {
                    if (!result.Contains(roleId, StringComparer.OrdinalIgnoreCase))
                    {
                        result.Add(roleId);
                    }
                }
            }
            return result;
        }
        finally
        {
            _lock.Release();
        }
    }

    public static bool MatchesPermission(string granted, string required)
    {
        if (granted == "*" || string.Equals(granted, required, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        if (granted.EndsWith(".*", StringComparison.Ordinal))
        {
            var prefix = granted[..^1]; // includes trailing '.'
            return required.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }

    private void CollectRolePermissions(string roleId, HashSet<string> visited, HashSet<string> output)
    {
        if (!visited.Add(roleId) || !_doc.Roles.TryGetValue(roleId, out var role))
        {
            return;
        }
        foreach (var parent in role.Parents)
        {
            CollectRolePermissions(parent, visited, output);
        }
        foreach (var perm in role.Permissions)
        {
            output.Add(perm);
        }
    }

    private static PermissionDocument LoadOrCreateDefault(string filePath)
    {
        if (File.Exists(filePath))
        {
            var text = File.ReadAllText(filePath);
            var loaded = JsonSerializer.Deserialize<PermissionDocument>(text, JsonOptions);
            if (loaded is not null)
            {
                // System.Text.Json replaces initialized dictionaries with default Ordinal comparers.
                // Rebuild with OrdinalIgnoreCase so role/player lookups stay case-insensitive across restarts.
                return new PermissionDocument
                {
                    Roles = new Dictionary<string, RoleEntry>(loaded.Roles, StringComparer.OrdinalIgnoreCase),
                    PlayerRoles = new Dictionary<string, List<string>>(loaded.PlayerRoles, StringComparer.OrdinalIgnoreCase)
                };
            }
        }

        var defaultDoc = new PermissionDocument
        {
            Roles = new Dictionary<string, RoleEntry>(StringComparer.OrdinalIgnoreCase)
            {
                ["default"] = new() { Parents = [], Permissions = ["core.help", "core.players", "core.warp", "core.motd"] },
                ["moderator"] = new() { Parents = ["default"], Permissions = ["core.say", "core.kick"] },
                ["admin"] = new() { Parents = ["moderator"], Permissions = ["*"] }
            },
            PlayerRoles = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
        };

        try
        {
            var dir = Path.GetDirectoryName(Path.GetFullPath(filePath));
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }
            var tempPath = $"{filePath}.{Guid.NewGuid():N}.tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(defaultDoc, JsonOptions));
            File.Move(tempPath, filePath, overwrite: true);
        }
        catch
        {
            // Ignore write errors on read-only paths; in-memory defaults remain active.
        }

        return defaultDoc;
    }

    private async Task SaveLockedAsync(CancellationToken ct)
    {
        var dir = Path.GetDirectoryName(Path.GetFullPath(_filePath));
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }
        var tempPath = $"{_filePath}.{Guid.NewGuid():N}.tmp";
        var json = JsonSerializer.Serialize(_doc, JsonOptions);
        try
        {
            await File.WriteAllTextAsync(tempPath, json, ct).ConfigureAwait(false);
            File.Move(tempPath, _filePath, overwrite: true);
        }
        catch
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            throw;
        }
    }
}
