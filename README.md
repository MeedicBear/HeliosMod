# HeliosMod

**HeliosMod** is a drop-in server plugin and admin framework for **Icarus Dedicated Server** (Steam App ID `2089300`), inspired by **OpenMod** and **RocketMod**.

Upload the pre-built package into your server folder, start the server, and you get full admin tools, permissions, warps, homes, kits, Discord chat relay, backups, scheduled announcements, an interactive console, an HTTP Admin/RCON API, and hot-reloadable C# plugins — **without requiring players to install any client mods.**

### Why Server Owners Use HeliosMod
- **Zero-CLI drop-in:** Works on locked-down managed game hosts with FTP/file-manager access only. No startup flags to edit and no `.NET` install required with the managed package.
- **Crash-isolated:** Plugins run in a separate companion process (`HeliosMod.Daemon`), so a misbehaving plugin cannot crash your Icarus world.
- **Survives weekly Icarus updates:** Automatic local symbol self-healing, staged auto-updates, and automatic crash rollback keep your server running through weekly patches.
- **Vanilla client compatible:** Players join normally with an unmodified Icarus client.

---

## What It Allows

- **60 built-in commands** covering admin modes, moderation, teleportation, fuzzy item search & spawning, weather/time/creature control, inventory inspection, warps, jail, personal homes & TPA, starter kits, MOTD, scheduled announcements, prospect backups, graceful restarts, and Discord integration.
- **Role-Based Permissions (RBAC):** Hierarchical roles (`default`, `moderator`, `admin`) with wildcard permissions (`*`, `kits.*`, `home.*`), managed live via `/perm` or `helios\permissions.json`.
- **Interactive Server Console:** Type commands directly into the Icarus server console (`help`, `players`, `plugins`, `reload <plugin-id>`, `update`) with a clean startup banner and structured logging.
- **Hot-Reloadable Configs & Plugins:** Edit plugin JSON configs in `helios\configs\` and apply changes live with `reload <plugin-id>` — no server restart required. Plugins are shadow-copied on load so DLL files in `helios\plugins\` are never locked (optional `WatchPluginsForChanges` auto-reloads on edit).
- **Scheduled Ops, Log Rotation & Audit Trail:** Built-in interval auto-backups with retention pruning, scheduled graceful restart countdowns (`/restart`), automatic log rotation for `helios_bridge.log` / `helios_daemon.log`, and a structured JSONL `helios\logs\audit.log` of privileged commands.
- **Zero-Collision Bridge Networking:** Set `"port": 0` in `helios\bridge.json` (or rely on automatic fallback if `27845` is in use) when hosting multiple Icarus servers on the same machine.
- **HTTP Admin / RCON API:** Loopback REST API (`http://127.0.0.1:27846/`) for web dashboards, Discord bots, and server management panels.
- **Patch Resilience & Auto-Updater:** Multi-pattern AOB scanning with automatic local PDB self-healing (`signatures.cache.json`), configurable auto-update modes (`Off`, `Notify`, `SignaturesOnly`, `Full`), SHA-256 + optional ECDSA P-256 verification, and automatic rollback if a new release fails to finish booting.

---

## Installation

