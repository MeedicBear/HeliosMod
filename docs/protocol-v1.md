# HeliosMod Bridge Protocol v1

**Audience:** Plugin Developers & External Bridge / Tooling Integrators

- **Protocol Version:** `1.0`
- **Transport:** WebSocket (RFC 6455) over loopback TCP
- **Endpoint:** `ws://127.0.0.1:<port>/bridge` (default `27845`; supports `0` / automatic ephemeral port fallback)
- **Authentication:** HTTP upgrade header `Authorization: Bearer <authToken>` (missing/invalid token receives `HTTP/1.1 401 Unauthorized` before upgrade)
- **Framing:** UTF-8 JSON-RPC 2.0 text frames (`camelCase` property names, nulls omitted on write)

---

## 1. Handshake

Immediately after upgrade, the bridge emits `bridge.hello` (and emits it again once dynamic gameplay symbols finish resolving):

```json
{
  "jsonrpc": "2.0",
  "method": "bridge.hello",
  "params": {
    "protocolVersion": "1.0",
    "bridgeVersion": "1.0.0",
    "serverBuild": "27490109 (3.1.2.161811-rel-Ursa)",
    "mode": "live",
    "symbolsResolved": {
      "GUObjectArray": true,
      "GNames": true,
      "ProcessEvent": true,
      "UWorldTick": true,
      "GLog": true
    },
    "capabilities": ["rpc", "interceptRules", "heartbeat", "ue4Reflection", "gameThreadQueue", "playerEvents", "playerRpc"]
  }
}
```

On connect, the daemon pushes declarative prefix rules via `bridge.setInterceptRules` (default: intercept `/` on `player.chat` with `suppressOriginal: true`).

---

## 2. Events (Bridge → Daemon Notifications — 14 Events)

Notifications omit `id` and expect no reply.

| Method | Params | Description |
| :--- | :--- | :--- |
| `bridge.hello` | `BridgeHelloEvent` | Handshake, build string, `mode` (`live`/`diagnostic`), `symbolsResolved` |
| `player.joined` | `{ player: PlayerInfo }` | Player completed login (`K2_PostLogin`) |
| `player.left` | `{ steamId, name, reason }` | Player disconnected (`K2_OnLogout`) |
| `player.chat` | `{ player: PlayerInfo, message, channel }` | Non-intercepted chat message |
| `player.command` | `{ player: PlayerInfo, rawMessage, commandName, args }` | Intercepted command message |
| `console.command` | `{ rawCommand }` | Line entered in interactive server console (`CONIN$`) |
| `player.died` | `{ steamId, name, cause, position }` | Player death (`OnServer_PlayerDeath`) |
| `prospect.stateChanged` | `{ state, prospectName }` | Transition between `Offline`, `Lobby`, `InProspect` |
| `server.heartbeat` | `{ state, playerCount, maxPlayers, uptimeSeconds, tickRate }` | Periodic server health snapshot |
| `creature.killed` | `{ creatureClass, creatureName, position }` | Optional hook: `IcarusNPCCharacter:OnActorDeath` |
| `item.crafted` | `{ itemRowName, count, crafterSteamId? }` | Optional hook: `CraftingSubsystem:BroadcastCraftedItemDelegate` |
| `structure.placed` | `{ structureType, position }` | Optional hook: `BuildingSubsystem:BroadcastBuildingPiecePlacedDelegate` |
| `structure.removed` | `{ structureType, position }` | Optional hook: `BuildingSubsystem:BroadcastBuildingPieceRemovedDelegate` |
| `weather.changed` | `{ weatherEvent, source }` | Optional hook: `AddWeatherEvent` / `ForceStopAllWeatherEvents` |

---

## 3. RPC Methods (Daemon → Bridge Requests — 30 Methods)

Requests include a string `id` and receive a matching JSON-RPC response containing `result` or `error`.

