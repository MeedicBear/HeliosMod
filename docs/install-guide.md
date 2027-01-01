# HeliosMod Install & Configuration Guide

**Audience:** Server Owners & Hosting Administrators

This guide covers installing pre-built **HeliosMod** packages on managed Windows game hosts, Pterodactyl/Pelican (Linux + Wine), standalone Windows dedicated servers, and Docker Compose, plus configuring permissions, plugins, Discord integration, scheduled ops, and auto-updates.

## Prerequisites

- **Icarus Dedicated Server** (Steam App ID `2089300`)
- **Windows Server / Windows 10+** (or **Linux + Wine** with `WINEDLLOVERRIDES="dwmapi=n,b"`)
- Players join with a standard **unmodified Icarus client** — no client mods required.

---

## 1. Choose Your Installation Method

Download pre-built packages from [**GitHub Releases**](https://github.com/MeedicBear/HeliosMod/releases/latest):

| Host Type | Release Package | Runtime Requirements |
| :--- | :--- | :--- |
| **Managed Windows Game Host (Recommended)** | `HeliosMod-v1.0.0-managed-win64.zip` | None — single-file self-contained `HeliosMod.Daemon.exe` |
| **Pterodactyl / Pelican (Linux + Wine)** | `HeliosMod-v1.0.0-pterodactyl.zip` + [`egg-icarus-heliosmod.json`](../pterodactyl/egg-icarus-heliosmod.json) | None — single-file native `linux-x64` daemon |
| **Standalone Windows Server** | `HeliosMod-v1.0.0-win64.zip` | **.NET 9 Runtime** |
| **Docker Compose (Linux + Wine)** | [`docker/docker-compose.yml`](../docker/docker-compose.yml) | Docker + Compose |

### Option A: Managed Windows Game Hosts *(Recommended — Zero CLI / FTP Drop-In)*

Ideal when your host only gives you FTP or a panel file manager.

1. **Stop** your Icarus server.
2. Extract the **contents** of `HeliosMod-v1.0.0-managed-win64.zip` directly into:
   ```text
   <IcarusServer>\Icarus\Binaries\Win64\
   ```
   Resulting directory layout:
   ```text
   Icarus\Binaries\Win64\
   ├── dwmapi.dll              # 118-ordinal proxy auto-loaded by IcarusServer
   ├── helios_bridge.dll       # Native UE 4.27 bridge + WS server + daemon supervisor
   └── helios\
       ├── appsettings.json    # Admin API, ops, item catalog, auto-updater config
       ├── bridge.json         # Loopback WS port (0 = auto), log rotation, autoStartDaemon
       ├── signatures.json     # AOB + PDB fallback definitions for Icarus patches
       ├── permissions.json    # Created automatically on first boot
       ├── configs\            # Per-plugin configs, saved warps/homes/jail, SQLite DBs
       ├── logs\               # helios_bridge.log, helios_daemon.log, audit.log
       ├── backups\            # Prospect zip backups
       ├── plugins\            # Bundled + custom third-party plugin folders
       └── daemon\             # Single-file HeliosMod.Daemon.exe (8 files total)
   ```
3. *(Optional)* Change `AdminApiToken` in `helios\appsettings.json` to a strong secret. Leave `authToken` in `helios\bridge.json` set to `"auto"` — the bridge generates a fresh 256-bit token every boot and passes it directly to the child daemon.
4. **Start** your server normally.
   - `dwmapi.dll` loads `helios_bridge.dll`, applies any staged auto-update (or rolls back if the previous boot failed), and launches `HeliosMod.Daemon.exe` inside a **Windows Job Object (`KILL_ON_JOB_CLOSE`)**.
   - Stopping or killing your server automatically stops the daemon (zero orphan processes).

### Option B: Pterodactyl / Pelican Panel *(Linux + Wine)*

1. Import [`pterodactyl/egg-icarus-heliosmod.json`](../pterodactyl/egg-icarus-heliosmod.json) under **Admin → Nests → Import Egg**.
   - The egg enforces `WINEDLLOVERRIDES="dwmapi=n,b"` in both the variable and startup command.
   - It performs atomic pre-load update swaps and crash rollbacks before starting Wine.
   - It runs the native `linux-x64` `HeliosMod.Daemon` alongside Wine with clean `trap EXIT INT TERM` shutdown.
2. Either set **`HeliosMod Download URL`** in the panel variables before installing, **or** extract `HeliosMod-v1.0.0-pterodactyl.zip` into `/home/container/Icarus/Binaries/Win64/` (the egg automatically runs `chmod +x` on `helios/daemon-linux/HeliosMod.Daemon`).
3. Set strong secrets for **`HeliosMod Bridge Token`** and **`HeliosMod Admin API Token`**, then click **Start**.

### Option C: Standalone Windows Server

Requires the **.NET 9 Runtime**.

1. Copy the contents of `server-dropin\` from `HeliosMod-v1.0.0-win64.zip` into `<IcarusServer>\Icarus\Binaries\Win64\`.
2. Set matching tokens in `bridge.json` (`authToken`) and `daemon\appsettings.json` (`BridgeAuthToken`), and set a strong `AdminApiToken`.
3. Start `IcarusServer-Win64-Shipping.exe`, then run `.\start-daemon.ps1`.

### Option D: Docker Compose *(Linux + Wine)*

1. Place `dwmapi.dll`, `helios_bridge.dll`, `bridge.json`, and `signatures.json` into `icarus-data/Icarus/Binaries/Win64/`.
2. Launch with [`docker/docker-compose.yml`](../docker/docker-compose.yml):
   ```bash
   HELIOS_BRIDGE_TOKEN=your-secret HELIOS_ADMIN_TOKEN=your-admin-secret \
     docker compose -f docker/docker-compose.yml up -d --build
   ```
   The daemon container uses `network_mode: "service:icarus-server"` to share loopback (`ws://127.0.0.1:27845/bridge`) while mounting `./helios-configs`, `./helios-plugins`, and `./permissions.json`.

---

## 2. Verifying Your Install

Check the live server console or `helios\logs\helios_bridge.log` + `helios\logs\helios_daemon.log` for the startup banner and:

```text
Prospect loaded - HeliosMod ready (4 plugins, 60 commands). Type 'help' for commands.
```

---

## 3. Configuration Reference

### `helios\bridge.json` (Native Bridge)

| Key | Default | Description |
| :--- | :--- | :--- |
| `bindAddress` | `"127.0.0.1"` | Loopback interface for bridge WebSocket |
| `port` | `27845` | Bridge WebSocket port (`0` requests an OS-assigned ephemeral port; with `autoStartDaemon: true`, port conflicts automatically fall back to `0`) |
| `path` | `"/bridge"` | WebSocket upgrade path |
| `authToken` | `"auto"` | `"auto"` generates a random 256-bit token every boot and passes it to the managed child daemon |
| `chainLoadDll` | `""` | Optional DLL path to chain-load after `helios_bridge.dll` |
| `heartbeatIntervalMs` | `5000` | Heartbeat event interval in milliseconds |
| `autoStartDaemon` | `true` *(managed)* / `false` *(ptero)* | Supervise `HeliosMod.Daemon` inside a Windows Job Object |
| `daemonExecutable` | `"helios/daemon/HeliosMod.Daemon.exe"` | Relative or absolute daemon executable path |
| `daemonWorkingDir` | `"helios"` | Working directory for daemon configs/logs/plugins |
| `daemonRestartDelayMs` | `3000` | Delay before restarting a crashed daemon |
| `daemonMaxRestarts` | `10` | Maximum automatic restart attempts |
| `maxLogSizeMb` | `5` | Rotate `helios_bridge.log` when exceeding this size (MB) |
| `maxLogFiles` | `5` | Number of rotated bridge log backups to keep |

### `helios\appsettings.json` (Daemon)

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.Hosting.Lifetime": "Warning"
    }
  },
  "Helios": {
    "BridgeUrl": "ws://127.0.0.1:27845/bridge",
    "BridgeAuthToken": "auto-injected-by-bridge",
    "ReconnectDelayMs": 2000,
    "RpcTimeoutMs": 5000,
    "PluginsDirectory": "plugins",
    "DataDirectory": "configs",
    "PermissionsFile": "permissions.json",
    "CommandPrefix": "/",
    "AdminApiEnabled": true,
    "AdminApiUrl": "http://127.0.0.1:27846/",
    "AdminApiToken": "change-me-admin-token",
    "ProspectsDirectory": "",
    "BackupsDirectory": "backups",
    "MaxBackupsToKeep": 15,
    "DataPakPath": "",
    "WatchPluginsForChanges": false,
    "AuditLogEnabled": true,
    "LogsDirectory": "logs",
    "MaxLogFileSizeBytes": 5242880,
    "MaxRetainedLogFiles": 5,
    "ScheduledBackups": {
      "Enabled": false,
      "IntervalMinutes": 60,
      "MaxBackupsToKeep": 24,
      "NotifyPlayers": true
    },
    "ScheduledRestarts": {
      "Enabled": false,
      "IntervalHours": 0,
      "DailyUtcTimes": [],
      "WarningMinutes": [15, 10, 5, 3, 1],
      "SaveBeforeRestart": true,
      "Reason": "Scheduled server restart"
    },
    "AutoUpdate": {
      "Mode": "Notify",
      "ManifestUrl": "",
      "Channel": "stable",
      "CheckOnStartup": true,
      "CheckIntervalMinutes": 360,
      "RequireSignature": false,
      "TrustedPublicKeyPem": ""
    }
  }
}
```

- **`DataPakPath`:** Leave blank to auto-detect `Icarus\Content\Data\data.pak` (powers `/finditem` and fuzzy `/give` across all 3,232 items).
- **`WatchPluginsForChanges`:** Set `true` to auto-reload plugins 1.5s after editing DLLs in `helios\plugins\` or JSON files in `helios\configs\`.
- **`AuditLogEnabled`:** Writes structured JSONL entries for every console and privileged command to `helios\logs\audit.log`.
- **`ScheduledBackups`:** Saves the prospect, zips it into `helios\backups\`, and prunes old `auto` snapshots beyond `ScheduledBackups.MaxBackupsToKeep`.
- **`ScheduledRestarts`:** Accepts `IntervalHours` and/or `DailyUtcTimes` (e.g. `["04:00", "16:00"]`), broadcasts countdown warnings, saves the prospect, and exits cleanly so your host panel restarts the server.
- **`AutoUpdate.Mode`:** `Off` | `Notify` | `SignaturesOnly` | `Full`. Enable `RequireSignature: true` and paste the release ECDSA P-256 public key into `TrustedPublicKeyPem` for cryptographic verification.

### `helios\permissions.json` (Admins & Roles)

Run in the server console to grant yourself admin immediately:

```text
perm role add <YourSteamID64> admin
```

To grant homes, warps, and MOTD to regular players:

```text
perm grant default home.*
perm grant default core.warp
perm grant default core.motd
```

### Plugin Configs (`helios\configs\`)

Edit any JSON file and apply changes live without restarting using `reload <plugin-id>` in the server console:

| Plugin ID | Files | Reload Command |
| :--- | :--- | :--- |
| `helios.core-admin` | `motd.json`, `warps.json`, `jail.json` | `reload helios.core-admin` |
| `helios.discord-bridge` | `config.json` | `reload helios.discord-bridge` |
| `helios.starter-kits` | `kits.json`, `claims.json` | `reload helios.starter-kits` |
| `helios.teleport-home` | `config.json`, `homes.json` | `reload helios.teleport-home` |

#### Discord Bridge Example (`helios\configs\helios.discord-bridge\config.json`)

Supports **outbound webhooks**, **two-way Bot Gateway v10**, or both together:

```json
{
  "webhookUrl": "https://discord.com/api/webhooks/...",
  "username": "HeliosMod",
  "relayChat": true,
  "relayJoinLeave": true,
  "relayDeaths": true,
  "botToken": "",
  "channelId": "",
  "adminChannelId": "",
  "commandPrefix": "!",
  "relayDiscordChatToGame": true,
  "allowDiscordCommands": true,
  "allowedAdminUserIds": [],
  "allowedAdminRoleIds": []
}
```

When `botToken` is set, enable **Message Content Intent** in the Discord Developer Portal. Messages in `channelId` relay into game chat as `[Discord] <Name>: <Message>`, and users matching `allowedAdminUserIds` or `allowedAdminRoleIds` can run `!players`, `!status`, `!say <msg>`, `!backup`, `!kick ...`, etc. in `adminChannelId`.

---

## 4. HTTP Admin / RCON API

Default URL: `http://127.0.0.1:27846/`. All `/api/*` endpoints require `Authorization: Bearer <AdminApiToken>`.

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/health` | Unauthenticated liveness & `bridgeConnected` check |
| `GET` | `/api/state` | Server build, `symbolsResolved` map, and `ServerState` |
| `GET` | `/api/players` | Connected players with live coordinates |
| `GET` | `/api/plugins` | Loaded plugins and manifests |
| `POST` | `/api/command` | Run any command: `{"command": "say Restarting in 5m"}` |

```powershell
Invoke-RestMethod -Method Post -Uri http://127.0.0.1:27846/api/command `
  -Headers @{ Authorization = "Bearer change-me-admin-token" } `
  -ContentType "application/json" `
  -Body '{"command":"status"}'
```

---

## 5. Logs, Updates & Troubleshooting

- **Logs:**
  - `helios\logs\helios_bridge.log` — Native bridge startup, symbol resolution/self-healing, WebSocket state (auto-rotated).
  - `helios\logs\helios_daemon.log` — Plugin loading, commands, scheduled ops, auto-updater (auto-rotated).
  - `helios\logs\audit.log` — JSONL audit log of console and privileged commands (auto-rotated).
  - `Icarus\Saved\Logs\Icarus.log` — Vanilla UE4 log including `LogHeliosMod` lines.
- **Updates:** Use `/update status`, `/update check`, `/update download`, `/update sigs`, or `/update rollback`. Staged updates never overwrite `helios\configs\`, `permissions.json`, `backups\`, `appsettings.json`, `bridge.json`, or custom third-party plugins.
- **Clean uninstall:** Stop the server and remove `dwmapi.dll`, `helios_bridge.dll`, and `helios\` from `Icarus\Binaries\Win64\`.
- **Item Row IDs:** See the [Complete Item Reference](items.md) for all 3,232 `D_ItemsStatic` items.
