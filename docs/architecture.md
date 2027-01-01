# HeliosMod Architecture

**Audience:** Plugin Developers & Technical Server Owners

HeliosMod uses a **thin native in-process bridge + out-of-process .NET 9 plugin daemon** architecture designed specifically for **Icarus Dedicated Server** (`IcarusServer-Win64-Shipping.exe`, Unreal Engine `4.27.2`, Win64) running on Windows or Linux/Wine.

```text
┌────────────────────────────────────────────────────────────────────┐
│  IcarusServer-Win64-Shipping.exe (UE 4.27.2, Windows or Wine)      │
│                                                                    │
│  dwmapi.dll (118-ordinal proxy + pre-load update swap/rollback)    │
│      └── helios_bridge.dll (C++20 + MinHook, zero 3rd-party deps)  │
│            ├── ReflectionManager (AOB + cache + dbghelp PDB heal)  │
│            ├── HookManager (lock-free UFunction filter + rules)    │
│            ├── GameThreadQueue (drained on UGameEngine::Tick)      │
│            ├── WsServer (RFC 6455 loopback + Bearer + port:0)      │
│            └── DaemonSupervisor (Win32 Job Object KILL_ON_CLOSE)   │
└───────────────────────────────┬────────────────────────────────────┘
                                │ ws://127.0.0.1:<port>/bridge
                                │ JSON-RPC 2.0 (Protocol v1.0)
┌───────────────────────────────▼────────────────────────────────────┐
│  HeliosMod.Daemon (single-file .NET 9, native Win64 or linux-x64)  │
│                                                                    │
│  ├── WebSocketBridgeClient      ├── AdminApiServer (:27846)        │
│  ├── CommandService + RBAC      ├── ScheduledOpsService            │
│  ├── EventBus (cancellable)     ├── UpdateService (SHA256/ECDSA)   │
│  ├── PakItemCatalogService      ├── AuditLogService (JSONL)        │
│  └── PluginManager (shadow-copied collectible LoadContexts)        │
│        ├── CoreAdmin (v0.5.0)       ├── StarterKits (v0.1.0)       │
│        ├── DiscordBridge (v0.2.0)   ├── TeleportHome (v0.1.0)      │
│        └── Custom third-party plugins (helios\plugins\*)           │
└────────────────────────────────────────────────────────────────────┘
```

---

## Key Design Decisions

### 1. Why Out-of-Process?
- **Wine stability:** Only a minimal C++20 proxy and bridge DLL run inside Wine (importing only OS DLLs: `KERNEL32`, `WS2_32`, `bcrypt`, CRT). The entire .NET 9 daemon runs **natively on Linux** (`linux-x64`) on Pterodactyl/Docker hosts, avoiding CoreCLR-in-Wine GC and thread-pool issues.
- **Crash isolation:** Slow SQLite queries, Discord HTTP calls, or buggy plugin code run in a separate process and cannot stall or crash the Unreal game thread.
- **Loopback WebSocket:** Works identically across Windows, Wine ↔ Linux host boundaries, and Docker sidecar containers (`network_mode: "service:icarus-server"`). Supports `"port": 0` and automatic ephemeral fallback on `WSAEADDRINUSE` so multiple servers can share a host without port collisions.

### 2. Native Bridge Components (`native/`)

