using HeliosMod.Protocol.Models;

namespace HeliosMod.Protocol.Events;

public sealed record BridgeHelloEvent(
    string ProtocolVersion,
    string BridgeVersion,
    string ServerBuild,
    string Mode,
    Dictionary<string, bool> SymbolsResolved,
    List<string> Capabilities);

public sealed record PlayerJoinedPayload(PlayerInfo Player);

public sealed record PlayerLeftPayload(string SteamId, string Name, string Reason);

public sealed record PlayerChatPayload(PlayerInfo Player, string Message, string Channel = "global");

public sealed record PlayerCommandPayload(
    PlayerInfo Player,
    string RawMessage,
    string CommandName,
    List<string> Args);

public sealed record ConsoleCommandPayload(string RawCommand);

public sealed record PlayerDiedPayload(string SteamId, string Name, string Cause, Vector3 Position);

public sealed record ProspectStateChangedPayload(ServerMode State, string ProspectName);

public sealed record ServerHeartbeatPayload(
    ServerMode State,
    int PlayerCount,
    int MaxPlayers,
    long UptimeSeconds,
    double TickRate);

public sealed record CreatureKilledPayload(string CreatureClass, string CreatureName, Vector3 Position);
public sealed record ItemCraftedPayload(string ItemRowName, int Count, string? CrafterSteamId = null);
public sealed record StructureEventPayload(string StructureType, Vector3 Position);
public sealed record WeatherChangedPayload(string WeatherEvent, string Source);
