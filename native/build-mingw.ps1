#Requires -Version 5.1
$ErrorActionPreference = 'Stop'

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$OutDir = Join-Path $ScriptDir 'out'
$ObjDir = Join-Path $ScriptDir 'build\obj'
New-Item -ItemType Directory -Force -Path $OutDir, $ObjDir | Out-Null

$Clang = Get-Command clang -ErrorAction SilentlyContinue
$ClangPP = Get-Command clang++ -ErrorAction SilentlyContinue
if (-not $Clang -or -not $ClangPP) {
    throw "clang/clang++ not found on PATH. Install LLVM-MinGW or build with CMake/MSVC."
}

Write-Host "Building dwmapi.dll (118-ordinal proxy)..." -ForegroundColor Cyan
& $ClangPP.Source -std=c++20 -O2 -Wall -Wextra -Wno-invalid-offsetof -shared `
    -DWIN32_LEAN_AND_MEAN -DNOMINMAX -DUNICODE -D_UNICODE `
    (Join-Path $ScriptDir 'proxy\dwmapi_proxy.cpp') `
    (Join-Path $ScriptDir 'proxy\dwmapi.def') `
    -o (Join-Path $OutDir 'dwmapi.dll') `
    '-Wl,--enable-stdcall-fixup' -static-libgcc -static-libstdc++
if ($LASTEXITCODE -ne 0) { throw "Failed to build dwmapi.dll" }

Write-Host "Building MinHook objects..." -ForegroundColor Cyan
$MhDir = Join-Path $ScriptDir 'third_party\minhook'
$MhSources = @('src\buffer.c', 'src\hook.c', 'src\trampoline.c', 'src\hde\hde64.c')
$MhObjs = @()
foreach ($rel in $MhSources) {
    $srcPath = Join-Path $MhDir $rel
    $objName = ([System.IO.Path]::GetFileNameWithoutExtension($rel)) + '.o'
    $objPath = Join-Path $ObjDir $objName
    & $Clang.Source -O2 -c -DWIN32_LEAN_AND_MEAN -I (Join-Path $MhDir 'include') $srcPath -o $objPath
    if ($LASTEXITCODE -ne 0) { throw "Failed to compile $rel" }
    $MhObjs += $objPath
}

Write-Host "Building helios_bridge.dll..." -ForegroundColor Cyan
& $ClangPP.Source -std=c++20 -O2 -Wall -Wextra -Wno-invalid-offsetof -shared `
    -DWIN32_LEAN_AND_MEAN -DNOMINMAX -DUNICODE -D_UNICODE `
    -I (Join-Path $ScriptDir 'bridge\include') `
    -I (Join-Path $MhDir 'include') `
    (Join-Path $ScriptDir 'bridge\src\dllmain.cpp') `
    (Join-Path $ScriptDir 'bridge\src\reflection.cpp') `
    (Join-Path $ScriptDir 'bridge\src\hooks.cpp') `
    (Join-Path $ScriptDir 'bridge\src\ws_server.cpp') `
    (Join-Path $ScriptDir 'bridge\src\daemon_supervisor.cpp') `
    (Join-Path $ScriptDir 'bridge\src\bridge_utils.cpp') `
    (Join-Path $ScriptDir 'bridge\src\bridge_hooks.cpp') `
    (Join-Path $ScriptDir 'bridge\src\bridge_ue_helpers.cpp') `
    (Join-Path $ScriptDir 'bridge\src\bridge_rpc_players.cpp') `
    (Join-Path $ScriptDir 'bridge\src\bridge_rpc_world.cpp') `
    (Join-Path $ScriptDir 'bridge\src\bridge_runtime.cpp') `
    @MhObjs `
    -o (Join-Path $OutDir 'helios_bridge.dll') `
    -lws2_32 -lbcrypt -static-libgcc -static-libstdc++
if ($LASTEXITCODE -ne 0) { throw "Failed to build helios_bridge.dll" }

Write-Host "Done! Artifacts written to $OutDir" -ForegroundColor Green
Get-ChildItem $OutDir | Select-Object Name, Length
