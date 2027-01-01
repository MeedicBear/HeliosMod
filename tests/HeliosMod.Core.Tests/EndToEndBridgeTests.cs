using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using HeliosMod.Core.Bridge;
using HeliosMod.Core.Commands;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Events;
using HeliosMod.Core.Permissions;
using HeliosMod.Core.Plugins;
using HeliosMod.Protocol;
using HeliosMod.Protocol.Events;
using HeliosMod.Protocol.Models;
using HeliosMod.Protocol.Rpc;
using HeliosMod.Sdk.Events;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace HeliosMod.Core.Tests;

public sealed class EndToEndBridgeTests
{
    [Fact]
    public async Task DynamicCoreAdminPlugin_HandlesJoinAndCommandsOverLoopbackWebSocket()
    {
        var port = GetFreePort();
        const string token = "test-secret-token";
        var tempRoot = Path.Combine(Path.GetTempPath(), $"helios-e2e-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempRoot);

        using var listener = new HttpListener();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/bridge/");
        listener.Start();

        var receivedBroadcasts = new ConcurrentQueue<string>();
        var receivedMessages = new ConcurrentQueue<SendMessageParams>();
        var rulesReceived = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var alice = new PlayerInfo("76561198000000001", "Alice", new Vector3(10, 20, 30), true, DateTimeOffset.UtcNow);
        var players = new List<PlayerInfo> { alice };
        var serverCts = new CancellationTokenSource();
        WebSocket? serverSocket = null;
        var wsSendLock = new SemaphoreSlim(1, 1);

        var serverTask = Task.Run(async () =>
        {
            var httpCtx = await listener.GetContextAsync();
            Assert.Equal($"Bearer {token}", httpCtx.Request.Headers["Authorization"]);
            var wsCtx = await httpCtx.AcceptWebSocketAsync(null);
            serverSocket = wsCtx.WebSocket;

            await SendJsonAsync(serverSocket, wsSendLock, new JsonRpcNotification(
                ProtocolConstants.Events.BridgeHello,
                JsonSerializer.SerializeToElement(new BridgeHelloEvent(
                    ProtocolConstants.ProtocolVersion, "0.1.0-test", "icarus-test", "live",
                    new() { ["ProcessEvent"] = true }, ["rpc", "interceptRules"]), ProtocolJson.Options)));

            var buf = new byte[16 * 1024];
            using var ms = new MemoryStream();
            while (serverSocket.State == WebSocketState.Open && !serverCts.IsCancellationRequested)
            {
                ms.SetLength(0);
                WebSocketReceiveResult r;
                try
                {
                    do
                    {
                        r = await serverSocket.ReceiveAsync(buf, serverCts.Token);
                        if (r.MessageType == WebSocketMessageType.Close) return;
                        ms.Write(buf, 0, r.Count);
                    } while (!r.EndOfMessage);
                }
                catch { return; }

                var req = JsonSerializer.Deserialize<JsonRpcRequest>(
                    Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length), ProtocolJson.Options);
                if (req is null) continue;

                object result = new SimpleAckResult(true);
                switch (req.Method)
                {
                    case ProtocolConstants.Methods.BridgeSetInterceptRules:
                        rulesReceived.TrySetResult(true);
                        result = new SimpleAckResult(true, 1);
                        break;
                    case ProtocolConstants.Methods.ServerGetState:
                        result = new ServerState(ServerMode.InProspect, "TestOlympus", players.Count, 8, 12, "icarus-test");
                        break;
                    case ProtocolConstants.Methods.PlayersList:
                        result = new ListPlayersResult(players);
                        break;
                    case ProtocolConstants.Methods.ServerBroadcast:
                    {
                        var p = req.Params!.Value.Deserialize<BroadcastParams>(ProtocolJson.Options)!;
                        receivedBroadcasts.Enqueue(p.Message);
                        break;
                    }
                    case ProtocolConstants.Methods.PlayerSendMessage:
                    {
                        var p = req.Params!.Value.Deserialize<SendMessageParams>(ProtocolJson.Options)!;
                        receivedMessages.Enqueue(p);
                        break;
                    }
                }

                await SendJsonAsync(serverSocket, wsSendLock,
                    new JsonRpcResponse(req.Id, JsonSerializer.SerializeToElement(result, ProtocolJson.Options)));
            }
        });

        try
        {
            var pluginDir = FindCoreAdminOutputDir();
            var cfg = Options.Create(new DaemonConfig
            {
                BridgeUrl = $"ws://127.0.0.1:{port}/bridge",
                BridgeAuthToken = token,
                PluginsDirectory = pluginDir,
                DataDirectory = Path.Combine(tempRoot, "data"),
                PermissionsFile = Path.Combine(tempRoot, "permissions.json"),
                CommandPrefix = "/"
            });

            var events = new EventBus(NullLogger<EventBus>.Instance);
            var consoleCommands = new ConcurrentQueue<string>();
            using var consoleSub = events.Subscribe<ConsoleCommandEvent>((evt, _) =>
            {
                consoleCommands.Enqueue(evt.RawCommand);
                return Task.CompletedTask;
            });
            var perms = new JsonPermissionService(cfg);
            await perms.AddPlayerToRoleAsync(alice.SteamId, "admin");
            var commands = new CommandService(perms, cfg, NullLogger<CommandService>.Instance);
            await using var bridge = new WebSocketBridgeClient(cfg, events, commands, NullLogger<WebSocketBridgeClient>.Instance);
            var server = new HeliosServerProxy(bridge);
            var pluginManager = new PluginManager(cfg, server, events, commands, perms, NullLoggerFactory.Instance);

            var loaded = await pluginManager.LoadFromDirectoryAsync(pluginDir);
            Assert.Equal("helios.core-admin", loaded.Manifest.Id);
            Assert.NotEmpty(commands.GetCommands());

            await bridge.StartAsync();
            await rulesReceived.Task.WaitAsync(TimeSpan.FromSeconds(5));

            // 1. Player joins -> CoreAdmin broadcasts welcome
            await SendJsonAsync(serverSocket!, wsSendLock, new JsonRpcNotification(
                ProtocolConstants.Events.PlayerJoined,
                JsonSerializer.SerializeToElement(new PlayerJoinedPayload(alice), ProtocolJson.Options)));

            // 2. Player runs /players
            await SendJsonAsync(serverSocket!, wsSendLock, new JsonRpcNotification(
                ProtocolConstants.Events.PlayerCommand,
                JsonSerializer.SerializeToElement(new PlayerCommandPayload(alice, "/players", "players", []), ProtocolJson.Options)));

            // 3. Player (admin) runs /say hello world
            await SendJsonAsync(serverSocket!, wsSendLock, new JsonRpcNotification(
                ProtocolConstants.Events.PlayerCommand,
                JsonSerializer.SerializeToElement(new PlayerCommandPayload(alice, "/say hello world", "say", ["hello", "world"]), ProtocolJson.Options)));

            // 4. Server console types 'status'
            await SendJsonAsync(serverSocket!, wsSendLock, new JsonRpcNotification(
                ProtocolConstants.Events.ConsoleCommand,
                JsonSerializer.SerializeToElement(new ConsoleCommandPayload("status"), ProtocolJson.Options)));

            await WaitForAsync(() =>
                bridge.CurrentState.Mode == ServerMode.InProspect &&
                bridge.CurrentState.ServerBuild == "icarus-test" &&
                receivedBroadcasts.Any(b => b.Contains("Alice joined")) &&
                receivedBroadcasts.Any(b => b.Contains("[Admin] hello world")) &&
                receivedMessages.Any(m => m.Message.Contains("Online (1): Alice")) &&
                consoleCommands.Any(c => c == "status"),
                TimeSpan.FromSeconds(5));

            Assert.True(await pluginManager.UnloadPluginAsync("helios.core-admin"));
            Assert.Empty(commands.GetCommands());
        }
        finally
        {
            await serverCts.CancelAsync();
            listener.Stop();
            try { await serverTask.WaitAsync(TimeSpan.FromSeconds(2)); } catch { }
            wsSendLock.Dispose();
            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
        }
    }

