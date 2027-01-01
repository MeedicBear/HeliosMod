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

bool BridgeRuntime::ConvertStringToFNameOnGameThread(const std::wstring& str,
                                                      const ResolvedSymbols& sym,
                                                      ue4::FName* out_name) {
    if (!out_name || !sym.cdo_kismet_string || !sym.fn_conv_string_to_name ||
        sym.off_conv_name_in < 0 || sym.off_conv_name_ret < 0 ||
        sym.fn_conv_string_to_name->parms_size < sizeof(ue4::FString) + sizeof(ue4::FName)) {
        return false;
    }
    SmallParamBuf buf(sym.fn_conv_string_to_name->parms_size);
    ue4::FString fs{};
    if (!str.empty()) {
        fs.data = const_cast<wchar_t*>(str.c_str());
        fs.count = static_cast<int32_t>(str.size()) + 1;
        fs.max = fs.count;
    }
    std::memcpy(buf.data() + sym.off_conv_name_in, &fs, sizeof(fs));
    hooks_.CallOriginalProcessEvent(sym.cdo_kismet_string, sym.fn_conv_string_to_name, buf.data());
    *out_name = ReadValueAtOffset<ue4::FName>(buf.data(), sym.off_conv_name_ret);
    return true;
}

bool BridgeRuntime::ConvertStringToFTextOnGameThread(const std::wstring& str,
                                                      const ResolvedSymbols& sym,
                                                      uint8_t out_ftext[24]) {
    if (!out_ftext || !sym.cdo_kismet_text || !sym.fn_conv_string_to_text ||
        sym.off_conv_text_in < 0 || sym.off_conv_text_ret < 0 ||
        sym.fn_conv_string_to_text->parms_size < sizeof(ue4::FString) + 24) {
        return false;
    }
    SmallParamBuf buf(sym.fn_conv_string_to_text->parms_size);
    ue4::FString fs{};
    if (!str.empty()) {
        fs.data = const_cast<wchar_t*>(str.c_str());
        fs.count = static_cast<int32_t>(str.size()) + 1;
        fs.max = fs.count;
    }
    std::memcpy(buf.data() + sym.off_conv_text_in, &fs, sizeof(fs));
    hooks_.CallOriginalProcessEvent(sym.cdo_kismet_text, sym.fn_conv_string_to_text, buf.data());
    std::memcpy(out_ftext, buf.data() + sym.off_conv_text_ret, 24);
    return true;
}

