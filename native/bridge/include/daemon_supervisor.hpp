#pragma once

#include <atomic>
#include <cstdint>
#include <functional>
#include <string>
#include <thread>
#include <utility>
#include <vector>

namespace helios {

struct DaemonLaunchConfig {
    bool enabled{false};
    std::wstring executable_path;
    std::wstring working_dir;
    std::wstring log_file_path;
    std::vector<std::pair<std::wstring, std::wstring>> env_overrides;
    int32_t restart_delay_ms{3000};
    int32_t max_restarts{10};
};

/// Spawns and supervises HeliosMod.Daemon.exe inside a Windows Job Object configured with
/// JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE so stopping or killing IcarusServer automatically
/// terminates the daemon with zero orphan processes.
class DaemonSupervisor {
public:
    using LogFn = std::function<void(const std::string&)>;

    DaemonSupervisor() = default;
    ~DaemonSupervisor();

    DaemonSupervisor(const DaemonSupervisor&) = delete;
    DaemonSupervisor& operator=(const DaemonSupervisor&) = delete;

    bool Start(const DaemonLaunchConfig& config, LogFn logger);
    void Stop();
    bool IsRunning() const { return child_running_.load(std::memory_order_acquire); }

private:
    void WatchdogLoop();
    void Log(const std::string& msg) const;

    DaemonLaunchConfig config_{};
    LogFn logger_;

    void* job_handle_{nullptr};
    void* stop_event_{nullptr};
    std::atomic<bool> running_{false};
    std::atomic<bool> child_running_{false};
    std::thread watchdog_thread_;
};

}  // namespace helios
