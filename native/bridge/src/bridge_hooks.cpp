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

void BridgeRuntime::OnGameThreadTick(float delta_seconds) {
    if (delta_seconds > 0.0001f && delta_seconds < 5.0f) {
        const double inst_hz = 1.0 / static_cast<double>(delta_seconds);
        const double prev = tick_rate_.load(std::memory_order_relaxed);
        const double next = (prev <= 0.0) ? inst_hz : (prev * 0.9 + inst_hz * 0.1);
        tick_rate_.store(next, std::memory_order_relaxed);
    }
    queue_.Drain(64);
}


bool BridgeRuntime::OnProcessEvent(ue4::UObjectBase* obj, ue4::UFunction* fn, void* params) {
    // symbols_ is written exclusively on the UE4 game thread (ResolveGameplaySymbols / EnsureWaypointHookOnGameThread).
    const ResolvedSymbols& sym = symbols_;

    if (fn == sym.fn_post_login && params) {
        EnsureWaypointHookOnGameThread();
        auto* new_player = ReadValueAtOffset<ue4::UObjectBase*>(params, sym.off_postlogin_player, nullptr);
        if (new_player) {
            const auto info = ExtractPlayerInfoOnGameThread(new_player, sym);
            EnqueueEventJson("{\"jsonrpc\":\"2.0\",\"method\":\"player.joined\",\"params\":{\"player\":" +
                             PlayerInfoToJson(info) + "}}");
            LogLine("Event: player.joined -> " + info.name + " (" + info.steam_id + ")");
            WriteToServerConsole("info", "Player joined: " + info.name + " (" + info.steam_id + ")");
        }
        return false;
    }

    if (sym.fn_move_waypoint && fn == sym.fn_move_waypoint && params && sym.off_waypoint_loc >= 0) {
        const auto info = ExtractPlayerInfoOnGameThread(obj, sym);
        const std::string key = ToLowerAscii(info.steam_id);
        if (mapjump_players_.count(key) > 0) {
            const float wp_x = ReadValueAtOffset<float>(params, sym.off_waypoint_loc, 0.0f);
            const float wp_y = ReadValueAtOffset<float>(params, sym.off_waypoint_loc + 4, 0.0f);
            const float wp_z = (sym.size_waypoint_loc >= 12)
                                   ? ReadValueAtOffset<float>(params, sym.off_waypoint_loc + 8, 0.0f)
                                   : 0.0f;

            if (ue4::UObjectBase* pc = FindPlayerControllerByTarget(info.steam_id, sym)) {
                ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);
                if (pawn && sym.fn_k2_teleport_to && sym.off_k2_teleport_loc >= 0 && sym.off_k2_teleport_rot >= 0) {
                    ue4::FVector dest{wp_x, wp_y, (wp_z != 0.0f ? wp_z : 5000.0f) + 120.0f};
                    if (sym.fn_line_trace_single && sym.cdo_kismet_system &&
                        sym.off_trace_world >= 0 && sym.off_trace_start >= 0 && sym.off_trace_end >= 0 &&
                        sym.off_trace_out_hit >= 0 && sym.off_trace_ret >= 0 &&
                        (sym.off_hit_impact_point >= 0 || sym.off_hit_location >= 0)) {
                        const ue4::FVector trace_start{wp_x, wp_y, 100000.0f};
                        const ue4::FVector trace_end{wp_x, wp_y, -100000.0f};
                        std::vector<uint8_t> tbuf(sym.fn_line_trace_single->parms_size, 0);
                        WriteValueAtOffsetChecked(tbuf, sym.off_trace_world, &pawn, sizeof(pawn));
                        WriteValueAtOffsetChecked(tbuf, sym.off_trace_start, &trace_start, sizeof(trace_start));
                        WriteValueAtOffsetChecked(tbuf, sym.off_trace_end, &trace_end, sizeof(trace_end));
                        if (sym.off_trace_channel >= 0 && static_cast<std::size_t>(sym.off_trace_channel) < tbuf.size()) tbuf[sym.off_trace_channel] = 0;
                        if (sym.off_trace_complex >= 0 && static_cast<std::size_t>(sym.off_trace_complex) < tbuf.size()) tbuf[sym.off_trace_complex] = 0;
                        if (sym.off_trace_debug >= 0 && static_cast<std::size_t>(sym.off_trace_debug) < tbuf.size()) tbuf[sym.off_trace_debug] = 0;
                        if (sym.off_trace_ignore_self >= 0 && static_cast<std::size_t>(sym.off_trace_ignore_self) < tbuf.size()) tbuf[sym.off_trace_ignore_self] = 1;
                        hooks_.CallOriginalProcessEvent(sym.cdo_kismet_system, sym.fn_line_trace_single, tbuf.data());
                        if (static_cast<std::size_t>(sym.off_trace_ret) < tbuf.size() && tbuf[sym.off_trace_ret] != 0) {
                            const int32_t hv = (sym.off_hit_impact_point >= 0) ? sym.off_hit_impact_point : sym.off_hit_location;
                            const ue4::FVector impact = ReadValueAtOffset<ue4::FVector>(tbuf.data(), sym.off_trace_out_hit + hv);
                            dest = ue4::FVector{impact.x, impact.y, impact.z + 120.0f};
                        }
                    }

                    ue4::FRotator rot{};
                    if (sym.fn_get_control_rotation && sym.off_ctrl_rot_ret >= 0) {
                        SmallParamBuf rbuf(sym.fn_get_control_rotation->parms_size);
                        hooks_.CallOriginalProcessEvent(pc, sym.fn_get_control_rotation, rbuf.data());
                        rot = ReadValueAtOffset<ue4::FRotator>(rbuf.data(), sym.off_ctrl_rot_ret);
                        rot.pitch = 0.0f;
                        rot.roll = 0.0f;
                    }

                    SmallParamBuf tp_buf(sym.fn_k2_teleport_to->parms_size);
                    std::memcpy(tp_buf.data() + sym.off_k2_teleport_loc, &dest, sizeof(dest));
                    std::memcpy(tp_buf.data() + sym.off_k2_teleport_rot, &rot, sizeof(rot));
                    hooks_.CallOriginalProcessEvent(pawn, sym.fn_k2_teleport_to, tp_buf.data());

                    std::ostringstream msg;
                    msg << "[Helios] MapJumped to (" << static_cast<int>(dest.x) << ", "
                        << static_cast<int>(dest.y) << ", " << static_cast<int>(dest.z) << ").";
                    if (sym.fn_client_receive_server_msg && sym.off_client_server_msg >= 0) {
                        std::wstring wmsg = Utf8ToWide(msg.str());
                        SmallParamBuf mbuf(sym.fn_client_receive_server_msg->parms_size);
                        if (sym.off_client_server_msg >= 0 && static_cast<std::size_t>(sym.off_client_server_msg) + sizeof(ue4::FString) <= mbuf.size()) {
                            ue4::FString fs{const_cast<wchar_t*>(wmsg.c_str()), static_cast<int32_t>(wmsg.size()) + 1, static_cast<int32_t>(wmsg.size()) + 1};
                            std::memcpy(mbuf.data() + sym.off_client_server_msg, &fs, sizeof(fs));
                        }
                        hooks_.CallOriginalProcessEvent(pc, sym.fn_client_receive_server_msg, mbuf.data());
                    }
                    WriteToServerConsole("info", "[MapJump] " + info.name + " -> (" +
                                                     std::to_string(static_cast<int>(dest.x)) + ", " +
                                                     std::to_string(static_cast<int>(dest.y)) + ", " +
                                                     std::to_string(static_cast<int>(dest.z)) + ")");
                }
            }
        }
        return false;  // Always let the personal waypoint place normally on the map.
    }

    if (fn == sym.fn_on_logout && params) {
        auto* exiting = ReadValueAtOffset<ue4::UObjectBase*>(params, sym.off_logout_ctrl, nullptr);
        if (exiting) {
            const auto info = ExtractPlayerInfoOnGameThread(exiting, sym, /*include_position=*/false);
            if (ue4::UObjectBase* ps = ReadValueAtOffset<ue4::UObjectBase*>(exiting, sym.off_ctrl_player_state, nullptr)) {
                player_meta_cache_.erase(ps);
            }
            if (ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(exiting, sym.off_ctrl_pawn, nullptr)) {
                if (sym.off_char_movement >= 0) {
                    if (ue4::UObjectBase* cmc = ReadValueAtOffset<ue4::UObjectBase*>(pawn, sym.off_char_movement, nullptr)) {
                        base_speed_cache_.erase(cmc);
                    }
                }
            }
            mapjump_players_.erase(ToLowerAscii(info.steam_id));
            player_meta_cache_.erase(exiting);
            std::ostringstream oss;
            oss << "{\"jsonrpc\":\"2.0\",\"method\":\"player.left\",\"params\":{"
                << "\"steamId\":\"" << JsonEscape(info.steam_id) << "\","
                << "\"name\":\"" << JsonEscape(info.name) << "\","
                << "\"reason\":\"disconnected\"}}";
            EnqueueEventJson(oss.str());
            LogLine("Event: player.left -> " + info.name + " (" + info.steam_id + ")");
            WriteToServerConsole("info", "Player left: " + info.name + " (" + info.steam_id + ")");
        }
        return false;
    }

    if (fn == sym.fn_on_player_death && obj) {
        const auto info = ExtractPlayerInfoOnGameThread(obj, sym);
        std::ostringstream oss;
        oss << "{\"jsonrpc\":\"2.0\",\"method\":\"player.died\",\"params\":{"
            << "\"steamId\":\"" << JsonEscape(info.steam_id) << "\","
            << "\"name\":\"" << JsonEscape(info.name) << "\","
            << "\"cause\":\"unknown\","
            << "\"position\":{\"x\":" << info.position.x << ",\"y\":" << info.position.y << ",\"z\":" << info.position.z << "}}}";
        EnqueueEventJson(oss.str());
        LogLine("Event: player.died -> " + info.name);
        WriteToServerConsole("info", "Player died: " + info.name);
        return false;
    }

    if (sym.fn_npc_on_actor_death && fn == sym.fn_npc_on_actor_death && obj) {
        const std::string cls_name = reflection_.GetObjectClassName(obj);
        const std::string obj_name = reflection_.GetObjectName(obj);
        ue4::FVector pos{};
        if (sym.fn_k2_get_actor_location && sym.off_k2_get_loc_ret >= 0) {
            SmallParamBuf loc_buf(sym.fn_k2_get_actor_location->parms_size);
            hooks_.CallOriginalProcessEvent(obj, sym.fn_k2_get_actor_location, loc_buf.data());
            pos = ReadValueAtOffset<ue4::FVector>(loc_buf.data(), sym.off_k2_get_loc_ret);
        }
        std::ostringstream oss;
        oss << "{\"jsonrpc\":\"2.0\",\"method\":\"creature.killed\",\"params\":{"
            << "\"creatureClass\":\"" << JsonEscape(cls_name) << "\","
            << "\"creatureName\":\"" << JsonEscape(obj_name) << "\","
            << "\"position\":{\"x\":" << pos.x << ",\"y\":" << pos.y << ",\"z\":" << pos.z << "}}}";
        EnqueueEventJson(oss.str());
        return false;
    }

    if (sym.fn_broadcast_crafted_item && fn == sym.fn_broadcast_crafted_item) {
        EnqueueEventJson("{\"jsonrpc\":\"2.0\",\"method\":\"item.crafted\",\"params\":{\"itemRowName\":\"\",\"count\":1}}");
        return false;
    }

    if (sym.fn_broadcast_piece_placed && fn == sym.fn_broadcast_piece_placed) {
        EnqueueEventJson("{\"jsonrpc\":\"2.0\",\"method\":\"structure.placed\",\"params\":{\"structureType\":\"building\",\"position\":{\"x\":0,\"y\":0,\"z\":0}}}");
        return false;
    }

    if (sym.fn_broadcast_piece_removed && fn == sym.fn_broadcast_piece_removed) {
        EnqueueEventJson("{\"jsonrpc\":\"2.0\",\"method\":\"structure.removed\",\"params\":{\"structureType\":\"building\",\"position\":{\"x\":0,\"y\":0,\"z\":0}}}");
        return false;
    }

    if ((sym.fn_weather_add_event && fn == sym.fn_weather_add_event) ||
        (sym.fn_weather_force_stop && fn == sym.fn_weather_force_stop)) {
        const char* source = (fn == sym.fn_weather_force_stop) ? "force_stop" : "weather_event";
        EnqueueEventJson(std::string("{\"jsonrpc\":\"2.0\",\"method\":\"weather.changed\",\"params\":{\"weatherEvent\":\"") +
                         source + "\",\"source\":\"" + source + "\"}}");
        return false;
    }

    if (fn == sym.fn_server_send_chat && params && sym.off_chat_msg >= 0) {
        const std::string text = ReadFStringAtOffset(params, sym.off_chat_msg);
        if (!text.empty()) {
            const auto info = ExtractPlayerInfoOnGameThread(obj, sym);
            std::string rule_id;
            std::string matched_prefix;
            if (hooks_.ShouldSuppressEvent("player.chat", text, &rule_id, &matched_prefix)) {
                std::string cmd_name;
                std::vector<std::string> cmd_args;
                SplitCommandParts(text, matched_prefix, cmd_name, cmd_args);
                if (IsVanillaIcarusCommand(ToLowerAscii(cmd_name))) {
                    LogLine("Event: vanilla command passthrough -> " + info.name + ": " + text);
                    WriteToServerConsole("info", "[Command] " + info.name + " (vanilla): " + text);
                    return false;
                }
                std::ostringstream oss;
                oss << "{\"jsonrpc\":\"2.0\",\"method\":\"player.command\",\"params\":{"
                    << "\"player\":" << PlayerInfoToJson(info) << ","
                    << "\"rawMessage\":\"" << JsonEscape(text) << "\","
                    << "\"commandName\":\"" << JsonEscape(cmd_name) << "\","
                    << "\"args\":[";
                for (std::size_t i = 0; i < cmd_args.size(); ++i) {
                    if (i > 0) oss << ',';
                    oss << "\"" << JsonEscape(cmd_args[i]) << "\"";
                }
                oss << "]}}";
                EnqueueEventJson(oss.str());
                LogLine("Event: player.command (suppressed by '" + rule_id + "') -> " + info.name + ": " + text);
                return true;
            }

            if (muted_players_.count(ToLowerAscii(info.steam_id)) > 0) {
                if (sym.fn_client_receive_server_msg && sym.off_client_server_msg >= 0) {
                    const std::wstring wmuted = L"[Helios] You are muted.";
                    SmallParamBuf mbuf(sym.fn_client_receive_server_msg->parms_size);
                    if (static_cast<std::size_t>(sym.off_client_server_msg) + sizeof(ue4::FString) <= mbuf.size()) {
                        ue4::FString fs{const_cast<wchar_t*>(wmuted.c_str()), static_cast<int32_t>(wmuted.size()) + 1, static_cast<int32_t>(wmuted.size()) + 1};
                        std::memcpy(mbuf.data() + sym.off_client_server_msg, &fs, sizeof(fs));
                    }
                    hooks_.CallOriginalProcessEvent(obj, sym.fn_client_receive_server_msg, mbuf.data());
                }
                WriteToServerConsole("info", "[Mute] Blocked chat from " + info.name + ": " + text);
                return true;
            }

            std::ostringstream oss;
            oss << "{\"jsonrpc\":\"2.0\",\"method\":\"player.chat\",\"params\":{"
                << "\"player\":" << PlayerInfoToJson(info) << ","
                << "\"message\":\"" << JsonEscape(text) << "\","
                << "\"channel\":\"global\"}}";
            EnqueueEventJson(oss.str());
        }
    }

    return false;
}


