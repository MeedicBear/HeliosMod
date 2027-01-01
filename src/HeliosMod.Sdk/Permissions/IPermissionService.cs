namespace HeliosMod.Sdk.Permissions;

public sealed record RoleDefinition(
    string Id,
    IReadOnlyList<string> Parents,
    IReadOnlyList<string> Permissions);

public interface IPermissionService
{
    Task<bool> HasPermissionAsync(string subjectId, string permission, CancellationToken cancellationToken = default);
    Task AddPlayerToRoleAsync(string steamId, string roleId, CancellationToken cancellationToken = default);
    Task RemovePlayerFromRoleAsync(string steamId, string roleId, CancellationToken cancellationToken = default);
    Task GrantRolePermissionAsync(string roleId, string permission, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RoleDefinition>> GetRolesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetPlayerRolesAsync(string steamId, CancellationToken cancellationToken = default);
}
