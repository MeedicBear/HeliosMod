#include <windows.h>

#include <cstdint>
#include <cstdio>
#include <string>
#include <vector>

namespace {

HMODULE g_real_dwmapi = nullptr;
INIT_ONCE g_init_once = INIT_ONCE_STATIC_INIT;

HRESULT WINAPI FallbackNotImpl() {
    return E_NOTIMPL;
}

#define ORDINAL_LIST(X) \
    X(100) X(101) X(102) X(103) X(104) X(105) X(106) X(107) X(108) X(109) \
    X(110) X(111) X(112) X(113) X(114) X(115) X(116) X(117) X(118) X(119) \
    X(120) X(121) X(122) X(123) X(124) X(125) X(126) X(127) X(128) X(129) \
    X(130) X(131) X(132) X(133) X(134) X(135) X(136) X(137) X(138) X(139) \
    X(140) X(141) X(142) X(143) X(144) X(145) X(146) X(147) X(148) X(149) \
    X(150) X(151) X(152) X(153) X(154) X(155) X(156) X(157) X(158) X(159) \
    X(160) X(161) X(162) X(163) X(164) X(165) X(166) X(167) X(168) X(169) \
    X(170) X(171) X(172) X(173) X(174) X(175) X(176) X(177) X(178) X(179) \
    X(180) X(181) X(182) X(183) X(184) X(185) X(186) X(187) X(188) X(189) \
    X(190) X(191) X(192) X(193) X(194) X(195) X(196) X(197) X(198) X(199) \
    X(200) X(201) X(202) X(203) X(204) X(205) X(206) X(207) X(208) X(209) \
    X(210) X(211) X(212) X(213) X(214) X(215) X(216) X(217)

}  // namespace

// Full 118-ordinal Win64 RIP-relative jump trampolines matching System32\dwmapi.dll (base 100..217).
// Preserves all integer, XMM, and stack arguments with zero signature assumptions.
#define DEFINE_PROXY(ORD) \
    extern "C" FARPROC g_proc_##ORD = reinterpret_cast<FARPROC>(FallbackNotImpl); \
    extern "C" __attribute__((naked)) void ProxyOrd_##ORD() { \
        __asm__ volatile("jmp *g_proc_" #ORD "(%rip)"); \
    }

ORDINAL_LIST(DEFINE_PROXY)

#undef DEFINE_PROXY

