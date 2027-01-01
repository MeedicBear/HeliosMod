# Icarus UE 4.27 Engine & Symbol Reference

**Audience:** Bridge Maintainers & Advanced Plugin Developers

This document summarizes the verified Unreal Engine `4.27.2` binary targets, signatures, struct layouts, and reflected gameplay `UFunction`s used by `helios_bridge.dll`.

---

## 1. Target Binary Metadata

| Field | Value |
| :--- | :--- |
| **Dedicated Server App ID** | `2089300` |
| **Steam Game App ID** | `1149460` |
| **Verified Steam Build ID** | `27490109` (`3.1.2.161811-rel-Ursa`) |
| **Unreal Engine Version** | `4.27.2` (`Shipping`, `Stats: Off`) |
| **Main Executable** | `IcarusServer-Win64-Shipping.exe` |
| **Shipped PDB** | `IcarusServer-Win64-Shipping.pdb` *(used for automatic local self-healing)* |

### `dwmapi.dll` Proxy Requirement
- `IcarusServer-Win64-Shipping.exe` imports `DwmGetCompositionTimingInfo`, `DwmIsCompositionEnabled`, and `DwmFlush`.
- `System32\d3d9.dll` imports `dwmapi.dll` **ordinal `137`** (`DwmpFreeSecurityDescriptor`).
- `native/proxy/dwmapi.def` exports **all 118 ordinals (`100..217`)** via Win64 jump trampolines.

---

## 2. Core Engine Targets (`native/config/signatures.json`)

Resolved in strict 3-tier fallback order:
1. **Primary + `fallbackPatterns` AOB scan** (unique-hit + RIP bounds validated).
2. **`helios\signatures.cache.json`** (cached RVAs keyed by binary metadata).
3. **Local PDB self-healing** via dynamically loaded `dbghelp.dll` (zero static import).

| Key | Target Symbol (`pdbSymbol`) | Verified PDB RVA | Primary Pattern |
| :--- | :--- | :--- | :--- |
| `GUObjectArray` | `?GUObjectArray@@3VFUObjectArray@@A` | `0x062B54C0` | `48 8D 0D ? ? ? ? E8 ? ? ? ? 48 8D 8D F8 01 00 00 E8` (`ripOff=3, len=7`) |
| `GNames` | `NamePoolData` | `0x06278F00` | `48 8D 05 ? ? ? ? EB 13 48 8D 0D ? ? ? ? E8 ? ? ? ? C6 05` (`ripOff=3, len=7`) |
| `ProcessEvent` | `?ProcessEvent@UObject@@UEAAXPEAVUFunction@@PEAX@Z` | `0x021A7380` | `40 55 56 57 41 54 41 55 41 56 41 57 48 81 EC F0 00 00 00 48 8D 6C 24 30` |
| `UWorldTick` | `?Tick@UGameEngine@@UEAAXM_N@Z` | `0x035DE840` | `48 8B C4 44 88 40 18 55 53 57 48 8D 68 A1 48 81` |
| `GLogGet` | `?Get@FOutputDeviceRedirector@@SAPEAV1@XZ` | `0x01F54520` | `48 83 EC 28 65 48 8B 04 25 58 00 00 00 8B 0D ? ? ? ? BA 08 01 00 00 48 8B 0C C8 8B 04 0A 39 05 ? ? ? ? 7F 0C 48 8D 05 ? ? ? ? 48 83 C4 28 C3 48 8D 0D ? ? ? ? E8 ? ? ? ? 83 3D ? ? ? ? FF 75 DF FF 15` |
| `GLogSerialize` | `?Serialize@FOutputDeviceRedirector@@UEAAXPEB_WW4Type@ELogVerbosity@@AEBVFName@@@Z` | `0x01F637E0` | `48 83 EC 38 F2 0F 10 05 ? ? ? ? F2 0F 11 44 24 20 E8 ? ? ? ? 48 83 C4 38 C3 CC CC CC CC E9 ? ? ? ? CC` |

---

