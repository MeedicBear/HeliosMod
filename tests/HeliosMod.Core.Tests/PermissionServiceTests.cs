using HeliosMod.Core.Permissions;
using Xunit;

namespace HeliosMod.Core.Tests;

public sealed class PermissionServiceTests
{
    [Theory]
    [InlineData("*", "anything.at.all", true)]
    [InlineData("core.*", "core.kick", true)]
    [InlineData("core.*", "CORE.SAY", true)]
    [InlineData("core.*", "other.cmd", false)]
    [InlineData("core.help", "core.help", true)]
    [InlineData("core.help", "core.kick", false)]
    public void MatchesPermission_EvaluatesWildcardsCorrectly(string granted, string required, bool expected)
    {
        Assert.Equal(expected, JsonPermissionService.MatchesPermission(granted, required));
    }

    [Fact]
    public async Task RoleInheritance_AndPersistence_RoundTrip()
    {
        var file = Path.Combine(Path.GetTempPath(), $"helios-perms-{Guid.NewGuid():N}.json");
        try
        {
            var svc1 = new JsonPermissionService(file);
            Assert.True(await svc1.HasPermissionAsync("user1", "core.help"));
            Assert.False(await svc1.HasPermissionAsync("user1", "core.kick"));

            await svc1.AddPlayerToRoleAsync("user1", "moderator");
            Assert.True(await svc1.HasPermissionAsync("user1", "core.kick"));
            Assert.False(await svc1.HasPermissionAsync("user1", "core.perm"));

            await svc1.AddPlayerToRoleAsync("user2", "admin");
            Assert.True(await svc1.HasPermissionAsync("user2", "custom.anything"));

            // Reload from disk and verify persistence & case-insensitive role matching
            var svc2 = new JsonPermissionService(file);
            Assert.True(await svc2.HasPermissionAsync("user1", "core.kick"));
            Assert.True(await svc2.HasPermissionAsync("user2", "custom.anything"));
            Assert.True(await svc2.HasPermissionAsync("USER2", "CUSTOM.ANYTHING"));
            await svc2.AddPlayerToRoleAsync("user3", "ADMIN");
            Assert.True(await svc2.HasPermissionAsync("user3", "custom.admin"));

            // Reload again with uppercase role name stored in JSON
            var svc3 = new JsonPermissionService(file);
            Assert.True(await svc3.HasPermissionAsync("USER3", "custom.admin"));
            await svc3.RemovePlayerFromRoleAsync("user3", "admin");
            Assert.False(await svc3.HasPermissionAsync("user3", "custom.admin"));
        }
        finally
        {
            if (File.Exists(file)) File.Delete(file);
        }
    }
}
