using HeliosMod.Protocol.Models;

namespace HeliosMod.Core.Bridge;

public interface IBridgeConnection : IAsyncDisposable
{
    bool IsConnected { get; }
    ServerState CurrentState { get; }
    string ServerBuild { get; }
    IReadOnlyDictionary<string, bool> SymbolsResolved { get; }

    Task StartAsync(CancellationToken cancellationToken = default);
    Task StopAsync(CancellationToken cancellationToken = default);
    Task<TResult> SendRequestAsync<TParams, TResult>(string method, TParams parameters, CancellationToken cancellationToken = default);
    Task SendNotificationAsync<TParams>(string method, TParams parameters, CancellationToken cancellationToken = default);
}

public sealed class BridgeRpcException(int code, string message) : Exception($"Bridge RPC error {code}: {message}")
{
    public int Code { get; } = code;
}
