using System.Reflection;
using System.Text;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Logging;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using HeliosMod.Sdk.Permissions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HeliosMod.Core.Commands;

public sealed class CommandService : ICommandService
{
    private sealed record RegisteredEntry(RegisteredCommandInfo Info, ICommand Command);

    private readonly object _lock = new();
    private readonly Dictionary<string, RegisteredEntry> _byAlias = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<RegisteredEntry> _entries = [];
    private IReadOnlyList<RegisteredCommandInfo>? _sortedCache;
    private readonly IPermissionService _permissions;
    private readonly string _prefix;
    private readonly ILogger<CommandService> _logger;
    private readonly IEventBus? _events;
    private readonly AuditLogService? _audit;

    public CommandService(
        IPermissionService permissions,
        IOptions<DaemonConfig> config,
        ILogger<CommandService> logger,
        IEventBus? events = null,
        AuditLogService? audit = null)
    {
        _permissions = permissions;
        _prefix = string.IsNullOrEmpty(config.Value.CommandPrefix) ? "/" : config.Value.CommandPrefix;
        _logger = logger;
        _events = events;
        _audit = audit;
    }

    public void Register(string ownerId, ICommand command, CommandAttribute? metadata = null)
    {
        ArgumentNullException.ThrowIfNull(command);
        metadata ??= command.GetType().GetCustomAttribute<CommandAttribute>()
                     ?? throw new InvalidOperationException(
                         $"Command type '{command.GetType().FullName}' is missing [Command] metadata.");

        var info = new RegisteredCommandInfo(
            ownerId,
            metadata.Name.ToLowerInvariant(),
            metadata.Aliases.Select(a => a.ToLowerInvariant()).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            metadata.Permission,
            metadata.Description,
            metadata.Usage);

        var entry = new RegisteredEntry(info, command);
        lock (_lock)
        {
            _entries.Add(entry);
            _byAlias[info.Name] = entry;
            foreach (var alias in info.Aliases)
            {
                _byAlias[alias] = entry;
            }
            _sortedCache = null;
        }

        _logger.LogDebug("Registered command '{Name}' (owner={Owner}).", info.Name, ownerId);
    }

    public int UnregisterByOwner(string ownerId)
    {
        lock (_lock)
        {
            var removed = _entries.Where(e => string.Equals(e.Info.OwnerId, ownerId, StringComparison.OrdinalIgnoreCase)).ToList();
            if (removed.Count == 0)
            {
                return 0;
            }

            _entries.RemoveAll(e => removed.Contains(e));
            foreach (var entry in removed)
            {
                if (_byAlias.TryGetValue(entry.Info.Name, out var existing) && existing == entry)
                {
                    _byAlias.Remove(entry.Info.Name);
                }
                foreach (var alias in entry.Info.Aliases)
                {
                    if (_byAlias.TryGetValue(alias, out var existingAlias) && existingAlias == entry)
                    {
                        _byAlias.Remove(alias);
                    }
                }
            }
            _sortedCache = null;
            return removed.Count;
        }
    }

    public IReadOnlyList<RegisteredCommandInfo> GetCommands()
    {
        lock (_lock)
        {
            return _sortedCache ??= _entries.Select(e => e.Info).OrderBy(e => e.Name).ToList();
        }
    }

