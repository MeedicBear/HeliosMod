namespace HeliosMod.Sdk.Commands;

public sealed record RegisteredCommandInfo(
    string OwnerId,
    string Name,
    IReadOnlyList<string> Aliases,
    string? Permission,
    string Description,
    string Usage);

public sealed record CommandExecutionResult(bool Found, bool Permitted, bool Succeeded, string? Message = null);

public interface ICommandService
{
    void Register(string ownerId, ICommand command, CommandAttribute? metadata = null);
    int UnregisterByOwner(string ownerId);
    IReadOnlyList<RegisteredCommandInfo> GetCommands();
    Task<CommandExecutionResult> ExecuteAsync(
        CommandSender sender,
        string rawInput,
        Func<string, CancellationToken, Task> replyFunc,
        CancellationToken cancellationToken = default);
}
