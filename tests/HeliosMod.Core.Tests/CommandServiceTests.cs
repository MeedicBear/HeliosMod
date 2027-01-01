using HeliosMod.Core.Commands;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Permissions;
using HeliosMod.Sdk.Commands;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace HeliosMod.Core.Tests;

public sealed class CommandServiceTests
{
    [Fact]
    public void Tokenize_HandlesQuotedArgumentsAndEscapes()
    {
        var tokens = CommandService.Tokenize("say \"hello world\" \\\"quoted\\\" 123");
        Assert.Equal(["say", "hello world", "\"quoted\"", "123"], tokens);
    }

    [Fact]
    public async Task Execute_EnforcesPermissions_AllowsConsole_AndSupportsOwnerUnregister()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"helios-perm-{Guid.NewGuid():N}.json");
        try
        {
            var perms = new JsonPermissionService(tempFile);
            var cfg = Options.Create(new DaemonConfig { CommandPrefix = "/" });
            var service = new CommandService(perms, cfg, NullLogger<CommandService>.Instance);
            service.Register("test-plugin", new EchoCommand());

            var replies = new List<string>();
            var player = CommandSender.FromPlayer(new("7656", "Bob", Protocol.Models.Vector3.Zero, false, DateTimeOffset.UtcNow));

            // Denied without permission
            var denied = await service.ExecuteAsync(player, "/ec hello", (m, _) => { replies.Add(m); return Task.CompletedTask; });
            Assert.True(denied.Found);
            Assert.False(denied.Permitted);

            // Console bypasses permission
            var consoleOk = await service.ExecuteAsync(CommandSender.Console, "/ec \"hi there\"", (m, _) => { replies.Add(m); return Task.CompletedTask; });
            Assert.True(consoleOk.Succeeded);
            Assert.Equal("hi there", replies[^1]);

            // Grant permission and run via alias
            await perms.AddPlayerToRoleAsync("7656", "moderator");
            await perms.GrantRolePermissionAsync("moderator", "test.echo");
            var allowed = await service.ExecuteAsync(player, "/echo ok", (m, _) => { replies.Add(m); return Task.CompletedTask; });
            Assert.True(allowed.Succeeded);
            Assert.Equal("ok", replies[^1]);

            // Unregister removes both name and alias
            var removed = service.UnregisterByOwner("test-plugin");
            Assert.Equal(1, removed);
            var missing = await service.ExecuteAsync(CommandSender.Console, "/ec after", (_, _) => Task.CompletedTask);
            Assert.False(missing.Found);
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }

    [Command("echo", Aliases = ["ec"], Permission = "test.echo", Description = "Echoes input")]
    private sealed class EchoCommand : ICommand
    {
        public Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
            => context.ReplyAsync(string.Join(' ', context.Args), cancellationToken);
    }
}
