# HeliosMod Plugin Authoring Guide

**Audience:** Plugin Developers

HeliosMod plugins are standard **.NET 9 class libraries** loaded into collectible `AssemblyLoadContext`s inside `HeliosMod.Daemon`. Because the daemon runs out-of-process from Unreal Engine, plugin faults cannot crash the Icarus world, and plugins can be hot-reloaded live without restarting the server.

---

## 1. Quickstart (`dotnet new`)

Install the template package (`HeliosMod.Templates` from GitHub Releases or local `dist/nuget/`) and scaffold a new plugin:

```bash
dotnet new install HeliosMod.Templates
dotnet new helios-plugin -n WelcomeBanner --PluginId myname.welcome-banner --PluginAuthor YourName
cd WelcomeBanner
dotnet build -c Release
```

### Manual `.csproj` Setup

Always keep `ExcludeAssets="runtime"` (and `<Private>false</Private>` for project references) so your plugin shares the daemon's contract assemblies instead of bundling duplicate copies:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <CopyLocalLockFileAssemblies>false</CopyLocalLockFileAssemblies>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="HeliosMod.Sdk" Version="1.0.0" ExcludeAssets="runtime" />
    <PackageReference Include="Microsoft.Extensions.Logging.Abstractions" Version="9.0.0" ExcludeAssets="runtime" />
  </ItemGroup>
  <ItemGroup>
    <None Update="plugin.json">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </None>
  </ItemGroup>
</Project>
```

---

## 2. Manifest (`plugin.json`)

Every plugin folder placed in `helios\plugins\<folder>\` must include a `plugin.json`:

```json
{
  "id": "myname.welcome-banner",
  "name": "WelcomeBanner",
  "version": "1.0.0",
  "author": "YourName",
  "description": "Greets joining players and tracks join counts.",
  "entryAssembly": "WelcomeBanner.dll",
  "dependencies": []
}
```

`dependencies` accepts an array of other plugin IDs. `PluginManager` resolves load order topologically so dependencies load first.

---

## 3. Writing Your Plugin (`HeliosPluginBase`)

Inherit from `HeliosPluginBase`. Subscriptions created with `Subscribe<T>`, commands registered with `RegisterCommand`, timers created via `Scheduler`, services published via `Services`, and SQLite pools opened via `SqlStore` are all **automatically cleaned up** on unload or hot-reload.

```csharp
using HeliosMod.Sdk;
using HeliosMod.Sdk.Commands;
using HeliosMod.Sdk.Events;
using Microsoft.Extensions.Logging;

namespace WelcomeBanner;

public sealed class WelcomeBannerPlugin : HeliosPluginBase
{
    public override PluginManifest Manifest { get; } = new(
        Id: "myname.welcome-banner",
        Name: "WelcomeBanner",
        Version: "1.0.0",
        Author: "YourName",
        Description: "Greets joining players and tracks join counts.",
        EntryAssembly: "WelcomeBanner.dll");

    protected override async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var greeting = await DataStore.LoadAsync("greeting", "Welcome to Icarus!", cancellationToken);
        await DataStore.SaveAsync("greeting", greeting, cancellationToken);

        await SqlStore.ExecuteAsync(
            "CREATE TABLE IF NOT EXISTS visits (steam_id TEXT PRIMARY KEY, count INTEGER NOT NULL);",
            cancellationToken: cancellationToken);

        RegisterCommand(new GreetCommand(greeting));

        // Cancellable pre-event: filter/modify chat before it is published
        Subscribe<PlayerChattingEvent>((evt, _) =>
        {
            if (evt.Message.Contains("badword", StringComparison.OrdinalIgnoreCase))
            {
                evt.IsCancelled = true;
                evt.CancelReason = "Message blocked by chat filter.";
            }
            return Task.CompletedTask;
        });

