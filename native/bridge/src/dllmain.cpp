#include <windows.h>

#include "bridge_runtime.hpp"

namespace {

DWORD WINAPI BridgeStartThread(LPVOID param) {
    helios::BridgeRuntime::Instance().Start(param);
    return 0;
}

}  // namespace

BOOL APIENTRY DllMain(HMODULE hModule, DWORD ul_reason_for_call, LPVOID lpReserved) {
    if (ul_reason_for_call == DLL_PROCESS_ATTACH) {
        DisableThreadLibraryCalls(hModule);
        HANDLE thread = CreateThread(nullptr, 0, BridgeStartThread, hModule, 0, nullptr);
        if (thread) {
            CloseHandle(thread);
        }
    } else if (ul_reason_for_call == DLL_PROCESS_DETACH) {
        if (lpReserved == nullptr) {
            // Dynamic FreeLibrary unload: safe to join worker threads.
            helios::BridgeRuntime::Instance().Stop();
        } else {
            // Process termination: avoid std::thread::join() under loader lock.
            helios::BridgeRuntime::Instance().OnProcessExit();
        }
    }
    return TRUE;
}