    public async Task<CommandExecutionResult> ExecuteAsync(
        CommandSender sender,
        string rawInput,
        Func<string, CancellationToken, Task> replyFunc,
        CancellationToken cancellationToken = default)
    {
        var trimmed = rawInput.Trim();
        if (trimmed.StartsWith(_prefix, StringComparison.Ordinal))
        {
            trimmed = trimmed[_prefix.Length..].TrimStart();
        }

        var tokens = Tokenize(trimmed);
        if (tokens.Count == 0)
        {
            return new CommandExecutionResult(Found: false, Permitted: false, Succeeded: false, "Empty command.");
        }

        var cmdName = tokens[0].ToLowerInvariant();
        var args = tokens.Skip(1).ToList();

        RegisteredEntry? entry;
        lock (_lock)
        {
            _byAlias.TryGetValue(cmdName, out entry);
        }

        if (entry is null)
        {
            _logger.LogWarning("{Sender} ({Id}) unknown command '{Command}' (raw: {Raw}).", sender.DisplayName, sender.Id, cmdName, rawInput);
            await replyFunc($"Unknown command '{cmdName}'. Try {_prefix}help.", cancellationToken).ConfigureAwait(false);
            return new CommandExecutionResult(Found: false, Permitted: false, Succeeded: false, $"Unknown command '{cmdName}'.");
        }

        if (!sender.IsConsole && !string.IsNullOrWhiteSpace(entry.Info.Permission))
        {
            var allowed = await _permissions.HasPermissionAsync(sender.Id, entry.Info.Permission, cancellationToken).ConfigureAwait(false);
            if (!allowed)
            {
                _logger.LogWarning("{Sender} ({Id}) denied '{Command}' (missing {Permission}).", sender.DisplayName, sender.Id, cmdName, entry.Info.Permission);
                RecordAudit(sender, cmdName, rawInput, entry.Info.Permission, permitted: false, succeeded: false, error: "Permission denied.");
                await replyFunc($"You do not have permission ({entry.Info.Permission}).", cancellationToken).ConfigureAwait(false);
                return new CommandExecutionResult(Found: true, Permitted: false, Succeeded: false, "Permission denied.");
            }
        }

        if (_events is not null)
        {
            var pre = new PlayerCommandExecutingEvent(sender, cmdName, args, rawInput);
            await _events.PublishAsync(pre, cancellationToken).ConfigureAwait(false);
            if (pre.IsCancelled)
            {
                var reason = pre.CancelReason ?? "Command cancelled.";
                RecordAudit(sender, cmdName, rawInput, entry.Info.Permission, permitted: true, succeeded: false, error: reason);
                await replyFunc(reason, cancellationToken).ConfigureAwait(false);
                return new CommandExecutionResult(Found: true, Permitted: true, Succeeded: false, reason);
            }
        }

        var ctx = new CommandContext(sender, rawInput, cmdName, args, replyFunc);
        try
        {
            await entry.Command.ExecuteAsync(ctx, cancellationToken).ConfigureAwait(false);
            _logger.LogInformation("{Sender} ({Id}) ran: {Raw}", sender.DisplayName, sender.Id, rawInput);
            RecordAudit(sender, cmdName, rawInput, entry.Info.Permission, permitted: true, succeeded: true, error: null);
            return new CommandExecutionResult(Found: true, Permitted: true, Succeeded: true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Command '{Command}' failed for sender {Sender}.", cmdName, sender.DisplayName);
            RecordAudit(sender, cmdName, rawInput, entry.Info.Permission, permitted: true, succeeded: false, error: ex.Message);
            await replyFunc($"Command error: {ex.Message}", cancellationToken).ConfigureAwait(false);
            return new CommandExecutionResult(Found: true, Permitted: true, Succeeded: false, ex.Message);
        }
    }

    private void RecordAudit(
        CommandSender sender,
        string cmdName,
        string rawInput,
        string? permission,
        bool permitted,
        bool succeeded,
        string? error)
    {
        if (_audit is null) return;
        if (!sender.IsConsole && string.IsNullOrWhiteSpace(permission)) return;
        _audit.Record(new AuditEntry(
            DateTimeOffset.UtcNow,
            sender.Id,
            sender.DisplayName,
            sender.IsConsole,
            cmdName,
            rawInput,
            permission,
            permitted,
            succeeded,
            error));
    }

    public static List<string> Tokenize(string input)
    {
        var tokens = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (c == '\\' && i + 1 < input.Length && (input[i + 1] == '"' || input[i + 1] == '\\'))
            {
                current.Append(input[++i]);
                continue;
            }
            if (c == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }
            if (char.IsWhiteSpace(c) && !inQuotes)
            {
                if (current.Length > 0)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                }
                continue;
            }
            current.Append(c);
        }

        if (current.Length > 0)
        {
            tokens.Add(current.ToString());
        }

        return tokens;
    }
}
