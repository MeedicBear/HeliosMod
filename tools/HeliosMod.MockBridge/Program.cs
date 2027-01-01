using System.Collections.Concurrent;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using HeliosMod.Protocol;
using HeliosMod.Protocol.Events;
using HeliosMod.Protocol.Models;
using HeliosMod.Protocol.Rpc;

var port = args.Length > 0 && int.TryParse(args[0], out var parsedPort) ? parsedPort : 27845;
var token = args.Length > 1 ? args[1] : "dev-helios-token";

var listener = new HttpListener();
listener.Prefixes.Add($"http://127.0.0.1:{port}/bridge/");
listener.Start();

var players = new ConcurrentDictionary<string, PlayerInfo>(StringComparer.OrdinalIgnoreCase);
var rules = new List<InterceptRule>();
var startedAt = DateTimeOffset.UtcNow;
WebSocket? activeSocket = null;
var sendLock = new SemaphoreSlim(1, 1);
var cts = new CancellationTokenSource();

Console.WriteLine($"[MockBridge] Listening on ws://127.0.0.1:{port}/bridge (token: {token})");
Console.WriteLine("[MockBridge] Commands: join <name>, leave <name>, chat <name> <message>, quit");

_ = Task.Run(async () =>
{
    while (!cts.IsCancellationRequested)
    {
        HttpListenerContext ctx;
        try { ctx = await listener.GetContextAsync(); }
        catch { break; }

        if (!string.Equals(ctx.Request.Headers["Authorization"], $"Bearer {token}", StringComparison.Ordinal))
        {
            ctx.Response.StatusCode = 401;
            ctx.Response.Close();
            continue;
        }

        if (!ctx.Request.IsWebSocketRequest)
        {
            ctx.Response.StatusCode = 400;
            ctx.Response.Close();
            continue;
        }

        var wsCtx = await ctx.AcceptWebSocketAsync(null);
        activeSocket = wsCtx.WebSocket;
        Console.WriteLine("[MockBridge] Daemon connected.");

        await SendNotificationAsync(ProtocolConstants.Events.BridgeHello, new BridgeHelloEvent(
            ProtocolConstants.ProtocolVersion,
            "0.1.0-mock",
            "icarus-mock-2026",
            "mock",
            new Dictionary<string, bool>
            {
                ["GUObjectArray"] = true,
                ["GNames"] = true,
                ["ProcessEvent"] = true,
                ["UWorldTick"] = true
            },
            ["rpc", "interceptRules", "heartbeat"]));

        var buffer = new byte[16 * 1024];
        using var ms = new MemoryStream();
        try
        {
            while (wsCtx.WebSocket.State == WebSocketState.Open && !cts.IsCancellationRequested)
            {
                ms.SetLength(0);
                WebSocketReceiveResult result;
                do
                {
                    result = await wsCtx.WebSocket.ReceiveAsync(buffer, cts.Token);
                    if (result.MessageType == WebSocketMessageType.Close) goto done;
                    ms.Write(buffer, 0, result.Count);
                } while (!result.EndOfMessage);

                var json = Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length);
                await HandleRpcAsync(json);
            }
        }
        catch { }
        done:
        Console.WriteLine("[MockBridge] Daemon disconnected.");
        activeSocket = null;
    }
});

