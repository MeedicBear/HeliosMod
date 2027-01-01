#Requires -Version 5.1
param(
    [string]$Version = '1.0.0',
    [string]$BaseUrl = '',
    [string]$SigningKeyPemPath = '',
    [switch]$SkipNativeBuild,
    [switch]$SkipManagedZip,
    [switch]$SkipPterodactylZip,
    [switch]$SkipNugetPack
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$PkgName = "HeliosMod-v$Version-win64"
$ManagedPkgName = "HeliosMod-v$Version-managed-win64"
$PteroPkgName = "HeliosMod-v$Version-pterodactyl"
$DistRoot = Join-Path $RepoRoot 'dist'
$StageDir = Join-Path $DistRoot $PkgName
$ZipPath = Join-Path $DistRoot "$PkgName.zip"
$ManagedStageDir = Join-Path $DistRoot $ManagedPkgName
$ManagedZipPath = Join-Path $DistRoot "$ManagedPkgName.zip"
$PteroStageDir = Join-Path $DistRoot $PteroPkgName
$PteroZipPath = Join-Path $DistRoot "$PteroPkgName.zip"

if (-not $SkipNativeBuild) {
    Write-Host '==> Building native Win64 bridge DLLs...' -ForegroundColor Cyan
    & (Join-Path $RepoRoot 'native\build-mingw.ps1')
    if ($LASTEXITCODE -ne 0) { throw 'Native bridge build failed.' }
}

Write-Host '==> Building and testing .NET 9 solution...' -ForegroundColor Cyan
dotnet build (Join-Path $RepoRoot 'HeliosMod.sln') -c Release
if ($LASTEXITCODE -ne 0) { throw '.NET build failed.' }
dotnet test (Join-Path $RepoRoot 'HeliosMod.sln') -c Release --no-build
if ($LASTEXITCODE -ne 0) { throw '.NET tests failed.' }

$PluginProjects = @{
    'core-admin'     = 'plugins\HeliosMod.Plugin.CoreAdmin\HeliosMod.Plugin.CoreAdmin.csproj'
    'teleport-home'  = 'plugins\HeliosMod.Plugin.TeleportHome\HeliosMod.Plugin.TeleportHome.csproj'
    'starter-kits'   = 'plugins\HeliosMod.Plugin.StarterKits\HeliosMod.Plugin.StarterKits.csproj'
    'discord-bridge' = 'plugins\HeliosMod.Plugin.DiscordBridge\HeliosMod.Plugin.DiscordBridge.csproj'
}

# --- 1. Standalone framework-dependent release ---
if (Test-Path $StageDir) { Remove-Item -Recurse -Force $StageDir }
if (Test-Path $ZipPath) { Remove-Item -Force $ZipPath }

$DropinDir = Join-Path $StageDir 'server-dropin'
$DaemonDir = Join-Path $StageDir 'daemon'
$PluginsDir = Join-Path $DaemonDir 'plugins'
New-Item -ItemType Directory -Force -Path $DropinDir, $DaemonDir, $PluginsDir | Out-Null

Write-Host '==> Staging standalone release...' -ForegroundColor Cyan
Copy-Item -Force (Join-Path $RepoRoot 'native\out\dwmapi.dll') $DropinDir
Copy-Item -Force (Join-Path $RepoRoot 'native\out\helios_bridge.dll') $DropinDir
Copy-Item -Force (Join-Path $RepoRoot 'native\config\bridge.json') $DropinDir
Copy-Item -Force (Join-Path $RepoRoot 'native\config\signatures.json') $DropinDir

dotnet publish (Join-Path $RepoRoot 'src\HeliosMod.Daemon\HeliosMod.Daemon.csproj') -c Release -o $DaemonDir --no-self-contained
if ($LASTEXITCODE -ne 0) { throw 'Failed to publish HeliosMod.Daemon.' }

foreach ($kv in $PluginProjects.GetEnumerator()) {
    $outPlugin = Join-Path $PluginsDir $kv.Key
    dotnet publish (Join-Path $RepoRoot $kv.Value) -c Release -o $outPlugin --no-self-contained
    if ($LASTEXITCODE -ne 0) { throw "Failed to publish plugin $($kv.Key)." }
}

@'
#Requires -Version 5.1
$ErrorActionPreference = 'Stop'
$Here = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location (Join-Path $Here 'daemon')
dotnet HeliosMod.Daemon.dll
'@ | Set-Content -Path (Join-Path $StageDir 'start-daemon.ps1') -Encoding UTF8

@"
HeliosMod v$Version (Win64 Standalone Release)
==============================================

1. Copy everything inside 'server-dropin\' into <IcarusServer>\Icarus\Binaries\Win64\
2. Edit 'bridge.json' (authToken) and 'daemon\appsettings.json' (BridgeAuthToken & AdminApiToken).
3. Start IcarusServer-Win64-Shipping.exe.
4. Run '.\start-daemon.ps1' (requires .NET 9 Runtime).
5. Admin HTTP API listens on http://127.0.0.1:27846/ (Bearer AdminApiToken).
"@ | Set-Content -Path (Join-Path $StageDir 'README-INSTALL.txt') -Encoding UTF8

Compress-Archive -Path $StageDir -DestinationPath $ZipPath -Force
$zipInfo = Get-Item $ZipPath
Write-Host ("Packaged: {0} ({1:N0} bytes)" -f $zipInfo.FullName, $zipInfo.Length) -ForegroundColor Green

# --- 2. Managed-Host Zero-CLI Self-Contained Drop-In Release ---
if (-not $SkipManagedZip) {
    Write-Host '==> Staging managed-host self-contained drop-in release...' -ForegroundColor Cyan
    if (Test-Path $ManagedStageDir) { Remove-Item -Recurse -Force $ManagedStageDir }
    if (Test-Path $ManagedZipPath) { Remove-Item -Force $ManagedZipPath }

    $MHeliosDir = Join-Path $ManagedStageDir 'helios'
    $MDaemonDir = Join-Path $MHeliosDir 'daemon'
    $MPluginsDir = Join-Path $MHeliosDir 'plugins'
    $MConfigsDir = Join-Path $MHeliosDir 'configs'
    $MLogsDir = Join-Path $MHeliosDir 'logs'
    New-Item -ItemType Directory -Force -Path $ManagedStageDir, $MHeliosDir, $MDaemonDir, $MPluginsDir, $MConfigsDir, $MLogsDir | Out-Null

    Copy-Item -Force (Join-Path $RepoRoot 'native\out\dwmapi.dll') $ManagedStageDir
    Copy-Item -Force (Join-Path $RepoRoot 'native\out\helios_bridge.dll') $ManagedStageDir
    Copy-Item -Force (Join-Path $RepoRoot 'native\config\signatures.json') $MHeliosDir

    @'
{
  "bindAddress": "127.0.0.1",
  "port": 27845,
  "path": "/bridge",
  "authToken": "auto",
  "logLevel": "info",
  "chainLoadDll": "",
  "commandPrefixes": ["/"],
  "heartbeatIntervalMs": 5000,
  "autoStartDaemon": true,
  "daemonExecutable": "helios/daemon/HeliosMod.Daemon.exe",
  "daemonWorkingDir": "helios",
  "daemonRestartDelayMs": 3000,
  "daemonMaxRestarts": 10
}
'@ | Set-Content -Path (Join-Path $MHeliosDir 'bridge.json') -Encoding UTF8

    @'
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.Hosting.Lifetime": "Warning"
    }
  },
  "Helios": {
    "BridgeUrl": "ws://127.0.0.1:27845/bridge",
    "BridgeAuthToken": "auto-injected-by-bridge",
    "ReconnectDelayMs": 2000,
    "RpcTimeoutMs": 5000,
    "PluginsDirectory": "plugins",
    "DataDirectory": "configs",
    "PermissionsFile": "permissions.json",
    "CommandPrefix": "/",
    "AdminApiEnabled": true,
    "AdminApiUrl": "http://127.0.0.1:27846/",
    "AdminApiToken": "dev-admin-token",
    "DataPakPath": "",
    "WatchPluginsForChanges": false,
    "AuditLogEnabled": true,
    "LogsDirectory": "logs",
    "MaxLogFileSizeBytes": 5242880,
    "MaxRetainedLogFiles": 5,
    "ScheduledBackups": {
      "Enabled": false,
      "IntervalMinutes": 60,
      "MaxBackupsToKeep": 24,
      "NotifyPlayers": true
    },
    "ScheduledRestarts": {
      "Enabled": false,
      "IntervalHours": 0,
      "DailyUtcTimes": [],
      "WarningMinutes": [15, 10, 5, 3, 1],
      "SaveBeforeRestart": true,
      "Reason": "Scheduled server restart"
    },
    "AutoUpdate": {
      "Mode": "Notify",
      "ManifestUrl": "https://github.com/MeedicBear/HeliosMod/releases/latest/download/helios-manifest.json",
      "Channel": "stable",
      "CheckOnStartup": true,
      "CheckIntervalMinutes": 360,
      "RequireSignature": false,
      "TrustedPublicKeyPem": "-----BEGIN PUBLIC KEY-----\nMFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEn7Gm3CxK2IuPwMnbK7IRq+ETBdOO\n/ZXz/Ie+2BbHmTjHtCMEyUWEDfbctRhr+90+ZYXJs2dV5Lra8rg7ww0VZw==\n-----END PUBLIC KEY-----"
    }
  }
}
'@ | Set-Content -Path (Join-Path $MHeliosDir 'appsettings.json') -Encoding UTF8

    dotnet publish (Join-Path $RepoRoot 'src\HeliosMod.Daemon\HeliosMod.Daemon.csproj') `
        -c Release -r win-x64 --self-contained true `
        -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true `
        -p:PublishReadyToRun=true -o $MDaemonDir
    if ($LASTEXITCODE -ne 0) { throw 'Failed to publish self-contained win-x64 HeliosMod.Daemon.' }

    # Place appsettings.json in both working dir (helios/) and daemon dir for safety.
    Copy-Item -Force (Join-Path $MHeliosDir 'appsettings.json') (Join-Path $MDaemonDir 'appsettings.json')

    foreach ($kv in $PluginProjects.GetEnumerator()) {
        $outPlugin = Join-Path $MPluginsDir $kv.Key
        dotnet publish (Join-Path $RepoRoot $kv.Value) -c Release -o $outPlugin --no-self-contained
        if ($LASTEXITCODE -ne 0) { throw "Failed to publish managed plugin $($kv.Key)." }
    }

    @"
HeliosMod v$Version (Managed-Host Zero-CLI Win64 Drop-In)
=========================================================

No command-line edits, no startup scripts, and no .NET install required!

1. Extract the CONTENTS of this zip directly into:
   <IcarusServer>\Icarus\Binaries\Win64\
2. Change 'AdminApiToken' in helios\appsettings.json if you expose the Admin API.
3. Click Start in your server host panel as usual.
   - dwmapi.dll loads helios_bridge.dll automatically.
   - helios_bridge.dll generates a random per-boot WebSocket token and launches
     helios\daemon\HeliosMod.Daemon.exe inside a Windows Job Object.
   - Stopping/killing the server automatically stops HeliosMod.Daemon.exe.
4. Logs:
   - helios\logs\helios_bridge.log
   - helios\logs\helios_daemon.log
5. Drop additional plugins into helios\plugins\<plugin-name>\ and restart.
"@ | Set-Content -Path (Join-Path $ManagedStageDir 'README-MANAGED-HOST.txt') -Encoding UTF8

    # Zip the CONTENTS directly so extracting into Binaries\Win64 places dwmapi.dll + helios\ at the root.
    Compress-Archive -Path (Join-Path $ManagedStageDir '*') -DestinationPath $ManagedZipPath -Force
    $mZipInfo = Get-Item $ManagedZipPath
    Write-Host ("Packaged: {0} ({1:N0} bytes)" -f $mZipInfo.FullName, $mZipInfo.Length) -ForegroundColor Green
}

# --- 3. Pterodactyl / Pelican Linux+Wine Drop-In Release (Win64 Bridge + Native linux-x64 Daemon) ---
if (-not $SkipPterodactylZip) {
    Write-Host '==> Staging Pterodactyl (Linux/Wine + native linux-x64 daemon) release...' -ForegroundColor Cyan
    if (Test-Path $PteroStageDir) { Remove-Item -Recurse -Force $PteroStageDir }
    if (Test-Path $PteroZipPath) { Remove-Item -Force $PteroZipPath }

    $PHeliosDir = Join-Path $PteroStageDir 'helios'
    $PDaemonDir = Join-Path $PHeliosDir 'daemon-linux'
    $PPluginsDir = Join-Path $PHeliosDir 'plugins'
    $PConfigsDir = Join-Path $PHeliosDir 'configs'
    $PLogsDir = Join-Path $PHeliosDir 'logs'
    New-Item -ItemType Directory -Force -Path $PteroStageDir, $PHeliosDir, $PDaemonDir, $PPluginsDir, $PConfigsDir, $PLogsDir | Out-Null

    Copy-Item -Force (Join-Path $RepoRoot 'native\out\dwmapi.dll') $PteroStageDir
    Copy-Item -Force (Join-Path $RepoRoot 'native\out\helios_bridge.dll') $PteroStageDir
    Copy-Item -Force (Join-Path $RepoRoot 'native\config\signatures.json') $PHeliosDir

    @'
{
  "bindAddress": "127.0.0.1",
  "port": 27845,
  "path": "/bridge",
  "authToken": "change-me-bridge-token",
  "logLevel": "info",
  "chainLoadDll": "",
  "commandPrefixes": ["/"],
  "heartbeatIntervalMs": 5000,
  "autoStartDaemon": false
}
'@ | Set-Content -Path (Join-Path $PHeliosDir 'bridge.json') -Encoding UTF8

    @'
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.Hosting.Lifetime": "Warning"
    }
  },
  "Helios": {
    "BridgeUrl": "ws://127.0.0.1:27845/bridge",
    "BridgeAuthToken": "change-me-bridge-token",
    "ReconnectDelayMs": 2000,
    "RpcTimeoutMs": 5000,
    "PluginsDirectory": "plugins",
    "DataDirectory": "configs",
    "PermissionsFile": "permissions.json",
    "CommandPrefix": "/",
    "AdminApiEnabled": true,
    "AdminApiUrl": "http://127.0.0.1:27846/",
    "AdminApiToken": "change-me-admin-token",
    "DataPakPath": "",
    "WatchPluginsForChanges": false,
    "AuditLogEnabled": true,
    "LogsDirectory": "logs",
    "MaxLogFileSizeBytes": 5242880,
    "MaxRetainedLogFiles": 5,
    "ScheduledBackups": {
      "Enabled": false,
      "IntervalMinutes": 60,
      "MaxBackupsToKeep": 24,
      "NotifyPlayers": true
    },
    "ScheduledRestarts": {
      "Enabled": false,
      "IntervalHours": 0,
      "DailyUtcTimes": [],
      "WarningMinutes": [15, 10, 5, 3, 1],
      "SaveBeforeRestart": true,
      "Reason": "Scheduled server restart"
    },
    "AutoUpdate": {
      "Mode": "Notify",
      "ManifestUrl": "https://github.com/MeedicBear/HeliosMod/releases/latest/download/helios-manifest.json",
      "Channel": "stable",
      "CheckOnStartup": true,
      "CheckIntervalMinutes": 360,
      "RequireSignature": false,
      "TrustedPublicKeyPem": "-----BEGIN PUBLIC KEY-----\nMFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEn7Gm3CxK2IuPwMnbK7IRq+ETBdOO\n/ZXz/Ie+2BbHmTjHtCMEyUWEDfbctRhr+90+ZYXJs2dV5Lra8rg7ww0VZw==\n-----END PUBLIC KEY-----"
    }
  }
}
'@ | Set-Content -Path (Join-Path $PHeliosDir 'appsettings.json') -Encoding UTF8

    dotnet publish (Join-Path $RepoRoot 'src\HeliosMod.Daemon\HeliosMod.Daemon.csproj') `
        -c Release -r linux-x64 --self-contained true `
        -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true `
        -o $PDaemonDir
    if ($LASTEXITCODE -ne 0) { throw 'Failed to publish self-contained linux-x64 HeliosMod.Daemon.' }

    Copy-Item -Force (Join-Path $PHeliosDir 'appsettings.json') (Join-Path $PDaemonDir 'appsettings.json')

    foreach ($kv in $PluginProjects.GetEnumerator()) {
        $outPlugin = Join-Path $PPluginsDir $kv.Key
        dotnet publish (Join-Path $RepoRoot $kv.Value) -c Release -o $outPlugin --no-self-contained
        if ($LASTEXITCODE -ne 0) { throw "Failed to publish pterodactyl plugin $($kv.Key)." }
    }

    @"
