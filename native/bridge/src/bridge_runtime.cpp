#include "bridge_runtime.hpp"
#include "bridge_internal.hpp"

#include <windows.h>

#include <algorithm>
#include <cctype>
#include <cmath>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <future>
#include <sstream>
#include <vector>

namespace helios {

BridgeRuntime& BridgeRuntime::Instance() {
    static BridgeRuntime instance;
    return instance;
}

void BridgeRuntime::RotateLogFileIfNeededLocked() {
    if (log_path_.empty() || config_.max_log_size_bytes == 0) {
        return;
    }
    if (log_bytes_written_ < config_.max_log_size_bytes) {
        return;
    }
    if (log_file_) {
        std::fclose(log_file_);
        log_file_ = nullptr;
    }
    const int keep = std::max(1, config_.max_log_files);
    for (int i = keep; i >= 1; --i) {
        const std::wstring src = (i == 1) ? log_path_ : (log_path_ + L"." + std::to_wstring(i - 1));
        const std::wstring dst = log_path_ + L"." + std::to_wstring(i);
        if (GetFileAttributesW(src.c_str()) == INVALID_FILE_ATTRIBUTES) continue;
        MoveFileExW(src.c_str(), dst.c_str(), MOVEFILE_REPLACE_EXISTING);
    }
    log_file_ = _wfopen(log_path_.c_str(), L"ab");
    log_bytes_written_ = 0;
}

void BridgeRuntime::LogLine(const std::string& msg) {
    if (!log_path_.empty()) {
        std::lock_guard<std::mutex> lock(log_mutex_);
        if (config_.max_log_size_bytes > 0 && log_bytes_written_ >= config_.max_log_size_bytes) {
            RotateLogFileIfNeededLocked();
        }
        if (!log_file_) {
            log_file_ = _wfopen(log_path_.c_str(), L"ab");
            if (log_file_) {
                const auto pos = _ftelli64(log_file_);
                log_bytes_written_ = (pos > 0) ? static_cast<uint64_t>(pos) : 0;
            }
        }
        if (log_file_) {
            const auto secs = std::chrono::duration_cast<std::chrono::milliseconds>(
                                  std::chrono::steady_clock::now() - started_at_)
                                  .count();
            const int written = std::fprintf(log_file_, "[+%lldms] %s\n", static_cast<long long>(secs), msg.c_str());
            if (written > 0) {
                log_bytes_written_ += static_cast<uint64_t>(written);
            }
            std::fflush(log_file_);
        }
    }
    if (symbols_ready_.load(std::memory_order_acquire) && msg.rfind("ERROR:", 0) == 0) {
        WriteToServerConsole("error", "[Bridge] " + msg);
    }
}

void BridgeRuntime::WriteToServerConsole(const std::string& level, const std::string& message) {
    const auto& ptrs = reflection_.Pointers();
    if (!ptrs.glog_get || !ptrs.glog_serialize || message.empty()) {
        return;
    }

    ue4::FName category{};
    bool has_cat = false;
    {
        std::lock_guard<std::mutex> lock(symbols_mutex_);
        if (symbols_.has_log_helios_name) {
            category = symbols_.fname_log_helios;
            has_cat = true;
        }
    }
    if (!has_cat) {
        return;
    }

    const std::string lvl = ToLowerAscii(level);
    uint8_t verbosity = 4;  // ELogVerbosity::Display (white)
    if (lvl == "error" || lvl == "critical" || lvl == "err") {
        verbosity = 2;  // ELogVerbosity::Error (red) — never use Fatal (1)!
    } else if (lvl == "warning" || lvl == "warn") {
        verbosity = 3;  // ELogVerbosity::Warning (yellow)
    }

    // Flatten embedded newlines so multi-line errors render cleanly as single UE4 log lines.
    std::string clean;
    clean.reserve(message.size());
    for (std::size_t i = 0; i < message.size(); ++i) {
        const char c = message[i];
        if (c == '\r') {
            continue;
        }
        if (c == '\n') {
            clean += " | ";
        } else {
            clean.push_back(c);
        }
    }

    const std::wstring wmsg = Utf8ToWide(clean);
    if (wmsg.empty()) {
        return;
    }

    using FnGLogGet = void* (*)();
    using FnGLogSerialize = void(__fastcall*)(void*, const wchar_t*, uint8_t, const ue4::FName*);
    auto* glog_get = reinterpret_cast<FnGLogGet>(ptrs.glog_get);
    auto* glog_serialize = reinterpret_cast<FnGLogSerialize>(ptrs.glog_serialize);
    if (void* glog = glog_get()) {
        glog_serialize(glog, wmsg.c_str(), verbosity, &category);
    }
}

void BridgeRuntime::LoadConfig(const std::wstring& config_dir) {
    const std::string json = ReadFileUtf8(config_dir + L"\\bridge.json");
    if (json.empty()) {
        return;
    }

    const std::string bind = ExtractString(json, "bindAddress");
    if (!bind.empty()) config_.bind_address = bind;
    config_.port = static_cast<uint16_t>(ExtractInt(json, "port", config_.port));
    const std::string path = ExtractString(json, "path");
    if (!path.empty()) config_.path = path;
    const std::string token = ExtractString(json, "authToken");
    if (!token.empty()) config_.auth_token = token;
    const std::string log_level = ExtractString(json, "logLevel");
    if (!log_level.empty()) config_.log_level = log_level;
    config_.chain_load_dll = ExtractString(json, "chainLoadDll");
    config_.heartbeat_interval_ms = ExtractInt(json, "heartbeatIntervalMs", config_.heartbeat_interval_ms);
    config_.auto_start_daemon = ExtractBool(json, "autoStartDaemon", config_.auto_start_daemon);
    const std::string daemon_exe = ExtractString(json, "daemonExecutable");
    if (!daemon_exe.empty()) config_.daemon_executable = daemon_exe;
    const std::string daemon_cwd = ExtractString(json, "daemonWorkingDir");
    if (!daemon_cwd.empty()) config_.daemon_working_dir = daemon_cwd;
    config_.daemon_restart_delay_ms = ExtractInt(json, "daemonRestartDelayMs", config_.daemon_restart_delay_ms);
    config_.daemon_max_restarts = ExtractInt(json, "daemonMaxRestarts", config_.daemon_max_restarts);
    const int32_t max_log_mb = ExtractInt(json, "maxLogSizeMb", 0);
    if (max_log_mb > 0) config_.max_log_size_bytes = static_cast<uint64_t>(max_log_mb) * 1024 * 1024;
    config_.max_log_files = std::max(1, ExtractInt(json, "maxLogFiles", config_.max_log_files));
}

bool BridgeRuntime::Start(void* module_handle) {
    if (running_.exchange(true)) {
        return true;
    }

    started_at_ = std::chrono::steady_clock::now();
    const std::wstring dir = GetModuleDir(module_handle);
    if (!dir.empty()) {
        // Support managed-host single-folder layout (Binaries/Win64/helios/) with full backward compatibility.
        const std::wstring candidate_helios = dir + L"\\helios";
        std::wstring config_dir = dir;
        if (FileExistsW(candidate_helios + L"\\bridge.json")) {
            helios_dir_ = candidate_helios;
            config_dir = candidate_helios;
            const std::wstring logs_dir = candidate_helios + L"\\logs";
            CreateDirectoryW(logs_dir.c_str(), nullptr);
            log_path_ = logs_dir + L"\\helios_bridge.log";
        } else {
            log_path_ = dir + L"\\helios_bridge.log";
        }
        {
            std::lock_guard<std::mutex> lock(log_mutex_);
            if (log_file_) {
                std::fclose(log_file_);
            }
            log_file_ = _wfopen(log_path_.c_str(), L"wb");
        }
        LoadConfig(config_dir);
        if (config_.auth_token.empty() || ToLowerAscii(config_.auth_token) == "auto") {
            const std::string generated = GenerateRandomHexToken(32);
            if (!generated.empty()) {
                config_.auth_token = generated;
                LogLine("Generated ephemeral 256-bit bridge auth token.");
            }
        }
        const bool sig_ok = reflection_.LoadSignaturesFile(config_dir + L"\\signatures.json");
        LogLine("HeliosMod bridge starting (build=" + reflection_.ServerBuild() +
                ", layout=" + (helios_dir_.empty() ? "flat" : "helios/") +
                ", autoStartDaemon=" + (config_.auto_start_daemon ? "true" : "false") +
                ", signaturesLoaded=" + (sig_ok ? "true" : "false") + ")");
    }

    const auto ptrs = reflection_.ScanMainModule();
    for (const auto& heal_msg : ptrs.self_heal_logs) {
        LogLine(heal_msg);
    }
    {
        std::ostringstream src_oss;
        src_oss << "Signature sources:";
        for (const auto& [k, v] : ptrs.resolution_source) {
            src_oss << ' ' << k << '=' << v;
        }
        LogLine(src_oss.str());
    }
    LogLine("Module base=" + HexPtr(reinterpret_cast<void*>(ptrs.module_base)) +
            " size=" + std::to_string(ptrs.module_size) +
            " GUObjectArray=" + HexPtr(ptrs.uobject_array) +
            " GNames=" + HexPtr(ptrs.gnames) +
            " ProcessEvent=" + HexPtr(ptrs.process_event) +
            " UGameEngine::Tick=" + HexPtr(ptrs.uworld_tick) +
            " GLogGet=" + HexPtr(ptrs.glog_get) +
            " GLogSerialize=" + HexPtr(ptrs.glog_serialize));

    const bool attached = hooks_.AttachIfReady(
        ptrs,
        [this](float dt) { OnGameThreadTick(dt); },
        [this](ue4::UObjectBase* obj, ue4::UFunction* fn, void* params) {
            return OnProcessEvent(obj, fn, params);
        });
    LogLine(std::string("MinHook attach result: ") + (attached ? "LIVE" : "DIAGNOSTIC"));

    if (!config_.chain_load_dll.empty()) {
        const std::wstring wpath = Utf8ToWide(config_.chain_load_dll);
        if (!wpath.empty()) {
            LoadLibraryW(wpath.c_str());
        }
    }

    const bool ws_ok = ws_server_.Start(
        config_.bind_address,
        config_.port,
        config_.path,
        config_.auth_token,
        [this](const std::string& msg) { OnMessageReceived(msg); },
        [this]() { OnClientConnected(); },
        /*allow_ephemeral_fallback=*/config_.auto_start_daemon);

    if (!ws_ok) {
        LogLine("ERROR: Failed to start WebSocket server.");
        running_.store(false);
        return false;
    }

    const uint16_t actual_port = ws_server_.BoundPort();
    LogLine("WebSocket server listening on ws://" + config_.bind_address + ":" +
            std::to_string(actual_port) + config_.path +
            (actual_port != config_.port ? " (ephemeral fallback)" : ""));

    outbox_thread_ = std::thread([this]() { OutboxLoop(); });
    if (attached) {
        symbol_init_thread_ = std::thread([this]() { InitReflectionSymbolsLoop(); });
    }
    heartbeat_thread_ = std::thread([this]() { HeartbeatLoop(); });
    console_input_thread_ = std::thread([this]() { ConsoleInputLoop(); });

    if (config_.auto_start_daemon && !dir.empty()) {
        DaemonLaunchConfig dcfg{};
        dcfg.enabled = true;
        dcfg.executable_path = NormalizeRelativePath(dir, config_.daemon_executable);
        dcfg.working_dir = NormalizeRelativePath(dir, config_.daemon_working_dir);
        dcfg.log_file_path = (!helios_dir_.empty() ? helios_dir_ + L"\\logs" : dir) + L"\\helios_daemon.log";
        dcfg.restart_delay_ms = config_.daemon_restart_delay_ms;
        dcfg.max_restarts = config_.daemon_max_restarts;

        const std::wstring ws_url = Utf8ToWide("ws://" + config_.bind_address + ":" + std::to_string(actual_port) + config_.path);
        dcfg.env_overrides = {
            {L"DOTNET_ENVIRONMENT", L"Production"},
            {L"Helios__BridgeUrl", ws_url},
            {L"Helios__BridgeAuthToken", Utf8ToWide(config_.auth_token)},
            {L"Helios__PluginsDirectory", dcfg.working_dir + L"\\plugins"},
            {L"Helios__DataDirectory", dcfg.working_dir + L"\\configs"},
            {L"Helios__PermissionsFile", dcfg.working_dir + L"\\permissions.json"}
        };
        daemon_supervisor_.Start(dcfg, [this](const std::string& msg) { LogLine(msg); });
    }
    return true;
}

void BridgeRuntime::Stop() {
    if (!running_.exchange(false)) {
        return;
    }
    daemon_supervisor_.Stop();
    outbox_cv_.notify_all();
    ws_server_.Stop();
    if (outbox_thread_.joinable()) {
        outbox_thread_.join();
    }
    if (symbol_init_thread_.joinable()) {
        symbol_init_thread_.join();
    }
    if (heartbeat_thread_.joinable()) {
        heartbeat_thread_.join();
    }
    if (console_input_thread_.joinable()) {
        CancelSynchronousIo(reinterpret_cast<HANDLE>(console_input_thread_.native_handle()));
        if (void* h = console_in_handle_.exchange(nullptr)) {
            CloseHandle(static_cast<HANDLE>(h));
        }
        console_input_thread_.join();
    }
    hooks_.Detach();
    LogLine("HeliosMod bridge stopped.");
    std::lock_guard<std::mutex> lock(log_mutex_);
    if (log_file_) {
        std::fclose(log_file_);
        log_file_ = nullptr;
    }
}

void BridgeRuntime::OnProcessExit() {
    running_.store(false, std::memory_order_release);
    if (log_file_) {
        std::fflush(log_file_);
        std::fclose(log_file_);
        log_file_ = nullptr;
    }
}

void BridgeRuntime::EnqueueEventJson(std::string json) {
    {
        std::lock_guard<std::mutex> lock(outbox_mutex_);
        if (outbox_.size() >= 1024) {
            outbox_.pop_front();
        }
        outbox_.push_back(std::move(json));
    }
    outbox_cv_.notify_one();
}

void BridgeRuntime::OutboxLoop() {
    while (running_.load()) {
        std::string msg;
        {
            std::unique_lock<std::mutex> lock(outbox_mutex_);
            outbox_cv_.wait(lock, [this]() { return !running_.load() || !outbox_.empty(); });
            if (!running_.load()) break;
            msg = std::move(outbox_.front());
            outbox_.pop_front();
        }
        if (ws_server_.HasClient()) {
            ws_server_.SendText(msg);
        }
    }
}


bool BridgeRuntime::RunOnGameThreadSync(std::function<void()> fn, int timeout_ms) {
    if (!hooks_.IsAttached()) {
        return false;
    }
    auto done = std::make_shared<std::promise<void>>();
    auto fut = done->get_future();
    queue_.Enqueue([fn = std::move(fn), done]() {
        try {
            fn();
        } catch (...) {
        }
        done->set_value();
    });
    return fut.wait_for(std::chrono::milliseconds(timeout_ms)) == std::future_status::ready;
}

void BridgeRuntime::InitReflectionSymbolsLoop() {
    for (int i = 0; i < 40 && running_.load(); ++i) {
        const int32_t obj_count = reflection_.GetObjectCount();
        if (obj_count > 1000) {
            LogLine("GUObjectArray ready with " + std::to_string(obj_count) + " objects; resolving Icarus symbols on game thread...");
            RunOnGameThreadSync([this]() { ResolveGameplaySymbols(); }, 25000);
            return;
        }
        std::this_thread::sleep_for(std::chrono::milliseconds(500));
    }
    LogLine("Timed out waiting for GUObjectArray > 1000 objects.");
}

void BridgeRuntime::ResolveGameplaySymbols() {
    ResolvedSymbols s{};

    // Single-pass batch lookup over GUObjectArray instead of ~25 full scans.
    std::map<std::string, ue4::UClass*> classes;
    std::map<std::string, ue4::UStruct*> structs;
    std::map<std::string, ue4::UObjectBase*> cdos;
    reflection_.BatchResolveObjects(
        {"GameModeBase",
         "IcarusPlayerController",
         "PlayerController",
         "Controller",
         "PlayerState",
         "IcarusGameModeBase",
         "IcarusGameModeSurvival",
         "DedicatedServerEntryGameMode",
         "GameSession",
         "TeleportManagerSubsystem",
         "IcarusController",
         "IcarusPlayerState",
         "IcarusPlayerCharacter",
         "CheatController",
         "Character",
         "CharacterMovementComponent",
         "ActorState",
         "KismetTextLibrary",
         "KismetStringLibrary",
         "KismetSystemLibrary",
         "InventoryItemLibrary",
         "Inventory",
         "TimeOfDaySubsystem",
         "Actor",
         "WeatherController",
         "WeatherManagerComponent",
         "IcarusNPCCharacter",
         "IcarusMountCharacter",
         "IcarusCharacter",
         "IcarusPlayerCharacterSurvival",
         "CharacterState",
         "SurvivalCharacterState",
         "AIBlueprintHelperLibrary",
         "AISetupLibrary"},
        {"ItemData", "ItemTemplateRowHandle", "ItemsStaticRowHandle", "HitResult", "InventorySlotsFastArray", "InventorySlot",
         "DurableData", "AISetup", "BiomesRowHandle", "BiomesEnum", "WeatherEventsRowHandle"},
        {"KismetTextLibrary", "KismetStringLibrary", "KismetSystemLibrary", "InventoryItemLibrary",
         "AIBlueprintHelperLibrary", "AISetupLibrary"},
        classes,
        structs,
        cdos);

    auto get_cls = [&](const std::string& name) -> ue4::UClass* {
        auto it = classes.find(name);
        return (it != classes.end()) ? it->second : nullptr;
    };
    auto get_struct = [&](const std::string& name) -> ue4::UStruct* {
        auto it = structs.find(name);
        return (it != structs.end()) ? it->second : nullptr;
    };
    auto get_cdo = [&](const std::string& name) -> ue4::UObjectBase* {
        auto it = cdos.find(name);
        return (it != cdos.end()) ? it->second : nullptr;
    };

    s.cls_player_state = get_cls("PlayerState");
    s.cls_icarus_player_state = get_cls("IcarusPlayerState");
    s.cls_icarus_player_character = get_cls("IcarusPlayerCharacter");
    s.cls_survival_char = get_cls("IcarusPlayerCharacterSurvival");
    s.cls_icarus_char = get_cls("IcarusCharacter");
    s.cls_npc_character = get_cls("IcarusNPCCharacter");
    s.cls_mount_character = get_cls("IcarusMountCharacter");
    s.cls_player_controller = get_cls("PlayerController");
    s.cls_survival_gm = get_cls("IcarusGameModeSurvival");
    s.cls_entry_gm = get_cls("DedicatedServerEntryGameMode");
    s.cls_icarus_gm = get_cls("IcarusGameModeBase");
    s.cls_game_session = get_cls("GameSession");
    s.cls_inventory = get_cls("Inventory");
    s.cls_time_of_day_sub = get_cls("TimeOfDaySubsystem");
    s.cls_weather_controller = get_cls("WeatherController");
    s.cls_weather_manager = get_cls("WeatherManagerComponent");

    s.fn_post_login = reflection_.FindFunctionInClass(get_cls("GameModeBase"), "K2_PostLogin");
    s.fn_on_logout = reflection_.FindFunctionInClass(get_cls("GameModeBase"), "K2_OnLogout");
    s.fn_server_send_chat = reflection_.FindFunctionInClass(get_cls("IcarusPlayerController"), "ServerSendChatMessage");
    s.fn_process_chat = reflection_.FindFunctionInClass(get_cls("IcarusPlayerController"), "ProcessChatMessage");
    s.fn_client_receive_chat = reflection_.FindFunctionInClass(get_cls("IcarusPlayerController"), "ClientReceiveChatMessage");
    s.fn_client_receive_server_msg = reflection_.FindFunctionInClass(get_cls("IcarusPlayerController"), "ClientReceiveServerMessage");
    s.fn_client_message = reflection_.FindFunctionInClass(s.cls_player_controller, "ClientMessage");
    s.fn_admin_say = reflection_.FindFunctionInClass(s.cls_icarus_gm, "AdminSay");
    s.fn_kick_player = reflection_.FindFunctionInClass(s.cls_icarus_gm, "KickPlayer");
    s.fn_on_player_death = reflection_.FindFunctionInClass(get_cls("IcarusPlayerController"), "OnServer_PlayerDeath");
    s.fn_k2_get_actor_location = reflection_.FindFunctionInClass(get_cls("Actor"), "K2_GetActorLocation");
    s.fn_k2_teleport_to = reflection_.FindFunctionInClass(get_cls("Actor"), "K2_TeleportTo");
    s.fn_teleport_transform = reflection_.FindFunctionInClass(get_cls("TeleportManagerSubsystem"), "TeleportPlayer_Transform");
    s.fn_on_server_add_item = reflection_.FindFunctionInClass(get_cls("IcarusController"), "OnServer_AddItem");
    s.fn_get_user_id = reflection_.FindFunctionInClass(s.cls_icarus_player_state, "GetUserID");
    s.fn_has_valid_user_id = reflection_.FindFunctionInClass(s.cls_icarus_player_state, "HasValidUserID");
    s.fn_conv_string_to_text = reflection_.FindFunctionInClass(get_cls("KismetTextLibrary"), "Conv_StringToText");
    s.fn_conv_string_to_name = reflection_.FindFunctionInClass(get_cls("KismetStringLibrary"), "Conv_StringToName");
    s.fn_create_item = reflection_.FindFunctionInClass(get_cls("InventoryItemLibrary"), "CreateItem");
    s.fn_force_add_items = reflection_.FindFunctionInClass(get_cls("Inventory"), "ForceAddItems");

    // Optional gameplay event hooks (never block LIVE mode if absent in a future patch)
    s.fn_npc_on_actor_death = reflection_.FindFunctionInClass(s.cls_npc_character, "OnActorDeath");
    if (ue4::UClass* craft_sub = reflection_.FindClass("CraftingSubsystem")) {
        s.fn_broadcast_crafted_item = reflection_.FindFunctionInClass(craft_sub, "BroadcastCraftedItemDelegate");
    }
    if (ue4::UClass* build_sub = reflection_.FindClass("BuildingSubsystem")) {
        s.fn_broadcast_piece_placed = reflection_.FindFunctionInClass(build_sub, "BroadcastBuildingPiecePlacedDelegate");
        s.fn_broadcast_piece_removed = reflection_.FindFunctionInClass(build_sub, "BroadcastBuildingPieceRemovedDelegate");
    }

    // Admin suite UFunctions
    ue4::UClass* cheat_cls = get_cls("CheatController");
    ue4::UClass* actor_cls = get_cls("Actor");
    ue4::UClass* char_cls = get_cls("Character");
    ue4::UClass* cmc_cls = get_cls("CharacterMovementComponent");
    ue4::UClass* actor_state_cls = get_cls("ActorState");
    ue4::UClass* ksl_cls = get_cls("KismetSystemLibrary");

    s.fn_set_god_mode = reflection_.FindFunctionInClass(cheat_cls, "SetGodModeEnabled");
    s.fn_set_unlimited_resources = reflection_.FindFunctionInClass(cheat_cls, "SetUnlimitedResourcesEnabled");
    s.fn_set_unlock_all_recipes = reflection_.FindFunctionInClass(cheat_cls, "SetUnlockAllRecipes");
    s.fn_set_actor_hidden = reflection_.FindFunctionInClass(actor_cls, "SetActorHiddenInGame");
    s.fn_on_actor_hidden_updated = reflection_.FindFunctionInClass(s.cls_icarus_player_character, "OnActorHiddenStateUpdated");
    s.fn_set_actor_collision = reflection_.FindFunctionInClass(actor_cls, "SetActorEnableCollision");
    s.fn_set_movement_mode = reflection_.FindFunctionInClass(cmc_cls, "SetMovementMode");
    s.fn_get_control_rotation = reflection_.FindFunctionInClass(get_cls("Controller"), "GetControlRotation");
    s.fn_get_eyes_view_point = reflection_.FindFunctionInClass(actor_cls, "GetActorEyesViewPoint");
    s.fn_line_trace_single = reflection_.FindFunctionInClass(ksl_cls, "LineTraceSingle");
    s.fn_get_max_health = reflection_.FindFunctionInClass(actor_state_cls, "GetMaxHealth");
    s.fn_set_health = reflection_.FindFunctionInClass(actor_state_cls, "SetHealth");
    s.fn_actor_state_kill = reflection_.FindFunctionInClass(actor_state_cls, "Kill");
    s.fn_set_building_integrity = reflection_.FindFunctionInClass(cheat_cls, "SetBuildingIntegrityDisabled");
    s.fn_set_sheltered_disabled = reflection_.FindFunctionInClass(cheat_cls, "SetShelteredRequiredDisabled");
    s.fn_ban_player = reflection_.FindFunctionInClass(s.cls_icarus_gm, "BanPlayer");
    s.fn_unban_player = reflection_.FindFunctionInClass(s.cls_icarus_gm, "UnbanPlayer");
    s.fn_get_item_stack_count = reflection_.FindFunctionInClass(get_cls("InventoryItemLibrary"), "GetItemStackCount");
    s.fn_inv_remove_all_items = reflection_.FindFunctionInClass(s.cls_inventory, "RemoveAllItems");
    s.fn_set_time_of_day = reflection_.FindFunctionInClass(s.cls_time_of_day_sub, "SetTimeOfDay");
    s.fn_get_time_of_day = reflection_.FindFunctionInClass(s.cls_time_of_day_sub, "GetTimeOfDay");

    // Wave-3 UFunctions
    ue4::UClass* cs_cls = get_cls("CharacterState");
    ue4::UClass* scs_cls = get_cls("SurvivalCharacterState");
    ue4::UClass* ai_bp_cls = get_cls("AIBlueprintHelperLibrary");
    ue4::UClass* ai_setup_cls = get_cls("AISetupLibrary");
    ue4::UClass* item_lib_cls = get_cls("InventoryItemLibrary");

    s.fn_weather_force_stop = reflection_.FindFunctionInClass(s.cls_weather_controller, "ForceStopAllWeatherEvents");
    s.fn_weather_add_event = reflection_.FindFunctionInClass(s.cls_weather_controller, "AddWeatherEvent");
    s.fn_wm_set_rain = reflection_.FindFunctionInClass(s.cls_weather_manager, "SetRainAmount");
    s.fn_wm_set_snow = reflection_.FindFunctionInClass(s.cls_weather_manager, "SetSnowAmount");
    s.fn_wm_set_wind = reflection_.FindFunctionInClass(s.cls_weather_manager, "SetWindForce");
    s.fn_wm_set_cloudy = reflection_.FindFunctionInClass(s.cls_weather_manager, "SetCloudyAmount");
    s.fn_wm_set_hail = reflection_.FindFunctionInClass(s.cls_weather_manager, "SetHail");
    s.fn_wm_set_whiteout = reflection_.FindFunctionInClass(s.cls_weather_manager, "SetWhiteout");
    s.fn_wm_set_fog = reflection_.FindFunctionInClass(s.cls_weather_manager, "SetFogDensity");

    s.fn_k2_destroy_actor = reflection_.FindFunctionInClass(actor_cls, "K2_DestroyActor");
    s.fn_spawn_ai_from_class = reflection_.FindFunctionInClass(ai_bp_cls, "SpawnAIFromClass");
    s.fn_get_ai_setup_struct = reflection_.FindFunctionInClass(ai_setup_cls, "GetAISetupStruct");
    s.fn_load_class_asset_blocking = reflection_.FindFunctionInClass(ksl_cls, "LoadClassAsset_Blocking");

    s.fn_get_health = reflection_.FindFunctionInClass(actor_state_cls, "GetHealth");
    s.fn_is_alive = reflection_.FindFunctionInClass(actor_state_cls, "IsAlive");
    s.fn_actor_state_respawn = reflection_.FindFunctionInClass(actor_state_cls, "Respawn");
    s.fn_char_survival_respawn = reflection_.FindFunctionInClass(s.cls_survival_char, "Respawn");

    s.fn_get_stamina = reflection_.FindFunctionInClass(cs_cls, "GetStamina");
    s.fn_get_max_stamina = reflection_.FindFunctionInClass(cs_cls, "GetMaxStamina");
    s.fn_set_stamina = reflection_.FindFunctionInClass(cs_cls, "SetStamina");
    s.fn_add_experience = reflection_.FindFunctionInClass(cs_cls, "AddExperience");
    s.fn_get_experience = reflection_.FindFunctionInClass(cs_cls, "GetExperience");

    s.fn_get_oxygen = reflection_.FindFunctionInClass(scs_cls, "GetOxygen");
    s.fn_get_max_oxygen = reflection_.FindFunctionInClass(scs_cls, "GetMaxOxygen");
    s.fn_set_oxygen = reflection_.FindFunctionInClass(scs_cls, "SetOxygen");
    s.fn_get_water = reflection_.FindFunctionInClass(scs_cls, "GetWater");
    s.fn_get_max_water = reflection_.FindFunctionInClass(scs_cls, "GetMaxWater");
    s.fn_set_water = reflection_.FindFunctionInClass(scs_cls, "SetWater");
    s.fn_get_food = reflection_.FindFunctionInClass(scs_cls, "GetFood");
    s.fn_get_max_food = reflection_.FindFunctionInClass(scs_cls, "GetMaxFood");
    s.fn_set_food = reflection_.FindFunctionInClass(scs_cls, "SetFood");

    s.fn_get_durable_data = reflection_.FindFunctionInClass(item_lib_cls, "GetDurableData");
    s.fn_inv_set_dynamic_prop = reflection_.FindFunctionInClass(s.cls_inventory, "SetItemDynamicProperty");
    s.fn_inv_mark_slot_dirty = reflection_.FindFunctionInClass(s.cls_inventory, "MarkSlotIndexDirty");
    s.fn_set_view_target = reflection_.FindFunctionInClass(s.cls_player_controller, "SetViewTargetWithBlend");
    s.fn_force_prospect_save = reflection_.FindFunctionInClass(s.cls_survival_gm, "ForceImmediateProspectSave");

    s.cdo_kismet_text = get_cdo("KismetTextLibrary");
    s.cdo_kismet_string = get_cdo("KismetStringLibrary");
    s.cdo_kismet_system = get_cdo("KismetSystemLibrary");
    s.cdo_inventory_item_lib = get_cdo("InventoryItemLibrary");
    s.cdo_ai_blueprint_lib = get_cdo("AIBlueprintHelperLibrary");
    s.cdo_ai_setup_lib = get_cdo("AISetupLibrary");
    s.struct_item_data = get_struct("ItemData");
    s.struct_item_template_row = get_struct("ItemTemplateRowHandle");
    s.struct_items_static_row = get_struct("ItemsStaticRowHandle");
    s.struct_hit_result = get_struct("HitResult");
    s.struct_inv_slots_array = get_struct("InventorySlotsFastArray");
    s.struct_inv_slot = get_struct("InventorySlot");
    s.struct_durable_data = get_struct("DurableData");
    s.struct_ai_setup = get_struct("AISetup");
    s.struct_biomes_row = get_struct("BiomesRowHandle");
    s.struct_biomes_enum = get_struct("BiomesEnum");
    s.struct_weather_events_row = get_struct("WeatherEventsRowHandle");
    if (s.struct_biomes_enum) {
        s.off_biomes_enum_value = reflection_.FindPropertyOffset(s.struct_biomes_enum, "Value");
    }

    if (s.cls_icarus_player_state) {
        s.off_ps_cheat_controller = reflection_.FindPropertyOffset(s.cls_icarus_player_state, "CheatController");
        s.off_ps_active_char_state = reflection_.FindPropertyOffset(s.cls_icarus_player_state, "ActivePlayerCharacterState");
    }
    if (char_cls) {
        s.off_char_movement = reflection_.FindPropertyOffset(char_cls, "CharacterMovement");
    }
    if (cmc_cls) {
        s.off_cmc_max_walk_speed = reflection_.FindPropertyOffset(cmc_cls, "MaxWalkSpeed");
        s.off_cmc_max_fly_speed = reflection_.FindPropertyOffset(cmc_cls, "MaxFlySpeed");
        s.prop_cmc_cheat_flying = static_cast<const ue4::FBoolProperty*>(reflection_.FindProperty(cmc_cls, "bCheatFlying"));
    }
    if (actor_cls) {
        s.prop_actor_can_be_damaged = static_cast<const ue4::FBoolProperty*>(reflection_.FindProperty(actor_cls, "bCanBeDamaged"));
    }
    if (s.struct_hit_result) {
        s.off_hit_impact_point = reflection_.FindPropertyOffset(s.struct_hit_result, "ImpactPoint");
        s.off_hit_location = reflection_.FindPropertyOffset(s.struct_hit_result, "Location");
    }

    auto first_prop_offset = [&](ue4::UFunction* fn, const char* type_name, int32_t fallback = -1) -> int32_t {
        if (!fn) return fallback;
        for (const auto& p : reflection_.DescribeProperties(fn, false)) {
            if (p.type_name == type_name) return p.offset;
        }
        return fallback;
    };

    s.off_god_enabled = first_prop_offset(s.fn_set_god_mode, "BoolProperty", 0);
    s.off_unlim_enabled = first_prop_offset(s.fn_set_unlimited_resources, "BoolProperty", 0);
    s.off_recipes_enabled = first_prop_offset(s.fn_set_unlock_all_recipes, "BoolProperty", 0);
    s.off_hidden_new = first_prop_offset(s.fn_set_actor_hidden, "BoolProperty", 0);
    s.off_hidden_updated_arg = first_prop_offset(s.fn_on_actor_hidden_updated, "BoolProperty", 0);
    s.off_collision_new = first_prop_offset(s.fn_set_actor_collision, "BoolProperty", 0);
    if (s.fn_set_movement_mode) {
        s.off_move_mode_new = reflection_.FindPropertyOffset(s.fn_set_movement_mode, "NewMovementMode");
        s.off_move_mode_custom = reflection_.FindPropertyOffset(s.fn_set_movement_mode, "NewCustomMode");
    }
    if (s.fn_get_control_rotation) {
        s.off_ctrl_rot_ret = reflection_.FindPropertyOffset(s.fn_get_control_rotation, "ReturnValue");
    }
    if (s.fn_get_eyes_view_point) {
        s.off_eyes_loc = reflection_.FindPropertyOffset(s.fn_get_eyes_view_point, "OutLocation");
        s.off_eyes_rot = reflection_.FindPropertyOffset(s.fn_get_eyes_view_point, "OutRotation");
    }
    if (s.fn_get_max_health) {
        s.off_get_max_health_ret = reflection_.FindPropertyOffset(s.fn_get_max_health, "ReturnValue");
    }
    s.off_set_health_val = first_prop_offset(s.fn_set_health, "IntProperty", 0);
    s.off_integrity_enabled = first_prop_offset(s.fn_set_building_integrity, "BoolProperty", 0);
    s.off_shelter_enabled = first_prop_offset(s.fn_set_sheltered_disabled, "BoolProperty", 0);
    if (s.fn_ban_player) {
        for (const auto& p : reflection_.DescribeProperties(s.fn_ban_player, false)) {
            if (p.type_name == "StrProperty" && s.off_ban_str < 0) s.off_ban_str = p.offset;
            else if (p.type_name == "TextProperty" && s.off_ban_text < 0) s.off_ban_text = p.offset;
        }
    }
    s.off_unban_str = first_prop_offset(s.fn_unban_player, "StrProperty", -1);
    if (s.cls_inventory) {
        s.off_inv_slots_struct = reflection_.FindPropertyOffset(s.cls_inventory, "Slots");
    }
    if (s.struct_inv_slots_array) {
        s.off_slots_fast_array = reflection_.FindPropertyOffset(s.struct_inv_slots_array, "Slots");
    }
    if (s.struct_inv_slot) {
        s.off_slot_index = reflection_.FindPropertyOffset(s.struct_inv_slot, "Index");
        s.off_slot_item_data = reflection_.FindPropertyOffset(s.struct_inv_slot, "ItemData");
    }
    if (s.fn_get_item_stack_count) {
        for (const auto& p : reflection_.DescribeProperties(s.fn_get_item_stack_count, false)) {
            if (p.type_name == "StructProperty" && s.off_stack_count_item < 0) s.off_stack_count_item = p.offset;
            else if (p.name == "ReturnValue" && p.type_name == "IntProperty") s.off_stack_count_ret = p.offset;
        }
    }
    s.off_set_time_val = first_prop_offset(s.fn_set_time_of_day, "FloatProperty", 0);
    if (s.fn_get_time_of_day) {
        int idx = 0;
        for (const auto& p : reflection_.DescribeProperties(s.fn_get_time_of_day, false)) {
            if (p.type_name == "FloatProperty") {
                if (idx == 0) s.off_get_time_h = p.offset;
                else if (idx == 1) s.off_get_time_m = p.offset;
                else if (idx == 2) s.off_get_time_s = p.offset;
                ++idx;
            }
        }
    }
    if (s.fn_line_trace_single) {
        s.off_trace_world = reflection_.FindPropertyOffset(s.fn_line_trace_single, "WorldContextObject");
        s.off_trace_start = reflection_.FindPropertyOffset(s.fn_line_trace_single, "Start");
        s.off_trace_end = reflection_.FindPropertyOffset(s.fn_line_trace_single, "End");
        s.off_trace_channel = reflection_.FindPropertyOffset(s.fn_line_trace_single, "TraceChannel");
        s.off_trace_complex = reflection_.FindPropertyOffset(s.fn_line_trace_single, "bTraceComplex");
        s.off_trace_debug = reflection_.FindPropertyOffset(s.fn_line_trace_single, "DrawDebugType");
        s.off_trace_out_hit = reflection_.FindPropertyOffset(s.fn_line_trace_single, "OutHit");
        s.off_trace_ignore_self = reflection_.FindPropertyOffset(s.fn_line_trace_single, "bIgnoreSelf");
        s.off_trace_ret = reflection_.FindPropertyOffset(s.fn_line_trace_single, "ReturnValue");
    }

    if (ue4::UClass* ctrl_cls = get_cls("Controller")) {
        s.off_ctrl_player_state = reflection_.FindPropertyOffset(ctrl_cls, "PlayerState");
        s.off_ctrl_pawn = reflection_.FindPropertyOffset(ctrl_cls, "Pawn");
    }
    if (s.cls_player_state) {
        s.off_ps_player_name = reflection_.FindPropertyOffset(s.cls_player_state, "PlayerNamePrivate");
        s.off_ps_player_id = reflection_.FindPropertyOffset(s.cls_player_state, "PlayerID");
        s.off_ps_ping = reflection_.FindPropertyOffset(s.cls_player_state, "Ping");
    }

    // Wave-3 parameter offset & numeric-type resolution
    auto resolve_num_param = [&](ue4::UFunction* fn, const char* name, int32_t& out_off, bool& out_is_float) {
        out_off = -1;
        out_is_float = false;
        if (!fn) return;
        for (const auto& p : reflection_.DescribeProperties(fn, false)) {
            if (!name || p.name == name) {
                if (p.type_name == "IntProperty" || p.type_name == "FloatProperty") {
                    out_off = p.offset;
                    out_is_float = (p.type_name == "FloatProperty");
                    return;
                }
            }
        }
    };

    if (s.cls_icarus_char) {
        s.off_icarus_char_actor_state = reflection_.FindPropertyOffset(s.cls_icarus_char, "ActorState");
    }
    if (actor_state_cls) {
        s.off_actor_state_current_biome = reflection_.FindPropertyOffset(actor_state_cls, "CurrentBiome");
    }
    if (s.fn_weather_add_event) {
        s.off_weather_add_biome = reflection_.FindPropertyOffset(s.fn_weather_add_event, "Biome");
        s.off_weather_add_event = reflection_.FindPropertyOffset(s.fn_weather_add_event, "Event");
        s.off_weather_add_start = reflection_.FindPropertyOffset(s.fn_weather_add_event, "StartTime");
        s.off_weather_add_ret = reflection_.FindPropertyOffset(s.fn_weather_add_event, "ReturnValue");
    }
    if (s.fn_wm_set_rain) {
        s.off_wm_biome = reflection_.FindPropertyOffset(s.fn_wm_set_rain, "Biome");
        s.off_wm_amount = reflection_.FindPropertyOffset(s.fn_wm_set_rain, "Amount");
    }
    if (s.fn_spawn_ai_from_class) {
        s.off_spawn_ai_world = reflection_.FindPropertyOffset(s.fn_spawn_ai_from_class, "WorldContextObject");
        s.off_spawn_ai_class = reflection_.FindPropertyOffset(s.fn_spawn_ai_from_class, "PawnClass");
        s.off_spawn_ai_bt = reflection_.FindPropertyOffset(s.fn_spawn_ai_from_class, "BehaviorTree");
        s.off_spawn_ai_loc = reflection_.FindPropertyOffset(s.fn_spawn_ai_from_class, "Location");
        s.off_spawn_ai_rot = reflection_.FindPropertyOffset(s.fn_spawn_ai_from_class, "Rotation");
        s.off_spawn_ai_nocollide = reflection_.FindPropertyOffset(s.fn_spawn_ai_from_class, "bNoCollisionFail");
        s.off_spawn_ai_owner = reflection_.FindPropertyOffset(s.fn_spawn_ai_from_class, "Owner");
        s.off_spawn_ai_ret = reflection_.FindPropertyOffset(s.fn_spawn_ai_from_class, "ReturnValue");
    }
    if (s.fn_get_ai_setup_struct) {
        s.off_ai_setup_rh = reflection_.FindPropertyOffset(s.fn_get_ai_setup_struct, "RowHandle");
        s.off_ai_setup_paths = reflection_.FindPropertyOffset(s.fn_get_ai_setup_struct, "Paths");
        s.off_ai_setup_out = reflection_.FindPropertyOffset(s.fn_get_ai_setup_struct, "AISetup");
    }
    if (s.struct_ai_setup) {
        s.off_ai_setup_actor_class = reflection_.FindPropertyOffset(s.struct_ai_setup, "ActorClass");
    }
    if (s.fn_load_class_asset_blocking) {
        s.off_load_cls_asset = reflection_.FindPropertyOffset(s.fn_load_class_asset_blocking, "AssetClass");
        s.off_load_cls_ret = reflection_.FindPropertyOffset(s.fn_load_class_asset_blocking, "ReturnValue");
    }

    resolve_num_param(s.fn_get_health, "ReturnValue", s.off_get_health_ret, s.is_float_get_health);
    resolve_num_param(s.fn_get_max_health, "ReturnValue", s.off_get_max_health_ret, s.is_float_get_max_health);
    resolve_num_param(s.fn_set_health, nullptr, s.off_set_health_val, s.is_float_set_health);
    if (s.fn_is_alive) {
        s.off_is_alive_ret = reflection_.FindPropertyOffset(s.fn_is_alive, "ReturnValue");
    }

    resolve_num_param(s.fn_get_stamina, "ReturnValue", s.off_get_stamina_ret, s.is_float_get_stamina);
    resolve_num_param(s.fn_get_max_stamina, "ReturnValue", s.off_get_max_stamina_ret, s.is_float_get_max_stamina);
    resolve_num_param(s.fn_set_stamina, "Amount", s.off_set_stamina_val, s.is_float_set_stamina);
    resolve_num_param(s.fn_add_experience, "Amount", s.off_add_xp_val, s.is_float_add_xp);
    resolve_num_param(s.fn_get_experience, "ReturnValue", s.off_get_xp_ret, s.is_float_get_xp);

    resolve_num_param(s.fn_get_oxygen, "ReturnValue", s.off_get_oxygen_ret, s.is_float_get_oxygen);
    resolve_num_param(s.fn_get_max_oxygen, "ReturnValue", s.off_get_max_oxygen_ret, s.is_float_get_max_oxygen);
    resolve_num_param(s.fn_set_oxygen, "Amount", s.off_set_oxygen_val, s.is_float_set_oxygen);
    resolve_num_param(s.fn_get_water, "ReturnValue", s.off_get_water_ret, s.is_float_get_water);
    resolve_num_param(s.fn_get_max_water, "ReturnValue", s.off_get_max_water_ret, s.is_float_get_max_water);
    resolve_num_param(s.fn_set_water, "Amount", s.off_set_water_val, s.is_float_set_water);
    resolve_num_param(s.fn_get_food, "ReturnValue", s.off_get_food_ret, s.is_float_get_food);
    resolve_num_param(s.fn_get_max_food, "ReturnValue", s.off_get_max_food_ret, s.is_float_get_max_food);
    resolve_num_param(s.fn_set_food, "Amount", s.off_set_food_val, s.is_float_set_food);

    if (s.fn_get_durable_data) {
        s.off_durable_item = reflection_.FindPropertyOffset(s.fn_get_durable_data, "Item");
        s.off_durable_paths = reflection_.FindPropertyOffset(s.fn_get_durable_data, "Paths");
        s.off_durable_out = reflection_.FindPropertyOffset(s.fn_get_durable_data, "DurableData");
    }
    if (s.struct_durable_data) {
        for (const auto& p : reflection_.DescribeProperties(s.struct_durable_data, false)) {
            if (p.name == "Max_Durability") {
                s.off_durable_max_durability = p.offset;
                s.is_float_max_durability = (p.type_name == "FloatProperty");
                break;
            }
        }
    }
    if (s.fn_inv_set_dynamic_prop) {
        s.off_set_dyn_loc = reflection_.FindPropertyOffset(s.fn_inv_set_dynamic_prop, "Location");
        s.off_set_dyn_prop = reflection_.FindPropertyOffset(s.fn_inv_set_dynamic_prop, "Property");
        s.off_set_dyn_val = reflection_.FindPropertyOffset(s.fn_inv_set_dynamic_prop, "Value");
        s.off_set_dyn_ret = reflection_.FindPropertyOffset(s.fn_inv_set_dynamic_prop, "ReturnValue");
    }
    if (s.fn_inv_mark_slot_dirty) {
        s.off_mark_dirty_slot = reflection_.FindPropertyOffset(s.fn_inv_mark_slot_dirty, "SlotIndex");
        s.off_mark_dirty_skip = reflection_.FindPropertyOffset(s.fn_inv_mark_slot_dirty, "bSkipUpdates");
    }
    if (!reflection_.FindEnumValue("EDynamicItemProperties", "Durability", &s.enum_val_durability)) {
        s.enum_val_durability = -1;
    }
    if (s.fn_set_view_target) {
        s.off_vt_target = reflection_.FindPropertyOffset(s.fn_set_view_target, "NewViewTarget");
        s.off_vt_blend_time = reflection_.FindPropertyOffset(s.fn_set_view_target, "BlendTime");
        s.off_vt_blend_func = reflection_.FindPropertyOffset(s.fn_set_view_target, "BlendFunc");
        s.off_vt_blend_exp = reflection_.FindPropertyOffset(s.fn_set_view_target, "BlendExp");
        s.off_vt_lock = reflection_.FindPropertyOffset(s.fn_set_view_target, "bLockOutgoing");
    }
    if (s.cls_game_session) {
        s.off_game_session_max_players = reflection_.FindPropertyOffset(s.cls_game_session, "MaxPlayers");
    }
    if (s.fn_server_send_chat) {
        s.off_chat_msg = reflection_.FindPropertyOffset(s.fn_server_send_chat, "Message");
    }
    if (s.fn_post_login) {
        s.off_postlogin_player = reflection_.FindPropertyOffset(s.fn_post_login, "NewPlayer");
    }
    if (s.fn_on_logout) {
        s.off_logout_ctrl = reflection_.FindPropertyOffset(s.fn_on_logout, "ExitingController");
    }
    if (s.fn_k2_get_actor_location) {
        s.off_k2_get_loc_ret = reflection_.FindPropertyOffset(s.fn_k2_get_actor_location, "ReturnValue");
    }
    if (s.fn_k2_teleport_to) {
        s.off_k2_teleport_loc = reflection_.FindPropertyOffset(s.fn_k2_teleport_to, "DestLocation");
        s.off_k2_teleport_rot = reflection_.FindPropertyOffset(s.fn_k2_teleport_to, "DestRotation");
    }
    if (s.struct_item_data) {
        s.off_item_data_static = reflection_.FindPropertyOffset(s.struct_item_data, "ItemStaticData");
    }
    if (ue4::UStruct* rh = s.struct_items_static_row ? s.struct_items_static_row : s.struct_item_template_row) {
        s.off_row_handle_name = reflection_.FindPropertyOffset(rh, "RowName");
        s.off_row_handle_table = reflection_.FindPropertyOffset(rh, "DataTableName");
    }
    if (s.fn_create_item) {
        s.off_create_item_in = reflection_.FindPropertyOffset(s.fn_create_item, "ItemData");
        s.off_create_item_world = reflection_.FindPropertyOffset(s.fn_create_item, "WorldContextObject");
        s.off_create_item_ret = reflection_.FindPropertyOffset(s.fn_create_item, "ReturnValue");
    }
    if (s.fn_on_server_add_item) {
        const auto props = reflection_.DescribeProperties(s.fn_on_server_add_item, false);
        for (const auto& p : props) {
            if (p.type_name == "StructProperty" && s.off_add_item_data < 0) {
                s.off_add_item_data = p.offset;
            }
        }
        if (s.off_add_item_data < 0) {
            s.off_add_item_data = 0;
        }
    }

    // Cache UFunction parameter offsets once so runtime RPCs never call DescribeProperties().
    if (s.fn_conv_string_to_name) {
        const auto props = reflection_.DescribeProperties(s.fn_conv_string_to_name, false);
        for (const auto& p : props) {
            if (p.type_name == "StrProperty" && s.off_conv_name_in < 0) s.off_conv_name_in = p.offset;
            else if (p.name == "ReturnValue" && p.type_name == "NameProperty") s.off_conv_name_ret = p.offset;
        }
    }
    if (s.fn_conv_string_to_text) {
        const auto props = reflection_.DescribeProperties(s.fn_conv_string_to_text, false);
        for (const auto& p : props) {
            if (p.type_name == "StrProperty" && s.off_conv_text_in < 0) s.off_conv_text_in = p.offset;
            else if (p.name == "ReturnValue" && p.type_name == "TextProperty") s.off_conv_text_ret = p.offset;
        }
    }
    if (s.fn_admin_say) {
        const auto props = reflection_.DescribeProperties(s.fn_admin_say, false);
        for (const auto& p : props) {
            if (p.type_name == "StrProperty") {
                s.off_admin_say_msg = p.offset;
                break;
            }
        }
        if (s.off_admin_say_msg < 0 && s.fn_admin_say->parms_size >= sizeof(ue4::FString)) {
            s.off_admin_say_msg = 0;
        }
    }
    if (s.fn_client_receive_chat) {
        const auto props = reflection_.DescribeProperties(s.fn_client_receive_chat, false);
        for (const auto& p : props) {
            if (p.name == "Message" && p.type_name == "StrProperty") s.off_client_chat_msg = p.offset;
            else if (p.name == "FromPlayer" && p.type_name == "StrProperty") s.off_client_chat_from = p.offset;
            else if (p.name == "FromPlayer" && p.type_name == "ObjectProperty") s.off_client_chat_from_obj = p.offset;
        }
    }
    if (s.fn_client_receive_server_msg) {
        const auto props = reflection_.DescribeProperties(s.fn_client_receive_server_msg, false);
        for (const auto& p : props) {
            if (p.type_name == "StrProperty") {
                s.off_client_server_msg = p.offset;
                break;
            }
        }
        if (s.off_client_server_msg < 0 && s.fn_client_receive_server_msg->parms_size >= sizeof(ue4::FString)) {
            s.off_client_server_msg = 0;
        }
    }
    if (s.fn_kick_player) {
        const auto props = reflection_.DescribeProperties(s.fn_kick_player, false);
        int str_idx = 0;
        for (const auto& p : props) {
            if (p.type_name == "StrProperty") {
                if (str_idx == 0) s.off_kick_str0 = p.offset;
                else if (str_idx == 1) s.off_kick_str1 = p.offset;
                ++str_idx;
            } else if (p.type_name == "TextProperty" && s.off_kick_text < 0) {
                s.off_kick_text = p.offset;
            }
        }
    }

    if (s.fn_conv_string_to_name && s.cdo_kismet_string &&
        s.off_conv_name_in >= 0 && s.off_conv_name_ret >= 0) {
        if (ConvertStringToFNameOnGameThread(L"LogHeliosMod", s, &s.fname_log_helios)) {
            s.has_log_helios_name = true;
        }
    }

    // Watch only non-overlapping functions so chat never double-fires.
    auto watch = [this](ue4::UFunction* fn) {
        if (fn) hooks_.WatchFunction(fn);
    };
    watch(s.fn_post_login);
    watch(s.fn_on_logout);
    watch(s.fn_server_send_chat);
    watch(s.fn_on_player_death);
    watch(s.fn_npc_on_actor_death);
    watch(s.fn_broadcast_crafted_item);
    watch(s.fn_broadcast_piece_placed);
    watch(s.fn_broadcast_piece_removed);
    watch(s.fn_weather_add_event);
    watch(s.fn_weather_force_stop);

    {
        std::lock_guard<std::mutex> lock(symbols_mutex_);
        symbols_ = s;
    }
    symbols_ready_.store(true, std::memory_order_release);

    {
        const auto status = BuildSymbolStatusMap();
        std::size_t resolved_count = 0;
        for (const auto& [k, v] : status) {
            if (v) ++resolved_count;
        }
        if (resolved_count < status.size()) {
            WriteToServerConsole("warning",
                                 "HeliosMod bridge live with missing symbols (" + std::to_string(resolved_count) + "/" +
                                     std::to_string(status.size()) + " resolved, build=" +
                                     reflection_.ServerBuild() + ").");
        }
    }

    LogLine("Symbols resolved (UObjects=" + std::to_string(reflection_.GetObjectCount()) +
            ") Controller::PlayerState=" + HexOffset(s.off_ctrl_player_state) +
            " Controller::Pawn=" + HexOffset(s.off_ctrl_pawn) +
            " PS::PlayerNamePrivate=" + HexOffset(s.off_ps_player_name) +
            " PS::PlayerId=" + HexOffset(s.off_ps_player_id));

    auto log_fn_schema = [&](const char* label, ue4::UFunction* fn) {
        if (!fn) {
            LogLine(std::string("SCHEMA ") + label + " -> MISSING");
            return;
        }
        const auto props = reflection_.DescribeProperties(fn, false);
        LogLine(std::string("SCHEMA ") + label + " (parmsSize=" + std::to_string(fn->parms_size) +
                "): " + reflection_.FormatPropertyList(props));
    };

    log_fn_schema("ServerSendChatMessage", s.fn_server_send_chat);
    log_fn_schema("ClientReceiveChatMessage", s.fn_client_receive_chat);
    log_fn_schema("ClientReceiveServerMessage", s.fn_client_receive_server_msg);
    log_fn_schema("ProcessChatMessage", s.fn_process_chat);
    log_fn_schema("ClientMessage", s.fn_client_message);
    log_fn_schema("AdminSay", s.fn_admin_say);
    log_fn_schema("KickPlayer", s.fn_kick_player);
    log_fn_schema("K2_PostLogin", s.fn_post_login);
    log_fn_schema("K2_OnLogout", s.fn_on_logout);
    log_fn_schema("K2_GetActorLocation", s.fn_k2_get_actor_location);
    log_fn_schema("K2_TeleportTo", s.fn_k2_teleport_to);
    log_fn_schema("TeleportPlayer_Transform", s.fn_teleport_transform);
    log_fn_schema("OnServer_AddItem", s.fn_on_server_add_item);
    log_fn_schema("GetUserID", s.fn_get_user_id);
    log_fn_schema("HasValidUserID", s.fn_has_valid_user_id);
    log_fn_schema("Conv_StringToText", s.fn_conv_string_to_text);
    log_fn_schema("Conv_StringToName", s.fn_conv_string_to_name);
    log_fn_schema("CreateItem", s.fn_create_item);
    log_fn_schema("ForceAddItems", s.fn_force_add_items);

    LogLine("CDOs: KismetText=" + HexPtr(s.cdo_kismet_text) +
            " KismetString=" + HexPtr(s.cdo_kismet_string) +
            " InventoryItemLib=" + HexPtr(s.cdo_inventory_item_lib));

    if (s.struct_item_data) {
        const auto props = reflection_.DescribeProperties(s.struct_item_data, false);
        LogLine("SCHEMA Struct ItemData (size=" + std::to_string(s.struct_item_data->properties_size) +
                "): " + reflection_.FormatPropertyList(props));
    }
    if (s.struct_item_template_row) {
        const auto props = reflection_.DescribeProperties(s.struct_item_template_row, true);
        LogLine("SCHEMA Struct ItemTemplateRowHandle (size=" + std::to_string(s.struct_item_template_row->properties_size) +
                "): " + reflection_.FormatPropertyList(props));
    }
    if (s.struct_items_static_row) {
        const auto props = reflection_.DescribeProperties(s.struct_items_static_row, true);
        LogLine("SCHEMA Struct ItemsStaticRowHandle (size=" + std::to_string(s.struct_items_static_row->properties_size) +
                "): " + reflection_.FormatPropertyList(props));
    }
    const bool item_give_ready =
        s.fn_on_server_add_item && s.fn_create_item && s.cdo_inventory_item_lib &&
        s.fn_conv_string_to_name && s.cdo_kismet_string &&
        s.off_item_data_static >= 0 && s.off_row_handle_name >= 0 && s.off_row_handle_table >= 0 &&
        s.off_create_item_in >= 0 && s.off_create_item_world >= 0 && s.off_create_item_ret >= 0 &&
        s.off_add_item_data >= 0;
    LogLine(std::string("ItemGiveReady=") + (item_give_ready ? "true" : "false") +
            " ItemStaticData=" + HexOffset(s.off_item_data_static) +
            " RowName=" + HexOffset(s.off_row_handle_name) +
            " DataTableName=" + HexOffset(s.off_row_handle_table) +
            " CreateItem(in=" + HexOffset(s.off_create_item_in) +
            ", world=" + HexOffset(s.off_create_item_world) +
            ", ret=" + HexOffset(s.off_create_item_ret) + ")");

    log_fn_schema("SetGodModeEnabled", s.fn_set_god_mode);
    log_fn_schema("SetUnlimitedResourcesEnabled", s.fn_set_unlimited_resources);
    log_fn_schema("SetUnlockAllRecipes", s.fn_set_unlock_all_recipes);
    log_fn_schema("SetActorHiddenInGame", s.fn_set_actor_hidden);
    log_fn_schema("OnActorHiddenStateUpdated", s.fn_on_actor_hidden_updated);
    log_fn_schema("SetActorEnableCollision", s.fn_set_actor_collision);
    log_fn_schema("SetMovementMode", s.fn_set_movement_mode);
    log_fn_schema("GetControlRotation", s.fn_get_control_rotation);
    log_fn_schema("GetActorEyesViewPoint", s.fn_get_eyes_view_point);
    log_fn_schema("LineTraceSingle", s.fn_line_trace_single);
    log_fn_schema("GetMaxHealth", s.fn_get_max_health);
    log_fn_schema("SetHealth", s.fn_set_health);
    log_fn_schema("ActorState::Kill", s.fn_actor_state_kill);
    log_fn_schema("SetBuildingIntegrityDisabled", s.fn_set_building_integrity);
    log_fn_schema("SetShelteredRequiredDisabled", s.fn_set_sheltered_disabled);
    log_fn_schema("BanPlayer", s.fn_ban_player);
    log_fn_schema("UnbanPlayer", s.fn_unban_player);
    log_fn_schema("GetItemStackCount", s.fn_get_item_stack_count);
    log_fn_schema("RemoveAllItems", s.fn_inv_remove_all_items);
    log_fn_schema("SetTimeOfDay", s.fn_set_time_of_day);
    log_fn_schema("GetTimeOfDay", s.fn_get_time_of_day);
    LogLine("InvOffsets: Slots=" + HexOffset(s.off_inv_slots_struct) +
            " FastArray=" + HexOffset(s.off_slots_fast_array) +
            " SlotStride=" + std::to_string(s.struct_inv_slot ? s.struct_inv_slot->properties_size : 0) +
            " SlotIdx=" + HexOffset(s.off_slot_index) +
            " SlotItem=" + HexOffset(s.off_slot_item_data));
    LogLine("AdminOffsets: CheatCtrl=" + HexOffset(s.off_ps_cheat_controller) +
            " CharState=" + HexOffset(s.off_ps_active_char_state) +
            " CharMove=" + HexOffset(s.off_char_movement) +
            " MaxWalk=" + HexOffset(s.off_cmc_max_walk_speed) +
            " MaxFly=" + HexOffset(s.off_cmc_max_fly_speed) +
            " HitImpact=" + HexOffset(s.off_hit_impact_point) +
            " HitLoc=" + HexOffset(s.off_hit_location));

    log_fn_schema("ForceStopAllWeatherEvents", s.fn_weather_force_stop);
    log_fn_schema("AddWeatherEvent", s.fn_weather_add_event);
    log_fn_schema("SetRainAmount", s.fn_wm_set_rain);
    log_fn_schema("SpawnAIFromClass", s.fn_spawn_ai_from_class);
    log_fn_schema("GetAISetupStruct", s.fn_get_ai_setup_struct);
    log_fn_schema("LoadClassAsset_Blocking", s.fn_load_class_asset_blocking);
    log_fn_schema("GetDurableData", s.fn_get_durable_data);
    log_fn_schema("SetItemDynamicProperty", s.fn_inv_set_dynamic_prop);
    log_fn_schema("MarkSlotIndexDirty", s.fn_inv_mark_slot_dirty);
    log_fn_schema("SetViewTargetWithBlend", s.fn_set_view_target);
    log_fn_schema("AddExperience", s.fn_add_experience);
    log_fn_schema("SetOxygen", s.fn_set_oxygen);
    log_fn_schema("SetWater", s.fn_set_water);
    log_fn_schema("SetFood", s.fn_set_food);
    log_fn_schema("SetStamina", s.fn_set_stamina);
    log_fn_schema("ForceImmediateProspectSave", s.fn_force_prospect_save);
    LogLine("Wave3: EDynamicItemProperties::Durability=" + std::to_string(s.enum_val_durability) +
            " Max_DurabilityOff=" + HexOffset(s.off_durable_max_durability) +
            " isFloat=" + (s.is_float_max_durability ? "true" : "false") +
            " ActorStateOff=" + HexOffset(s.off_icarus_char_actor_state) +
            " CurrentBiomeOff=" + HexOffset(s.off_actor_state_current_biome) +
            " AISetup.ActorClass=" + HexOffset(s.off_ai_setup_actor_class) +
            " PingOff=" + HexOffset(s.off_ps_ping));

    if (s.cls_icarus_player_state) {
        const auto props = reflection_.DescribeProperties(s.cls_icarus_player_state, false);
        LogLine("SCHEMA IcarusPlayerState: " + reflection_.FormatPropertyList(props));
    }
    if (s.cls_player_state) {
        const auto props = reflection_.DescribeProperties(s.cls_player_state, false);
        LogLine("SCHEMA PlayerState: " + reflection_.FormatPropertyList(props));
    }

    // Push fresh bridge.hello non-blockingly so any already-connected daemon updates immediately.
    EnsureWaypointHookOnGameThread();
    if (hooks_.IsAttached() && !helios_dir_.empty()) {
        const std::wstring boot_flag = helios_dir_ + L"\\updates\\boot_pending.flag";
        if (FileExistsW(boot_flag)) {
            if (DeleteFileW(boot_flag.c_str())) {
                LogLine("Verified LIVE boot; cleared boot_pending.flag.");
            }
        }
    }
    EnqueueEventJson(BuildHelloJson());
}


void BridgeRuntime::OnClientConnected() {
    LogLine("Daemon WebSocket client connected.");
    SendHello();
}

std::string BridgeRuntime::BuildHelloJson() const {
    const auto status = BuildSymbolStatusMap();
    const bool live = hooks_.IsAttached();

    std::ostringstream oss;
    oss << "{\"jsonrpc\":\"2.0\",\"method\":\"bridge.hello\",\"params\":{"
        << "\"protocolVersion\":\"1.0\","
        << "\"bridgeVersion\":\"1.0.0\","
        << "\"serverBuild\":\"" << JsonEscape(reflection_.ServerBuild()) << "\","
        << "\"mode\":\"" << (live ? "live" : "diagnostic") << "\","
        << "\"symbolsResolved\":{";
    bool first = true;
    for (const auto& [k, v] : status) {
        if (!first) oss << ',';
        first = false;
        oss << "\"" << JsonEscape(k) << "\":" << (v ? "true" : "false");
    }
    oss << "},\"capabilities\":[\"rpc\",\"interceptRules\",\"heartbeat\",\"ue4Reflection\",\"gameThreadQueue\",\"playerEvents\",\"playerRpc\"]}}";
    return oss.str();
}

void BridgeRuntime::SendHello() {
    ws_server_.SendText(BuildHelloJson());
}

void BridgeRuntime::ConsoleInputLoop() {
    // Wait up to 20s for UE4's -log AllocConsole() window to appear; exit quietly in headless mode.
    HWND con_wnd = nullptr;
    for (int i = 0; i < 80 && running_.load(); ++i) {
        con_wnd = GetConsoleWindow();
        if (con_wnd != nullptr) break;
        std::this_thread::sleep_for(std::chrono::milliseconds(250));
    }
    if (!running_.load() || !con_wnd) {
        return;
    }

    HANDLE h_in = CreateFileW(L"CONIN$",
                              GENERIC_READ | GENERIC_WRITE,
                              FILE_SHARE_READ | FILE_SHARE_WRITE,
                              nullptr,
                              OPEN_EXISTING,
                              0,
                              nullptr);
    if (h_in == INVALID_HANDLE_VALUE) {
        LogLine("ConsoleInputLoop: failed to open CONIN$ (err=" + std::to_string(GetLastError()) + ").");
        return;
    }
    console_in_handle_.store(h_in, std::memory_order_release);

    DWORD mode = 0;
    if (GetConsoleMode(h_in, &mode)) {
        SetConsoleMode(h_in, mode | ENABLE_LINE_INPUT | ENABLE_ECHO_INPUT | ENABLE_PROCESSED_INPUT);
    }

    // Wait briefly for symbols_ready_ so the banner writes via native LogHeliosMod.
    for (int i = 0; i < 60 && running_.load() && !symbols_ready_.load(std::memory_order_acquire); ++i) {
        std::this_thread::sleep_for(std::chrono::milliseconds(250));
    }
    LogLine("Interactive console input ready on CONIN$.");

    wchar_t wbuf[1024]{};
    while (running_.load()) {
        DWORD read_chars = 0;
        if (!ReadConsoleW(h_in, wbuf, 1024, &read_chars, nullptr)) {
            break;
        }
        if (read_chars == 0) {
            continue;
        }

        std::string line = WideToUtf8(wbuf, static_cast<int>(read_chars));
        while (!line.empty() && (line.back() == '\r' || line.back() == '\n' || line.back() == ' ' || line.back() == '\t')) {
            line.pop_back();
        }
        std::size_t first = 0;
        while (first < line.size() && (line[first] == ' ' || line[first] == '\t')) {
            ++first;
        }
        if (first > 0) {
            line.erase(0, first);
        }
        if (line.empty()) {
            continue;
        }

        if (!ws_server_.HasClient()) {
            WriteToServerConsole("warning", "[Console] HeliosMod daemon is not connected yet.");
            continue;
        }

        LogLine("Event: console.command -> " + line);
        EnqueueEventJson("{\"jsonrpc\":\"2.0\",\"method\":\"console.command\",\"params\":{\"rawCommand\":\"" +
                         JsonEscape(line) + "\"}}");
    }

    if (void* h = console_in_handle_.exchange(nullptr, std::memory_order_acq_rel)) {
        CloseHandle(static_cast<HANDLE>(h));
    }
}

void BridgeRuntime::HeartbeatLoop() {
    const auto interval = std::chrono::milliseconds(
        config_.heartbeat_interval_ms > 500 ? config_.heartbeat_interval_ms : 500);
    while (running_.load()) {
        std::this_thread::sleep_for(interval);
        if (!running_.load()) break;
        if (!ws_server_.HasClient()) continue;

        const auto uptime = std::chrono::duration_cast<std::chrono::seconds>(
                                std::chrono::steady_clock::now() - started_at_)
                                .count();
        std::string mode = "Offline";
        int32_t player_count = 0;
        int32_t max_players = max_players_.load(std::memory_order_relaxed);
        if (hooks_.IsAttached()) {
            RunOnGameThreadSync([&]() { mode = DetectServerModeOnGameThread(&player_count, &max_players); }, 1000);
        }

        std::ostringstream oss;
        oss << "{\"jsonrpc\":\"2.0\",\"method\":\"server.heartbeat\",\"params\":{"
            << "\"state\":\"" << mode << "\","
            << "\"playerCount\":" << player_count << ","
            << "\"maxPlayers\":" << max_players << ","
            << "\"uptimeSeconds\":" << uptime << ","
            << "\"tickRate\":" << tick_rate_.load(std::memory_order_relaxed) << "}}";
        ws_server_.SendText(oss.str());
    }
}

void BridgeRuntime::SendJsonRpcResponse(const std::string& id_json, const std::string& result_json) {
    ws_server_.SendText("{\"jsonrpc\":\"2.0\",\"id\":" + id_json + ",\"result\":" + result_json + "}");
}

void BridgeRuntime::SendJsonRpcError(const std::string& id_json, int code, const std::string& message) {
    std::ostringstream oss;
    oss << "{\"jsonrpc\":\"2.0\",\"id\":" << id_json
        << ",\"error\":{\"code\":" << code << ",\"message\":\"" << JsonEscape(message) << "\"}}";
    ws_server_.SendText(oss.str());
}

void BridgeRuntime::OnMessageReceived(const std::string& json) {
    const std::string id_json = ExtractRawValue(json, "id");
    const std::string method = ExtractString(json, "method");
    if (method.empty()) {
        return;
    }

    if (HandlePlayerRpc(method, id_json, json)) {
        return;
    }
    if (HandleWorldRpc(method, id_json, json)) {
        return;
    }
    SendJsonRpcError(id_json, -32601, "MethodNotFound: " + method);
}

}  // namespace helios