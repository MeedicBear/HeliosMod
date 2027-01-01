using HeliosMod.Protocol.Models;

namespace HeliosMod.Sdk.Commands;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class CommandAttribute(string name) : Attribute
{
    public string Name { get; } = name;
    public string[] Aliases { get; init; } = [];
    public string? Permission { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Usage { get; init; } = string.Empty;
}

public sealed record CommandSender(
    string Id,
    string DisplayName,
    bool IsConsole,
    PlayerInfo? Player = null)
{
    public static CommandSender Console { get; } = new("console", "Console", IsConsole: true);
    public static CommandSender Rcon(string id = "rcon") => new(id, "RCON", IsConsole: true);
    public static CommandSender FromPlayer(PlayerInfo player) => new(player.SteamId, player.Name, IsConsole: false, player);
}

public sealed class CommandContext
{
    private readonly Func<string, CancellationToken, Task> _replyFunc;

    public CommandContext(
        CommandSender sender,
        string rawInput,
        string commandName,
        IReadOnlyList<string> args,
        Func<string, CancellationToken, Task> replyFunc)
    {
        Sender = sender;
        RawInput = rawInput;
        CommandName = commandName;
        Args = args;
        _replyFunc = replyFunc;
    }

    public CommandSender Sender { get; }
    public string RawInput { get; }
    public string CommandName { get; }
    public IReadOnlyList<string> Args { get; }

    public Task ReplyAsync(string message, CancellationToken cancellationToken = default)
        => _replyFunc(message, cancellationToken);
}

public interface ICommand
{
    Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default);
}
