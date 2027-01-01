#pragma once

#include <atomic>
#include <chrono>
#include <condition_variable>
#include <cstdio>
#include <cstdint>
#include <deque>
#include <functional>
#include <map>
#include <mutex>
#include <string>
#include <thread>
#include <unordered_map>
#include <unordered_set>
#include <utility>

#include "daemon_supervisor.hpp"
#include "game_thread_queue.hpp"
#include "hooks.hpp"
#include "reflection.hpp"
#include "ws_server.hpp"

namespace helios {

struct BridgeConfig {
    std::string bind_address{"127.0.0.1"};
    uint16_t port{27845};
    std::string path{"/bridge"};
    std::string auth_token{"dev-helios-token"};
    std::string log_level{"info"};
    std::string chain_load_dll;
    int32_t heartbeat_interval_ms{5000};
    bool auto_start_daemon{false};
    std::string daemon_executable{"helios/daemon/HeliosMod.Daemon.exe"};
    std::string daemon_working_dir{"helios"};
    int32_t daemon_restart_delay_ms{3000};
    int32_t daemon_max_restarts{10};
    uint64_t max_log_size_bytes{5 * 1024 * 1024};
    int32_t max_log_files{5};
};

struct ResolvedSymbols {
    ue4::UFunction* fn_post_login{nullptr};
    ue4::UFunction* fn_on_logout{nullptr};
    ue4::UFunction* fn_server_send_chat{nullptr};
    ue4::UFunction* fn_process_chat{nullptr};
    ue4::UFunction* fn_client_receive_chat{nullptr};
    ue4::UFunction* fn_client_receive_server_msg{nullptr};
    ue4::UFunction* fn_client_message{nullptr};
    ue4::UFunction* fn_admin_say{nullptr};
    ue4::UFunction* fn_kick_player{nullptr};
    ue4::UFunction* fn_on_player_death{nullptr};
    ue4::UFunction* fn_k2_get_actor_location{nullptr};
    ue4::UFunction* fn_k2_teleport_to{nullptr};
    ue4::UFunction* fn_teleport_transform{nullptr};
    ue4::UFunction* fn_on_server_add_item{nullptr};
    ue4::UFunction* fn_get_user_id{nullptr};
    ue4::UFunction* fn_has_valid_user_id{nullptr};
    ue4::UFunction* fn_conv_string_to_text{nullptr};
    ue4::UFunction* fn_conv_string_to_name{nullptr};
    ue4::UFunction* fn_create_item{nullptr};
    ue4::UFunction* fn_force_add_items{nullptr};

    // Admin suite UFunctions
    ue4::UFunction* fn_set_god_mode{nullptr};
    ue4::UFunction* fn_set_unlimited_resources{nullptr};
    ue4::UFunction* fn_set_unlock_all_recipes{nullptr};
    ue4::UFunction* fn_set_actor_hidden{nullptr};
    ue4::UFunction* fn_on_actor_hidden_updated{nullptr};
    ue4::UFunction* fn_set_actor_collision{nullptr};
    ue4::UFunction* fn_set_movement_mode{nullptr};
    ue4::UFunction* fn_get_control_rotation{nullptr};
    ue4::UFunction* fn_get_eyes_view_point{nullptr};
    ue4::UFunction* fn_line_trace_single{nullptr};
    ue4::UFunction* fn_get_max_health{nullptr};
    ue4::UFunction* fn_set_health{nullptr};
    ue4::UFunction* fn_actor_state_kill{nullptr};
    ue4::UFunction* fn_set_building_integrity{nullptr};
    ue4::UFunction* fn_set_sheltered_disabled{nullptr};
    ue4::UFunction* fn_ban_player{nullptr};
    ue4::UFunction* fn_unban_player{nullptr};
    ue4::UFunction* fn_get_item_stack_count{nullptr};
    ue4::UFunction* fn_inv_remove_all_items{nullptr};
    ue4::UFunction* fn_set_time_of_day{nullptr};
    ue4::UFunction* fn_get_time_of_day{nullptr};
    ue4::UFunction* fn_move_waypoint{nullptr};

