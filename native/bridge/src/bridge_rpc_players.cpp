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

bool BridgeRuntime::HandlePlayerRpc(const std::string& method, const std::string& id_json, const std::string& json) {
    bool handled = true;
    auto dispatch = [&]() {
    if (method == "players.list") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcResponse(id_json, "{\"players\":[]}");
            return;
        }
        std::string players_json = "{\"players\":[]}";
        if (!RunOnGameThreadSync([&]() { players_json = BuildPlayersJsonOnGameThread(); }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: players.list");
            return;
        }
        SendJsonRpcResponse(id_json, players_json);
        return;
    }


    if (method == "player.sendMessage") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const std::wstring wmsg = Utf8ToWide(ExtractString(json, "message"));
        const std::wstring wfrom = L"Server";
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

                if (sym.fn_client_receive_server_msg && sym.off_client_server_msg >= 0 &&
                    sym.fn_client_receive_server_msg->parms_size >= sizeof(ue4::FString)) {
                    std::vector<uint8_t> buf(sym.fn_client_receive_server_msg->parms_size, 0);
                    WriteFStringIntoBuffer(buf, sym.off_client_server_msg, wmsg);
                    hooks_.CallOriginalProcessEvent(pc, sym.fn_client_receive_server_msg, buf.data());
                    status = 0;
                    return;
                }

                if (sym.fn_client_receive_chat && sym.fn_client_receive_chat->parms_size > 0 &&
                    sym.off_client_chat_msg >= 0) {
                    std::vector<uint8_t> buf(sym.fn_client_receive_chat->parms_size, 0);
                    WriteFStringIntoBuffer(buf, sym.off_client_chat_msg, wmsg);
                    if (sym.off_client_chat_from_obj >= 0 &&
                        static_cast<std::size_t>(sym.off_client_chat_from_obj) + sizeof(void*) <= buf.size()) {
                        ue4::UObjectBase* self_ps = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_player_state, nullptr);
                        if (self_ps) {
                            std::memcpy(buf.data() + sym.off_client_chat_from_obj, &self_ps, sizeof(self_ps));
                        }
                    } else if (sym.off_client_chat_from >= 0) {
                        WriteFStringIntoBuffer(buf, sym.off_client_chat_from, wfrom);
                    }
                    hooks_.CallOriginalProcessEvent(pc, sym.fn_client_receive_chat, buf.data());
                    status = 0;
                    return;
                }

                if (sym.fn_client_message && sym.fn_client_message->parms_size >= sizeof(ue4::FString)) {
                    std::vector<uint8_t> buf(sym.fn_client_message->parms_size, 0);
                    WriteFStringIntoBuffer(buf, 0, wmsg);
                    hooks_.CallOriginalProcessEvent(pc, sym.fn_client_message, buf.data());
                    status = 0;
                    return;
                }

                status = -32001;
                err = "SymbolNotResolved: no chat delivery UFunction available";
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.sendMessage");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "player.teleport") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const auto pos_idx = json.find("\"position\"");
        const std::size_t from = (pos_idx == std::string::npos) ? 0 : pos_idx;
        const ue4::FVector target{
            ExtractFloat(json, "x", from, 0.0f),
            ExtractFloat(json, "y", from, 0.0f),
            ExtractFloat(json, "z", from, 0.0f)
        };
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
                ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);
                if (!pawn) {
                    err = "PlayerNotFound: player has no live pawn";
                    return;
                }
                if (!sym.fn_k2_teleport_to || sym.off_k2_teleport_loc < 0 || sym.off_k2_teleport_rot < 0) {
                    status = -32001;
                    err = "SymbolNotResolved: AActor::K2_TeleportTo";
                    return;
                }
                std::vector<uint8_t> buf(sym.fn_k2_teleport_to->parms_size, 0);
                ue4::FRotator rot{};
                std::memcpy(buf.data() + sym.off_k2_teleport_loc, &target, sizeof(target));
                std::memcpy(buf.data() + sym.off_k2_teleport_rot, &rot, sizeof(rot));
                hooks_.CallOriginalProcessEvent(pawn, sym.fn_k2_teleport_to, buf.data());
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.teleport");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "player.kick") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::wstring wtarget = Utf8ToWide(ExtractString(json, "steamId"));
        const std::wstring wreason = Utf8ToWide(ExtractString(json, "reason"));
        int status = -32001;
        std::string err = "No live IcarusGameModeBase or KickPlayer UFunction found";

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                ue4::UObjectBase* gm = sym.cls_icarus_gm
                                            ? reflection_.FindFirstLiveInstance(sym.cls_icarus_gm)
                                            : reflection_.FindFirstLiveInstance("IcarusGameModeBase");
                if (!gm || !sym.fn_kick_player || sym.fn_kick_player->parms_size == 0) return;
                if (sym.off_kick_str0 < 0) {
                    const auto props = reflection_.DescribeProperties(sym.fn_kick_player, false);
                    err = "KickPlayer has non-string parameter schema: " + reflection_.FormatPropertyList(props);
                    return;
                }

                std::vector<uint8_t> buf(sym.fn_kick_player->parms_size, 0);
                WriteFStringIntoBuffer(buf, sym.off_kick_str0, wtarget);
                if (sym.off_kick_str1 >= 0) {
                    WriteFStringIntoBuffer(buf, sym.off_kick_str1, wreason);
                }
                if (sym.off_kick_text >= 0 && !wreason.empty() &&
                    static_cast<std::size_t>(sym.off_kick_text) + 24 <= buf.size()) {
                    uint8_t reason_ftext[24]{};
                    if (ConvertStringToFTextOnGameThread(wreason, sym, reason_ftext)) {
                        std::memcpy(buf.data() + sym.off_kick_text, reason_ftext, 24);
                    }
                }
                hooks_.CallOriginalProcessEvent(gm, sym.fn_kick_player, buf.data());
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.kick");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "player.giveItem") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const std::string item_row = ExtractString(json, "itemRowName");
        const int32_t count = std::clamp(ExtractInt(json, "count", 1), 1, 100);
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

                const bool item_give_ready =
                    sym.fn_on_server_add_item && sym.fn_create_item && sym.cdo_inventory_item_lib &&
                    sym.fn_conv_string_to_name && sym.cdo_kismet_string &&
                    sym.off_item_data_static >= 0 && sym.off_row_handle_name >= 0 && sym.off_row_handle_table >= 0 &&
                    sym.off_create_item_in >= 0 && sym.off_create_item_world >= 0 && sym.off_create_item_ret >= 0 &&
                    sym.off_add_item_data >= 0;
                if (!item_give_ready) {
                    status = -32001;
                    err = "SymbolNotResolved: ItemGiveReady prerequisites missing";
                    return;
                }

                ue4::FName row_fname{};
                ue4::FName table_fname{};
                if (!ConvertStringToFNameOnGameThread(Utf8ToWide(item_row), sym, &row_fname) ||
                    !ConvertStringToFNameOnGameThread(L"D_ItemsStatic", sym, &table_fname)) {
                    status = -32001;
                    err = "SymbolNotResolved: Conv_StringToName failed";
                    return;
                }

                const std::size_t item_copy_size = sym.struct_item_data && sym.struct_item_data->properties_size > 0
                                                       ? static_cast<std::size_t>(sym.struct_item_data->properties_size)
                                                       : static_cast<std::size_t>(sym.fn_on_server_add_item->parms_size);
                if (static_cast<std::size_t>(sym.off_create_item_in + sym.off_item_data_static + sym.off_row_handle_table) + sizeof(ue4::FName) > sym.fn_create_item->parms_size ||
                    static_cast<std::size_t>(sym.off_create_item_world) + sizeof(void*) > sym.fn_create_item->parms_size ||
                    static_cast<std::size_t>(sym.off_create_item_ret) + item_copy_size > sym.fn_create_item->parms_size ||
                    static_cast<std::size_t>(sym.off_add_item_data) + item_copy_size > sym.fn_on_server_add_item->parms_size) {
                    status = -32001;
                    err = "SymbolNotResolved: CreateItem/OnServer_AddItem buffer bounds check failed";
                    return;
                }

                const std::size_t handle_base = static_cast<std::size_t>(sym.off_create_item_in + sym.off_item_data_static);
                // Invoke CreateItem per iteration with fresh buffers so OnServer_AddItem never receives
                // aliased internal TArray/dynamic-data pointers across multiple item copies.
                for (int32_t i = 0; i < count; ++i) {
                    std::vector<uint8_t> create_buf(sym.fn_create_item->parms_size, 0);
                    std::memcpy(create_buf.data() + handle_base + sym.off_row_handle_name, &row_fname, sizeof(row_fname));
                    std::memcpy(create_buf.data() + handle_base + sym.off_row_handle_table, &table_fname, sizeof(table_fname));
                    std::memcpy(create_buf.data() + sym.off_create_item_world, &pc, sizeof(pc));

                    hooks_.CallOriginalProcessEvent(sym.cdo_inventory_item_lib, sym.fn_create_item, create_buf.data());

                    std::vector<uint8_t> add_buf(sym.fn_on_server_add_item->parms_size, 0);
                    std::memcpy(add_buf.data() + sym.off_add_item_data, create_buf.data() + sym.off_create_item_ret, item_copy_size);
                    hooks_.CallOriginalProcessEvent(pc, sym.fn_on_server_add_item, add_buf.data());
                }
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.giveItem");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true,\"count\":" + std::to_string(count) + "}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "player.setAdminFlag") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const std::string flag = ToLowerAscii(ExtractString(json, "flag"));
        const bool enabled = ExtractBool(json, "enabled", true);
        int status = -32002;
        std::string err = "PlayerNotFound: " + steam_id;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                // Handle mute before live-controller check so offline /mute & /unmute <steamId> work cleanly.
                if (flag == "mute") {
                    ue4::UObjectBase* mpc = FindPlayerControllerByTarget(steam_id, sym);
                    std::string key = ToLowerAscii(steam_id);
                    if (mpc) {
                        key = ToLowerAscii(ExtractPlayerInfoOnGameThread(mpc, sym, /*include_position=*/false).steam_id);
                    }
                    if (enabled) muted_players_.insert(key);
                    else muted_players_.erase(key);
                    status = 0;
                    return;
                }

                ue4::UObjectBase* pc = FindPlayerControllerByTarget(steam_id, sym);
                if (!pc) return;
                ue4::UObjectBase* ps = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_player_state, nullptr);
                ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);

                if (flag == "god") {
                    bool applied = false;
                    if (ps && sym.off_ps_cheat_controller >= 0 && sym.fn_set_god_mode && sym.fn_set_god_mode->parms_size >= 1) {
                        if (ue4::UObjectBase* cheat = ReadValueAtOffset<ue4::UObjectBase*>(ps, sym.off_ps_cheat_controller, nullptr)) {
                            std::vector<uint8_t> buf(sym.fn_set_god_mode->parms_size, 0);
                            if (sym.off_god_enabled >= 0 && static_cast<std::size_t>(sym.off_god_enabled) < buf.size()) {
                                buf[sym.off_god_enabled] = enabled ? 1 : 0;
                            }
                            hooks_.CallOriginalProcessEvent(cheat, sym.fn_set_god_mode, buf.data());
                            applied = true;
                        }
                    }
                    if (pawn && sym.prop_actor_can_be_damaged) {
                        WriteBoolProperty(pawn, sym.prop_actor_can_be_damaged, !enabled);
                        applied = true;
                    }
                    if (!applied) {
                        status = -32001;
                        err = "God mode requires an active CheatController or pawn in prospect.";
                        return;
                    }
                    status = 0;
                    return;
                }

                if (flag == "vanish") {
                    if (!pawn) {
                        err = "PlayerNotFound: player has no live pawn";
                        return;
                    }
                    if (!sym.fn_set_actor_hidden || sym.fn_set_actor_hidden->parms_size < 1) {
                        status = -32001;
                        err = "SymbolNotResolved: AActor::SetActorHiddenInGame";
                        return;
                    }
                    std::vector<uint8_t> buf(sym.fn_set_actor_hidden->parms_size, 0);
                    if (sym.off_hidden_new >= 0 && static_cast<std::size_t>(sym.off_hidden_new) < buf.size()) {
                        buf[sym.off_hidden_new] = enabled ? 1 : 0;
                    }
                    hooks_.CallOriginalProcessEvent(pawn, sym.fn_set_actor_hidden, buf.data());

                    if (sym.fn_on_actor_hidden_updated && sym.fn_on_actor_hidden_updated->parms_size >= 1 &&
                        sym.cls_icarus_player_character && reflection_.IsA(pawn, sym.cls_icarus_player_character)) {
                        std::vector<uint8_t> ubuf(sym.fn_on_actor_hidden_updated->parms_size, 0);
                        if (sym.off_hidden_updated_arg >= 0 && static_cast<std::size_t>(sym.off_hidden_updated_arg) < ubuf.size()) {
                            ubuf[sym.off_hidden_updated_arg] = enabled ? 1 : 0;
                        }
                        hooks_.CallOriginalProcessEvent(pawn, sym.fn_on_actor_hidden_updated, ubuf.data());
                    }
                    status = 0;
                    return;
                }

                if (flag == "noclip" || flag == "fly") {
                    if (!pawn) {
                        err = "PlayerNotFound: player has no live pawn";
                        return;
                    }
                    if (sym.fn_set_actor_collision && sym.fn_set_actor_collision->parms_size >= 1) {
                        const bool collide = (flag == "noclip") ? !enabled : true;
                        std::vector<uint8_t> cbuf(sym.fn_set_actor_collision->parms_size, 0);
                        if (sym.off_collision_new >= 0 && static_cast<std::size_t>(sym.off_collision_new) < cbuf.size()) {
                            cbuf[sym.off_collision_new] = collide ? 1 : 0;
                        }
                        hooks_.CallOriginalProcessEvent(pawn, sym.fn_set_actor_collision, cbuf.data());
                    }
                    if (sym.off_char_movement < 0) {
                        status = -32001;
                        err = "SymbolNotResolved: Character::CharacterMovement";
                        return;
                    }
                    ue4::UObjectBase* cmc = ReadValueAtOffset<ue4::UObjectBase*>(pawn, sym.off_char_movement, nullptr);
                    if (!cmc || !sym.fn_set_movement_mode || sym.off_move_mode_new < 0) {
                        status = -32001;
                        err = "SymbolNotResolved: CharacterMovementComponent::SetMovementMode";
                        return;
                    }
                    if (sym.prop_cmc_cheat_flying) {
                        WriteBoolProperty(cmc, sym.prop_cmc_cheat_flying, enabled);
                    }
                    std::vector<uint8_t> mbuf(sym.fn_set_movement_mode->parms_size, 0);
                    if (static_cast<std::size_t>(sym.off_move_mode_new) < mbuf.size()) {
                        mbuf[sym.off_move_mode_new] = enabled ? 5 : 1;  // MOVE_Flying=5, MOVE_Walking=1
                    }
                    if (sym.off_move_mode_custom >= 0 && static_cast<std::size_t>(sym.off_move_mode_custom) < mbuf.size()) {
                        mbuf[sym.off_move_mode_custom] = 0;
                    }
                    hooks_.CallOriginalProcessEvent(cmc, sym.fn_set_movement_mode, mbuf.data());
                    status = 0;
                    return;
                }

                if (flag == "mapjump") {
                    EnsureWaypointHookOnGameThread();
                    const auto info = ExtractPlayerInfoOnGameThread(pc, sym, /*include_position=*/false);
                    const std::string key = ToLowerAscii(info.steam_id);
                    if (enabled) mapjump_players_.insert(key);
                    else mapjump_players_.erase(key);
                    status = 0;
                    return;
                }

                if (flag == "freeze") {
                    if (!pawn || sym.off_char_movement < 0) {
                        status = -32001;
                        err = "SymbolNotResolved: pawn or CharacterMovement missing";
                        return;
                    }
                    ue4::UObjectBase* cmc = ReadValueAtOffset<ue4::UObjectBase*>(pawn, sym.off_char_movement, nullptr);
                    if (!cmc || !sym.fn_set_movement_mode || sym.off_move_mode_new < 0) {
                        status = -32001;
                        err = "SymbolNotResolved: SetMovementMode";
                        return;
                    }
                    if (enabled && sym.prop_cmc_cheat_flying) {
                        WriteBoolProperty(cmc, sym.prop_cmc_cheat_flying, false);
                    }
                    std::vector<uint8_t> mbuf(sym.fn_set_movement_mode->parms_size, 0);
                    if (static_cast<std::size_t>(sym.off_move_mode_new) < mbuf.size()) {
                        mbuf[sym.off_move_mode_new] = enabled ? 0 : 1;  // MOVE_None=0, MOVE_Walking=1
                    }
                    if (sym.off_move_mode_custom >= 0 && static_cast<std::size_t>(sym.off_move_mode_custom) < mbuf.size()) {
                        mbuf[sym.off_move_mode_custom] = 0;
                    }
                    hooks_.CallOriginalProcessEvent(cmc, sym.fn_set_movement_mode, mbuf.data());
                    status = 0;
                    return;
                }

                if (flag == "nointegrity" || flag == "noshelter") {
                    if (!ps || sym.off_ps_cheat_controller < 0) {
                        status = -32001;
                        err = "CheatController not available (player may not be in prospect).";
                        return;
                    }
                    ue4::UObjectBase* cheat = ReadValueAtOffset<ue4::UObjectBase*>(ps, sym.off_ps_cheat_controller, nullptr);
                    ue4::UFunction* fn = (flag == "nointegrity") ? sym.fn_set_building_integrity : sym.fn_set_sheltered_disabled;
                    int32_t off = (flag == "nointegrity") ? sym.off_integrity_enabled : sym.off_shelter_enabled;
                    if (!cheat || !fn || fn->parms_size < 1) {
                        status = -32001;
                        err = "CheatController flag function not resolved.";
                        return;
                    }
                    std::vector<uint8_t> buf(fn->parms_size, 0);
                    if (off >= 0 && static_cast<std::size_t>(off) < buf.size()) {
                        buf[off] = enabled ? 1 : 0;
                    }
                    hooks_.CallOriginalProcessEvent(cheat, fn, buf.data());
                    status = 0;
                    return;
                }

                if (flag == "freecraft") {
                    if (!ps || sym.off_ps_cheat_controller < 0) {
                        status = -32001;
                        err = "FreeCraft requires an active CheatController in prospect.";
                        return;
                    }
                    ue4::UObjectBase* cheat = ReadValueAtOffset<ue4::UObjectBase*>(ps, sym.off_ps_cheat_controller, nullptr);
                    if (!cheat) {
                        status = -32001;
                        err = "CheatController is null (player may not be in prospect).";
                        return;
                    }
                    bool any = false;
                    if (sym.fn_set_unlimited_resources && sym.fn_set_unlimited_resources->parms_size >= 1) {
                        std::vector<uint8_t> buf(sym.fn_set_unlimited_resources->parms_size, 0);
                        if (sym.off_unlim_enabled >= 0 && static_cast<std::size_t>(sym.off_unlim_enabled) < buf.size()) {
                            buf[sym.off_unlim_enabled] = enabled ? 1 : 0;
                        }
                        hooks_.CallOriginalProcessEvent(cheat, sym.fn_set_unlimited_resources, buf.data());
                        any = true;
                    }
                    if (sym.fn_set_unlock_all_recipes && sym.fn_set_unlock_all_recipes->parms_size >= 1) {
                        std::vector<uint8_t> buf(sym.fn_set_unlock_all_recipes->parms_size, 0);
                        if (sym.off_recipes_enabled >= 0 && static_cast<std::size_t>(sym.off_recipes_enabled) < buf.size()) {
                            buf[sym.off_recipes_enabled] = enabled ? 1 : 0;
                        }
                        hooks_.CallOriginalProcessEvent(cheat, sym.fn_set_unlock_all_recipes, buf.data());
                        any = true;
                    }
                    if (!any) {
                        status = -32001;
                        err = "SymbolNotResolved: CheatController freecraft functions";
                        return;
                    }
                    status = 0;
                    return;
                }

                status = -32602;
                err = "InvalidParams: unknown admin flag '" + flag + "'";
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.setAdminFlag");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "player.jump") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const float requested_meters = ExtractFloat(json, "distanceMeters", 0, -1.0f);
        int status = -32002;
        std::string err = "PlayerNotFound: " + steam_id;
        bool hit_surface = false;
        float actual_meters = 0.0f;
        ue4::FVector dest{};

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                ue4::UObjectBase* pc = FindPlayerControllerByTarget(steam_id, sym);
                if (!pc) return;
                ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);
                if (!pawn) {
                    err = "PlayerNotFound: player has no live pawn";
                    return;
                }
                if (!sym.fn_k2_teleport_to || sym.off_k2_teleport_loc < 0 || sym.off_k2_teleport_rot < 0) {
                    status = -32001;
                    err = "SymbolNotResolved: AActor::K2_TeleportTo";
                    return;
                }

                ue4::FVector eye{};
                ue4::FRotator rot{};
                bool got_eye = false;
                if (sym.fn_get_eyes_view_point && sym.off_eyes_loc >= 0 && sym.off_eyes_rot >= 0) {
                    std::vector<uint8_t> ebuf(sym.fn_get_eyes_view_point->parms_size, 0);
                    hooks_.CallOriginalProcessEvent(pc, sym.fn_get_eyes_view_point, ebuf.data());
                    eye = ReadValueAtOffset<ue4::FVector>(ebuf.data(), sym.off_eyes_loc);
                    rot = ReadValueAtOffset<ue4::FRotator>(ebuf.data(), sym.off_eyes_rot);
                    got_eye = true;
                }
                if (!got_eye) {
                    if (sym.fn_k2_get_actor_location && sym.off_k2_get_loc_ret >= 0) {
                        std::vector<uint8_t> lbuf(sym.fn_k2_get_actor_location->parms_size, 0);
                        hooks_.CallOriginalProcessEvent(pawn, sym.fn_k2_get_actor_location, lbuf.data());
                        eye = ReadValueAtOffset<ue4::FVector>(lbuf.data(), sym.off_k2_get_loc_ret);
                        eye.z += 70.0f;
                    }
                    if (sym.fn_get_control_rotation && sym.off_ctrl_rot_ret >= 0) {
                        std::vector<uint8_t> rbuf(sym.fn_get_control_rotation->parms_size, 0);
                        hooks_.CallOriginalProcessEvent(pc, sym.fn_get_control_rotation, rbuf.data());
                        rot = ReadValueAtOffset<ue4::FRotator>(rbuf.data(), sym.off_ctrl_rot_ret);
                    }
                }

                constexpr float kDegToRad = 3.14159265358979323846f / 180.0f;
                const float pitch_rad = rot.pitch * kDegToRad;
                const float yaw_rad = rot.yaw * kDegToRad;
                const float cp = std::cos(pitch_rad);
                const ue4::FVector dir{cp * std::cos(yaw_rad), cp * std::sin(yaw_rad), std::sin(pitch_rad)};

                const float trace_cm = (requested_meters > 0.0f)
                                           ? (std::clamp(requested_meters, 1.0f, 1000.0f) * 100.0f)
                                           : 50000.0f;
                const ue4::FVector trace_start{eye.x + dir.x * 100.0f, eye.y + dir.y * 100.0f, eye.z + dir.z * 100.0f};
                const ue4::FVector trace_end{eye.x + dir.x * trace_cm, eye.y + dir.y * trace_cm, eye.z + dir.z * trace_cm};

                if (sym.fn_line_trace_single && sym.cdo_kismet_system &&
                    sym.off_trace_world >= 0 && sym.off_trace_start >= 0 && sym.off_trace_end >= 0 &&
                    sym.off_trace_out_hit >= 0 && sym.off_trace_ret >= 0 &&
                    (sym.off_hit_impact_point >= 0 || sym.off_hit_location >= 0)) {
                    std::vector<uint8_t> tbuf(sym.fn_line_trace_single->parms_size, 0);
                    WriteValueAtOffsetChecked(tbuf, sym.off_trace_world, &pawn, sizeof(pawn));
                    WriteValueAtOffsetChecked(tbuf, sym.off_trace_start, &trace_start, sizeof(trace_start));
                    WriteValueAtOffsetChecked(tbuf, sym.off_trace_end, &trace_end, sizeof(trace_end));
                    if (sym.off_trace_channel >= 0 && static_cast<std::size_t>(sym.off_trace_channel) < tbuf.size()) {
                        tbuf[sym.off_trace_channel] = 0;  // TraceTypeQuery1 (Visibility)
                    }
                    if (sym.off_trace_complex >= 0 && static_cast<std::size_t>(sym.off_trace_complex) < tbuf.size()) {
                        tbuf[sym.off_trace_complex] = 0;
                    }
                    if (sym.off_trace_debug >= 0 && static_cast<std::size_t>(sym.off_trace_debug) < tbuf.size()) {
                        tbuf[sym.off_trace_debug] = 0;  // EDrawDebugTrace::None
                    }
                    if (sym.off_trace_ignore_self >= 0 && static_cast<std::size_t>(sym.off_trace_ignore_self) < tbuf.size()) {
                        tbuf[sym.off_trace_ignore_self] = 1;
                    }
                    hooks_.CallOriginalProcessEvent(sym.cdo_kismet_system, sym.fn_line_trace_single, tbuf.data());
                    if (static_cast<std::size_t>(sym.off_trace_ret) < tbuf.size() && tbuf[sym.off_trace_ret] != 0) {
                        const int32_t hit_vec_off = (sym.off_hit_impact_point >= 0) ? sym.off_hit_impact_point : sym.off_hit_location;
                        const ue4::FVector impact = ReadValueAtOffset<ue4::FVector>(tbuf.data(), sym.off_trace_out_hit + hit_vec_off);
                        dest = ue4::FVector{impact.x, impact.y, impact.z + 110.0f};
                        hit_surface = true;
                    }
                }

                if (!hit_surface) {
                    const float fallback_cm = (requested_meters > 0.0f) ? trace_cm : 3000.0f;
                    dest = ue4::FVector{eye.x + dir.x * fallback_cm, eye.y + dir.y * fallback_cm, eye.z + dir.z * fallback_cm};
                }

                const float dx = dest.x - eye.x;
                const float dy = dest.y - eye.y;
                const float dz = dest.z - eye.z;
                actual_meters = std::sqrt(dx * dx + dy * dy + dz * dz) / 100.0f;

                std::vector<uint8_t> tp_buf(sym.fn_k2_teleport_to->parms_size, 0);
                ue4::FRotator tp_rot{0.0f, rot.yaw, 0.0f};
                std::memcpy(tp_buf.data() + sym.off_k2_teleport_loc, &dest, sizeof(dest));
                std::memcpy(tp_buf.data() + sym.off_k2_teleport_rot, &tp_rot, sizeof(tp_rot));
                hooks_.CallOriginalProcessEvent(pawn, sym.fn_k2_teleport_to, tp_buf.data());
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.jump");
            return;
        }

        if (status == 0) {
            std::ostringstream oss;
            oss << "{\"ok\":true,\"hitSurface\":" << (hit_surface ? "true" : "false")
                << ",\"distanceMeters\":" << actual_meters
                << ",\"position\":{\"x\":" << dest.x << ",\"y\":" << dest.y << ",\"z\":" << dest.z << "}}";
            SendJsonRpcResponse(id_json, oss.str());
        } else {
            SendJsonRpcError(id_json, status, err);
        }
        return;
    }

    if (method == "player.setHealth") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const std::string action = ToLowerAscii(ExtractString(json, "action"));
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
                if (!ps || sym.off_ps_active_char_state < 0) {
                    status = -32001;
                    err = "SymbolNotResolved: IcarusPlayerState::ActivePlayerCharacterState";
                    return;
                }
                ue4::UObjectBase* char_state = ReadValueAtOffset<ue4::UObjectBase*>(ps, sym.off_ps_active_char_state, nullptr);
                if (!char_state) {
                    err = "Player has no active character state (not spawned in prospect).";
                    return;
                }

                if (action == "heal") {
                    if (!sym.fn_get_max_health || !sym.fn_set_health ||
                        sym.off_get_max_health_ret < 0 || sym.off_set_health_val < 0) {
                        status = -32001;
                        err = "SymbolNotResolved: ActorState::GetMaxHealth / SetHealth";
                        return;
                    }
                    std::vector<uint8_t> mbuf(sym.fn_get_max_health->parms_size, 0);
                    hooks_.CallOriginalProcessEvent(char_state, sym.fn_get_max_health, mbuf.data());
                    const int32_t max_hp = ReadValueAtOffset<int32_t>(mbuf.data(), sym.off_get_max_health_ret, 100);
                    std::vector<uint8_t> sbuf(sym.fn_set_health->parms_size, 0);
                    WriteValueAtOffsetChecked(sbuf, sym.off_set_health_val, &max_hp, sizeof(max_hp));
                    hooks_.CallOriginalProcessEvent(char_state, sym.fn_set_health, sbuf.data());
                    status = 0;
                    return;
                }

                if (action == "slay") {
                    if (!sym.fn_actor_state_kill) {
                        status = -32001;
                        err = "SymbolNotResolved: ActorState::Kill";
                        return;
                    }
                    std::vector<uint8_t> kbuf(std::max<std::size_t>(1, sym.fn_actor_state_kill->parms_size), 0);
                    hooks_.CallOriginalProcessEvent(char_state, sym.fn_actor_state_kill, kbuf.data());
                    status = 0;
                    return;
                }

                status = -32602;
                err = "InvalidParams: unknown health action '" + action + "'";
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.setHealth");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "player.getInventory") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        int status = -32002;
        std::string err = "PlayerNotFound: " + steam_id;
        std::string result_json;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                ue4::UObjectBase* pc = FindPlayerControllerByTarget(steam_id, sym);
                if (!pc) return;
                const auto info = ExtractPlayerInfoOnGameThread(pc, sym);
                ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);
                if (!pawn || !sym.cls_inventory || !sym.struct_inv_slot ||
                    sym.off_inv_slots_struct < 0 || sym.off_slots_fast_array < 0 ||
                    sym.off_slot_item_data < 0 || sym.off_item_data_static < 0 ||
                    sym.off_row_handle_name < 0) {
                    status = -32001;
                    err = "SymbolNotResolved: inventory reflection prerequisites missing";
                    return;
                }

                const int32_t slot_stride = sym.struct_inv_slot->properties_size;
                if (slot_stride <= 0) {
                    status = -32001;
                    err = "Invalid InventorySlot stride";
                    return;
                }
                const int32_t item_size = sym.struct_item_data ? sym.struct_item_data->properties_size : 0;

                std::vector<ue4::UObjectBase*> inventories;
                reflection_.ForEachGcObject([&](ue4::UObjectBase* obj) {
                    if (ReflectionManager::IsLiveObjectFlags(obj) &&
                        obj->outer_private == pawn &&
                        reflection_.IsA(obj, sym.cls_inventory)) {
                        inventories.push_back(obj);
                    }
                    return true;
                });

                std::ostringstream oss;
                oss << "{\"playerName\":\"" << JsonEscape(info.name) << "\",\"items\":[";
                bool first = true;
                int32_t total_used = 0;

                for (ue4::UObjectBase* inv : inventories) {
                    const std::string container_name = reflection_.GetObjectName(inv);
                    const auto* slots_arr = reinterpret_cast<const ue4::TArray<uint8_t>*>(
                        static_cast<const uint8_t*>(static_cast<const void*>(inv)) +
                        sym.off_inv_slots_struct + sym.off_slots_fast_array);
                    if (!slots_arr || !slots_arr->data || slots_arr->count <= 0 || slots_arr->count > 512) {
                        continue;
                    }

                    for (int32_t i = 0; i < slots_arr->count; ++i) {
                        const uint8_t* slot_ptr = slots_arr->data + static_cast<std::size_t>(i) * static_cast<std::size_t>(slot_stride);
                        const uint8_t* item_ptr = slot_ptr + sym.off_slot_item_data;
                        const ue4::FName row_fname = ReadValueAtOffset<ue4::FName>(
                            item_ptr, sym.off_item_data_static + sym.off_row_handle_name);
                        const std::string row_name = reflection_.GetNameString(row_fname);
                        if (row_name.empty() || row_name == "None") {
                            continue;
                        }

                        int32_t count = 1;
                        if (sym.fn_get_item_stack_count && sym.cdo_inventory_item_lib &&
                            sym.off_stack_count_item >= 0 && sym.off_stack_count_ret >= 0 &&
                            item_size > 0 &&
                            static_cast<std::size_t>(sym.off_stack_count_item + item_size) <= sym.fn_get_item_stack_count->parms_size) {
                            std::vector<uint8_t> cbuf(sym.fn_get_item_stack_count->parms_size, 0);
                            std::memcpy(cbuf.data() + sym.off_stack_count_item, item_ptr, static_cast<std::size_t>(item_size));
                            hooks_.CallOriginalProcessEvent(sym.cdo_inventory_item_lib, sym.fn_get_item_stack_count, cbuf.data());
                            const int32_t sc = ReadValueAtOffset<int32_t>(cbuf.data(), sym.off_stack_count_ret, 1);
                            if (sc > 0) count = sc;
                        }

                        const int32_t slot_idx = (sym.off_slot_index >= 0)
                                                     ? ReadValueAtOffset<int32_t>(slot_ptr, sym.off_slot_index, i)
                                                     : i;
                        if (!first) oss << ',';
                        first = false;
                        oss << "{\"container\":\"" << JsonEscape(container_name)
                            << "\",\"slot\":" << slot_idx
                            << ",\"itemRowName\":\"" << JsonEscape(row_name)
                            << "\",\"count\":" << count << "}";
                        ++total_used;
                    }
                }
                oss << "],\"totalSlotsUsed\":" << total_used << "}";
                result_json = oss.str();
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.getInventory");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, result_json);
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "player.clearInventory") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        int status = -32002;
        std::string err = "PlayerNotFound: " + steam_id;
        int32_t cleared = 0;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                ue4::UObjectBase* pc = FindPlayerControllerByTarget(steam_id, sym);
                if (!pc) return;
                ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);
                if (!pawn || !sym.cls_inventory || !sym.fn_inv_remove_all_items) {
                    status = -32001;
                    err = "SymbolNotResolved: UInventory::RemoveAllItems";
                    return;
                }

                std::vector<ue4::UObjectBase*> inventories;
                reflection_.ForEachGcObject([&](ue4::UObjectBase* obj) {
                    if (ReflectionManager::IsLiveObjectFlags(obj) &&
                        obj->outer_private == pawn &&
                        reflection_.IsA(obj, sym.cls_inventory)) {
                        inventories.push_back(obj);
                    }
                    return true;
                });

                for (ue4::UObjectBase* inv : inventories) {
                    std::vector<uint8_t> rbuf(std::max<std::size_t>(16, sym.fn_inv_remove_all_items->parms_size), 0);
                    hooks_.CallOriginalProcessEvent(inv, sym.fn_inv_remove_all_items, rbuf.data());
                    ++cleared;
                }
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.clearInventory");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true,\"count\":" + std::to_string(cleared) + "}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "player.ban" || method == "player.unban") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const bool is_ban = (method == "player.ban");
        const std::wstring wtarget = Utf8ToWide(ExtractString(json, "steamId"));
        const std::wstring wreason = is_ban ? Utf8ToWide(ExtractString(json, "reason")) : L"";
        int status = -32001;
        std::string err = "No live IcarusGameModeBase or BanPlayer/UnbanPlayer UFunction found";

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                ue4::UObjectBase* gm = sym.cls_icarus_gm
                                            ? reflection_.FindFirstLiveInstance(sym.cls_icarus_gm)
                                            : reflection_.FindFirstLiveInstance("IcarusGameModeBase");
                if (!gm) return;

                if (is_ban) {
                    if (!sym.fn_ban_player || sym.off_ban_str < 0) return;
                    std::vector<uint8_t> buf(sym.fn_ban_player->parms_size, 0);
                    WriteFStringIntoBuffer(buf, sym.off_ban_str, wtarget);
                    if (sym.off_ban_text >= 0 && !wreason.empty() &&
                        static_cast<std::size_t>(sym.off_ban_text) + 24 <= buf.size()) {
                        uint8_t reason_ftext[24]{};
                        if (ConvertStringToFTextOnGameThread(wreason, sym, reason_ftext)) {
                            std::memcpy(buf.data() + sym.off_ban_text, reason_ftext, 24);
                        }
                    }
                    hooks_.CallOriginalProcessEvent(gm, sym.fn_ban_player, buf.data());
                    status = 0;
                } else {
                    if (!sym.fn_unban_player || sym.off_unban_str < 0) return;
                    std::vector<uint8_t> buf(sym.fn_unban_player->parms_size, 0);
                    WriteFStringIntoBuffer(buf, sym.off_unban_str, wtarget);
                    hooks_.CallOriginalProcessEvent(gm, sym.fn_unban_player, buf.data());
                    status = 0;
                }
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: " + method);
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }


    if (method == "player.setSpeed") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const float mult = std::clamp(ExtractFloat(json, "multiplier", 0, 1.0f), 0.2f, 10.0f);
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
                ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);
                if (!pawn || sym.off_char_movement < 0 || sym.off_cmc_max_walk_speed < 0) {
                    status = -32001;
                    err = "SymbolNotResolved: CharacterMovementComponent speed offsets";
                    return;
                }
                ue4::UObjectBase* cmc = ReadValueAtOffset<ue4::UObjectBase*>(pawn, sym.off_char_movement, nullptr);
                if (!cmc) {
                    err = "Player has no active CharacterMovementComponent.";
                    return;
                }

                auto it = base_speed_cache_.find(cmc);
                if (it == base_speed_cache_.end()) {
                    const float base_walk = ReadValueAtOffset<float>(cmc, sym.off_cmc_max_walk_speed, 600.0f);
                    const float base_fly = (sym.off_cmc_max_fly_speed >= 0)
                                               ? ReadValueAtOffset<float>(cmc, sym.off_cmc_max_fly_speed, 600.0f)
                                               : 600.0f;
                    it = base_speed_cache_.emplace(cmc, std::make_pair(base_walk > 1.0f ? base_walk : 600.0f,
                                                                       base_fly > 1.0f ? base_fly : 600.0f)).first;
                }

                const float new_walk = it->second.first * mult;
                std::memcpy(static_cast<uint8_t*>(static_cast<void*>(cmc)) + sym.off_cmc_max_walk_speed,
                            &new_walk, sizeof(new_walk));
                if (sym.off_cmc_max_fly_speed >= 0) {
                    const float new_fly = it->second.second * mult;
                    std::memcpy(static_cast<uint8_t*>(static_cast<void*>(cmc)) + sym.off_cmc_max_fly_speed,
                                &new_fly, sizeof(new_fly));
                }
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.setSpeed");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }


    if (method == "player.repair") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        int status = -32002;
        std::string err = "PlayerNotFound: " + steam_id;
        int32_t repaired = 0;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                if (!sym.cls_inventory || !sym.struct_inv_slot || !sym.fn_get_durable_data ||
                    !sym.cdo_inventory_item_lib || !sym.fn_inv_set_dynamic_prop || sym.enum_val_durability < 0 ||
                    sym.off_inv_slots_struct < 0 || sym.off_slots_fast_array < 0 ||
                    sym.off_slot_item_data < 0 || sym.off_durable_item < 0 || sym.off_durable_out < 0 ||
                    sym.off_durable_paths < 0 || sym.off_durable_max_durability < 0 ||
                    sym.off_set_dyn_loc < 0 || sym.off_set_dyn_prop < 0 || sym.off_set_dyn_val < 0) {
                    status = -32001;
                    err = "SymbolNotResolved: repair reflection prerequisites missing";
                    return;
                }
                ue4::UObjectBase* pc = FindPlayerControllerByTarget(steam_id, sym);
                if (!pc) return;
                ue4::UObjectBase* pawn = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_pawn, nullptr);
                if (!pawn) {
                    err = "Player has no live pawn.";
                    return;
                }

                const int32_t slot_stride = sym.struct_inv_slot->properties_size;
                const int32_t item_size = sym.struct_item_data ? sym.struct_item_data->properties_size : 0;
                if (slot_stride <= 0 || item_size <= 0) {
                    status = -32001;
                    err = "Invalid InventorySlot/ItemData stride";
                    return;
                }

                std::vector<ue4::UObjectBase*> inventories;
                reflection_.ForEachGcObject([&](ue4::UObjectBase* obj) {
                    if (ReflectionManager::IsLiveObjectFlags(obj) &&
                        obj->outer_private == pawn &&
                        reflection_.IsA(obj, sym.cls_inventory)) {
                        inventories.push_back(obj);
                    }
                    return true;
                });

                const uint8_t dur_prop_byte = static_cast<uint8_t>(sym.enum_val_durability & 0xFF);
                for (ue4::UObjectBase* inv : inventories) {
                    const auto* slots_arr = reinterpret_cast<const ue4::TArray<uint8_t>*>(
                        static_cast<const uint8_t*>(static_cast<const void*>(inv)) +
                        sym.off_inv_slots_struct + sym.off_slots_fast_array);
                    if (!slots_arr || !slots_arr->data || slots_arr->count <= 0 || slots_arr->count > 512) {
                        continue;
                    }
                    for (int32_t i = 0; i < slots_arr->count; ++i) {
                        const uint8_t* slot_ptr = slots_arr->data + static_cast<std::size_t>(i) * static_cast<std::size_t>(slot_stride);
                        const uint8_t* item_ptr = slot_ptr + sym.off_slot_item_data;
                        const ue4::FName row_fname = ReadValueAtOffset<ue4::FName>(
                            item_ptr, sym.off_item_data_static + sym.off_row_handle_name);
                        const std::string row_name = reflection_.GetNameString(row_fname);
                        if (row_name.empty() || row_name == "None") continue;

                        if (static_cast<std::size_t>(sym.off_durable_item + item_size) > sym.fn_get_durable_data->parms_size) {
                            continue;
                        }
                        std::vector<uint8_t> dbuf(sym.fn_get_durable_data->parms_size, 0);
                        std::memcpy(dbuf.data() + sym.off_durable_item, item_ptr, static_cast<std::size_t>(item_size));
                        hooks_.CallOriginalProcessEvent(sym.cdo_inventory_item_lib, sym.fn_get_durable_data, dbuf.data());
                        const uint8_t paths_val = (static_cast<std::size_t>(sym.off_durable_paths) < dbuf.size())
                                                      ? dbuf[sym.off_durable_paths]
                                                      : 1;
                        if (paths_val != 0) continue;  // EValid::NotValid

                        const int32_t max_dur = ReadNumParamAsInt(
                            dbuf.data(), sym.off_durable_out + sym.off_durable_max_durability, sym.is_float_max_durability, 0);
                        if (max_dur <= 0) continue;

                        const int32_t slot_idx = (sym.off_slot_index >= 0)
                                                     ? ReadValueAtOffset<int32_t>(slot_ptr, sym.off_slot_index, i)
                                                     : i;
                        std::vector<uint8_t> pbuf(sym.fn_inv_set_dynamic_prop->parms_size, 0);
                        WriteValueAtOffsetChecked(pbuf, sym.off_set_dyn_loc, &slot_idx, sizeof(slot_idx));
                        WriteValueAtOffsetChecked(pbuf, sym.off_set_dyn_prop, &dur_prop_byte, sizeof(dur_prop_byte));
                        WriteValueAtOffsetChecked(pbuf, sym.off_set_dyn_val, &max_dur, sizeof(max_dur));
                        hooks_.CallOriginalProcessEvent(inv, sym.fn_inv_set_dynamic_prop, pbuf.data());
                        const bool ok_set = (sym.off_set_dyn_ret < 0) ||
                                            (static_cast<std::size_t>(sym.off_set_dyn_ret) < pbuf.size() && pbuf[sym.off_set_dyn_ret] != 0);
                        if (ok_set) {
                            if (sym.fn_inv_mark_slot_dirty && sym.off_mark_dirty_slot >= 0) {
                                std::vector<uint8_t> mbuf(sym.fn_inv_mark_slot_dirty->parms_size, 0);
                                WriteValueAtOffsetChecked(mbuf, sym.off_mark_dirty_slot, &slot_idx, sizeof(slot_idx));
                                if (sym.off_mark_dirty_skip >= 0 && static_cast<std::size_t>(sym.off_mark_dirty_skip) < mbuf.size()) {
                                    mbuf[sym.off_mark_dirty_skip] = 0;
                                }
                                hooks_.CallOriginalProcessEvent(inv, sym.fn_inv_mark_slot_dirty, mbuf.data());
                            }
                            ++repaired;
                        }
                    }
                }
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.repair");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true,\"count\":" + std::to_string(repaired) + "}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "player.spectate") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const std::string target_id = ExtractString(json, "targetSteamId");
        int status = -32002;
        std::string err = "PlayerNotFound: " + steam_id;
        std::string label = "self";

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                if (!sym.fn_set_view_target || sym.off_vt_target < 0) {
                    status = -32001;
                    err = "SymbolNotResolved: APlayerController::SetViewTargetWithBlend";
                    return;
                }
                ue4::UObjectBase* viewer_pc = FindPlayerControllerByTarget(steam_id, sym);
                if (!viewer_pc) return;
                ue4::UObjectBase* target_pawn = nullptr;
                if (target_id.empty()) {
                    target_pawn = ReadValueAtOffset<ue4::UObjectBase*>(viewer_pc, sym.off_ctrl_pawn, nullptr);
                    label = "self";
                } else {
                    ue4::UObjectBase* target_pc = FindPlayerControllerByTarget(target_id, sym);
                    if (!target_pc) {
                        err = "Target player not found: " + target_id;
                        return;
                    }
                    target_pawn = ReadValueAtOffset<ue4::UObjectBase*>(target_pc, sym.off_ctrl_pawn, nullptr);
                    label = ExtractPlayerInfoOnGameThread(target_pc, sym).name;
                }
                if (!target_pawn) {
                    err = "Target player has no live pawn.";
                    return;
                }
                std::vector<uint8_t> vbuf(sym.fn_set_view_target->parms_size, 0);
                WriteValueAtOffsetChecked(vbuf, sym.off_vt_target, &target_pawn, sizeof(target_pawn));
                float blend = 0.2f;
                WriteValueAtOffsetChecked(vbuf, sym.off_vt_blend_time, &blend, sizeof(blend));
                hooks_.CallOriginalProcessEvent(viewer_pc, sym.fn_set_view_target, vbuf.data());
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.spectate");
            return;
        }

        if (status == 0) {
            SendJsonRpcResponse(id_json, "{\"ok\":true,\"resultJson\":\"" + JsonEscape(label) + "\"}");
        } else {
            SendJsonRpcError(id_json, status, err);
        }
        return;
    }

    if (method == "player.addXp") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        const int32_t amount = std::clamp(ExtractInt(json, "amount", 0), 1, 10000000);
        int status = -32002;
        std::string err = "PlayerNotFound: " + steam_id;
        int32_t total_xp = 0;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                if (!sym.fn_add_experience || sym.off_add_xp_val < 0 || sym.off_ps_active_char_state < 0) {
                    status = -32001;
                    err = "SymbolNotResolved: CharacterState::AddExperience";
                    return;
                }
                ue4::UObjectBase* pc = FindPlayerControllerByTarget(steam_id, sym);
                if (!pc) return;
                ue4::UObjectBase* ps = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_player_state, nullptr);
                ue4::UObjectBase* cs = ps ? ReadValueAtOffset<ue4::UObjectBase*>(ps, sym.off_ps_active_char_state, nullptr) : nullptr;
                if (!cs) {
                    err = "Player has no active character state.";
                    return;
                }
                std::vector<uint8_t> abuf(std::max<std::size_t>(4, sym.fn_add_experience->parms_size), 0);
                WriteNumParam(abuf, sym.off_add_xp_val, sym.is_float_add_xp, amount);
                hooks_.CallOriginalProcessEvent(cs, sym.fn_add_experience, abuf.data());

                if (sym.fn_get_experience && sym.off_get_xp_ret >= 0) {
                    std::vector<uint8_t> gbuf(std::max<std::size_t>(4, sym.fn_get_experience->parms_size), 0);
                    hooks_.CallOriginalProcessEvent(cs, sym.fn_get_experience, gbuf.data());
                    total_xp = ReadNumParamAsInt(gbuf.data(), sym.off_get_xp_ret, sym.is_float_get_xp, 0);
                }
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.addXp");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, "{\"ok\":true,\"count\":" + std::to_string(total_xp) + "}");
        else SendJsonRpcError(id_json, status, err);
        return;
    }

    if (method == "player.getDetails") {
        if (!hooks_.IsAttached()) {
            SendJsonRpcError(id_json, -32001, "SymbolNotResolved: bridge is in diagnostic mode");
            return;
        }
        const std::string steam_id = ExtractString(json, "steamId");
        int status = -32002;
        std::string err = "PlayerNotFound: " + steam_id;
        std::string result_json;

        if (!RunOnGameThreadSync([&]() {
                ResolvedSymbols sym;
                {
                    std::lock_guard<std::mutex> lock(symbols_mutex_);
                    sym = symbols_;
                }
                ue4::UObjectBase* pc = FindPlayerControllerByTarget(steam_id, sym);
                if (!pc) return;
                const auto info = ExtractPlayerInfoOnGameThread(pc, sym);
                ue4::UObjectBase* ps = ReadValueAtOffset<ue4::UObjectBase*>(pc, sym.off_ctrl_player_state, nullptr);
                const int32_t ping_ms = (ps && sym.off_ps_ping >= 0)
                                            ? static_cast<int32_t>(ReadValueAtOffset<uint8_t>(ps, sym.off_ps_ping, 0)) * 4
                                            : 0;
                ue4::UObjectBase* cs = (ps && sym.off_ps_active_char_state >= 0)
                                           ? ReadValueAtOffset<ue4::UObjectBase*>(ps, sym.off_ps_active_char_state, nullptr)
                                           : nullptr;

                auto read_stat = [&](ue4::UFunction* fn, int32_t off, bool is_float) -> int32_t {
                    if (!cs || !fn || off < 0) return 0;
                    std::vector<uint8_t> buf(std::max<std::size_t>(4, fn->parms_size), 0);
                    hooks_.CallOriginalProcessEvent(cs, fn, buf.data());
                    return ReadNumParamAsInt(buf.data(), off, is_float, 0);
                };

                bool is_alive = true;
                if (cs && sym.fn_is_alive && sym.off_is_alive_ret >= 0) {
                    std::vector<uint8_t> abuf(std::max<std::size_t>(1, sym.fn_is_alive->parms_size), 0);
                    hooks_.CallOriginalProcessEvent(cs, sym.fn_is_alive, abuf.data());
                    is_alive = (static_cast<std::size_t>(sym.off_is_alive_ret) < abuf.size() && abuf[sym.off_is_alive_ret] != 0);
                }

                const int32_t hp = read_stat(sym.fn_get_health, sym.off_get_health_ret, sym.is_float_get_health);
                const int32_t mhp = read_stat(sym.fn_get_max_health, sym.off_get_max_health_ret, sym.is_float_get_max_health);
                const int32_t st = read_stat(sym.fn_get_stamina, sym.off_get_stamina_ret, sym.is_float_get_stamina);
                const int32_t mst = read_stat(sym.fn_get_max_stamina, sym.off_get_max_stamina_ret, sym.is_float_get_max_stamina);
                const int32_t ox = read_stat(sym.fn_get_oxygen, sym.off_get_oxygen_ret, sym.is_float_get_oxygen);
                const int32_t mox = read_stat(sym.fn_get_max_oxygen, sym.off_get_max_oxygen_ret, sym.is_float_get_max_oxygen);
                const int32_t wa = read_stat(sym.fn_get_water, sym.off_get_water_ret, sym.is_float_get_water);
                const int32_t mwa = read_stat(sym.fn_get_max_water, sym.off_get_max_water_ret, sym.is_float_get_max_water);
                const int32_t fo = read_stat(sym.fn_get_food, sym.off_get_food_ret, sym.is_float_get_food);
                const int32_t mfo = read_stat(sym.fn_get_max_food, sym.off_get_max_food_ret, sym.is_float_get_max_food);
                const int32_t xp = read_stat(sym.fn_get_experience, sym.off_get_xp_ret, sym.is_float_get_xp);

                const std::string ts = info.connected_at_utc.empty() ? CurrentUtcIso8601() : info.connected_at_utc;
                std::ostringstream oss;
                oss << "{\"steamId\":\"" << JsonEscape(info.steam_id) << "\","
                    << "\"name\":\"" << JsonEscape(info.name) << "\","
                    << "\"position\":{\"x\":" << info.position.x << ",\"y\":" << info.position.y << ",\"z\":" << info.position.z << "},"
                    << "\"isAdmin\":" << (info.is_admin ? "true" : "false") << ","
                    << "\"connectedAtUtc\":\"" << JsonEscape(ts) << "\","
                    << "\"pingMs\":" << ping_ms << ","
                    << "\"isAlive\":" << (is_alive ? "true" : "false") << ","
                    << "\"health\":" << hp << ",\"maxHealth\":" << mhp << ","
                    << "\"stamina\":" << st << ",\"maxStamina\":" << mst << ","
                    << "\"oxygen\":" << ox << ",\"maxOxygen\":" << mox << ","
                    << "\"water\":" << wa << ",\"maxWater\":" << mwa << ","
                    << "\"food\":" << fo << ",\"maxFood\":" << mfo << ","
                    << "\"experience\":" << xp << "}";
                result_json = oss.str();
                status = 0;
            }, 3000)) {
            SendJsonRpcError(id_json, -32003, "GameThreadTimeout: player.getDetails");
            return;
        }

        if (status == 0) SendJsonRpcResponse(id_json, result_json);
        else SendJsonRpcError(id_json, status, err);
        return;
    }


        handled = false;
    };
    dispatch();
    return handled;
}

}  // namespace helios