### Server & Bridge RPCs (11)
| Method | Params | Result |
| :--- | :--- | :--- |
| `server.getState` | `{}` | `ServerState` |
| `server.broadcast` | `{ message }` | `{ ok: true }` |
| `server.log` | `{ level, category, message }` | *(notification or request)* `{ ok: true }` |
| `server.setTime` | `{ hours }` | `{ ok, hours, minutes, seconds }` |
| `server.setWeather` | `{ weather, steamId? }` | `{ ok, applied }` |
| `server.butcher` | `{ steamId?, radiusMeters }` | `{ ok, count }` |
| `server.spawnCreature` | `{ steamId, creature, count }` | `{ ok, count, className }` |
| `server.saveProspect` | `{}` | `{ ok }` |
| `server.shutdown` | `{ saveProspect, reason? }` | `{ ok: true }` *(exits server cleanly after 500ms)* |
| `bridge.setInterceptRules` | `{ rules: InterceptRule[] }` | `{ ok: true, count }` |
| `ue.callUFunction` | `{ objectPath, functionName, argsJson }` | `{ ok: true, resultJson }` *(schema inspection)* |

### Player RPCs (19)
| Method | Params | Result |
| :--- | :--- | :--- |
| `players.list` | `{}` | `{ players: PlayerInfo[] }` |
| `player.sendMessage` | `{ steamId, message }` | `{ ok: true }` |
| `player.teleport` | `{ steamId, position: Vector3 }` | `{ ok: true }` |
| `player.kick` | `{ steamId, reason }` | `{ ok: true }` |
| `player.ban` | `{ steamId, reason }` | `{ ok: true }` |
| `player.unban` | `{ steamId }` | `{ ok: true }` |
| `player.giveItem` | `{ steamId, itemRowName, count }` | `{ ok: true, count }` |
| `player.setAdminFlag` | `{ steamId, flag, enabled }` | `{ ok: true }` (`god`, `vanish`, `noclip`, `fly`, `freecraft`, `mapjump`, `freeze`, `mute`, `nointegrity`, `noshelter`) |
| `player.jump` | `{ steamId, distanceMeters? }` | `{ ok, hitSurface, distanceMeters, position }` |
| `player.setHealth` | `{ steamId, action }` | `{ ok: true }` (`heal`, `slay`) |
| `player.setSpeed` | `{ steamId, multiplier }` | `{ ok: true }` |
| `player.getInventory` | `{ steamId }` | `{ playerName, totalSlotsUsed, items: InventoryItemEntry[] }` |
| `player.clearInventory` | `{ steamId }` | `{ ok, count }` |
| `player.revive` | `{ steamId }` | `{ ok: true }` |
| `player.repair` | `{ steamId }` | `{ ok, count }` |
| `player.refill` | `{ steamId }` | `{ ok: true }` |
| `player.spectate` | `{ steamId, targetSteamId? }` | `{ ok, resultJson }` |
| `player.addXp` | `{ steamId, amount }` | `{ ok, count }` |
| `player.getDetails` | `{ steamId }` | `PlayerDetailsResult` |

---

## 4. Shared Types

```json
// Vector3
{ "x": 0.0, "y": 0.0, "z": 0.0 }

// PlayerInfo
{
  "steamId": "76561198000000000",
  "name": "Alice",
  "position": { "x": 100.0, "y": 200.0, "z": 50.0 },
  "isAdmin": false,
  "connectedAtUtc": "2027-01-01T00:00:00Z"
}

// InterceptRule
{
  "id": "default-commands",
  "eventType": "player.chat",
  "matchPrefix": "/",
  "suppressOriginal": true
}
```

---

## 5. Error Codes

| Code | Name | Meaning |
| :--- | :--- | :--- |
| `-32700` | `ParseError` | Invalid JSON |
| `-32600` | `InvalidRequest` | Invalid JSON-RPC envelope |
| `-32601` | `MethodNotFound` | Unknown RPC method |
| `-32602` | `InvalidParams` | Missing or malformed parameters |
| `-32603` | `InternalError` | Unexpected bridge error |
| `-32001` | `SymbolNotResolved` | Required UE 4.27 symbol missing (diagnostic mode or patch mismatch) |
| `-32002` | `PlayerNotFound` | No connected player matches `steamId` |
| `-32003` | `GameThreadTimeout` | Queued closure did not drain on UE game thread before timeout |
| `-32004` | `Unauthorized` | Missing or invalid bearer token |