HeliosMod v$Version (Pterodactyl / Pelican Linux+Wine Drop-In)
==============================================================

1. Import 'pterodactyl/egg-icarus-heliosmod.json' in your Pterodactyl/Pelican panel.
   The egg automatically enforces WINEDLLOVERRIDES="dwmapi=n,b" and launches both
   IcarusServer (Wine) and the native linux-x64 HeliosMod.Daemon.
2. Either set HELIOS_DOWNLOAD_URL in the panel variables before installing, OR
   extract the CONTENTS of this zip into:
   /home/container/Icarus/Binaries/Win64/
   and run: chmod +x /home/container/Icarus/Binaries/Win64/helios/daemon-linux/HeliosMod.Daemon
3. Set strong values for HELIOS_BRIDGE_TOKEN and HELIOS_ADMIN_TOKEN in the panel.
4. Logs:
   - helios/logs/helios_bridge.log
   - helios/logs/helios_daemon.log
"@ | Set-Content -Path (Join-Path $PteroStageDir 'README-PTERODACTYL.txt') -Encoding UTF8

    Compress-Archive -Path (Join-Path $PteroStageDir '*') -DestinationPath $PteroZipPath -Force
    $pZipInfo = Get-Item $PteroZipPath
    Write-Host ("Packaged: {0} ({1:N0} bytes)" -f $pZipInfo.FullName, $pZipInfo.Length) -ForegroundColor Green
}

