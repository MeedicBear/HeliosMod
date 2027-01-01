using System.Text.Json;
using System.Text.Json.Serialization;

namespace HeliosMod.Protocol;

public static class ProtocolJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };
}

public sealed record JsonRpcRequest(
    string Id,
    string Method,
    JsonElement? Params = null,
    string Jsonrpc = "2.0");

public sealed record JsonRpcNotification(
    string Method,
    JsonElement? Params = null,
    string Jsonrpc = "2.0");

public sealed record JsonRpcError(
    int Code,
    string Message,
    JsonElement? Data = null);

public sealed record JsonRpcResponse(
    string Id,
    JsonElement? Result = null,
    JsonRpcError? Error = null,
    string Jsonrpc = "2.0");
