cmake_minimum_required(VERSION 3.21)
project(HeliosModBridge LANGUAGES C CXX)

set(CMAKE_C_STANDARD 11)
set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

if(NOT WIN32)
    message(FATAL_ERROR "HeliosMod native bridge targets Win64 only (Windows or Linux/Wine).")
endif()

add_library(dwmapi SHARED
    proxy/dwmapi_proxy.cpp
    proxy/dwmapi.def
)
target_compile_definitions(dwmapi PRIVATE WIN32_LEAN_AND_MEAN NOMINMAX UNICODE _UNICODE)

add_library(helios_bridge SHARED
    bridge/src/dllmain.cpp
    bridge/src/reflection.cpp
    bridge/src/hooks.cpp
    bridge/src/ws_server.cpp
    bridge/src/daemon_supervisor.cpp
    bridge/src/bridge_utils.cpp
    bridge/src/bridge_hooks.cpp
    bridge/src/bridge_ue_helpers.cpp
    bridge/src/bridge_rpc_players.cpp
    bridge/src/bridge_rpc_world.cpp
    bridge/src/bridge_runtime.cpp
    third_party/minhook/src/buffer.c
    third_party/minhook/src/hook.c
    third_party/minhook/src/trampoline.c
    third_party/minhook/src/hde/hde64.c
)
target_include_directories(helios_bridge PRIVATE
    bridge/include
    third_party/minhook/include
)
target_compile_definitions(helios_bridge PRIVATE WIN32_LEAN_AND_MEAN NOMINMAX UNICODE _UNICODE)
target_link_libraries(helios_bridge PRIVATE ws2_32 bcrypt)