# --- 4. Generate helios-manifest.json for auto-updater ---
$sigPath = Join-Path $RepoRoot 'native\config\signatures.json'
$sigJson = Get-Content $sigPath -Raw | ConvertFrom-Json
$sigHash = (Get-FileHash -Algorithm SHA256 -Path $sigPath).Hash.ToLowerInvariant()
$manifestSigOut = Join-Path $DistRoot 'signatures.json'
Copy-Item -Force $sigPath $manifestSigOut

$urlPrefix = if ([string]::IsNullOrWhiteSpace($BaseUrl)) { '' } else { $BaseUrl.TrimEnd('/') + '/' }
$packages = [ordered]@{}
if (Test-Path $ManagedZipPath) {
    $packages['managed-win64'] = [ordered]@{
        url    = $urlPrefix + (Split-Path -Leaf $ManagedZipPath)
        sha256 = (Get-FileHash -Algorithm SHA256 -Path $ManagedZipPath).Hash.ToLowerInvariant()
    }
}
if (Test-Path $PteroZipPath) {
    $packages['pterodactyl'] = [ordered]@{
        url    = $urlPrefix + (Split-Path -Leaf $PteroZipPath)
        sha256 = (Get-FileHash -Algorithm SHA256 -Path $PteroZipPath).Hash.ToLowerInvariant()
    }
}