## 3. Core UE 4.27.2 Struct Offsets

| Field | Offset / Size |
| :--- | :--- |
| `UObjectBase::ObjectFlags` | `0x08` |
| `UObjectBase::InternalIndex_Private` | `0x0C` |
| `UObjectBase::ClassPrivate` | `0x10` |
| `UObjectBase::NamePrivate` | `0x18` |
| `UObjectBase::OuterPrivate` | `0x20` |
| `UObjectBase` total size | `0x28` |
| `AController::PlayerState` / `Pawn` | `0x228` / `0x250` |
| `APlayerState::PlayerID` / `PlayerNamePrivate` | `0x224` / `0x300` |
| `AGameModeBase::GameSession` | `0x278` |
| `ScriptStruct ItemData` | `496B` (`ItemStaticData@0x18`, `24B` row handle) |
| `ScriptStruct ItemTemplateRowHandle` | `24B` (`RowName@0x8`, `DataTableName@0x10`) |

---

## 4. Reflected Gameplay Functions

### Watched Hooks (`HookManager::WatchFunction`)
- **Required / Core:** `GameModeBase:K2_PostLogin`, `GameModeBase:K2_OnLogout`, `IcarusPlayerController:ServerSendChatMessage`, `IcarusPlayerController:OnServer_PlayerDeath`, `BP_IcarusPlayerState_C:ServerMovePersonalWaypoint` *(attached lazily on login for `/mapjump`)*
- **Optional Gameplay Events:** `IcarusNPCCharacter:OnActorDeath`, `CraftingSubsystem:BroadcastCraftedItemDelegate`, `BuildingSubsystem:BroadcastBuildingPiecePlacedDelegate`, `BuildingSubsystem:BroadcastBuildingPieceRemovedDelegate`, `WeatherController:AddWeatherEvent`, `WeatherController:ForceStopAllWeatherEvents`

### Invoked RPC / Helper Functions
- **Chat & Moderation:** `ClientReceiveServerMessage`, `ClientReceiveChatMessage`, `ClientMessage`, `AdminSay`, `KickPlayer`, `BanPlayer`, `UnbanPlayer`
- **Items & Inventory:** `InventoryItemLibrary:CreateItem`, `IcarusController:OnServer_AddItem`, `Inventory:ForceAddItems`, `GetItemStackCount`, `RemoveAllItems`, `GetDurableData`, `SetItemDynamicProperty`, `MarkSlotIndexDirty`
- **Movement, Cheats & Camera:** `Actor:K2_GetActorLocation`, `Actor:K2_TeleportTo`, `CheatController` flags (`God`, `UnlimitedResources`, `UnlockAllRecipes`, `BuildingIntegrity`, `ShelteredDisabled`), `SetActorHiddenInGame`, `SetActorEnableCollision`, `SetMovementMode`, `LineTraceSingle`, `SetViewTargetWithBlend`
- **World, AI & Persistence:** `TimeOfDaySubsystem` (`SetTimeOfDay`/`GetTimeOfDay`), `WeatherController` / `WeatherManagerComponent`, `SpawnAIFromClass`, `GetAISetupStruct`, `LoadClassAsset_Blocking`, `K2_DestroyActor`, `IcarusGameModeSurvival:ForceImmediateProspectSave`
- **Vitals & XP:** `GetHealth`/`GetMaxHealth`/`SetHealth`, `GetStamina`/`GetMaxStamina`/`SetStamina`, `GetOxygen`/`GetMaxOxygen`/`SetOxygen`, `GetWater`/`GetMaxWater`/`SetWater`, `GetFood`/`GetMaxFood`/`SetFood`, `AddExperience`/`GetExperience`, `IsAlive`, `Respawn`, `Kill`

---

## 5. Validating Signatures After a Weekly Patch

Run the inline C# AOB + PDB scanner (`< 1s`):

```powershell
.\scripts\check-signatures.ps1
```

Expected output when healthy: all 6 targets report `AOB OK` and `PDB OK`.