ExtractedPlayerInfo BridgeRuntime::ExtractPlayerInfoOnGameThread(ue4::UObjectBase* ctrl_or_ps,
                                                                   const ResolvedSymbols& sym,
                                                                   bool include_position) {
    ExtractedPlayerInfo info{};
    if (!ctrl_or_ps) return info;

    ue4::UObjectBase* ps = nullptr;
    ue4::UObjectBase* pawn = nullptr;
    const bool is_ps = sym.cls_player_state ? reflection_.IsA(ctrl_or_ps, sym.cls_player_state)
                                            : reflection_.IsA(ctrl_or_ps, "PlayerState");
    if (is_ps) {
        ps = ctrl_or_ps;
    } else {
        ps = ReadValueAtOffset<ue4::UObjectBase*>(ctrl_or_ps, sym.off_ctrl_player_state, nullptr);
        pawn = ReadValueAtOffset<ue4::UObjectBase*>(ctrl_or_ps, sym.off_ctrl_pawn, nullptr);
    }

    if (ps) {
        info.name = ReadFStringAtOffset(ps, sym.off_ps_player_name);

        // Cache SteamID & join time per PlayerState* so GetUserID (which returns a UE4-allocated FString)
        // is invoked at most once per player session instead of on every chat/list/event.
        auto& meta = player_meta_cache_[ps];
        if (meta.connected_at_utc.empty()) {
            meta.connected_at_utc = CurrentUtcIso8601();
        }
        if (meta.steam_id.empty()) {
            const bool is_ips = sym.cls_icarus_player_state
                                    ? reflection_.IsA(ps, sym.cls_icarus_player_state)
                                    : reflection_.IsA(ps, "IcarusPlayerState");
            if (sym.fn_get_user_id && is_ips &&
                sym.fn_get_user_id->parms_size >= sizeof(ue4::FString)) {
                bool valid = true;
                if (sym.fn_has_valid_user_id && sym.fn_has_valid_user_id->parms_size >= 1) {
                    SmallParamBuf vbuf(sym.fn_has_valid_user_id->parms_size);
                    hooks_.CallOriginalProcessEvent(ps, sym.fn_has_valid_user_id, vbuf.data());
                    valid = vbuf.data()[0] != 0;
                }
                if (valid) {
                    SmallParamBuf ubuf(sym.fn_get_user_id->parms_size);
                    hooks_.CallOriginalProcessEvent(ps, sym.fn_get_user_id, ubuf.data());
                    const std::string uid = ReadFStringAtOffset(ubuf.data(), 0);
                    if (!uid.empty()) {
                        meta.steam_id = uid;
                    }
                }
            }
            if (meta.steam_id.empty() && sym.off_ps_player_id >= 0) {
                const int32_t pid = ReadValueAtOffset<int32_t>(ps, sym.off_ps_player_id, 0);
                if (pid != 0) {
                    meta.steam_id = std::to_string(pid);
                }
            }
        }

        info.steam_id = meta.steam_id;
        info.connected_at_utc = meta.connected_at_utc;
        if (info.steam_id.empty()) info.steam_id = reflection_.GetObjectName(ps);
        if (info.name.empty()) info.name = reflection_.GetObjectName(ps);
    } else {
        info.steam_id = reflection_.GetObjectName(ctrl_or_ps);
        info.name = info.steam_id;
        info.connected_at_utc = CurrentUtcIso8601();
    }

    if (include_position && pawn && sym.fn_k2_get_actor_location && sym.off_k2_get_loc_ret >= 0 &&
        sym.fn_k2_get_actor_location->parms_size >= sizeof(ue4::FVector)) {
        SmallParamBuf buf(sym.fn_k2_get_actor_location->parms_size);
        hooks_.CallOriginalProcessEvent(pawn, sym.fn_k2_get_actor_location, buf.data());
        info.position = ReadValueAtOffset<ue4::FVector>(buf.data(), sym.off_k2_get_loc_ret);
    }

    return info;
}

std::string BridgeRuntime::PlayerInfoToJson(const ExtractedPlayerInfo& info) const {
    const std::string ts = info.connected_at_utc.empty() ? CurrentUtcIso8601() : info.connected_at_utc;
    std::ostringstream oss;
    oss << "{\"steamId\":\"" << JsonEscape(info.steam_id) << "\","
        << "\"name\":\"" << JsonEscape(info.name) << "\","
        << "\"position\":{\"x\":" << info.position.x << ",\"y\":" << info.position.y << ",\"z\":" << info.position.z << "},"
        << "\"isAdmin\":" << (info.is_admin ? "true" : "false") << ","
        << "\"connectedAtUtc\":\"" << JsonEscape(ts) << "\"}";
    return oss.str();
}

ue4::UObjectBase* BridgeRuntime::FindPlayerControllerByTarget(const std::string& target, const ResolvedSymbols& sym) {
    if (target.empty()) return nullptr;
    const std::string target_low = ToLowerAscii(target);

    const auto pcs = sym.cls_player_controller
                         ? reflection_.FindLiveInstances(sym.cls_player_controller)
                         : reflection_.FindLiveInstances("PlayerController");
    for (ue4::UObjectBase* pc : pcs) {
        const auto info = ExtractPlayerInfoOnGameThread(pc, sym, /*include_position=*/false);
        if (ToLowerAscii(info.steam_id) == target_low ||
            ToLowerAscii(info.name) == target_low ||
            ToLowerAscii(reflection_.GetObjectName(pc)) == target_low) {
            return pc;
        }
    }
    return nullptr;
}