    // Wave-3 UFunctions (weather, butcher, spawn, revive, repair, refill, spectate, xp, save)
    ue4::UFunction* fn_weather_force_stop{nullptr};
    ue4::UFunction* fn_weather_add_event{nullptr};
    ue4::UFunction* fn_wm_set_rain{nullptr};
    ue4::UFunction* fn_wm_set_snow{nullptr};
    ue4::UFunction* fn_wm_set_wind{nullptr};
    ue4::UFunction* fn_wm_set_cloudy{nullptr};
    ue4::UFunction* fn_wm_set_hail{nullptr};
    ue4::UFunction* fn_wm_set_whiteout{nullptr};
    ue4::UFunction* fn_wm_set_fog{nullptr};

    ue4::UFunction* fn_k2_destroy_actor{nullptr};
    ue4::UFunction* fn_spawn_ai_from_class{nullptr};
    ue4::UFunction* fn_get_ai_setup_struct{nullptr};
    ue4::UFunction* fn_load_class_asset_blocking{nullptr};

    ue4::UFunction* fn_get_health{nullptr};
    ue4::UFunction* fn_is_alive{nullptr};
    ue4::UFunction* fn_actor_state_respawn{nullptr};
    ue4::UFunction* fn_char_survival_respawn{nullptr};
    ue4::UFunction* fn_get_stamina{nullptr};
    ue4::UFunction* fn_get_max_stamina{nullptr};
    ue4::UFunction* fn_set_stamina{nullptr};
    ue4::UFunction* fn_add_experience{nullptr};
    ue4::UFunction* fn_get_experience{nullptr};
    ue4::UFunction* fn_get_oxygen{nullptr};
    ue4::UFunction* fn_get_max_oxygen{nullptr};
    ue4::UFunction* fn_set_oxygen{nullptr};
    ue4::UFunction* fn_get_water{nullptr};
    ue4::UFunction* fn_get_max_water{nullptr};
    ue4::UFunction* fn_set_water{nullptr};
    ue4::UFunction* fn_get_food{nullptr};
    ue4::UFunction* fn_get_max_food{nullptr};
    ue4::UFunction* fn_set_food{nullptr};

    ue4::UFunction* fn_get_durable_data{nullptr};
    ue4::UFunction* fn_inv_set_dynamic_prop{nullptr};
    ue4::UFunction* fn_inv_mark_slot_dirty{nullptr};
    ue4::UFunction* fn_set_view_target{nullptr};
    ue4::UFunction* fn_force_prospect_save{nullptr};

    // Optional gameplay event hooks
    ue4::UFunction* fn_npc_on_actor_death{nullptr};
    ue4::UFunction* fn_broadcast_crafted_item{nullptr};
    ue4::UFunction* fn_broadcast_piece_placed{nullptr};
    ue4::UFunction* fn_broadcast_piece_removed{nullptr};

    ue4::UObjectBase* cdo_kismet_text{nullptr};
    ue4::UObjectBase* cdo_kismet_string{nullptr};
    ue4::UObjectBase* cdo_kismet_system{nullptr};
    ue4::UObjectBase* cdo_inventory_item_lib{nullptr};
    ue4::UObjectBase* cdo_ai_blueprint_lib{nullptr};
    ue4::UObjectBase* cdo_ai_setup_lib{nullptr};
    ue4::UStruct* struct_item_data{nullptr};
    ue4::UStruct* struct_item_template_row{nullptr};
    ue4::UStruct* struct_items_static_row{nullptr};
    ue4::UStruct* struct_hit_result{nullptr};
    ue4::UStruct* struct_inv_slots_array{nullptr};
    ue4::UStruct* struct_inv_slot{nullptr};
    ue4::UStruct* struct_durable_data{nullptr};
    ue4::UStruct* struct_ai_setup{nullptr};
    ue4::UStruct* struct_biomes_row{nullptr};
    ue4::UStruct* struct_biomes_enum{nullptr};
    ue4::UStruct* struct_weather_events_row{nullptr};

