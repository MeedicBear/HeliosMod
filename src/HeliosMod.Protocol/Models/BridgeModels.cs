namespace HeliosMod.Protocol.Models;

public sealed record Vector3(float X, float Y, float Z)
{
    public static readonly Vector3 Zero = new(0f, 0f, 0f);
    public override string ToString() => $"({X:0.##}, {Y:0.##}, {Z:0.##})";
}

public sealed record PlayerInfo(
    string SteamId,
    string Name,
    Vector3 Position,
    bool IsAdmin,
    DateTimeOffset ConnectedAtUtc);

public enum ServerMode
{
    Offline,
    Lobby,
    InProspect
}

public sealed record ServerState(
    ServerMode Mode,
    string ProspectName,
    int PlayerCount,
    int MaxPlayers,
    long UptimeSeconds,
    string ServerBuild)
{
    public static readonly ServerState Disconnected = new(ServerMode.Offline, string.Empty, 0, 8, 0, "unknown");
}

public sealed record InterceptRule(
    string Id,
    string EventType,
    string MatchPrefix,
    bool SuppressOriginal = true);