std::string BridgeRuntime::DetectServerModeOnGameThread(int32_t* out_player_count, int32_t* out_max_players) {
    ResolvedSymbols sym;
    {
        std::lock_guard<std::mutex> lock(symbols_mutex_);
        sym = symbols_;
    }

    int32_t player_count = 0;
    int32_t max_players = max_players_.load(std::memory_order_relaxed);
    bool has_survival_gm = false;
    bool has_entry_or_base_gm = false;

    // Single zero-allocation pointer-based pass over GC objects (skips static engine metadata).
    reflection_.ForEachGcObject([&](ue4::UObjectBase* obj) {
        if (!ReflectionManager::IsLiveObjectFlags(obj)) return true;

        if (out_player_count && sym.cls_player_state && reflection_.IsA(obj, sym.cls_player_state)) {
            ++player_count;
            return true;
        }
        if (!has_survival_gm && sym.cls_survival_gm && reflection_.IsA(obj, sym.cls_survival_gm)) {
            has_survival_gm = true;
            has_entry_or_base_gm = true;
            return true;
        }
        if (!has_entry_or_base_gm &&
            ((sym.cls_entry_gm && reflection_.IsA(obj, sym.cls_entry_gm)) ||
             (sym.cls_icarus_gm && reflection_.IsA(obj, sym.cls_icarus_gm)))) {
            has_entry_or_base_gm = true;
            return true;
        }
        if (out_max_players && sym.cls_game_session && sym.off_game_session_max_players >= 0 &&
            reflection_.IsA(obj, sym.cls_game_session)) {
            const int32_t mp = ReadValueAtOffset<int32_t>(obj, sym.off_game_session_max_players, 0);
            if (mp > 0 && mp <= 128) {
                max_players = mp;
                max_players_.store(mp, std::memory_order_relaxed);
            }
        }
        return true;
    });

    if (out_player_count) *out_player_count = player_count;
    if (out_max_players) *out_max_players = (max_players > 0) ? max_players : 8;

    if (has_survival_gm) return "InProspect";
    if (has_entry_or_base_gm || hooks_.IsAttached()) return "Lobby";
    return "Offline";
}

std::string BridgeRuntime::BuildPlayersJsonOnGameThread() {
    ResolvedSymbols sym;
    {
        std::lock_guard<std::mutex> lock(symbols_mutex_);
        sym = symbols_;
    }

    auto instances = sym.cls_player_controller
                         ? reflection_.FindLiveInstances(sym.cls_player_controller)
                         : reflection_.FindLiveInstances("PlayerController");
    if (instances.empty()) {
        instances = sym.cls_player_state
                        ? reflection_.FindLiveInstances(sym.cls_player_state)
                        : reflection_.FindLiveInstances("PlayerState");
    }

    // Build set of active PlayerState* to prune any stale metadata cache entries.
    std::vector<const ue4::UObjectBase*> live_keys;
    live_keys.reserve(instances.size() * 2);

    std::ostringstream oss;
    oss << "{\"players\":[";
    bool first = true;
    for (ue4::UObjectBase* obj : instances) {
        live_keys.push_back(obj);
        if (sym.cls_player_state && !reflection_.IsA(obj, sym.cls_player_state)) {
            if (ue4::UObjectBase* ps = ReadValueAtOffset<ue4::UObjectBase*>(obj, sym.off_ctrl_player_state, nullptr)) {
                live_keys.push_back(ps);
            }
        }
        const auto info = ExtractPlayerInfoOnGameThread(obj, sym);
        if (!first) oss << ',';
        first = false;
        oss << PlayerInfoToJson(info);
    }
    oss << "]}";

    if (!player_meta_cache_.empty()) {
        for (auto it = player_meta_cache_.begin(); it != player_meta_cache_.end();) {
            if (std::find(live_keys.begin(), live_keys.end(), it->first) == live_keys.end()) {
                it = player_meta_cache_.erase(it);
            } else {
                ++it;
            }
        }
    }
    if (instances.empty() && !base_speed_cache_.empty()) {
        base_speed_cache_.clear();
    }
    return oss.str();
}