    // Cached UClass* pointers for zero-allocation IsA() checks on the game thread.
    ue4::UClass* cls_player_state{nullptr};
    ue4::UClass* cls_icarus_player_state{nullptr};
    ue4::UClass* cls_icarus_player_character{nullptr};
    ue4::UClass* cls_survival_char{nullptr};
    ue4::UClass* cls_icarus_char{nullptr};
    ue4::UClass* cls_npc_character{nullptr};
    ue4::UClass* cls_mount_character{nullptr};
    ue4::UClass* cls_player_controller{nullptr};
    ue4::UClass* cls_survival_gm{nullptr};
    ue4::UClass* cls_entry_gm{nullptr};
    ue4::UClass* cls_icarus_gm{nullptr};
    ue4::UClass* cls_game_session{nullptr};
    ue4::UClass* cls_inventory{nullptr};
    ue4::UClass* cls_time_of_day_sub{nullptr};
    ue4::UClass* cls_weather_controller{nullptr};
    ue4::UClass* cls_weather_manager{nullptr};

    int32_t off_ctrl_player_state{-1};
    int32_t off_ctrl_pawn{-1};
    int32_t off_ps_player_name{-1};
    int32_t off_ps_player_id{-1};
    int32_t off_chat_msg{-1};
    int32_t off_postlogin_player{-1};
    int32_t off_logout_ctrl{-1};
    int32_t off_k2_get_loc_ret{-1};
    int32_t off_k2_teleport_loc{-1};
    int32_t off_k2_teleport_rot{-1};
    int32_t off_item_data_static{-1};
    int32_t off_row_handle_name{-1};
    int32_t off_row_handle_table{-1};
    int32_t off_create_item_in{-1};
    int32_t off_create_item_world{-1};
    int32_t off_create_item_ret{-1};

    // Cached UFunction parameter offsets to avoid DescribeProperties() per RPC.
    int32_t off_conv_name_in{-1};
    int32_t off_conv_name_ret{-1};
    int32_t off_conv_text_in{-1};
    int32_t off_conv_text_ret{-1};
    int32_t off_admin_say_msg{-1};
    int32_t off_client_chat_msg{-1};
    int32_t off_client_chat_from{-1};
    int32_t off_client_chat_from_obj{-1};
    int32_t off_client_server_msg{-1};
    int32_t off_kick_str0{-1};
    int32_t off_kick_str1{-1};
    int32_t off_kick_text{-1};
    int32_t off_add_item_data{-1};
    int32_t off_game_session_max_players{-1};

    // Admin suite property offsets & bitfields
    int32_t off_ps_cheat_controller{-1};
    int32_t off_ps_active_char_state{-1};
    int32_t off_char_movement{-1};
    int32_t off_cmc_max_walk_speed{-1};
    int32_t off_cmc_max_fly_speed{-1};
    const ue4::FBoolProperty* prop_cmc_cheat_flying{nullptr};
    const ue4::FBoolProperty* prop_actor_can_be_damaged{nullptr};

    // Admin suite UFunction parameter offsets
    int32_t off_god_enabled{-1};
    int32_t off_unlim_enabled{-1};
    int32_t off_recipes_enabled{-1};
    int32_t off_hidden_new{-1};
    int32_t off_hidden_updated_arg{-1};
    int32_t off_collision_new{-1};
    int32_t off_move_mode_new{-1};
    int32_t off_move_mode_custom{-1};
    int32_t off_ctrl_rot_ret{-1};
    int32_t off_eyes_loc{-1};
    int32_t off_eyes_rot{-1};
    int32_t off_get_max_health_ret{-1};
    int32_t off_set_health_val{-1};

    // LineTraceSingle & HitResult offsets
    int32_t off_trace_world{-1};
    int32_t off_trace_start{-1};
    int32_t off_trace_end{-1};
    int32_t off_trace_channel{-1};
    int32_t off_trace_complex{-1};
    int32_t off_trace_debug{-1};
    int32_t off_trace_out_hit{-1};
    int32_t off_trace_ignore_self{-1};
    int32_t off_trace_ret{-1};
    int32_t off_hit_impact_point{-1};
    int32_t off_hit_location{-1};

    ue4::FName fname_log_helios{};
    bool has_log_helios_name{false};