while (true)
{
    var line = Console.ReadLine();
    if (line is null) break;
    var parts = line.Trim().Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length == 0) continue;

    switch (parts[0].ToLowerInvariant())
    {
        case "quit":
        case "exit":
            cts.Cancel();
            listener.Stop();
            return;

        case "join" when parts.Length >= 2:
        {
            var name = parts[1];
            var steamId = $"76561198{Math.Abs(name.GetHashCode()):D9}"[..17];
            var info = new PlayerInfo(steamId, name, Vector3.Zero, false, DateTimeOffset.UtcNow);
            players[name] = info;
            Console.WriteLine($"[MockBridge] + {name} ({steamId}) joined.");
            await SendNotificationAsync(ProtocolConstants.Events.PlayerJoined, new PlayerJoinedPayload(info));
            break;
        }
        case "leave" when parts.Length >= 2:
        {
            if (players.TryRemove(parts[1], out var info))
            {
                Console.WriteLine($"[MockBridge] - {info.Name} left.");
                await SendNotificationAsync(ProtocolConstants.Events.PlayerLeft, new PlayerLeftPayload(info.SteamId, info.Name, "disconnected"));
            }
            break;
        }
        case "chat" when parts.Length >= 3:
        {
            if (!players.TryGetValue(parts[1], out var info))
            {
                Console.WriteLine($"[MockBridge] Unknown player '{parts[1]}'. Use: join {parts[1]}");
                break;
            }
            var message = parts[2];
            var matchedRule = rules.FirstOrDefault(r =>
                r.EventType == ProtocolConstants.Events.PlayerChat &&
                !string.IsNullOrEmpty(r.MatchPrefix) &&
                message.StartsWith(r.MatchPrefix, StringComparison.Ordinal));
            if (matchedRule is not null)
            {
                var trimmed = message[matchedRule.MatchPrefix.Length..].Trim();
                var split = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var cmdName = split.Length > 0 ? split[0] : string.Empty;
                var cmdArgs = split.Skip(1).ToList();
                await SendNotificationAsync(ProtocolConstants.Events.PlayerCommand,
                    new PlayerCommandPayload(info, message, cmdName, cmdArgs));
            }
            else
            {
                Console.WriteLine($"[CHAT] {info.Name}: {message}");
                await SendNotificationAsync(ProtocolConstants.Events.PlayerChat, new PlayerChatPayload(info, message));
            }
            break;
        }
        default:
            Console.WriteLine("[MockBridge] Commands: join <name>, leave <name>, chat <name> <message>, quit");
            break;
    }
}

