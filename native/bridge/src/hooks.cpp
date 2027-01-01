#include "hooks.hpp"

#include <MinHook.h>

namespace helios {
namespace {

using FnGameEngineTick = void(__fastcall*)(void* engine, float delta_seconds, bool idle_mode);
using FnProcessEvent = void(__fastcall*)(ue4::UObjectBase* obj, ue4::UFunction* fn, void* params);

HookManager* g_instance = nullptr;
FnGameEngineTick g_orig_tick = nullptr;
FnProcessEvent g_orig_process_event = nullptr;
void* g_target_tick = nullptr;
void* g_target_process_event = nullptr;

}  // namespace

void __fastcall HookManager::DetourGameEngineTick(void* engine, float delta_seconds, bool idle_mode) {
    if (g_orig_tick) {
        g_orig_tick(engine, delta_seconds, idle_mode);
    }
    if (g_instance && g_instance->on_tick_) {
        g_instance->on_tick_(delta_seconds);
    }
}

void __fastcall HookManager::DetourProcessEvent(ue4::UObjectBase* obj, ue4::UFunction* fn, void* params) {
    if (g_instance && fn) {
        const std::size_t count = g_instance->watched_count_.load(std::memory_order_acquire);
        if (count > 0) {
            for (std::size_t i = 0; i < count; ++i) {
                if (g_instance->watched_[i].load(std::memory_order_relaxed) == fn) {
                    if (g_instance->on_process_event_ && g_instance->on_process_event_(obj, fn, params)) {
                        return;  // Suppress original UFunction call.
                    }
                    break;
                }
            }
        }
    }

    if (g_orig_process_event) {
        g_orig_process_event(obj, fn, params);
    }
}

void HookManager::SetInterceptRules(std::vector<InterceptRule> rules) {
    std::lock_guard<std::mutex> lock(rules_mutex_);
    rules_ = std::move(rules);
}

std::vector<InterceptRule> HookManager::GetInterceptRules() const {
    std::lock_guard<std::mutex> lock(rules_mutex_);
    return rules_;
}

bool HookManager::ShouldSuppressEvent(const std::string& event_type,
                                      const std::string& text,
                                      std::string* matched_rule_id,
                                      std::string* matched_prefix) const {
    std::lock_guard<std::mutex> lock(rules_mutex_);
    for (const auto& rule : rules_) {
        if (rule.event_type != event_type) {
            continue;
        }
        if (!rule.match_prefix.empty() && text.rfind(rule.match_prefix, 0) == 0) {
            if (matched_rule_id) {
                *matched_rule_id = rule.id;
            }
            if (matched_prefix) {
                *matched_prefix = rule.match_prefix;
            }
            return rule.suppress_original;
        }
    }
    return false;
}

void HookManager::WatchFunction(void* ufunction_ptr) {
    if (!ufunction_ptr) return;
    std::lock_guard<std::mutex> lock(watch_mutex_);
    const std::size_t count = watched_count_.load(std::memory_order_relaxed);
    for (std::size_t i = 0; i < count; ++i) {
        if (watched_[i].load(std::memory_order_relaxed) == ufunction_ptr) {
            return;
        }
    }
    if (count < kMaxWatchedFunctions) {
        watched_[count].store(ufunction_ptr, std::memory_order_relaxed);
        watched_count_.store(count + 1, std::memory_order_release);
    }
}

void HookManager::UnwatchFunction(void* ufunction_ptr) {
    if (!ufunction_ptr) return;
    std::lock_guard<std::mutex> lock(watch_mutex_);
    const std::size_t count = watched_count_.load(std::memory_order_relaxed);
    for (std::size_t i = 0; i < count; ++i) {
        if (watched_[i].load(std::memory_order_relaxed) == ufunction_ptr) {
            void* last = watched_[count - 1].load(std::memory_order_relaxed);
            watched_[i].store(last, std::memory_order_relaxed);
            watched_[count - 1].store(nullptr, std::memory_order_relaxed);
            watched_count_.store(count - 1, std::memory_order_release);
            return;
        }
    }
}

bool HookManager::IsWatchedFunction(void* ufunction_ptr) const {
    const std::size_t count = watched_count_.load(std::memory_order_acquire);
    for (std::size_t i = 0; i < count; ++i) {
        if (watched_[i].load(std::memory_order_relaxed) == ufunction_ptr) {
            return true;
        }
    }
    return false;
}

bool HookManager::AttachIfReady(const ResolvedEnginePointers& ptrs,
                                TickCallback on_tick,
                                ProcessEventCallback on_process_event) {
    if (attached_.load(std::memory_order_acquire)) {
        return true;
    }
    if (!ptrs.AllResolved()) {
        attached_.store(false, std::memory_order_release);
        return false;
    }

    on_tick_ = std::move(on_tick);
    on_process_event_ = std::move(on_process_event);
    g_instance = this;
    g_target_tick = ptrs.uworld_tick;
    g_target_process_event = ptrs.process_event;

    if (MH_Initialize() != MH_OK) {
        return false;
    }

    if (MH_CreateHook(g_target_tick, reinterpret_cast<void*>(&DetourGameEngineTick),
                      reinterpret_cast<void**>(&g_orig_tick)) != MH_OK) {
        MH_Uninitialize();
        return false;
    }

    if (MH_CreateHook(g_target_process_event, reinterpret_cast<void*>(&DetourProcessEvent),
                      reinterpret_cast<void**>(&g_orig_process_event)) != MH_OK) {
        MH_Uninitialize();
        return false;
    }

    if (MH_EnableHook(g_target_tick) != MH_OK || MH_EnableHook(g_target_process_event) != MH_OK) {
        MH_DisableHook(MH_ALL_HOOKS);
        MH_Uninitialize();
        return false;
    }

    attached_.store(true, std::memory_order_release);
    return true;
}

void HookManager::Detach() {
    if (!attached_.exchange(false, std::memory_order_acq_rel)) {
        return;
    }
    MH_DisableHook(MH_ALL_HOOKS);
    MH_Uninitialize();
    g_orig_tick = nullptr;
    g_orig_process_event = nullptr;
    g_target_tick = nullptr;
    g_target_process_event = nullptr;
    g_instance = nullptr;
    watched_count_.store(0, std::memory_order_release);
}

void HookManager::CallOriginalProcessEvent(ue4::UObjectBase* obj, ue4::UFunction* fn, void* params) const {
    if (g_orig_process_event && obj && fn) {
        g_orig_process_event(obj, fn, params);
    }
}

}  // namespace helios