Download the pre-built release package matching your hosting setup from the [**GitHub Releases page**](https://github.com/MeedicBear/HeliosMod/releases/latest). No compiling or building is needed.

| Host Type | Package | Notes |
| --- | --- | --- |
| **Managed Windows Game Host (Recommended)** | `HeliosMod-v1.0.0-managed-win64.zip` | FTP drag-and-drop only, zero CLI edits, `.NET` runtime bundled |
| **Pterodactyl / Pelican (Linux + Wine)** | `HeliosMod-v1.0.0-pterodactyl.zip` + [egg-icarus-heliosmod.json](pterodactyl/egg-icarus-heliosmod.json) | Auto-sets `WINEDLLOVERRIDES="dwmapi=n,b"` and runs native Linux daemon |
| **Standalone Windows Server** | `HeliosMod-v1.0.0-win64.zip` | Self-hosted Windows PC/VPS (requires **.NET 9 Runtime**) |
| **Docker Compose (Linux + Wine)** | [docker-compose.yml](docker/docker-compose.yml) | Sidecar container setup with mounted config/plugin volumes |

### Option 1: Managed Windows Game Hosts (Recommended)

Ideal for rented game hosts where you only have FTP / panel file-manager access.

1. **Stop** your Icarus server.
2. Download `HeliosMod-v1.0.0-managed-win64.zip` and extract its **contents** directly into:
   ```text
   <IcarusServer>\Icarus\Binaries\Win64\
   ```
   Your folder should look like this:
   ```text
   Icarus\Binaries\Win64\
   ├── dwmapi.dll
   ├── helios_bridge.dll
   └── helios\
       ├── appsettings.json
       ├── bridge.json
       ├── signatures.json
       ├── configs\
       ├── daemon\
       ├── logs\
       └── plugins\
           ├── core-admin\
           ├── discord-bridge\
           ├── starter-kits\
           └── teleport-home\
   ```
3. *(Optional)* Open `helios\appsettings.json` and change `AdminApiToken` to a strong secret if you plan to expose the Admin API. You do **not** need to change `authToken` in `helios\bridge.json` — it defaults to `"auto"` and generates a fresh random token every boot.
4. **Start** your server normally in your host panel.
   - `dwmapi.dll` automatically loads `helios_bridge.dll` and starts `helios\daemon\HeliosMod.Daemon.exe` inside a Windows Job Object.
   - Stopping or killing your server automatically stops `HeliosMod.Daemon.exe`.

### Option 2: Pterodactyl / Pelican (Linux + Wine)

1. Import [pterodactyl/egg-icarus-heliosmod.json](pterodactyl/egg-icarus-heliosmod.json) into your Pterodactyl or Pelican panel. The egg automatically enforces `WINEDLLOVERRIDES="dwmapi=n,b"`, runs the native `linux-x64` `HeliosMod.Daemon` alongside the Wine `IcarusServer`, and handles pre-load update/rollback swaps.
2. Either set `HELIOS_DOWNLOAD_URL` in the panel variables before running install, **or** extract the contents of `HeliosMod-v1.0.0-pterodactyl.zip` into `/home/container/Icarus/Binaries/Win64/` and make the daemon executable:
   ```bash
   chmod +x /home/container/Icarus/Binaries/Win64/helios/daemon-linux/HeliosMod.Daemon
   ```
3. Set strong values for `HELIOS_BRIDGE_TOKEN` and `HELIOS_ADMIN_TOKEN` in the panel variables and start the server.

### Option 3: Standalone Windows Dedicated Server & Docker

- **Standalone Windows** (requires **.NET 9 Runtime**): Extract `HeliosMod-v1.0.0-win64.zip`, copy the contents of `server-dropin\` into `Icarus\Binaries\Win64\`, set matching `authToken` in `bridge.json` and `BridgeAuthToken` in `daemon\appsettings.json`, start your Icarus server, and run `.\start-daemon.ps1`.
- **Docker Compose (Linux + Wine):** Use [docker/docker-compose.yml](docker/docker-compose.yml), which mounts `./helios-configs:/app/configs`, `./helios-plugins:/app/plugins`, and `./permissions.json:/app/permissions.json`.

### Verifying Your Install

Once the server boots, check the server console (or `helios\logs\helios_bridge.log` and `helios\logs\helios_daemon.log`) for the HeliosMod startup banner and:

```text
Prospect loaded - HeliosMod ready (4 plugins, 60 commands). Type 'help' for commands.
```

---

## First-Time Setup & Configuration

### Making Yourself Admin

Run this directly in the **server console**:

```text
perm role add <YourSteamID64> admin
```

Or edit `helios\permissions.json` (auto-created on first start) and replace the example SteamID with your own:

```json
{
  "roles": {
    "default": {
      "parents": [],
      "permissions": [
        "core.help",
        "core.players",
        "kits.*"
      ]
    },
    "moderator": {
      "parents": ["default"],
      "permissions": [
        "core.say",
        "core.kick"
      ]
    },
    "admin": {
      "parents": ["moderator"],
      "permissions": ["*"]
    }
  },
  "playerRoles": {
    "76561198000000000": ["admin"]
  }
}
```

To allow regular players to use homes, warps, or MOTD, grant them on the `default` role:

```text
perm grant default home.*
perm grant default core.warp
perm grant default core.motd
```

### Editing Plugin Settings (`helios\configs\`)

All plugin settings and saved data live under `helios\configs\<plugin-id>\`:

| Plugin ID | Config / Data Files | What They Control |
| --- | --- | --- |
| `helios.core-admin` | `motd.json`, `warps.json`, `jail.json` | Message of the Day, scheduled announcements, shared server warps, jail coordinates & jailed players |
| `helios.discord-bridge` | `config.json` | Outbound Discord webhook URL and optional two-way Discord Bot Gateway (`BotToken`, `ChannelId`, `AdminChannelId`, `!` commands) |
| `helios.starter-kits` | `kits.json`, `claims.json` | Kit items, cooldowns, and per-player claim history |
| `helios.teleport-home` | `config.json`, `homes.json` | Max homes per player, teleport cooldowns, and saved homes |

To apply config edits **live without restarting the server**, run `reload <plugin-id>` in the server console (for example):

```text
reload helios.discord-bridge
reload helios.starter-kits
reload helios.teleport-home
reload helios.core-admin
```

### Installing Additional Plugins

Drop any third-party plugin folder into `helios\plugins\<plugin-name>\` and restart the server. Use `plugins` in the console to list loaded plugins. Both custom plugins in `helios\plugins\` and your files in `helios\configs\` are preserved automatically during HeliosMod updates.

---

## Built-In Commands Reference (60 Commands)

All commands use the `/` prefix in-game (configurable via `CommandPrefix` in `helios\appsettings.json`). In the server console, the leading `/` is optional.

### General & Server Info

| Command | Aliases | Permission | Description |
| --- | --- | --- | --- |
| `/help [page\|command]` | `/?` | `core.help` | Lists available commands or shows usage for one command |
| `/players` | `/who`, `/list` | `core.players` | Lists connected players |
| `/status` | — | `core.players` | Displays bridge and server status |
| `/pos [player]` | `/coords`, `/loc` | `core.players` | Shows your or another player's world coordinates |
| `/motd [set <message>]` | — | `core.motd` | Shows or updates the Message of the Day |
| `/say <message>` | `/broadcast` | `core.say` | Broadcasts a message to all players |
| `/perm grant <role> <perm> \| /perm role <add\|remove> <steamId> <role>` | — | `core.perm` | Manages roles and permissions |

### Admin Movement & Modes

| Command | Aliases | Permission | Description |
| --- | --- | --- | --- |
| `/god [on\|off] [player]` | — | `admin.god` | Toggles god mode (invulnerability) |
| `/vanish [on\|off] [player]` | `/v` | `admin.vanish` | Toggles invisibility to other players |
| `/noclip [on\|off]` | `/ghost` | `admin.noclip` | Toggles flying with collision disabled |
| `/fly [on\|off]` | — | `admin.fly` | Toggles free-flight with collision enabled |
| `/jump [meters]` | `/j` | `admin.jump` | Teleports forward to where you are looking |
| `/mapjump [on\|off]` | `/mj` | `admin.mapjump` | Toggles teleporting whenever you place or move your personal map waypoint |
| `/speed <multiplier>` | — | `admin.speed` | Sets movement speed multiplier (`0.2` to `10`) |
| `/freecraft [on\|off]` | `/creative` | `admin.freecraft` | Toggles unlimited resources and unlocked recipes |
| `/spectate [player\|off]` | `/spec` | `admin.spectate` | Attaches your camera to another player (or returns to self) |
| `/tp <player \| x y z \| playerA playerB>` | — | `admin.tp` | Teleports to a player, coordinates, or player to player |
| `/tphere <player>` | `/bring` | `admin.tp` | Teleports another player to your location |

### Player Management & Moderation

| Command | Aliases | Permission | Description |
| --- | --- | --- | --- |
| `/heal [player]` | — | `admin.heal` | Restores full health to yourself or a player |
| `/refill [player]` | `/feed`, `/vitals` | `admin.refill` | Refills health, stamina, oxygen, water, and food |
| `/revive [player]` | — | `admin.revive` | Revives a downed/dead player and refills vitals |
| `/repair [player]` | — | `admin.repair` | Repairs all durable gear in a player's inventories |
| `/xp <amount> [player]` | `/givexp` | `admin.xp` | Grants character experience (XP) |
| `/finditem <query> [limit]` | `/item`, `/items`, `/searchitem` | `admin.give` | Searches the [D_ItemsStatic](docs/items.md) catalog by name or Row ID |
| `/give <item> [count] [player]` | `/i` | `admin.give` | Spawns an item by [D_ItemsStatic](docs/items.md) row ID or fuzzy display name |
| `/invsee <player> [page]` | `/inv` | `admin.invsee` | Inspects a player's live inventory slots |
| `/clearinv <player>` | `/ci` | `admin.clearinv` | Clears all items from a player's inventories |
| `/slay <player>` | `/kill` | `admin.slay` | Kills a target player immediately |
| `/whois <player>` | `/info` | `admin.whois` | Shows detailed player status, roles, vitals, and flags |
| `/kick <player> [reason]` | — | `core.kick` | Kicks a player by name or SteamID64 |
| `/ban <player> [reason]` | — | `admin.ban` | Bans a player by name or SteamID64 |
| `/unban <steamId>` | — | `admin.ban` | Unbans a player by SteamID64 |
| `/freeze <player> [on\|off]` | — | `admin.freeze` | Freezes or unfreezes a player in place |
| `/mute <player> [on\|off]` | — | `admin.mute` | Mutes or unmutes a player from global chat |
| `/setjail` | — | `admin.jail` | Sets the server jail location at your current position |
| `/jail <player> [reason]` | — | `admin.jail` | Sends a player to jail and freezes them |
| `/unjail <player>` | — | `admin.jail` | Releases a player from jail (returns them to their pre-jail position) |

### World, Building & Server Operations

| Command | Aliases | Permission | Description |
| --- | --- | --- | --- |
| `/time [0-24 \| dawn \| day \| noon \| sunset \| night]` | — | `admin.time` | Gets or sets the prospect time of day |
| `/weather <clear\|storm\|rain\|lightrain\|snow\|blizzard\|wind\|sandstorm\|row>` | — | `admin.weather` | Changes or clears active weather |
| `/butcher [radiusMeters]` | `/killall` | `admin.butcher` | Kills wild hostile/NPC creatures (skips mounts) |
| `/spawn <creature> [count]` | `/summon` | `admin.spawn` | Spawns creatures in front of you |
| `/nointegrity [on\|off]` | — | `admin.nointegrity` | Toggles building structural integrity checks |
| `/noshelter [on\|off]` | — | `admin.noshelter` | Toggles shelter requirement checks for crafting |
| `/backup [label]` | — | `admin.backup` | Saves the prospect and creates a zip backup snapshot |
| `/restart <minutes\|cancel\|status> [reason]` | — | `admin.restart` | Schedules, checks, or cancels a graceful server restart with countdowns |
| `/announce <add <msg>\|list\|remove <#>\|interval <sec>\|now>` | — | `admin.announce` | Manages scheduled server announcements |
| `/update [status\|check\|download\|sigs\|rollback]` | — | `admin.update` | Checks, stages, or rolls back HeliosMod updates |

### Warps, Homes & Teleport Requests

| Command | Aliases | Permission | Description |
| --- | --- | --- | --- |
| `/setwarp <name>` | — | `admin.setwarp` | Sets a shared server warp at your current location |
| `/warp <name>` | — | `core.warp` | Teleports you to a shared server warp |
| `/warps` | — | `core.warp` | Lists all shared server warps |
| `/delwarp <name>` | — | `admin.delwarp` | Deletes a shared server warp |
| `/sethome [name]` | — | `home.set` | Saves your current location as a home |
| `/home [name]` | — | `home.use` | Teleports to a saved home |
| `/homes` | — | `home.use` | Lists your saved homes |
| `/delhome <name>` | — | `home.set` | Deletes a saved home |
| `/tpa <player>` | — | `home.tpa` | Requests to teleport to another player |
| `/tpaccept` | — | `home.tpa` | Accepts a pending teleport request |

### Starter Kits & Discord Bridge

| Command | Aliases | Permission | Description |
| --- | --- | --- | --- |
| `/kits` | — | `kits.list` | Lists available item kits |
| `/kit <name>` | — | `kits.use` | Claims a kit if off cooldown |
| `/discord [status]` | — | `discord.admin` | Shows Discord webhook and Bot Gateway bridge status |

### Console Built-Ins & Vanilla Passthrough

- **Server Console Built-Ins:** `plugins` (list loaded plugins), `reload <plugin-id>` (hot-reload a plugin and its config), and `quit` / `exit` (stop the daemon).
- **Vanilla Icarus Commands:** Built-in game commands such as `/adminlogin`, `/adminlogout`, `/adminsay`, `/kickplayer`, `/banplayer`, `/unbanplayer`, and `/unstuck` pass straight through to Icarus unchanged.

---

## Surviving Weekly Icarus Updates & Auto-Updater

Icarus receives frequent weekly patches that can shift internal game offsets. HeliosMod handles this in three layers:

1. **Automatic Local Self-Healing:** If a patch shifts a memory signature, `helios_bridge.dll` automatically resolves the updated symbol from the server's shipped `.pdb` file and caches the result in `helios\signatures.cache.json` — usually with zero downtime or manual updates needed.
2. **Staged Auto-Updater:** Configure update behavior under `Helios.AutoUpdate` in `helios\appsettings.json`:
   - `Off` — Disable update checks.
   - `Notify` *(default)* — Check on startup/interval and log when a newer version is available.
   - `SignaturesOnly` — Automatically download verified `signatures.json` updates.
   - `Full` — Download and stage full HeliosMod updates for your next restart.
3. **Safe Swaps & Automatic Crash Rollback:** Downloaded updates are verified with **SHA-256** (and optional **ECDSA P-256** signatures when `RequireSignature` is enabled) and staged without touching your `helios\configs\`, `helios\permissions.json`, `helios\backups\`, or custom third-party plugins. On the next server restart, the loader swaps the update in atomically before the game starts — and automatically rolls back to the previous working version if the server fails to finish booting.

Manage updates anytime with:

```text
/update status
/update check
/update download
/update sigs
/update rollback
```

---

## HTTP Admin / RCON API

HeliosMod includes a loopback HTTP Admin API (enabled by default at `http://127.0.0.1:27846/`). All `/api/*` endpoints require your token from `helios\appsettings.json` (`Helios.AdminApiToken`):

```http
Authorization: Bearer <AdminApiToken>
```

| Endpoint | Method | Description |
| --- | --- | --- |
| `/health` | `GET` | Basic liveness check |
| `/api/state` | `GET` | Bridge, server, and prospect status |
| `/api/players` | `GET` | Connected players and positions |
| `/api/plugins` | `GET` | Loaded plugins and versions |
| `/api/command` | `POST` | Execute a command remotely (e.g., `{"command": "say Server restarting in 5 minutes"}`) |

---

## Logs & Troubleshooting

- **Log locations:**
  - `helios\logs\helios_bridge.log` — Native bridge startup, symbol resolution/self-healing, and WebSocket status (auto-rotated).
  - `helios\logs\helios_daemon.log` — Plugin loading, commands, permissions, and auto-updater activity (auto-rotated).
  - `helios\logs\audit.log` — Structured JSONL audit trail of privileged and console commands (auto-rotated).
  - `Icarus\Saved\Logs\Icarus.log` — Standard Icarus server log (includes HeliosMod banner and command log lines).
- **Linux / Wine not loading HeliosMod:** Make sure your startup environment includes `WINEDLLOVERRIDES="dwmapi=n,b"` (the Pterodactyl egg sets this automatically) and that `helios/daemon-linux/HeliosMod.Daemon` has execute permission (`chmod +x`).
- **Commands say no permission:** Confirm your SteamID64 is listed under `"admin"` in `helios\permissions.json`, or run `perm role add <YourSteamID64> admin` in the server console.
- **Clean uninstall:** Stop the server and delete `dwmapi.dll`, `helios_bridge.dll`, and the `helios\` folder from `Icarus\Binaries\Win64\`. Your world save files are untouched.

---

## Further Documentation

### For Server Owners
- [Install & Configuration Guide](docs/install-guide.md) — Managed hosts, Pterodactyl, Windows, Docker, Discord bot setup, scheduled backups/restarts, and auto-updater configuration.
- [Complete Item Reference](docs/items.md) — All 3,232 Icarus item row IDs (`D_ItemsStatic`) for `/give`, `/finditem`, and starter kits.

### For Plugin Developers
- [Plugin Authoring Guide](docs/plugin-authoring.md) — `dotnet new helios-plugin` quickstart, SDK services (`SqlStore`, `Scheduler`, `Cooldowns`, `Services`, `Items`), cancellable pre-events, and gameplay events.
- [Architecture Overview](docs/architecture.md) — Out-of-process bridge design, game-thread safety, shadow-copy hot-reload, and 3-layer patch resilience.
- [Bridge Protocol v1](docs/protocol-v1.md) — Complete JSON-RPC 2.0 WebSocket specification (14 events, 30 RPC methods).
- [Icarus UE 4.27 Symbol Reference](docs/icarus-symbols.md) — Engine offsets, AOB/PDB targets, and post-patch signature validation.