    // Wave-2 admin utility offsets (ban/unban, inventory, time of day, mapjump, cheat flags)
    int32_t off_integrity_enabled{-1};
    int32_t off_shelter_enabled{-1};
    int32_t off_ban_str{-1};
    int32_t off_ban_text{-1};
    int32_t off_unban_str{-1};
    int32_t off_inv_slots_struct{-1};
    int32_t off_slots_fast_array{-1};
    int32_t off_slot_index{-1};
    int32_t off_slot_item_data{-1};
    int32_t off_stack_count_item{-1};
    int32_t off_stack_count_ret{-1};
    int32_t off_set_time_val{-1};
    int32_t off_get_time_h{-1};
    int32_t off_get_time_m{-1};
    int32_t off_get_time_s{-1};
    int32_t off_waypoint_loc{-1};
    int32_t size_waypoint_loc{0};

    // Wave-3 cached offsets & numeric type flags
    int32_t off_ps_ping{-1};
    int32_t off_icarus_char_actor_state{-1};
    int32_t off_actor_state_current_biome{-1};
    int32_t off_biomes_enum_value{-1};

    int32_t off_weather_add_biome{-1};
    int32_t off_weather_add_event{-1};
    int32_t off_weather_add_start{-1};
    int32_t off_weather_add_ret{-1};
    int32_t off_wm_biome{-1};
    int32_t off_wm_amount{-1};

    int32_t off_spawn_ai_world{-1};
    int32_t off_spawn_ai_class{-1};
    int32_t off_spawn_ai_bt{-1};
    int32_t off_spawn_ai_loc{-1};
    int32_t off_spawn_ai_rot{-1};
    int32_t off_spawn_ai_nocollide{-1};
    int32_t off_spawn_ai_owner{-1};
    int32_t off_spawn_ai_ret{-1};

    int32_t off_ai_setup_rh{-1};
    int32_t off_ai_setup_paths{-1};
    int32_t off_ai_setup_out{-1};
    int32_t off_ai_setup_actor_class{-1};
    int32_t off_load_cls_asset{-1};
    int32_t off_load_cls_ret{-1};

    int32_t off_get_health_ret{-1};
    bool is_float_get_health{false};
    bool is_float_get_max_health{false};
    bool is_float_set_health{false};
    int32_t off_is_alive_ret{-1};

    int32_t off_get_stamina_ret{-1}; bool is_float_get_stamina{false};
    int32_t off_get_max_stamina_ret{-1}; bool is_float_get_max_stamina{false};
    int32_t off_set_stamina_val{-1}; bool is_float_set_stamina{false};
    int32_t off_add_xp_val{-1}; bool is_float_add_xp{false};
    int32_t off_get_xp_ret{-1}; bool is_float_get_xp{false};

    int32_t off_get_oxygen_ret{-1}; bool is_float_get_oxygen{false};
    int32_t off_get_max_oxygen_ret{-1}; bool is_float_get_max_oxygen{false};
    int32_t off_set_oxygen_val{-1}; bool is_float_set_oxygen{false};
    int32_t off_get_water_ret{-1}; bool is_float_get_water{false};
    int32_t off_get_max_water_ret{-1}; bool is_float_get_max_water{false};
    int32_t off_set_water_val{-1}; bool is_float_set_water{false};
    int32_t off_get_food_ret{-1}; bool is_float_get_food{false};
    int32_t off_get_max_food_ret{-1}; bool is_float_get_max_food{false};
    int32_t off_set_food_val{-1}; bool is_float_set_food{false};

    int32_t off_durable_item{-1};
    int32_t off_durable_paths{-1};
    int32_t off_durable_out{-1};
    int32_t off_durable_max_durability{-1};
    bool is_float_max_durability{false};
    int32_t off_set_dyn_loc{-1};
    int32_t off_set_dyn_prop{-1};
    int32_t off_set_dyn_val{-1};
    int32_t off_set_dyn_ret{-1};
    int32_t off_mark_dirty_slot{-1};
    int32_t off_mark_dirty_skip{-1};
    int64_t enum_val_durability{-1};

    int32_t off_vt_target{-1};
    int32_t off_vt_blend_time{-1};
    int32_t off_vt_blend_func{-1};
    int32_t off_vt_blend_exp{-1};
    int32_t off_vt_lock{-1};
};

struct CachedPlayerMeta {
    std::string steam_id;
    std::string connected_at_utc;
};

struct ExtractedPlayerInfo {
    std::string steam_id;
    std::string name;
    ue4::FVector position{};
    bool is_admin{false};
    std::string connected_at_utc;
};

class BridgeRuntime {
public:
    static BridgeRuntime& Instance();