    private static string FindCoreAdminOutputDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "HeliosMod.sln")))
        {
            dir = dir.Parent;
        }
        Assert.NotNull(dir);
        var config = AppContext.BaseDirectory.Contains("Release", StringComparison.OrdinalIgnoreCase) ? "Release" : "Debug";
        var path = Path.Combine(dir!.FullName, "plugins", "HeliosMod.Plugin.CoreAdmin", "bin", config, "net9.0");
        Assert.True(Directory.Exists(path), $"Expected compiled CoreAdmin plugin at {path}");
        return path;
    }

    private static int GetFreePort()
    {
        using var tcp = new TcpListener(IPAddress.Loopback, 0);
        tcp.Start();
        return ((IPEndPoint)tcp.LocalEndpoint).Port;
    }

    private static async Task SendJsonAsync<T>(WebSocket socket, SemaphoreSlim sendLock, T payload)
    {
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload, ProtocolJson.Options));
        await sendLock.WaitAsync();
        try { await socket.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None); }
        finally { sendLock.Release(); }
    }

    private static async Task WaitForAsync(Func<bool> predicate, TimeSpan timeout)
    {
        var deadline = DateTimeOffset.UtcNow + timeout;
        while (DateTimeOffset.UtcNow < deadline)
        {
            if (predicate()) return;
            await Task.Delay(25);
        }
        Assert.True(predicate(), "Timed out waiting for expected bridge messages.");
    }
}