namespace {

struct OrdinalSlot {
    uint16_t ordinal;
    FARPROC* slot;
};

#define TABLE_ENTRY(ORD) {ORD, &g_proc_##ORD},

OrdinalSlot g_slots[] = {
    ORDINAL_LIST(TABLE_ENTRY)
};

#undef TABLE_ENTRY

BOOL CALLBACK InitRealDwmapiCallback(PINIT_ONCE, PVOID, PVOID*) {
    wchar_t sys_dir[MAX_PATH]{};
    const UINT len = GetSystemDirectoryW(sys_dir, MAX_PATH);
    if (len == 0 || len >= MAX_PATH) {
        return FALSE;
    }

    const std::wstring real_path = std::wstring(sys_dir, len) + L"\\dwmapi.dll";
    g_real_dwmapi = LoadLibraryW(real_path.c_str());
    if (!g_real_dwmapi) {
        return FALSE;
    }

    for (const auto& entry : g_slots) {
        if (FARPROC fn = GetProcAddress(g_real_dwmapi, MAKEINTRESOURCEA(entry.ordinal))) {
            *entry.slot = fn;
        }
    }
    return TRUE;
}

void EnsureRealDwmapi() {
    InitOnceExecuteOnce(&g_init_once, InitRealDwmapiCallback, nullptr, nullptr);
}

std::wstring GetModuleDirectory(HMODULE mod) {
    wchar_t path[MAX_PATH]{};
    const DWORD len = GetModuleFileNameW(mod, path, MAX_PATH);
    if (len == 0 || len >= MAX_PATH) {
        return {};
    }
    const std::wstring full(path, len);
    const auto slash = full.find_last_of(L"\\/");
    return (slash == std::wstring::npos) ? std::wstring{} : full.substr(0, slash);
}

bool PathExistsW(const std::wstring& path) {
    return GetFileAttributesW(path.c_str()) != INVALID_FILE_ATTRIBUTES;
}

bool IsDirW(const std::wstring& path) {
    const DWORD attrs = GetFileAttributesW(path.c_str());
    return attrs != INVALID_FILE_ATTRIBUTES && (attrs & FILE_ATTRIBUTE_DIRECTORY) != 0;
}

bool IsFileW(const std::wstring& path) {
    const DWORD attrs = GetFileAttributesW(path.c_str());
    return attrs != INVALID_FILE_ATTRIBUTES && (attrs & FILE_ATTRIBUTE_DIRECTORY) == 0;
}

void EnsureDirTreeW(const std::wstring& dir) {
    if (dir.empty() || IsDirW(dir)) return;
    const auto slash = dir.find_last_of(L"\\/");
    if (slash != std::wstring::npos && slash > 2) {
        EnsureDirTreeW(dir.substr(0, slash));
    }
    CreateDirectoryW(dir.c_str(), nullptr);
}

void EnsureParentDirW(const std::wstring& path) {
    const auto slash = path.find_last_of(L"\\/");
    if (slash != std::wstring::npos && slash > 2) {
        EnsureDirTreeW(path.substr(0, slash));
    }
}

void DeleteTreeW(const std::wstring& path) {
    const DWORD attrs = GetFileAttributesW(path.c_str());
    if (attrs == INVALID_FILE_ATTRIBUTES) return;
    if ((attrs & FILE_ATTRIBUTE_DIRECTORY) == 0) {
        SetFileAttributesW(path.c_str(), FILE_ATTRIBUTE_NORMAL);
        DeleteFileW(path.c_str());
        return;
    }

    WIN32_FIND_DATAW fd{};
    HANDLE h = FindFirstFileW((path + L"\\*").c_str(), &fd);
    if (h != INVALID_HANDLE_VALUE) {
        do {
            if (wcscmp(fd.cFileName, L".") == 0 || wcscmp(fd.cFileName, L"..") == 0) continue;
            DeleteTreeW(path + L"\\" + fd.cFileName);
        } while (FindNextFileW(h, &fd));
        FindClose(h);
    }
    RemoveDirectoryW(path.c_str());
}

bool CopyTreeW(const std::wstring& src, const std::wstring& dst) {
    if (!IsDirW(src)) {
        EnsureParentDirW(dst);
        return CopyFileW(src.c_str(), dst.c_str(), FALSE) != 0;
    }
    EnsureDirTreeW(dst);
    WIN32_FIND_DATAW fd{};
    HANDLE h = FindFirstFileW((src + L"\\*").c_str(), &fd);
    if (h == INVALID_HANDLE_VALUE) return true;
    bool ok = true;
    do {
        if (wcscmp(fd.cFileName, L".") == 0 || wcscmp(fd.cFileName, L"..") == 0) continue;
        if (!CopyTreeW(src + L"\\" + fd.cFileName, dst + L"\\" + fd.cFileName)) {
            ok = false;
        }
    } while (FindNextFileW(h, &fd));
    FindClose(h);
    return ok;
}

bool SafeMovePathW(const std::wstring& src, const std::wstring& dst) {
    if (!PathExistsW(src)) return true;
    EnsureParentDirW(dst);
    if (PathExistsW(dst)) {
        DeleteTreeW(dst);
    }
    if (MoveFileExW(src.c_str(), dst.c_str(), MOVEFILE_REPLACE_EXISTING | MOVEFILE_WRITE_THROUGH)) {
        return true;
    }
    // Fallback for cross-volume or transient AV directory lock.
    if (CopyTreeW(src, dst)) {
        DeleteTreeW(src);
        return true;
    }
    return false;
}

void AppendUpdaterLog(const std::wstring& log_path, const char* msg) {
    EnsureParentDirW(log_path);
    FILE* f = _wfopen(log_path.c_str(), L"ab");
    if (!f) return;
    SYSTEMTIME st{};
    GetSystemTime(&st);
    std::fprintf(f, "[%04u-%02u-%02uT%02u:%02u:%02uZ] %s\r\n",
                 st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond, msg);
    std::fclose(f);
}

void WriteFlagFileW(const std::wstring& path, const char* text) {
    EnsureParentDirW(path);
    FILE* f = _wfopen(path.c_str(), L"wb");
    if (!f) return;
    std::fputs(text, f);
    std::fclose(f);
}

// Pre-load atomic swap & crash rollback executed BEFORE helios_bridge.dll is loaded
// so no DLL, daemon binary, or plugin assembly is locked by the OS.
// Never touches configs/, permissions.json, appsettings.json, bridge.json, backups/, logs/, or dwmapi.dll.
void ProcessPendingUpdateOrRollback(const std::wstring& bin_dir) {
    const std::wstring helios_dir = bin_dir + L"\\helios";
    const std::wstring updates_dir = helios_dir + L"\\updates";
    const std::wstring pending_dir = updates_dir + L"\\pending";
    const std::wstring rollback_dir = updates_dir + L"\\rollback";
    const std::wstring failed_dir = updates_dir + L"\\failed";
    const std::wstring boot_flag = updates_dir + L"\\boot_pending.flag";
    const std::wstring force_rb_flag = updates_dir + L"\\force_rollback.flag";
    const std::wstring ready_flag = pending_dir + L"\\ready.flag";
    const std::wstring log_path = helios_dir + L"\\logs\\helios_updater.log";

    struct UpdateTarget {
        const wchar_t* rel_staged;
        std::wstring active_path;
    };

    const UpdateTarget targets[] = {
        {L"helios_bridge.dll", bin_dir + L"\\helios_bridge.dll"},
        {L"helios\\signatures.json", helios_dir + L"\\signatures.json"},
        {L"helios\\daemon", helios_dir + L"\\daemon"},
    };

    auto list_subdirs = [](const std::wstring& parent) -> std::vector<std::wstring> {
        std::vector<std::wstring> out;
        WIN32_FIND_DATAW fd{};
        HANDLE h = FindFirstFileW((parent + L"\\*").c_str(), &fd);
        if (h == INVALID_HANDLE_VALUE) return out;
        do {
            if ((fd.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) == 0) continue;
            if (wcscmp(fd.cFileName, L".") == 0 || wcscmp(fd.cFileName, L"..") == 0) continue;
            out.emplace_back(fd.cFileName);
        } while (FindNextFileW(h, &fd));
        FindClose(h);
        return out;
    };

    const std::wstring pending_plugins = pending_dir + L"\\helios\\plugins";
    const std::wstring rollback_plugins = rollback_dir + L"\\helios\\plugins";
    const std::wstring active_plugins = helios_dir + L"\\plugins";

    // Case 1: Automatic crash rollback (boot_pending.flag survived a crash) or manual /update rollback.
    if ((IsFileW(boot_flag) || IsFileW(force_rb_flag)) && IsDirW(rollback_dir)) {
        const bool forced = IsFileW(force_rb_flag);
        AppendUpdaterLog(log_path, forced ? "Manual rollback requested; restoring rollback snapshot..."
                                          : "Previous update failed to reach LIVE; auto-rolling back...");
        DeleteTreeW(failed_dir);
        for (const auto& t : targets) {
            const std::wstring rb_item = rollback_dir + L"\\" + t.rel_staged;
            if (!PathExistsW(rb_item)) continue;
            if (PathExistsW(t.active_path)) {
                SafeMovePathW(t.active_path, failed_dir + L"\\" + t.rel_staged);
            }
            SafeMovePathW(rb_item, t.active_path);
        }
        // Restore ONLY plugin subfolders that were replaced during the update (preserves third-party plugins).
        if (IsDirW(rollback_plugins)) {
            for (const auto& name : list_subdirs(rollback_plugins)) {
                const std::wstring rb_p = rollback_plugins + L"\\" + name;
                const std::wstring act_p = active_plugins + L"\\" + name;
                if (PathExistsW(act_p)) {
                    SafeMovePathW(act_p, failed_dir + L"\\helios\\plugins\\" + name);
                }
                SafeMovePathW(rb_p, act_p);
            }
        }
        DeleteFileW(boot_flag.c_str());
        DeleteFileW(force_rb_flag.c_str());
        DeleteFileW(ready_flag.c_str());
        AppendUpdaterLog(log_path, "Rollback complete.");
        return;
    }

    // Case 2: Apply staged update when ready.flag is present.
    if (!IsFileW(ready_flag)) {
        return;
    }

    AppendUpdaterLog(log_path, "Staged update detected (ready.flag); applying pre-load swap...");
    DeleteTreeW(rollback_dir);
    EnsureDirTreeW(rollback_dir);

    std::vector<std::pair<std::wstring, std::wstring>> applied_pairs;  // (rollback_path, active_path)
    bool ok = true;
    for (const auto& t : targets) {
        const std::wstring staged = pending_dir + L"\\" + t.rel_staged;
        if (!PathExistsW(staged)) continue;
        const std::wstring rb_path = rollback_dir + L"\\" + t.rel_staged;

        if (PathExistsW(t.active_path)) {
            if (!SafeMovePathW(t.active_path, rb_path)) {
                AppendUpdaterLog(log_path, "ERROR: Failed to back up active item into rollback/; aborting swap.");
                ok = false;
                break;
            }
        }
        if (!SafeMovePathW(staged, t.active_path)) {
            AppendUpdaterLog(log_path, "ERROR: Failed to move staged item into place; reverting...");
            if (PathExistsW(rb_path)) SafeMovePathW(rb_path, t.active_path);
            ok = false;
            break;
        }
        applied_pairs.emplace_back(rb_path, t.active_path);
    }

    // Swap ONLY plugin subfolders present in pending/helios/plugins/ so custom third-party plugins stay intact.
    if (ok && IsDirW(pending_plugins)) {
        for (const auto& name : list_subdirs(pending_plugins)) {
            const std::wstring staged_p = pending_plugins + L"\\" + name;
            const std::wstring act_p = active_plugins + L"\\" + name;
            const std::wstring rb_p = rollback_plugins + L"\\" + name;

            if (PathExistsW(act_p)) {
                if (!SafeMovePathW(act_p, rb_p)) {
                    AppendUpdaterLog(log_path, "ERROR: Failed to back up plugin subfolder into rollback/; aborting swap.");
                    ok = false;
                    break;
                }
            }
            if (!SafeMovePathW(staged_p, act_p)) {
                AppendUpdaterLog(log_path, "ERROR: Failed to swap plugin subfolder; reverting...");
                if (PathExistsW(rb_p)) SafeMovePathW(rb_p, act_p);
                ok = false;
                break;
            }
            applied_pairs.emplace_back(rb_p, act_p);
        }
    }

    if (!ok) {
        for (auto it = applied_pairs.rbegin(); it != applied_pairs.rend(); ++it) {
            if (PathExistsW(it->first)) {
                SafeMovePathW(it->first, it->second);
            }
        }
        DeleteFileW(ready_flag.c_str());
        AppendUpdaterLog(log_path, "Swap aborted and reverted to previous files.");
        return;
    }

    WriteFlagFileW(boot_flag, "pending\n");
    DeleteTreeW(pending_dir);
    // Clear cached PDB RVAs so updated signatures.json gets re-evaluated cleanly.
    DeleteFileW((helios_dir + L"\\signatures.cache.json").c_str());
    AppendUpdaterLog(log_path, "Staged update applied; boot_pending.flag armed.");
}

// Load helios_bridge.dll outside DllMain loader lock so initialization is safe on Windows and Wine.
DWORD WINAPI BootstrapThreadProc(LPVOID param) {
    auto* self_mod = static_cast<HMODULE>(param);
    EnsureRealDwmapi();

    const std::wstring dir = GetModuleDirectory(self_mod);
    if (!dir.empty()) {
        ProcessPendingUpdateOrRollback(dir);
        const std::wstring bridge_path = dir + L"\\helios_bridge.dll";
        LoadLibraryW(bridge_path.c_str());
    }
    return 0;
}

}  // namespace

BOOL APIENTRY DllMain(HMODULE hModule, DWORD ul_reason_for_call, LPVOID) {
    if (ul_reason_for_call == DLL_PROCESS_ATTACH) {
        DisableThreadLibraryCalls(hModule);
        // Resolve System32\dwmapi.dll exports before d3d9.dll calls ordinal 137 during process init.
        EnsureRealDwmapi();

        HANDLE thread = CreateThread(nullptr, 0, BootstrapThreadProc, hModule, 0, nullptr);
        if (thread) {
            CloseHandle(thread);
        }
    }
    return TRUE;
}