async Task HandleRpcAsync(string json)
{
    var req = JsonSerializer.Deserialize<JsonRpcRequest>(json, ProtocolJson.Options);
    if (req is null) return;

    object result = new SimpleAckResult(true);
    switch (req.Method)
    {
        case ProtocolConstants.Methods.ServerGetState:
            result = new ServerState(ServerMode.InProspect, "MockOlympus", players.Count, 8,
                (long)(DateTimeOffset.UtcNow - startedAt).TotalSeconds, "icarus-mock-2026");
            break;
        case ProtocolConstants.Methods.PlayersList:
            result = new ListPlayersResult(players.Values.ToList());
            break;
        case ProtocolConstants.Methods.ServerBroadcast:
        {
            var p = req.Params?.Deserialize<BroadcastParams>(ProtocolJson.Options);
            Console.WriteLine($"[BROADCAST] {p?.Message}");
            break;
        }
        case ProtocolConstants.Methods.ServerLog:
        {
            var p = req.Params?.Deserialize<ServerLogParams>(ProtocolJson.Options);
            Console.WriteLine($"[SERVER-LOG/{p?.Level?.ToUpperInvariant()}] [{p?.Category}] {p?.Message}");
            break;
        }
        case ProtocolConstants.Methods.PlayerSendMessage:
        {
            var p = req.Params?.Deserialize<SendMessageParams>(ProtocolJson.Options);
            Console.WriteLine($"[WHISPER -> {p?.SteamId}] {p?.Message}");
            break;
        }
        case ProtocolConstants.Methods.PlayerKick:
        {
            var p = req.Params?.Deserialize<KickParams>(ProtocolJson.Options);
            var target = players.Values.FirstOrDefault(x => x.SteamId == p?.SteamId);
            if (target is not null) players.TryRemove(target.Name, out _);
            Console.WriteLine($"[KICK] {p?.SteamId}: {p?.Reason}");
            break;
        }
        case ProtocolConstants.Methods.PlayerSetAdminFlag:
        {
            var p = req.Params?.Deserialize<SetAdminFlagParams>(ProtocolJson.Options);
            Console.WriteLine($"[ADMIN-FLAG] {p?.SteamId}: {p?.Flag}={(p?.Enabled == true ? "ON" : "OFF")}");
            break;
        }
        case ProtocolConstants.Methods.PlayerJump:
        {
            var p = req.Params?.Deserialize<JumpParams>(ProtocolJson.Options);
            var dist = p?.DistanceMeters ?? 30f;
            Console.WriteLine($"[JUMP] {p?.SteamId}: {dist:0.#}m");
            result = new JumpResult(true, false, dist, Vector3.Zero);
            break;
        }
        case ProtocolConstants.Methods.PlayerSetHealth:
        {
            var p = req.Params?.Deserialize<SetHealthParams>(ProtocolJson.Options);
            Console.WriteLine($"[HEALTH] {p?.SteamId}: {p?.Action}");
            break;
        }
        case ProtocolConstants.Methods.PlayerSetSpeed:
        {
            var p = req.Params?.Deserialize<SetSpeedParams>(ProtocolJson.Options);
            Console.WriteLine($"[SPEED] {p?.SteamId}: {p?.Multiplier:0.##}x");
            break;
        }
        case ProtocolConstants.Methods.PlayerGetInventory:
        {
            var p = req.Params?.Deserialize<GetInventoryParams>(ProtocolJson.Options);
            Console.WriteLine($"[INVSEE] {p?.SteamId}");
            result = new InventoryResult(p?.SteamId ?? "unknown", 0, []);
            break;
        }
        case ProtocolConstants.Methods.PlayerClearInventory:
        {
            var p = req.Params?.Deserialize<ClearInventoryParams>(ProtocolJson.Options);
            Console.WriteLine($"[CLEARINV] {p?.SteamId}");
            result = new SimpleAckResult(true, 1);
            break;
        }
        case ProtocolConstants.Methods.PlayerBan:
        {
            var p = req.Params?.Deserialize<BanParams>(ProtocolJson.Options);
            Console.WriteLine($"[BAN] {p?.SteamId}: {p?.Reason}");
            break;
        }
        case ProtocolConstants.Methods.PlayerUnban:
        {
            var p = req.Params?.Deserialize<UnbanParams>(ProtocolJson.Options);
            Console.WriteLine($"[UNBAN] {p?.SteamId}");
            break;
        }
        case ProtocolConstants.Methods.ServerSetTime:
        {
            var p = req.Params?.Deserialize<SetTimeParams>(ProtocolJson.Options);
            var h = p?.Hours >= 0 ? p.Hours : 12f;
            Console.WriteLine($"[TIME] {h:0.##}h");
            result = new TimeOfDayResult(true, MathF.Floor(h), (h - MathF.Floor(h)) * 60f, 0f);
            break;
        }
        case ProtocolConstants.Methods.BridgeSetInterceptRules:
        {
            var p = req.Params?.Deserialize<SetInterceptRulesParams>(ProtocolJson.Options);
            rules = p?.Rules.ToList() ?? [];
            Console.WriteLine($"[RULES] Installed {rules.Count} intercept rule(s).");
            result = new SimpleAckResult(true, rules.Count);
            break;
        }
    }

    var resp = new JsonRpcResponse(req.Id, JsonSerializer.SerializeToElement(result, ProtocolJson.Options));
    await SendTextAsync(JsonSerializer.Serialize(resp, ProtocolJson.Options));
}

Task SendNotificationAsync<TPayload>(string method, TPayload payload)
{
    var el = JsonSerializer.SerializeToElement(payload, ProtocolJson.Options);
    var note = new JsonRpcNotification(method, el);
    return SendTextAsync(JsonSerializer.Serialize(note, ProtocolJson.Options));
}

async Task SendTextAsync(string text)
{
    var socket = activeSocket;
    if (socket is null || socket.State != WebSocketState.Open) return;
    var bytes = Encoding.UTF8.GetBytes(text);
    await sendLock.WaitAsync();
    try { await socket.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None); }
    finally { sendLock.Release(); }
}