    bool Start(void* module_handle);
    void Stop();
    void OnProcessExit();

    GameThreadQueue& Queue() { return queue_; }
    HookManager& Hooks() { return hooks_; }
    ReflectionManager& Reflection() { return reflection_; }

private:
    BridgeRuntime() = default;

    void LoadConfig(const std::wstring& exe_dir);
    void LogLine(const std::string& msg);
    void WriteToServerConsole(const std::string& level, const std::string& message);
    void OnGameThreadTick(float delta_seconds);
    bool OnProcessEvent(ue4::UObjectBase* obj, ue4::UFunction* fn, void* params);
    bool RunOnGameThreadSync(std::function<void()> fn, int timeout_ms = 3000);
    void InitReflectionSymbolsLoop();
    void ResolveGameplaySymbols();
    void EnsureWaypointHookOnGameThread();

    void EnqueueEventJson(std::string json);
    void OutboxLoop();

    ExtractedPlayerInfo ExtractPlayerInfoOnGameThread(ue4::UObjectBase* ctrl_or_ps,
                                                      const ResolvedSymbols& sym,
                                                      bool include_position = true);
    bool ConvertStringToFNameOnGameThread(const std::wstring& str, const ResolvedSymbols& sym, ue4::FName* out_name);
    bool ConvertStringToFTextOnGameThread(const std::wstring& str, const ResolvedSymbols& sym, uint8_t out_ftext[24]);
    std::string PlayerInfoToJson(const ExtractedPlayerInfo& info) const;
    ue4::UObjectBase* FindPlayerControllerByTarget(const std::string& target, const ResolvedSymbols& sym);

    std::string DetectServerModeOnGameThread(int32_t* out_player_count, int32_t* out_max_players = nullptr);
    std::string BuildPlayersJsonOnGameThread();
    std::map<std::string, bool> BuildSymbolStatusMap() const;

    void OnClientConnected();
    void OnMessageReceived(const std::string& json);
    bool HandlePlayerRpc(const std::string& method, const std::string& id_json, const std::string& json);
    bool HandleWorldRpc(const std::string& method, const std::string& id_json, const std::string& json);
    void RotateLogFileIfNeededLocked();
    void HeartbeatLoop();
    void ConsoleInputLoop();
    std::string BuildHelloJson() const;
    void SendHello();
    void SendJsonRpcResponse(const std::string& id_json, const std::string& result_json);
    void SendJsonRpcError(const std::string& id_json, int code, const std::string& message);

    BridgeConfig config_;
    ReflectionManager reflection_;
    HookManager hooks_;
    GameThreadQueue queue_;
    WsServer ws_server_;
    DaemonSupervisor daemon_supervisor_;

    std::wstring helios_dir_;
    std::wstring log_path_;
    FILE* log_file_{nullptr};
    uint64_t log_bytes_written_{0};
    std::mutex log_mutex_;
    mutable std::mutex symbols_mutex_;
    ResolvedSymbols symbols_{};
    std::atomic<bool> symbols_ready_{false};

    // Accessed exclusively on the UE4 game thread (OnProcessEvent & RunOnGameThreadSync).
    std::unordered_map<const ue4::UObjectBase*, CachedPlayerMeta> player_meta_cache_;
    std::unordered_map<const ue4::UObjectBase*, std::pair<float, float>> base_speed_cache_;
    std::unordered_set<std::string> mapjump_players_;
    std::unordered_set<std::string> muted_players_;
    std::atomic<int32_t> max_players_{8};

    std::mutex outbox_mutex_;
    std::condition_variable outbox_cv_;
    std::deque<std::string> outbox_;
    std::thread outbox_thread_;

    std::atomic<bool> running_{false};
    std::atomic<double> tick_rate_{0.0};
    std::thread heartbeat_thread_;
    std::thread symbol_init_thread_;
    std::thread console_input_thread_;
    std::atomic<void*> console_in_handle_{nullptr};
    std::chrono::steady_clock::time_point started_at_;
};

}  // namespace helios