        Subscribe<PlayerJoinedEvent>(async (evt, ct) =>
        {
            await SqlStore.ExecuteAsync(
                "INSERT INTO visits (steam_id, count) VALUES (@id, 1) " +
                "ON CONFLICT(steam_id) DO UPDATE SET count = count + 1;",
                new Dictionary<string, object?> { ["id"] = evt.Player.SteamId },
                ct);

            var visits = await SqlStore.ExecuteScalarAsync<long>(
                "SELECT count FROM visits WHERE steam_id = @id;",
                new Dictionary<string, object?> { ["id"] = evt.Player.SteamId },
                ct);

            await Server.SendMessageAsync(evt.Player.SteamId, $"{greeting} (visit #{visits})", ct);
            Logger.LogInformation("Greeted {Name} (visit #{Visits}).", evt.Player.Name, visits);
        });
    }

    [Command("greet", Aliases = ["welcome"], Permission = "welcome.use", Description = "Shows the greeting.", Usage = "/greet")]
    private sealed class GreetCommand(string message) : ICommand
    {
        public Task ExecuteAsync(CommandContext context, CancellationToken cancellationToken = default)
            => context.ReplyAsync(message, cancellationToken);
    }
}
```

---

## 4. Context Services Reference (`IHeliosPluginContext` / `HeliosPluginBase`)

| Property | Interface | Capabilities |
| :--- | :--- | :--- |
| `Server` | `IHeliosServer` | Live server & player RPCs (`GetPlayersAsync`, `BroadcastAsync`, `SendMessageAsync`, `TeleportAsync`, `KickAsync`, `BanAsync`, `UnbanAsync`, `GiveItemAsync`, `SetAdminFlagAsync`, `JumpAsync`, `SetHealthAsync`, `SetSpeedAsync`, `GetInventoryAsync`, `ClearInventoryAsync`, `SetTimeOfDayAsync`, `SetWeatherAsync`, `ButcherAsync`, `SpawnCreatureAsync`, `ReviveAsync`, `RepairAsync`, `RefillAsync`, `SpectateAsync`, `AddXpAsync`, `GetPlayerDetailsAsync`, `CreateBackupAsync`, `RequestShutdownAsync`, `GetUpdateStatusAsync`, `CheckForUpdatesAsync`, `StageUpdateAsync`, `RequestRollbackAsync`, `SetInterceptRulesAsync`) |
| `Events` | `IEventBus` | Subscribe/publish async events (see Section 5) |
| `Commands` | `ICommandService` | Register/unregister commands and execute programmatically |
| `Permissions` | `IPermissionService` | Hierarchical RBAC roles & wildcard checks (`*`, `core.*`, `home.*`) |
| `DataStore` | `IPluginDataStore` | Atomic per-plugin JSON storage in `helios\configs\<plugin-id>\<key>.json` |
| `SqlStore` | `ISqlDataStore` | Lazy per-plugin SQLite database (`helios\configs\<plugin-id>\data.db`, WAL mode, parameterized `ExecuteAsync` / `ExecuteScalarAsync<T>` / `QueryAsync`) |
| `Scheduler` | `ISchedulerService` | Plugin-scoped `ScheduleOnce` and `ScheduleRepeating` timers (auto-cancelled on unload) |
| `Cooldowns` | `ICooldownService` | Thread-safe `(scope, key)` cooldowns (`TryConsume`, `GetRemaining`, `Reset`, `ClearScope`) |
| `Services` | `IServiceRegistry` | Shared inter-plugin service registry (`Register<T>`, `Get<T>`, `TryGet<T>`); registrations auto-removed on unload |
| `Items` | `IItemCatalogService` | Search & fuzzy resolution over all 3,232 `D_ItemsStatic` items (`FindExact`, `Search`, `ResolveBest`); see [items.md](items.md) |
| `Logger` | `ILogger` | Scoped logger (`Plugin.<id>`) forwarded to `helios_daemon.log` (and console for warnings/errors) |

### Inter-Plugin Service Sharing Example

```csharp
// Provider plugin (e.g. EconomyPlugin)
public interface IEconomyService
{
    Task<bool> TryChargeAsync(string steamId, decimal amount, CancellationToken ct);
}