void BridgeRuntime::EnsureWaypointHookOnGameThread() {
    {
        std::lock_guard<std::mutex> lock(symbols_mutex_);
        if (symbols_.fn_move_waypoint != nullptr) {
            return;
        }
    }

    ue4::UClass* bp_ps = reflection_.FindClass("BP_IcarusPlayerState_C");
    if (!bp_ps) {
        return;
    }
    ue4::UFunction* fn = reflection_.FindFunctionInClass(bp_ps, "ServerMovePersonalWaypoint");
    if (!fn) {
        return;
    }

    int32_t loc_off = -1;
    int32_t loc_size = 0;
    const auto props = reflection_.DescribeProperties(fn, false);
    for (const auto& p : props) {
        if (p.type_name == "StructProperty" && (p.element_size == 12 || p.element_size == 8)) {
            loc_off = p.offset;
            loc_size = p.element_size;
            break;
        }
    }

    {
        std::lock_guard<std::mutex> lock(symbols_mutex_);
        symbols_.fn_move_waypoint = fn;
        symbols_.off_waypoint_loc = loc_off;
        symbols_.size_waypoint_loc = loc_size;
    }
    hooks_.WatchFunction(fn);
    LogLine("SCHEMA ServerMovePersonalWaypoint (parmsSize=" + std::to_string(fn->parms_size) +
            "): " + reflection_.FormatPropertyList(props));
    WriteToServerConsole("info", "MapJump waypoint hook attached.");
}


}  // namespace helios