std::map<std::string, bool> BridgeRuntime::BuildSymbolStatusMap() const {
    auto status = reflection_.Pointers().StatusMap();
    ResolvedSymbols sym;
    {
        std::lock_guard<std::mutex> lock(symbols_mutex_);
        sym = symbols_;
    }
    status["K2_PostLogin"] = sym.fn_post_login != nullptr;
    status["K2_OnLogout"] = sym.fn_on_logout != nullptr;
    status["ServerSendChatMessage"] = sym.fn_server_send_chat != nullptr;
    status["ProcessChatMessage"] = sym.fn_process_chat != nullptr;
    status["ClientReceiveChatMessage"] = sym.fn_client_receive_chat != nullptr;
    status["ClientReceiveServerMessage"] = sym.fn_client_receive_server_msg != nullptr;
    status["ClientMessage"] = sym.fn_client_message != nullptr;
    status["AdminSay"] = sym.fn_admin_say != nullptr;
    status["KickPlayer"] = sym.fn_kick_player != nullptr;
    status["OnServer_PlayerDeath"] = sym.fn_on_player_death != nullptr;
    status["K2_GetActorLocation"] = sym.fn_k2_get_actor_location != nullptr;
    status["K2_TeleportTo"] = sym.fn_k2_teleport_to != nullptr;
    status["OnServer_AddItem"] = sym.fn_on_server_add_item != nullptr;
    status["GetUserID"] = sym.fn_get_user_id != nullptr;
    status["Conv_StringToText"] = sym.fn_conv_string_to_text != nullptr && sym.cdo_kismet_text != nullptr;
    status["Conv_StringToName"] = sym.fn_conv_string_to_name != nullptr && sym.cdo_kismet_string != nullptr;
    status["CreateItem"] = sym.fn_create_item != nullptr && sym.cdo_inventory_item_lib != nullptr;
    status["ItemGiveReady"] =
        sym.fn_on_server_add_item != nullptr && sym.fn_create_item != nullptr &&
        sym.cdo_inventory_item_lib != nullptr && sym.fn_conv_string_to_name != nullptr &&
        sym.cdo_kismet_string != nullptr && sym.off_item_data_static >= 0 &&
        sym.off_row_handle_name >= 0 && sym.off_row_handle_table >= 0 &&
        sym.off_create_item_in >= 0 && sym.off_create_item_world >= 0 && sym.off_create_item_ret >= 0 &&
        sym.off_add_item_data >= 0;
    status["SetGodModeEnabled"] = sym.fn_set_god_mode != nullptr && sym.off_ps_cheat_controller >= 0;
    status["SetActorHiddenInGame"] = sym.fn_set_actor_hidden != nullptr;
    status["SetMovementMode"] = sym.fn_set_movement_mode != nullptr && sym.off_char_movement >= 0;
    status["LineTraceSingle"] = sym.fn_line_trace_single != nullptr && sym.cdo_kismet_system != nullptr;
    status["SetHealth"] = sym.fn_set_health != nullptr && sym.fn_get_max_health != nullptr && sym.off_ps_active_char_state >= 0;
    status["Kill"] = sym.fn_actor_state_kill != nullptr && sym.off_ps_active_char_state >= 0;
    status["BanPlayer"] = sym.fn_ban_player != nullptr;
    status["UnbanPlayer"] = sym.fn_unban_player != nullptr;
    status["GetItemStackCount"] = sym.fn_get_item_stack_count != nullptr && sym.cdo_inventory_item_lib != nullptr;
    status["RemoveAllItems"] = sym.fn_inv_remove_all_items != nullptr && sym.cls_inventory != nullptr;
    status["SetTimeOfDay"] = sym.fn_set_time_of_day != nullptr && sym.cls_time_of_day_sub != nullptr;
    status["SetBuildingIntegrityDisabled"] = sym.fn_set_building_integrity != nullptr;
    status["SetShelteredRequiredDisabled"] = sym.fn_set_sheltered_disabled != nullptr;
    status["SetWeather"] = sym.fn_weather_force_stop != nullptr && sym.fn_weather_add_event != nullptr;
    status["SpawnAI"] = sym.fn_spawn_ai_from_class != nullptr && sym.cdo_ai_blueprint_lib != nullptr;
    status["RepairItems"] = sym.fn_get_durable_data != nullptr && sym.fn_inv_set_dynamic_prop != nullptr && sym.enum_val_durability >= 0;
    status["RefillVitals"] = sym.fn_set_stamina != nullptr && sym.fn_set_oxygen != nullptr && sym.fn_set_water != nullptr && sym.fn_set_food != nullptr;
    status["RevivePlayer"] = sym.fn_actor_state_respawn != nullptr && sym.fn_is_alive != nullptr;
    status["SetViewTarget"] = sym.fn_set_view_target != nullptr;
    status["AddExperience"] = sym.fn_add_experience != nullptr && sym.fn_get_experience != nullptr;
    status["ForceProspectSave"] = sym.fn_force_prospect_save != nullptr;
    status["AdminToolsReady"] =
        status["SetGodModeEnabled"] && status["SetActorHiddenInGame"] &&
        status["SetMovementMode"] && status["LineTraceSingle"] &&
        status["SetHealth"] && status["Kill"];
    return status;
}


}  // namespace helios