#pragma once

#include <atomic>
#include <array>
#include <cstddef>
#include <functional>
#include <mutex>
#include <string>
#include <vector>

#include "reflection.hpp"

namespace helios {

struct InterceptRule {
    std::string id;
    std::string event_type;
    std::string match_prefix;
    bool suppress_original{true};
};

// Manages lock-free UFunction* filtering, declarative intercept rules, and MinHook detours.
class HookManager {
public:
    using TickCallback = std::function<void(float delta_seconds)>;
    // Returns true to suppress the original UObject::ProcessEvent call.
    using ProcessEventCallback = std::function<bool(ue4::UObjectBase* obj, ue4::UFunction* fn, void* params)>;

    static constexpr std::size_t kMaxWatchedFunctions = 32;

    void SetInterceptRules(std::vector<InterceptRule> rules);
    std::vector<InterceptRule> GetInterceptRules() const;

    bool ShouldSuppressEvent(const std::string& event_type,
                             const std::string& text,
                             std::string* matched_rule_id = nullptr,
                             std::string* matched_prefix = nullptr) const;

    void WatchFunction(void* ufunction_ptr);
    void UnwatchFunction(void* ufunction_ptr);
    bool IsWatchedFunction(void* ufunction_ptr) const;

    bool AttachIfReady(const ResolvedEnginePointers& ptrs,
                       TickCallback on_tick,
                       ProcessEventCallback on_process_event);
    void Detach();
    bool IsAttached() const { return attached_.load(std::memory_order_acquire); }

    // Calls the real unhooked UObject::ProcessEvent trampoline directly (no recursion).
    void CallOriginalProcessEvent(ue4::UObjectBase* obj, ue4::UFunction* fn, void* params) const;

private:
    static void __fastcall DetourGameEngineTick(void* engine, float delta_seconds, bool idle_mode);
    static void __fastcall DetourProcessEvent(ue4::UObjectBase* obj, ue4::UFunction* fn, void* params);

    mutable std::mutex rules_mutex_;
    std::vector<InterceptRule> rules_;

    std::array<std::atomic<void*>, kMaxWatchedFunctions> watched_{};
    std::atomic<std::size_t> watched_count_{0};
    std::mutex watch_mutex_;

    std::atomic<bool> attached_{false};
    TickCallback on_tick_;
    ProcessEventCallback on_process_event_;
};

}  // namespace helios