$manifest = [ordered]@{
    schemaVersion  = 1
    channel        = 'stable'
    version        = $Version
    publishedAtUtc = (Get-Date).ToUniversalTime().ToString('o')
    releaseNotes   = "HeliosMod v$Version release (with PDB self-healing, single-file daemon, and staged auto-updater)."
    signatures     = [ordered]@{
        serverBuild = $sigJson.serverBuild
        url         = $urlPrefix + 'signatures.json'
        sha256      = $sigHash
    }
    packages       = $packages
}
$manifestPath = Join-Path $DistRoot 'helios-manifest.json'
$manifest | ConvertTo-Json -Depth 6 | Set-Content -Path $manifestPath -Encoding UTF8
Write-Host ("Generated manifest: {0}" -f $manifestPath) -ForegroundColor Green

if (-not [string]::IsNullOrWhiteSpace($SigningKeyPemPath)) {
    & (Join-Path $RepoRoot 'scripts\sign-manifest.ps1') -ManifestPath $manifestPath -PrivateKeyPemPath $SigningKeyPemPath -ArtifactsDir $DistRoot
}

if (-not $SkipNugetPack) {
    Write-Host '==> Packing NuGet SDK & template packages...' -ForegroundColor Cyan
    $NugetDir = Join-Path $DistRoot 'nuget'
    New-Item -ItemType Directory -Force -Path $NugetDir | Out-Null
    foreach ($proj in @('src\HeliosMod.Protocol\HeliosMod.Protocol.csproj', 'src\HeliosMod.Sdk\HeliosMod.Sdk.csproj', 'templates\HeliosMod.Templates.csproj')) {
        dotnet pack (Join-Path $RepoRoot $proj) -c Release -o $NugetDir
        if ($LASTEXITCODE -ne 0) { throw "Failed to pack $proj" }
    }
}
