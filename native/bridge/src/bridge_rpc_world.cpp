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

bool BridgeRuntime::HandleWorldRpc(const std::string& method, const std::string& id_json, const std::string& json) {
    bool handled = true;
    auto dispatch = [&]() {
    if (method == "server.log") {
        const std::string level = ExtractString(json, "level");
        const std::string category = ExtractString(json, "category");
        const std::string message = ExtractString(json, "message");
        const std::string formatted = category.empty() ? message : ("[" + category + "] " + message);
        WriteToServerConsole(level, formatted);
        if (!id_json.empty()) {
            SendJsonRpcResponse(id_json, "{\"ok\":true}");
        }
        return;
    }

    if (id_json.empty()) {
        return;
    }

    if (method == "bridge.setInterceptRules") {
        auto rules = ParseInterceptRules(json);
        const auto count = rules.size();
        hooks_.SetInterceptRules(std::move(rules));
        SendJsonRpcResponse(id_json, "{\"ok\":true,\"count\":" + std::to_string(count) + "}");
        return;
    }

    if (method == "server.getState") {
        const auto uptime = std::chrono::duration_cast<std::chrono::seconds>(
                                std::chrono::steady_clock::now() - started_at_)
                                .count();
        std::string mode = "Offline";
        int32_t player_count = 0;
        int32_t max_players = max_players_.load(std::memory_order_relaxed);
        if (hooks_.IsAttached()) {
            if (!RunOnGameThreadSync([&]() { mode = DetectServerModeOnGameThread(&player_count, &max_players); }, 3000)) {
                SendJsonRpcError(id_json, -32003, "GameThreadTimeout: server.getState");
                return;
            }
        }
        std::ostringstream oss;
        oss << "{\"mode\":\"" << mode << "\","
            << "\"prospectName\":\"\","
            << "\"playerCount\":" << player_count << ","
            << "\"maxPlayers\":" << max_players << ","
            << "\"uptimeSeconds\":" << uptime << ","
            << "\"serverBuild\":\"" << JsonEscape(reflection_.ServerBuild()) << "\"}";
        SendJsonRpcResponse(id_json, oss.str());
        return;
    }


    if (method == "server.broadcast") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string message = ExtractString(json, "message");
        const std::wstring wmsg = Utf8ToWide(message);
        bool ok = false;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                if (sym.fn_client_receive_server_msg && sym.off_client_server_msg >= 0 &&
                    sym.fn_client_receive_server_msg->parms_size >= sizeof(ue4::FString)) {
                    const auto pcs = sym.cls_player_controller
                                         ? reflection_.FindLiveInstances(sym.cls_player_controller)
                                         : reflection_.FindLiveInstances("PlayerController");
                    std::vector<uint8_t> buf(sym.fn_client_receive_server_msg->parms_size, 0);
                    WriteFStringIntoBuffer(buf, sym.off_client_server_msg, wmsg);
                    for (ue4::UObjectBase* pc : pcs) {
                        hooks_.CallOriginalProcessEvent(pc, sym.fn_client_receive_server_msg, buf.data());
                    }
                    ok = true;
                    return;
                }
                ue4::UObjectBase* gm = sym.cls_icarus_gm
                                            ? reflection_.FindFirstLiveInstance(sym.cls_icarus_gm)
                                            : reflection_.FindFirstLiveInstance("IcarusGameModeBase");
                if (!gm || !sym.fn_admin_say || sym.off_admin_say_msg < 0 ||
                    sym.fn_admin_say->parms_size < sizeof(ue4::FString)) {
                    return;
                }
                std::vector<uint8_t> buf(sym.fn_admin_say->parms_size, 0);
                WriteFStringIntoBuffer(buf, sym.off_admin_say_msg, wmsg);
                hooks_.CallOriginalProcessEvent(gm, sym.fn_admin_say, buf.data());
                ok = true;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: server.broadcast");
            return;
        }

        if (ok) SendJsonRpcResponse(id_json, "{\"ok\":true}");
        else SendJsonRpcError(id_json, -32001, "No live IcarusGameModeBase or AdminSay UFunction found (server may be in lobby)");
        return;
    }


    if (method == "server.setTime") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const float req_hours = ExtractFloat(json, "hours", 0, -1.0f);
        int status = -32001;
        std::string err = "TimeOfDaySubsystem not available (server may be in lobby).";
        float out_h = 0.0f, out_m = 0.0f, out_s = 0.0f;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                if (!sym.cls_time_of_day_sub) return;
                ue4::UObjectBase* tod = reflection_.FindFirstLiveInstance(sym.cls_time_of_day_sub);
                if (!tod) return;

                float cur_total = 0.0f;
                float cur_norm = 0.0f;
                auto read_tod = [&]() {
                    if (sym.fn_get_time_of_day && sym.off_get_time_h >= 0 && sym.off_get_time_m >= 0) {
                        std::vector<uint8_t> gbuf(sym.fn_get_time_of_day->parms_size, 0);
                        hooks_.CallOriginalProcessEvent(tod, sym.fn_get_time_of_day, gbuf.data());
                        cur_total = ReadValueAtOffset<float>(gbuf.data(), sym.off_get_time_h, cur_total);
                        cur_norm = ReadValueAtOffset<float>(gbuf.data(), sym.off_get_time_m, cur_norm);
                    }
                };

                // GetTimeOfDay returns (Total@0x0, Normalized@0x4, Realtime@0x8), NOT (H, M, S).
                read_tod();
                const float day_length = (cur_norm > 0.0005f && cur_total > 1.0f)
                                             ? (cur_total / cur_norm)
                                             : 86400.0f;

                if (req_hours >= 0.0f) {
                    if (!sym.fn_set_time_of_day || sym.off_set_time_val < 0) {
                        err = "SymbolNotResolved: TimeOfDaySubsystem::SetTimeOfDay";
                        return;
                    }
                    const float clamped = std::clamp(req_hours, 0.0f, 23.99f);
                    const float target_total = (clamped / 24.0f) * day_length;
                    std::vector<uint8_t> sbuf(sym.fn_set_time_of_day->parms_size, 0);
                    WriteValueAtOffsetChecked(sbuf, sym.off_set_time_val, &target_total, sizeof(target_total));
                    hooks_.CallOriginalProcessEvent(tod, sym.fn_set_time_of_day, sbuf.data());
                    cur_norm = clamped / 24.0f;
                    read_tod();
                }

                const float hrs24 = std::clamp(cur_norm, 0.0f, 1.0f) * 24.0f;
                out_h = std::floor(hrs24);
                const float rem_min = (hrs24 - out_h) * 60.0f;
                out_m = std::floor(rem_min);
                out_s = std::floor((rem_min - out_m) * 60.0f);
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: server.setTime");
            return;
        }

        if (status == 0) {
            std::ostringstream oss;
            oss << "{\"ok\":true,\"hours\":" << out_h << ",\"minutes\":" << out_m << ",\"seconds\":" << out_s << "}";
            SendJsonRpcResponse(id_json, oss.str());
        } else {
            SendJsonRpcError(id_json, status, err);
        }
        return;
    }


    if (method == "server.setWeather") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string weather_raw = ExtractString(json, "weather");
        const std::string weather_low = ToLowerAscii(weather_raw);
        const std::string steam_id = ExtractString(json, "steamId");
        int status = -32001;
        std::string err = "WeatherController not available (server may be in lobby).";
        std::string applied;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                ue4::UObjectBase* wc = sym.cls_weather_controller
                                           ? reflection_.FindFirstLiveInstance(sym.cls_weather_controller)
                                           : nullptr;
                ue4::UObjectBase* wm = sym.cls_weather_manager
                                           ? reflection_.FindFirstLiveInstance(sym.cls_weather_manager)
                                           : nullptr;
                if (!wc && !wm) return;

                // Resolve biome row handle (24B) from caller/first player's ActorState::CurrentBiome, else Forest.
                uint8_t biome_rh[24]{};
                bool has_biome = false;
                auto try_read_biome = [&](ue4::UObjectBase* pc) {
                    if (!pc || sym.off_ps_active_char_state < 0 || sym.off_actor_state_current_biome < 0) return;
                    ue4::UObjectBase* ps = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_player_state, nullptr);
                    if (!ps) return;
                    ue4::UObjectBase* cs = ReadValueAtOffset<ue4::UObjectBase*>(ps, sym.off_ps_active_char_state, nullptr);
                    if (!cs) return;
                    std::memcpy(biome_rh,
                                static_cast<const uint8_t*>(static_cast<const void*>(cs)) + sym.off_actor_state_current_biome,
                                sizeof(biome_rh));
                    has_biome = true;
                };
                if (!steam_id.empty()) {
                    try_read_biome(FindPlayerControllerByTarget(steam_id, sym));
                }
                if (!has_biome && sym.cls_player_controller) {
                    for (ue4::UObjectBase* pc : reflection_.FindLiveInstances(sym.cls_player_controller)) {
                        try_read_biome(pc);
                        if (has_biome) break;
                    }
                }
                if (!has_biome && sym.off_row_handle_name >= 0 && sym.off_row_handle_table >= 0) {
                    ue4::FName rn{}, tn{};
                    if (ConvertStringToFNameOnGameThread(L"Forest", sym, &rn) &&
                        ConvertStringToFNameOnGameThread(L"D_Biomes", sym, &tn)) {
                        std::memcpy(biome_rh + sym.off_row_handle_name, &rn, sizeof(rn));
                        std::memcpy(biome_rh + sym.off_row_handle_table, &tn, sizeof(tn));
                    }
                }

                // Use cached FBiomesEnum (16B) offset resolved once at startup for WeatherManagerComponent sliders.
                uint8_t biome_enum[16]{};
                bool has_biome_enum = false;
                if (sym.struct_biomes_enum && sym.off_biomes_enum_value >= 0 &&
                    static_cast<std::size_t>(sym.off_biomes_enum_value + sizeof(ue4::FName)) <= sizeof(biome_enum) &&
                    sym.off_row_handle_name >= 0) {
                    std::memcpy(biome_enum + sym.off_biomes_enum_value, biome_rh + sym.off_row_handle_name, sizeof(ue4::FName));
                    has_biome_enum = true;
                }

                auto set_wm_float = [&](ue4::UFunction* fn, float val) {
                    if (!wm || !fn || !has_biome_enum || sym.off_wm_biome < 0 || sym.off_wm_amount < 0) return;
                    if (sym.off_wm_amount - sym.off_wm_biome < static_cast<int32_t>(sizeof(biome_enum))) return;
                    std::vector<uint8_t> buf(fn->parms_size, 0);
                    WriteValueAtOffsetChecked(buf, sym.off_wm_biome, biome_enum, sizeof(biome_enum));
                    WriteValueAtOffsetChecked(buf, sym.off_wm_amount, &val, sizeof(val));
                    hooks_.CallOriginalProcessEvent(wm, fn, buf.data());
                };

                if (wc && sym.fn_weather_force_stop) {
                    std::vector<uint8_t> fbuf(std::max<std::size_t>(1, sym.fn_weather_force_stop->parms_size), 0);
                    hooks_.CallOriginalProcessEvent(wc, sym.fn_weather_force_stop, fbuf.data());
                }

                if (weather_low == "clear" || weather_low == "stop" || weather_low == "sunny" || weather_low == "none") {
                    set_wm_float(sym.fn_wm_set_rain, 0.0f);
                    set_wm_float(sym.fn_wm_set_snow, 0.0f);
                    set_wm_float(sym.fn_wm_set_wind, 0.0f);
                    set_wm_float(sym.fn_wm_set_cloudy, 0.0f);
                    set_wm_float(sym.fn_wm_set_hail, 0.0f);
                    set_wm_float(sym.fn_wm_set_whiteout, 0.0f);
                    set_wm_float(sym.fn_wm_set_fog, 0.0f);
                    applied = "clear";
                    status = 0;
                    return;
                }

                std::string event_row = weather_raw;
                if (weather_low == "storm") event_row = "Forest_Storm";
                else if (weather_low == "rain") event_row = "Forest_Rain";
                else if (weather_low == "lightrain") event_row = "Forest_LightRain";
                else if (weather_low == "wind") event_row = "Forest_Wind";
                else if (weather_low == "snow") event_row = "Arctic_Snow";
                else if (weather_low == "blizzard") event_row = "Arctic_Blizzard";
                else if (weather_low == "sandstorm") event_row = "Desert_Sandstorm";

                bool added = false;
                if (wc && sym.fn_weather_add_event && sym.off_weather_add_biome >= 0 &&
                    sym.off_weather_add_event >= 0 && sym.off_row_handle_name >= 0 && sym.off_row_handle_table >= 0) {
                    uint8_t ev_rh[24]{};
                    ue4::FName rn{}, tn{};
                    if (ConvertStringToFNameOnGameThread(Utf8ToWide(event_row), sym, &rn) &&
                        ConvertStringToFNameOnGameThread(L"D_WeatherEvents", sym, &tn)) {
                        std::memcpy(ev_rh + sym.off_row_handle_name, &rn, sizeof(rn));
                        std::memcpy(ev_rh + sym.off_row_handle_table, &tn, sizeof(tn));
                        std::vector<uint8_t> abuf(sym.fn_weather_add_event->parms_size, 0);
                        WriteValueAtOffsetChecked(abuf, sym.off_weather_add_biome, biome_rh, sizeof(biome_rh));
                        WriteValueAtOffsetChecked(abuf, sym.off_weather_add_event, ev_rh, sizeof(ev_rh));
                        int32_t start_time = 0;
                        WriteValueAtOffsetChecked(abuf, sym.off_weather_add_start, &start_time, sizeof(start_time));
                        hooks_.CallOriginalProcessEvent(wc, sym.fn_weather_add_event, abuf.data());
                        if (sym.off_weather_add_ret >= 0 &&
                            static_cast<std::size_t>(sym.off_weather_add_ret) < abuf.size() &&
                            abuf[sym.off_weather_add_ret] != 0) {
                            added = true;
                        }
                    }
                }

                if (added) {
                    applied = event_row;
                    status = 0;
                    return;
                }

                // Fallback to WeatherManagerComponent sliders for known presets so presets always have an effect.
                if (wm) {
                    if (weather_low == "rain" || weather_low == "lightrain") {
                        set_wm_float(sym.fn_wm_set_rain, weather_low == "rain" ? 0.9f : 0.4f);
                        set_wm_float(sym.fn_wm_set_cloudy, 0.8f);
                        applied = weather_low + " (visual fallback)";
                        status = 0;
                        return;
                    }
                    if (weather_low == "storm") {
                        set_wm_float(sym.fn_wm_set_rain, 1.0f);
                        set_wm_float(sym.fn_wm_set_wind, 1.0f);
                        set_wm_float(sym.fn_wm_set_cloudy, 1.0f);
                        set_wm_float(sym.fn_wm_set_hail, 0.5f);
                        applied = "storm (visual fallback)";
                        status = 0;
                        return;
                    }
                    if (weather_low == "wind") {
                        set_wm_float(sym.fn_wm_set_wind, 1.0f);
                        set_wm_float(sym.fn_wm_set_cloudy, 0.5f);
                        applied = "wind (visual fallback)";
                        status = 0;
                        return;
                    }
                    if (weather_low == "snow" || weather_low == "blizzard") {
                        set_wm_float(sym.fn_wm_set_snow, 1.0f);
                        set_wm_float(sym.fn_wm_set_wind, weather_low == "blizzard" ? 1.0f : 0.4f);
                        set_wm_float(sym.fn_wm_set_whiteout, weather_low == "blizzard" ? 0.9f : 0.2f);
                        applied = weather_low + " (visual fallback)";
                        status = 0;
                        return;
                    }
                    if (weather_low == "sandstorm") {
                        set_wm_float(sym.fn_wm_set_wind, 1.0f);
                        set_wm_float(sym.fn_wm_set_fog, 0.85f);
                        set_wm_float(sym.fn_wm_set_cloudy, 0.9f);
                        applied = "sandstorm (visual fallback)";
                        status = 0;
                        return;
                    }
                }

                status = -32602;
                err = "Weather event '" + event_row + "' was rejected by WeatherController.";
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: server.setWeather");
            return;
        }

        if (status == 0) {
            SendJsonRpcResponse(id_json, "{\"ok\":true,\"applied\":\"" + JsonEscape(applied) + "\"}");
        } else {
            SendJsonRpcError(id_json, status, err);
        }
        return;
    }

    if (method == "server.butcher") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const float radius_m = ExtractFloat(json, "radiusMeters", 0, 0.0f);
        int32_t killed = 0;
        int status = 0;
        std::string err;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                if (!sym.cls_npc_character) {
                    status = -32001;
                    err = "SymbolNotResolved: IcarusNPCCharacter";
                    return;
                }

                bool has_origin = false;
                ue4::FVector origin{};
                if (radius_m > 0.0f && !steam_id.empty()) {
                    if (ue4::UObjectBase* pc = FindPlayerControllerByTarget(steam_id, sym)) {
                        ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);
                        if (pawn && sym.fn_k2_get_actor_location && sym.off_k2_get_loc_ret >= 0) {
                            std::vector<uint8_t> lbuf(sym.fn_k2_get_actor_location->parms_size, 0);
                            hooks_.CallOriginalProcessEvent(pawn, sym.fn_k2_get_actor_location, lbuf.data());
                            origin = ReadValueAtOffset<ue4::FVector>(lbuf.data(), sym.off_k2_get_loc_ret);
                            has_origin = true;
                        }
                    }
                }
                const float max_dist_sq = (radius_m > 0.0f) ? (radius_m * 100.0f) * (radius_m * 100.0f) : 0.0f;

                std::vector<ue4::UObjectBase*> npcs;
                reflection_.ForEachGcObject([&](ue4::UObjectBase* obj) {
                    if (!ReflectionManager::IsLiveObjectFlags(obj)) return true;
                    if (!reflection_.IsA(obj, sym.cls_npc_character)) return true;
                    if (sym.cls_mount_character && reflection_.IsA(obj, sym.cls_mount_character)) return true;
                    npcs.push_back(obj);
                    return true;
                });

                for (ue4::UObjectBase* npc : npcs) {
                    if (has_origin && sym.fn_k2_get_actor_location && sym.off_k2_get_loc_ret >= 0) {
                        std::vector<uint8_t> lbuf(sym.fn_k2_get_actor_location->parms_size, 0);
                        hooks_.CallOriginalProcessEvent(npc, sym.fn_k2_get_actor_location, lbuf.data());
                        const ue4::FVector pos = ReadValueAtOffset<ue4::FVector>(lbuf.data(), sym.off_k2_get_loc_ret);
                        const float dx = pos.x - origin.x;
                        const float dy = pos.y - origin.y;
                        const float dz = pos.z - origin.z;
                        if (dx * dx + dy * dy + dz * dz > max_dist_sq) continue;
                    }

                    ue4::UObjectBase* actor_state = (sym.off_icarus_char_actor_state >= 0)
                                                        ? ReadValueAtOffset<ue4::UObjectBase*>(npc, sym.off_icarus_char_actor_state, nullptr)
                                                        : nullptr;
                    if (actor_state && sym.fn_is_alive && sym.off_is_alive_ret >= 0) {
                        std::vector<uint8_t> abuf(std::max<std::size_t>(1, sym.fn_is_alive->parms_size), 0);
                        hooks_.CallOriginalProcessEvent(actor_state, sym.fn_is_alive, abuf.data());
                        if (static_cast<std::size_t>(sym.off_is_alive_ret) < abuf.size() && abuf[sym.off_is_alive_ret] == 0) {
                            continue;
                        }
                    }

                    if (actor_state && sym.fn_actor_state_kill) {
                        std::vector<uint8_t> kbuf(std::max<std::size_t>(1, sym.fn_actor_state_kill->parms_size), 0);
                        hooks_.CallOriginalProcessEvent(actor_state, sym.fn_actor_state_kill, kbuf.data());
                        ++killed;
                    } else if (sym.fn_k2_destroy_actor) {
                        std::vector<uint8_t> dbuf(std::max<std::size_t>(1, sym.fn_k2_destroy_actor->parms_size), 0);
                        hooks_.CallOriginalProcessEvent(npc, sym.fn_k2_destroy_actor, dbuf.data());
                        ++killed;
                    }
                }
            }, 5000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: server.butcher");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true,\"count\":" + std::to_string(killed) + "}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "server.spawnCreature") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const std::string creature = ExtractString(json, "creature");
        const int32_t count = std::clamp(ExtractInt(json, "count", 1), 1, 20);
        int status = -32002;
        std::string err = "PlayerNotFound: " + steam_id;
        int32_t spawned = 0;
        std::string resolved_class_name;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                if (!sym.fn_spawn_ai_from_class || !sym.cdo_ai_blueprint_lib ||
                    sym.off_spawn_ai_world < 0 || sym.off_spawn_ai_class < 0 ||
                    sym.off_spawn_ai_loc < 0 || sym.off_spawn_ai_rot < 0) {
                    status = -32001;
                    err = "SymbolNotResolved: AIBlueprintHelperLibrary::SpawnAIFromClass";
                    return;
                }
                ue4::UObjectBase* pc = FindPlayerControllerByTarget(steam_id, sym);
                if (!pc) return;
                ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);
                if (!pawn) {
                    err = "Player has no live pawn.";
                    return;
                }

                ue4::UClass* pawn_cls = nullptr;
                // 1) Try D_AISetup row handle -> SoftClass -> LoadClassAsset_Blocking
                if (sym.fn_get_ai_setup_struct && sym.cdo_ai_setup_lib && sym.struct_ai_setup &&
                    sym.fn_load_class_asset_blocking && sym.cdo_kismet_system &&
                    sym.off_ai_setup_rh >= 0 && sym.off_ai_setup_paths >= 0 &&
                    sym.off_ai_setup_out >= 0 && sym.off_ai_setup_actor_class >= 0 &&
                    sym.off_load_cls_asset >= 0 && sym.off_load_cls_ret >= 0 &&
                    sym.off_row_handle_name >= 0 && sym.off_row_handle_table >= 0) {
                    uint8_t rh[24]{};
                    ue4::FName rn{}, tn{};
                    if (ConvertStringToFNameOnGameThread(Utf8ToWide(creature), sym, &rn) &&
                        ConvertStringToFNameOnGameThread(L"D_AISetup", sym, &tn)) {
                        std::memcpy(rh + sym.off_row_handle_name, &rn, sizeof(rn));
                        std::memcpy(rh + sym.off_row_handle_table, &tn, sizeof(tn));
                        std::vector<uint8_t> sbuf(sym.fn_get_ai_setup_struct->parms_size, 0);
                        WriteValueAtOffsetChecked(sbuf, sym.off_ai_setup_rh, rh, sizeof(rh));
                        hooks_.CallOriginalProcessEvent(sym.cdo_ai_setup_lib, sym.fn_get_ai_setup_struct, sbuf.data());
                        const uint8_t path_res = (static_cast<std::size_t>(sym.off_ai_setup_paths) < sbuf.size())
                                                     ? sbuf[sym.off_ai_setup_paths]
                                                     : 1;
                        if (path_res == 0) {
                            // FSoftObjectPtr is 40 bytes in UE 4.27 (TWeakObjectPtr 8B + FSoftObjectPath 32B)
                            std::vector<uint8_t> lbuf(sym.fn_load_class_asset_blocking->parms_size, 0);
                            const int32_t soft_off = sym.off_ai_setup_out + sym.off_ai_setup_actor_class;
                            if (static_cast<std::size_t>(soft_off + 40) <= sbuf.size() &&
                                static_cast<std::size_t>(sym.off_load_cls_asset + 40) <= lbuf.size()) {
                                std::memcpy(lbuf.data() + sym.off_load_cls_asset, sbuf.data() + soft_off, 40);
                                hooks_.CallOriginalProcessEvent(sym.cdo_kismet_system, sym.fn_load_class_asset_blocking, lbuf.data());
                                pawn_cls = ReadValueAtOffset<ue4::UClass*>(lbuf.data(), sym.off_load_cls_ret, nullptr);
                            }
                        }
                    }
                }

                // 2) Fallback: scan loaded UClass objects deriving from IcarusNPCCharacter.
                std::vector<std::string> hints;
                if (!pawn_cls && sym.cls_npc_character) {
                    const std::string c_low = ToLowerAscii(creature);
                    const std::string bp1 = "bp_" + c_low + "_c";
                    const std::string bp2 = "bp_" + c_low + "_character_c";
                    ue4::UClass* sub_match = nullptr;
                    std::size_t sub_len = SIZE_MAX;

                    const ue4::UClass* cls_class = nullptr;
                    reflection_.ForEachObject([&](ue4::UObjectBase* obj) {
                        const ue4::UClass* oc = obj->class_private;
                        if (!oc) return true;
                        if (oc != cls_class) {
                            if (cls_class != nullptr) return true;
                            if (reflection_.GetNameString(oc->name_private) != "Class") return true;
                            cls_class = oc;
                        }
                        auto* cand = reinterpret_cast<ue4::UClass*>(obj);
                        if (cand == sym.cls_npc_character) return true;
                        bool derives = false;
                        for (const ue4::UStruct* st = cand->super_struct; st != nullptr; st = st->super_struct) {
                            if (st == sym.cls_npc_character) { derives = true; break; }
                        }
                        if (!derives) return true;
                        const std::string name = reflection_.GetObjectName(cand);
                        if (name.rfind("SKEL_", 0) == 0 || name.rfind("REINST_", 0) == 0 || name.rfind("Default__", 0) == 0) {
                            return true;
                        }
                        if (hints.size() < 8) hints.push_back(name);
                        const std::string nl = ToLowerAscii(name);
                        if (nl == c_low || nl == bp1 || nl == bp2) {
                            pawn_cls = cand;
                            return false;
                        }
                        if (nl.find(c_low) != std::string::npos && nl.size() < sub_len) {
                            sub_match = cand;
                            sub_len = nl.size();
                        }
                        return true;
                    });
                    if (!pawn_cls) pawn_cls = sub_match;
                }

                if (!pawn_cls) {
                    status = -32602;
                    err = "Creature '" + creature + "' not found.";
                    if (!hints.empty()) {
                        err += " Loaded NPC examples: ";
                        for (std::size_t i = 0; i < hints.size(); ++i) {
                            if (i > 0) err += ", ";
                            err += hints[i];
                        }
                    }
                    return;
                }

                resolved_class_name = reflection_.GetObjectName(pawn_cls);

                ue4::FVector origin{};
                ue4::FRotator rot{};
                if (sym.fn_k2_get_actor_location && sym.off_k2_get_loc_ret >= 0) {
                    std::vector<uint8_t> lbuf(sym.fn_k2_get_actor_location->parms_size, 0);
                    hooks_.CallOriginalProcessEvent(pawn, sym.fn_k2_get_actor_location, lbuf.data());
                    origin = ReadValueAtOffset<ue4::FVector>(lbuf.data(), sym.off_k2_get_loc_ret);
                }
                if (sym.fn_get_control_rotation && sym.off_ctrl_rot_ret >= 0) {
                    std::vector<uint8_t> rbuf(sym.fn_get_control_rotation->parms_size, 0);
                    hooks_.CallOriginalProcessEvent(pc, sym.fn_get_control_rotation, rbuf.data());
                    rot = ReadValueAtOffset<ue4::FRotator>(rbuf.data(), sym.off_ctrl_rot_ret);
                }

                constexpr float kDegToRad = 3.14159265358979323846f / 180.0f;
                const ue4::FRotator spawn_rot{0.0f, rot.yaw + 180.0f, 0.0f};
                for (int32_t i = 0; i < count; ++i) {
                    const float spread_deg = (count > 1) ? (static_cast<float>(i) - (count - 1) * 0.5f) * 18.0f : 0.0f;
                    const float yaw_rad = (rot.yaw + spread_deg) * kDegToRad;
                    const float dist = 350.0f + static_cast<float>(i / 5) * 180.0f;
                    ue4::FVector pos{origin.x + std::cos(yaw_rad) * dist,
                                     origin.y + std::sin(yaw_rad) * dist,
                                     origin.z + 100.0f};
                    if (sym.fn_line_trace_single && sym.cdo_kismet_system &&
                        sym.off_trace_world >= 0 && sym.off_trace_start >= 0 && sym.off_trace_end >= 0 &&
                        sym.off_trace_out_hit >= 0 && sym.off_trace_ret >= 0 &&
                        (sym.off_hit_impact_point >= 0 || sym.off_hit_location >= 0)) {
                        const ue4::FVector t_start{pos.x, pos.y, origin.z + 2000.0f};
                        const ue4::FVector t_end{pos.x, pos.y, origin.z - 2000.0f};
                        std::vector<uint8_t> tbuf(sym.fn_line_trace_single->parms_size, 0);
                        WriteValueAtOffsetChecked(tbuf, sym.off_trace_world, &pawn, sizeof(pawn));
                        WriteValueAtOffsetChecked(tbuf, sym.off_trace_start, &t_start, sizeof(t_start));
                        WriteValueAtOffsetChecked(tbuf, sym.off_trace_end, &t_end, sizeof(t_end));
                        if (sym.off_trace_ignore_self >= 0 && static_cast<std::size_t>(sym.off_trace_ignore_self) < tbuf.size()) tbuf[sym.off_trace_ignore_self] = 1;
                        hooks_.CallOriginalProcessEvent(sym.cdo_kismet_system, sym.fn_line_trace_single, tbuf.data());
                        if (static_cast<std::size_t>(sym.off_trace_ret) < tbuf.size() && tbuf[sym.off_trace_ret] != 0) {
                            const int32_t hv = (sym.off_hit_impact_point >= 0) ? sym.off_hit_impact_point : sym.off_hit_location;
                            const ue4::FVector imp = ReadValueAtOffset<ue4::FVector>(tbuf.data(), sym.off_trace_out_hit + hv);
                            pos.z = imp.z + 95.0f;
                        }
                    }

                    std::vector<uint8_t> sbuf(sym.fn_spawn_ai_from_class->parms_size, 0);
                    WriteValueAtOffsetChecked(sbuf, sym.off_spawn_ai_world, &pawn, sizeof(pawn));
                    WriteValueAtOffsetChecked(sbuf, sym.off_spawn_ai_class, &pawn_cls, sizeof(pawn_cls));
                    WriteValueAtOffsetChecked(sbuf, sym.off_spawn_ai_loc, &pos, sizeof(pos));
                    WriteValueAtOffsetChecked(sbuf, sym.off_spawn_ai_rot, &spawn_rot, sizeof(spawn_rot));
                    if (sym.off_spawn_ai_nocollide >= 0 && static_cast<std::size_t>(sym.off_spawn_ai_nocollide) < sbuf.size()) {
                        sbuf[sym.off_spawn_ai_nocollide] = 1;
                    }
                    hooks_.CallOriginalProcessEvent(sym.cdo_ai_blueprint_lib, sym.fn_spawn_ai_from_class, sbuf.data());
                    ue4::UObjectBase* ret_pawn = (sym.off_spawn_ai_ret >= 0)
                                                     ? ReadValueAtOffset<ue4::UObjectBase*>(sbuf.data(), sym.off_spawn_ai_ret, nullptr)
                                                     : nullptr;
                    if (ret_pawn) ++spawned;
                }
                status = (spawned > 0) ? 0 : -32603;
                if (spawned == 0) err = "SpawnAIFromClass returned null for " + resolved_class_name;
            }, 5000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: server.spawnCreature");
            return;
        }

        if (status == 0) {
            SendJsonRpcResponse(id_json, "{\"ok\":true,\"count\":" + std::to_string(spawned) +
                                             ",\"className\":\"" + JsonEscape(resolved_class_name) + "\"}");
        } else {
            SendJsonRpcError(id_json, status, err);
        }
        return;
    }

    if (method == "player.revive" || method == "player.refill") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const bool do_revive = (method == "player.revive");
        const std::string steam_id = ExtractString(json, "steamId");
        int status = -32002;
        std::string err = "PlayerNotFound: " + steam_id;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                ue4::UObjectBase* pc = FindPlayerControllerByTarget(steam_id, sym);
                if (!pc) return;
                ue4::UObjectBase* ps = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_player_state, nullptr);
                ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);
                if (!ps || sym.off_ps_active_char_state < 0) {
                    status = -32001;
                    err = "SymbolNotResolved: ActivePlayerCharacterState";
                    return;
                }
                ue4::UObjectBase* cs = ReadValueAtOffset<ue4::UObjectBase*>(ps, sym.off_ps_active_char_state, nullptr);
                if (!cs) {
                    err = "Player has no active character state (not spawned in prospect).";
                    return;
                }

                if (do_revive) {
                    bool alive = true;
                    if (sym.fn_is_alive && sym.off_is_alive_ret >= 0) {
                        std::vector<uint8_t> abuf(std::max<std::size_t>(1, sym.fn_is_alive->parms_size), 0);
                        hooks_.CallOriginalProcessEvent(cs, sym.fn_is_alive, abuf.data());
                        alive = (static_cast<std::size_t>(sym.off_is_alive_ret) < abuf.size() && abuf[sym.off_is_alive_ret] != 0);
                    }
                    if (!alive) {
                        if (sym.fn_actor_state_respawn) {
                            std::vector<uint8_t> rbuf(std::max<std::size_t>(1, sym.fn_actor_state_respawn->parms_size), 0);
                            hooks_.CallOriginalProcessEvent(cs, sym.fn_actor_state_respawn, rbuf.data());
                        }
                        if (sym.fn_is_alive && sym.off_is_alive_ret >= 0) {
                            std::vector<uint8_t> abuf(std::max<std::size_t>(1, sym.fn_is_alive->parms_size), 0);
                            hooks_.CallOriginalProcessEvent(cs, sym.fn_is_alive, abuf.data());
                            alive = (static_cast<std::size_t>(sym.off_is_alive_ret) < abuf.size() && abuf[sym.off_is_alive_ret] != 0);
                        }
                        if (!alive && pawn && sym.cls_survival_char && reflection_.IsA(pawn, sym.cls_survival_char) && sym.fn_char_survival_respawn) {
                            std::vector<uint8_t> pbuf(std::max<std::size_t>(1, sym.fn_char_survival_respawn->parms_size), 0);
                            hooks_.CallOriginalProcessEvent(pawn, sym.fn_char_survival_respawn, pbuf.data());
                        }
                    }
                }

                auto refill_stat = [&](ue4::UFunction* fn_max, int32_t off_max, bool float_max,
                                       ue4::UFunction* fn_set, int32_t off_set, bool float_set, int32_t fallback) {
                    if (!fn_set || off_set < 0) return;
                    int32_t val = fallback;
                    if (fn_max && off_max >= 0) {
                        std::vector<uint8_t> gbuf(std::max<std::size_t>(4, fn_max->parms_size), 0);
                        hooks_.CallOriginalProcessEvent(cs, fn_max, gbuf.data());
                        const int32_t mv = ReadNumParamAsInt(gbuf.data(), off_max, float_max, fallback);
                        if (mv > 0) val = mv;
                    }
                    std::vector<uint8_t> sbuf(std::max<std::size_t>(4, fn_set->parms_size), 0);
                    WriteNumParam(sbuf, off_set, float_set, val);
                    hooks_.CallOriginalProcessEvent(cs, fn_set, sbuf.data());
                };

                refill_stat(sym.fn_get_max_health, sym.off_get_max_health_ret, sym.is_float_get_max_health,
                            sym.fn_set_health, sym.off_set_health_val, sym.is_float_set_health, 100);
                refill_stat(sym.fn_get_max_stamina, sym.off_get_max_stamina_ret, sym.is_float_get_max_stamina,
                            sym.fn_set_stamina, sym.off_set_stamina_val, sym.is_float_set_stamina, 100);
                refill_stat(sym.fn_get_max_oxygen, sym.off_get_max_oxygen_ret, sym.is_float_get_max_oxygen,
                            sym.fn_set_oxygen, sym.off_set_oxygen_val, sym.is_float_set_oxygen, 100);
                refill_stat(sym.fn_get_max_water, sym.off_get_max_water_ret, sym.is_float_get_max_water,
                            sym.fn_set_water, sym.off_set_water_val, sym.is_float_set_water, 100);
                refill_stat(sym.fn_get_max_food, sym.off_get_max_food_ret, sym.is_float_get_max_food,
                            sym.fn_set_food, sym.off_set_food_val, sym.is_float_set_food, 100);
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: " + method);
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }


    if (method == "server.saveProspect") {
        bool saved = false;
        if (hooks_.IsAttached()) {
            RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                if (sym.cls_survival_gm && sym.fn_force_prospect_save) {
                    if (ue4::UObjectBase* gm = reflection_.FindFirstLiveInstance(sym.cls_survival_gm)) {
                        std::vector<uint8_t> sbuf(std::max<std::size_t>(1, sym.fn_force_prospect_save->parms_size), 0);
                        hooks_.CallOriginalProcessEvent(gm, sym.fn_force_prospect_save, sbuf.data());
                        saved = true;
                    }
                }
            }, 5000);
        }
        SendJsonRpcResponse(id_json, saved ? "{\"ok\":true}" : "{\"ok\":false}");
        return;
    }

    if (method == "server.shutdown") {
        const bool save_prospect = ExtractBool(json, "saveProspect", true);
        const std::string reason = ExtractString(json, "reason");
        if (save_prospect && hooks_.IsAttached()) {
            RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                if (sym.fn_force_prospect_save && sym.cls_survival_gm) {
                    if (ue4::UObjectBase* gm = reflection_.FindFirstLiveInstance(sym.cls_survival_gm)) {
                        std::vector<uint8_t> buf(std::max<std::size_t>(1, sym.fn_force_prospect_save->parms_size), 0);
                        hooks_.CallOriginalProcessEvent(gm, sym.fn_force_prospect_save, buf.data());
                    }
                }
            }, 5000);
        }
        LogLine("Graceful shutdown requested" + (reason.empty() ? std::string(".") : (": " + reason)));
        WriteToServerConsole("info", "Graceful shutdown requested" + (reason.empty() ? std::string(".") : (": " + reason)));
        SendJsonRpcResponse(id_json, "{\"ok\":true}");
        std::thread([]() {
            std::this_thread::sleep_for(std::chrono::milliseconds(500));
            ExitProcess(0);
        }).detach();
        return;
    }

    if (method == "ue.callUFunction") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string object_path = ExtractString(json, "objectPath");
        const std::string fn_name = ExtractString(json, "functionName");
        bool found = false;
        uint16_t parms_size = 0;
        std::vector<PropertyDescriptor> params;
        if (!RunOnGameThreadSync([&]() {
                if (ue4::UFunction* fn = reflection_.FindFunction(object_path, fn_name)) {
                    found = true;
                    parms_size = fn->parms_size;
                    params = reflection_.DescribeProperties(fn, false);
                }
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: ue.callUFunction");
            return;
        }

        std::ostringstream inner;
        inner << "{\\\"found\\\":" << (found ? "true" : "false")
              << ",\\\"class\\\":\\\"" << JsonEscape(object_path) << "\\\""
              << ",\\\"function\\\":\\\"" << JsonEscape(fn_name) << "\\\""
              << ",\\\"parmsSize\\\":" << parms_size
              << ",\\\"params\\\":[";
        for (std::size_t i = 0; i < params.size(); ++i) {
            if (i > 0) inner << ',';
            inner << "{\\\"name\\\":\\\"" << JsonEscape(params[i].name)
                  << "\\\",\\\"type\\\":\\\"" << JsonEscape(params[i].type_name)
                  << "\\\",\\\"offset\\\":" << params[i].offset
                  << ",\\\"size\\\":" << params[i].element_size << "}";
        }
        inner << "]}";
        SendJsonRpcResponse(id_json, "{\"ok\":true,\"resultJson\":\"" + inner.str() + "\"}");
        return;
    }

        handled = false;
    };
    dispatch();
    return handled;
}

}  // namespace helios