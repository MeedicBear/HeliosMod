using HeliosMod.Protocol.Models;
using HeliosMod.Sdk.Commands;

namespace HeliosMod.Sdk.Events;

public interface ICancellableEvent
{
    bool IsCancelled { get; set; }
    string? CancelReason { get; set; }
}

// Connection & server lifecycle events
public sealed record BridgeConnectedEvent(string ServerBuild, string Mode, IReadOnlyDictionary<string, bool> SymbolsResolved);
public sealed record BridgeDisconnectedEvent(string Reason);
public sealed record ProspectStateChangedEvent(ServerMode State, string ProspectName);
public sealed record ServerHeartbeatEvent(ServerMode State, int PlayerCount, int MaxPlayers, long UptimeSeconds, double TickRate);
public sealed record ConsoleCommandEvent(string RawCommand);

// Cancellable pre-events
public sealed class PlayerConnectingEvent(PlayerInfo player) : ICancellableEvent
{
    public PlayerInfo Player { get; } = player;
    public bool IsCancelled { get; set; }
    public string? CancelReason { get; set; }
}

public sealed class PlayerChattingEvent(PlayerInfo player, string message, string channel) : ICancellableEvent
{
    public PlayerInfo Player { get; } = player;
    public string Message { get; set; } = message;
    public string Channel { get; } = channel;
    public bool IsCancelled { get; set; }
    public string? CancelReason { get; set; }
}

public sealed class PlayerCommandExecutingEvent(
    CommandSender sender,
    string commandName,
    IReadOnlyList<string> args,
    string rawInput) : ICancellableEvent
{
    public CommandSender Sender { get; } = sender;
    public string CommandName { get; } = commandName;
    public IReadOnlyList<string> Args { get; } = args;
    public string RawInput { get; } = rawInput;
    public bool IsCancelled { get; set; }
    public string? CancelReason { get; set; }
}

// Post/notification events
public sealed record PlayerJoinedEvent(PlayerInfo Player);
public sealed record PlayerLeftEvent(string SteamId, string Name, string Reason);
public sealed record PlayerChatEvent(PlayerInfo Player, string Message, string Channel);
public sealed record PlayerDiedEvent(string SteamId, string Name, string Cause, Vector3 Position);

// Gameplay events
public sealed record CreatureKilledEvent(string CreatureClass, string CreatureName, Vector3 Position);
public sealed record ItemCraftedEvent(string ItemRowName, int Count, string? CrafterSteamId);
public sealed record StructurePlacedEvent(string StructureType, Vector3 Position);
public sealed record StructureRemovedEvent(string StructureType, Vector3 Position);
public sealed record WeatherChangedEvent(string WeatherEvent, string Source);
