#include "daemon_supervisor.hpp"

#include <windows.h>

#include <algorithm>
#include <chrono>
#include <cwchar>
#include <map>
#include <string>
#include <vector>

namespace helios {
namespace {

struct CaseInsensitiveLess {
    bool operator()(const std::wstring& a, const std::wstring& b) const {
        return _wcsicmp(a.c_str(), b.c_str()) < 0;
    }
};

// Builds a sorted, double-null-terminated Unicode environment block merging parent env + overrides.
std::vector<wchar_t> BuildMergedEnvironment(
    const std::vector<std::pair<std::wstring, std::wstring>>& overrides) {
    std::map<std::wstring, std::wstring, CaseInsensitiveLess> env_map;

    if (LPWCH raw = GetEnvironmentStringsW()) {
        for (const wchar_t* p = raw; *p != L'\0'; p += std::wcslen(p) + 1) {
            const std::wstring entry(p);
            const auto eq = entry.find(L'=');
            if (eq == std::wstring::npos || eq == 0) {
                continue;
            }
            env_map[entry.substr(0, eq)] = entry.substr(eq + 1);
        }
        FreeEnvironmentStringsW(raw);
    }

    for (const auto& [key, val] : overrides) {
        if (!key.empty()) {
            env_map[key] = val;
        }
    }

    std::vector<wchar_t> block;
    for (const auto& [key, val] : env_map) {
        block.insert(block.end(), key.begin(), key.end());
        block.push_back(L'=');
        block.insert(block.end(), val.begin(), val.end());
        block.push_back(L'\0');
    }
    block.push_back(L'\0');
    return block;
}

void RotateFileIfNeeded(const std::wstring& path, uint64_t max_bytes = 5 * 1024 * 1024, int max_files = 5) {
    WIN32_FILE_ATTRIBUTE_DATA fad{};
    if (!GetFileAttributesExW(path.c_str(), GetFileExInfoStandard, &fad)) {
        return;
    }
    const uint64_t size = (static_cast<uint64_t>(fad.nFileSizeHigh) << 32) | fad.nFileSizeLow;
    if (size < max_bytes) {
        return;
    }
    for (int i = max_files; i >= 1; --i) {
        const std::wstring src = (i == 1) ? path : (path + L"." + std::to_wstring(i - 1));
        const std::wstring dst = path + L"." + std::to_wstring(i);
        if (GetFileAttributesW(src.c_str()) == INVALID_FILE_ATTRIBUTES) {
            continue;
        }
        MoveFileExW(src.c_str(), dst.c_str(), MOVEFILE_REPLACE_EXISTING);
    }
}

HANDLE OpenInheritableLogFile(const std::wstring& path) {
    if (path.empty()) return INVALID_HANDLE_VALUE;
    RotateFileIfNeeded(path);
    SECURITY_ATTRIBUTES sa{};
    sa.nLength = sizeof(sa);
    sa.bInheritHandle = TRUE;
    HANDLE h = CreateFileW(path.c_str(),
                           FILE_APPEND_DATA,
                           FILE_SHARE_READ | FILE_SHARE_WRITE,
                           &sa,
                           OPEN_ALWAYS,
                           FILE_ATTRIBUTE_NORMAL,
                           nullptr);
    if (h != INVALID_HANDLE_VALUE) {
        SetFilePointer(h, 0, nullptr, FILE_END);
    }
    return h;
}

void EnsureParentDirExists(const std::wstring& file_path) {
    const auto slash = file_path.find_last_of(L"\\/");
    if (slash != std::wstring::npos) {
        CreateDirectoryW(file_path.substr(0, slash).c_str(), nullptr);
    }
}

}  // namespace

DaemonSupervisor::~DaemonSupervisor() {
    Stop();
}

void DaemonSupervisor::Log(const std::string& msg) const {
    if (logger_) {
        logger_(msg);
    }
}

bool DaemonSupervisor::Start(const DaemonLaunchConfig& config, LogFn logger) {
    if (running_.exchange(true)) {
        return true;
    }

    config_ = config;
    logger_ = std::move(logger);

    if (!config_.enabled || config_.executable_path.empty()) {
        running_.store(false);
        return false;
    }

    const DWORD attrs = GetFileAttributesW(config_.executable_path.c_str());
    if (attrs == INVALID_FILE_ATTRIBUTES || (attrs & FILE_ATTRIBUTE_DIRECTORY) != 0) {
        Log("DaemonSupervisor: executable not found; skipping auto-start.");
        running_.store(false);
        return false;
    }

    HANDLE stop_evt = CreateEventW(nullptr, TRUE, FALSE, nullptr);
    if (!stop_evt) {
        Log("DaemonSupervisor: failed to create stop event.");
        running_.store(false);
        return false;
    }
    stop_event_ = stop_evt;

    // Create Job Object so closing/killing the game server immediately kills the child daemon.
    HANDLE job = CreateJobObjectW(nullptr, nullptr);
    if (job) {
        JOBOBJECT_EXTENDED_LIMIT_INFORMATION info{};
        info.BasicLimitInformation.LimitFlags = JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE;
        if (!SetInformationJobObject(job, JobObjectExtendedLimitInformation, &info, sizeof(info))) {
            Log("DaemonSupervisor: WARNING - SetInformationJobObject failed (err=" +
                std::to_string(GetLastError()) + ").");
        }
        job_handle_ = job;
    } else {
        Log("DaemonSupervisor: WARNING - CreateJobObjectW failed (err=" +
            std::to_string(GetLastError()) + ").");
    }

    watchdog_thread_ = std::thread([this]() { WatchdogLoop(); });
    return true;
}

void DaemonSupervisor::Stop() {
    if (!running_.exchange(false)) {
        return;
    }

    if (stop_event_) {
        SetEvent(static_cast<HANDLE>(stop_event_));
    }

    if (watchdog_thread_.joinable()) {
        watchdog_thread_.join();
    }

    if (stop_event_) {
        CloseHandle(static_cast<HANDLE>(stop_event_));
        stop_event_ = nullptr;
    }

    if (job_handle_) {
        CloseHandle(static_cast<HANDLE>(job_handle_));
        job_handle_ = nullptr;
    }

    child_running_.store(false, std::memory_order_release);
}

void DaemonSupervisor::WatchdogLoop() {
    const int32_t restart_delay = (config_.restart_delay_ms >= 500) ? config_.restart_delay_ms : 500;
    const int32_t max_restarts = (config_.max_restarts >= 0) ? config_.max_restarts : 0;
    int32_t crash_count = 0;

    while (running_.load(std::memory_order_acquire)) {
        EnsureParentDirExists(config_.log_file_path);
        HANDLE log_handle = OpenInheritableLogFile(config_.log_file_path);
        HANDLE nul_in = CreateFileW(L"NUL", GENERIC_READ, FILE_SHARE_READ | FILE_SHARE_WRITE,
                                    nullptr, OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, nullptr);
        if (nul_in != INVALID_HANDLE_VALUE) {
            SetHandleInformation(nul_in, HANDLE_FLAG_INHERIT, HANDLE_FLAG_INHERIT);
        }

        auto env_block = BuildMergedEnvironment(config_.env_overrides);

        STARTUPINFOW si{};
        si.cb = sizeof(si);
        si.dwFlags = STARTF_USESTDHANDLES;
        si.hStdInput = (nul_in != INVALID_HANDLE_VALUE) ? nul_in : GetStdHandle(STD_INPUT_HANDLE);
        if (log_handle != INVALID_HANDLE_VALUE) {
            si.hStdOutput = log_handle;
            si.hStdError = log_handle;
        } else {
            si.hStdOutput = GetStdHandle(STD_OUTPUT_HANDLE);
            si.hStdError = GetStdHandle(STD_ERROR_HANDLE);
        }

        std::wstring cmdline = L"\"" + config_.executable_path + L"\"";
        PROCESS_INFORMATION pi{};
        const DWORD flags = CREATE_SUSPENDED | CREATE_NO_WINDOW | CREATE_UNICODE_ENVIRONMENT;
        const BOOL ok = CreateProcessW(
            config_.executable_path.c_str(),
            cmdline.data(),
            nullptr,
            nullptr,
            TRUE,
            flags,
            env_block.data(),
            config_.working_dir.empty() ? nullptr : config_.working_dir.c_str(),
            &si,
            &pi);

        // Close parent copies immediately so child log file is never locked by parent.
        if (log_handle != INVALID_HANDLE_VALUE) CloseHandle(log_handle);
        if (nul_in != INVALID_HANDLE_VALUE) CloseHandle(nul_in);

        if (!ok) {
            Log("DaemonSupervisor: ERROR - CreateProcessW failed (err=" +
                std::to_string(GetLastError()) + ").");
            break;
        }

        if (job_handle_) {
            if (!AssignProcessToJobObject(static_cast<HANDLE>(job_handle_), pi.hProcess)) {
                Log("DaemonSupervisor: WARNING - AssignProcessToJobObject failed (err=" +
                    std::to_string(GetLastError()) + "); host may use nested job restrictions.");
            } else {
                Log("DaemonSupervisor: child daemon assigned to Job Object (KILL_ON_JOB_CLOSE).");
            }
        }

        ResumeThread(pi.hThread);
        CloseHandle(pi.hThread);
        child_running_.store(true, std::memory_order_release);
        const auto launched_at = std::chrono::steady_clock::now();
        Log("DaemonSupervisor: started HeliosMod.Daemon (pid=" + std::to_string(pi.dwProcessId) + ").");

        HANDLE wait_handles[2] = {static_cast<HANDLE>(stop_event_), pi.hProcess};
        const DWORD wait_res = WaitForMultipleObjects(2, wait_handles, FALSE, INFINITE);
        child_running_.store(false, std::memory_order_release);

        if (wait_res == WAIT_OBJECT_0 || !running_.load(std::memory_order_acquire)) {
            Log("DaemonSupervisor: stopping child daemon...");
            TerminateProcess(pi.hProcess, 0);
            WaitForSingleObject(pi.hProcess, 3000);
            CloseHandle(pi.hProcess);
            return;
        }

        DWORD exit_code = 0;
        GetExitCodeProcess(pi.hProcess, &exit_code);
        CloseHandle(pi.hProcess);

        const auto uptime = std::chrono::duration_cast<std::chrono::seconds>(
                                std::chrono::steady_clock::now() - launched_at)
                                .count();
        if (uptime >= 60) {
            crash_count = 0;
        } else {
            ++crash_count;
        }

        Log("DaemonSupervisor: child daemon exited (code=" + std::to_string(exit_code) +
            ", uptime=" + std::to_string(uptime) + "s, crashCount=" + std::to_string(crash_count) + ").");

        if (crash_count > max_restarts) {
            Log("DaemonSupervisor: exceeded max restarts (" + std::to_string(max_restarts) + "); giving up.");
            return;
        }

        const DWORD sleep_res = WaitForSingleObject(static_cast<HANDLE>(stop_event_), static_cast<DWORD>(restart_delay));
        if (sleep_res == WAIT_OBJECT_0 || !running_.load(std::memory_order_acquire)) {
            return;
        }
    }
}

}  // namespace helios