- **`proxy/dwmapi_proxy.cpp` + `dwmapi.def`:** Exports all **118 `System32\dwmapi.dll` ordinals (`100..217`)** via zero-overhead Win64 jump trampolines (required because `d3d9.dll` imports ordinal `137` directly). Before loading `helios_bridge.dll`, it performs atomic staged update swaps (per-plugin subfolder so custom plugins are never wiped) and automatic crash rollback if `boot_pending.flag` was not cleared by a verified `LIVE` boot.
- **`bridge/src/` (6 modular translation units):**
  - `bridge_runtime.cpp` — Lifecycle, config, byte-tracked log rotation, `GUObjectArray` symbol resolution, heartbeat, interactive `CONIN$` console reader, RPC router.
  - `bridge_hooks.cpp` — `UGameEngine::Tick` queue drain, `UObject::ProcessEvent` dispatch (chat intercept, mute, MapJump waypoint, login/logout, deaths, optional gameplay events).
  - `bridge_ue_helpers.cpp` — Stack-buffered (`SmallParamBuf`) FName/FText conversion, cached `PlayerState` metadata extraction, live player lookup.
  - `bridge_rpc_players.cpp` — All `players.list` and `player.*` RPC handlers.
  - `bridge_rpc_world.cpp` — All `server.*` (including `server.shutdown`), `bridge.*`, and `ue.*` RPC handlers.
  - `bridge_utils.cpp` — JSON parsing/escaping, UTF-8/UTF-16 conversion, CSPRNG token generation (`BCryptGenRandom`).
- **`reflection.cpp`:** Scans the main executable with bounds-checked, unique-hit AOB signatures (`signatures.json`), caches resolved RVAs in `signatures.cache.json`, and dynamically loads `dbghelp.dll` on demand to self-heal missing symbols from the shipped `IcarusServer-Win64-Shipping.pdb`.
- **`hooks.cpp`:** Uses a lock-free atomic array of watched `UFunction*` pointers (`kMaxWatchedFunctions = 32`) so non-watched `ProcessEvent` calls return immediately with zero locks or allocations.
- **`daemon_supervisor.cpp`:** Spawns the managed daemon inside a Windows Job Object (`JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE`), rotates `helios_daemon.log` before opening, injects the random per-boot auth token + bound WebSocket URL via env vars, and restarts the daemon with backoff on unexpected exit.

### 3. Game-Thread Safety & Zero-Stall Interception
- Incoming WebSocket RPCs execute on the bridge socket thread and enqueue closures onto `GameThreadQueue`.
- The `UGameEngine::Tick` hook drains up to **64** queued items per tick on the UE4 game thread.
- Chat command interception is evaluated **in-memory** via declarative rules pushed by `bridge.setInterceptRules` on connect (e.g., prefix `/`), so `ProcessEvent` never blocks waiting for the daemon. Vanilla Icarus commands (`/adminlogin`, `/kickplayer`, etc.) pass straight through unchanged.

### 4. Plugin Isolation, Shadow-Copy Hot-Reload & Scoped Resources
- `PluginManager` shadow-copies each plugin's `.dll`, `.pdb`, and `.json` files into a temp folder before loading them into a collectible `PluginLoadContext` (`AssemblyLoadContext(isCollectible: true)`), preventing Windows file locks on `helios\plugins\`.
- Shared contract assemblies (`HeliosMod.Sdk`, `HeliosMod.Protocol`, `Microsoft.Data.Sqlite`, `SQLitePCLRaw.*`, `Microsoft.Extensions.*`) resolve from `AssemblyLoadContext.Default`.
- Each plugin receives scoped `Scheduler`, `Services`, `Events` tracking, and lazy `SqlStore` handles that are automatically cancelled/disposed/unregistered on unload or reload.

### 5. Three-Layer Weekly Patch Resilience
1. **Multi-pattern AOB scanning:** Externalized `signatures.json` with primary + `fallbackPatterns` (no DLL recompile needed).
2. **Local PDB self-healing:** If an Icarus patch shifts an AOB pattern, `helios_bridge.dll` resolves the exact mangled symbol from `IcarusServer-Win64-Shipping.pdb` and caches the RVA in `signatures.cache.json`.
3. **Staged auto-updater + crash rollback:** `UpdateService` downloads and verifies `signatures.json` or full packages with **SHA-256** (+ optional **ECDSA P-256**), stages them without touching user configs/permissions/backups/third-party plugins, and lets `dwmapi.dll` (Windows) or the Pterodactyl egg (Linux/Wine) swap atomically with automatic rollback if `boot_pending.flag` isn't cleared by a healthy `LIVE` boot.