protected override Task OnLoadAsync(CancellationToken ct)
{
    Services.Register<IEconomyService>(this);
    return Task.CompletedTask;
}

// Consumer plugin (e.g. TeleportHomePlugin)
if (Services.TryGet<IEconomyService>(out var economy) && economy is not null)
{
    if (!await economy.TryChargeAsync(playerId, 10m, ct))
    {
        await context.ReplyAsync("Not enough credits.", ct);
        return;
    }
}
```

### Shared Assemblies

`PluginLoadContext` always resolves these from the host (`AssemblyLoadContext.Default`):
`HeliosMod.Sdk`, `HeliosMod.Protocol`, `Microsoft.Data.Sqlite`, `SQLitePCLRaw.core`, `SQLitePCLRaw.batteries_v2`, and `Microsoft.Extensions.*`.

---

## 5. Event Reference

### Lifecycle & Server Events
| Event | Properties |
| :--- | :--- |
| `BridgeConnectedEvent` | `ServerBuild`, `Mode`, `SymbolsResolved` |
| `BridgeDisconnectedEvent` | `Reason` |
| `ProspectStateChangedEvent` | `State`, `ProspectName` |
| `ServerHeartbeatEvent` | `State`, `PlayerCount`, `MaxPlayers`, `UptimeSeconds`, `TickRate` |
| `ConsoleCommandEvent` | `RawCommand` |

### Cancellable Pre-Events (`ICancellableEvent`)
Set `evt.IsCancelled = true` and optional `evt.CancelReason`:

| Event | Behavior When Cancelled |
| :--- | :--- |
| `PlayerConnectingEvent` | Automatically kicks the connecting player with `CancelReason` and suppresses `PlayerJoinedEvent` |
| `PlayerChattingEvent` | Suppresses `PlayerChatEvent` (you can also mutate `evt.Message`) |
| `PlayerCommandExecutingEvent` | Blocks command execution and replies with `CancelReason` |

### Player & Gameplay Events
| Event | Properties |
| :--- | :--- |
| `PlayerJoinedEvent` | `Player` |
| `PlayerLeftEvent` | `SteamId`, `Name`, `Reason` |
| `PlayerChatEvent` | `Player`, `Message`, `Channel` |
| `PlayerDiedEvent` | `SteamId`, `Name`, `Cause`, `Position` |
| `CreatureKilledEvent` | `CreatureClass`, `CreatureName`, `Position` |
| `ItemCraftedEvent` | `ItemRowName`, `Count`, `CrafterSteamId` |
| `StructurePlacedEvent` | `StructureType`, `Position` |
| `StructureRemovedEvent` | `StructureType`, `Position` |
| `WeatherChangedEvent` | `WeatherEvent`, `Source` |

> [!NOTE]
> `CreatureKilledEvent`, `ItemCraftedEvent`, `StructurePlacedEvent`, `StructureRemovedEvent`, and `WeatherChangedEvent` rely on optional native hooks; if RocketWerkz renames one of those internal UFunctions in a weekly patch, the server stays in `LIVE` mode normally.

---

## 6. Hot-Reload & Local Testing

- **Shadow-copy loading:** `PluginManager` copies each plugin folder's `.dll`, `.pdb`, and `.json` files into a temp shadow folder before loading, so Windows never locks files in `helios\plugins\`. Overwrite your DLL and run:
  ```text
  reload myname.welcome-banner
  ```
- **Auto-reload on save:** Set `"WatchPluginsForChanges": true` in `helios\appsettings.json` for 1.5s debounced auto-reloading when DLLs or config JSONs change.
- **Testing without Icarus:** Run `HeliosMod.MockBridge` (from the repository under `tools/HeliosMod.MockBridge`) to simulate players connecting, chatting, and executing commands over the real WebSocket protocol (see [protocol-v1.md](protocol-v1.md)).
