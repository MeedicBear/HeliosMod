#Requires -Version 5.1
param(
    [string]$ServerDir = '',
    [int]$Port = 17777,
    [int]$QueryPort = 27015,
    [string]$ServerName = 'HeliosMod Local Test',
    [switch]$ReinstallMod,
    [int]$TimeoutSeconds = 30
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
if (-not $ServerDir) { $ServerDir = Join-Path $RepoRoot 'recon\icarus-server' }

$BinDir = Join-Path $ServerDir 'Icarus\Binaries\Win64'
$ExePath = Join-Path $BinDir 'IcarusServer-Win64-Shipping.exe'
$HeliosDir = Join-Path $BinDir 'helios'
$HeliosBridgeJson = Join-Path $HeliosDir 'bridge.json'
$ManagedZip = Join-Path $RepoRoot 'dist\HeliosMod-v1.0.0-managed-win64.zip'

if (-not (Test-Path $ExePath)) {
    throw "IcarusServer-Win64-Shipping.exe not found at $ExePath"
}

$existing = Get-Process -Name 'IcarusServer-Win64-Shipping' -ErrorAction SilentlyContinue
if ($existing) {
    $pids = ($existing | ForEach-Object { $_.Id }) -join ', '
    Write-Host "IcarusServer-Win64-Shipping is already running (PID: $pids). Run .\scripts\stop-local-server.ps1 first." -ForegroundColor Yellow
    exit 1
}

if ($ReinstallMod -or -not (Test-Path $HeliosBridgeJson)) {
    if (-not (Test-Path $ManagedZip)) {
        throw "Managed HeliosMod package not found at $ManagedZip. Run .\scripts\package-release.ps1 first."
    }

    Write-Host "==> Installing managed-host HeliosMod into $BinDir..." -ForegroundColor Cyan
    $backupRoot = Join-Path $env:TEMP ("helios-backup-" + [Guid]::NewGuid().ToString('N'))
    $hasPermBackup = $false
    $hasConfigsBackup = $false
    $hasBackupsBackup = $false
    $permFile = Join-Path $HeliosDir 'permissions.json'
    $configsDir = Join-Path $HeliosDir 'configs'
    $legacyDataDir = Join-Path $HeliosDir 'data'
    $backupsDir = Join-Path $HeliosDir 'backups'
    if ((Test-Path $permFile) -or (Test-Path $configsDir) -or (Test-Path $legacyDataDir) -or (Test-Path $backupsDir)) {
        New-Item -ItemType Directory -Force -Path $backupRoot | Out-Null
        if (Test-Path $permFile) {
            Copy-Item -Force $permFile (Join-Path $backupRoot 'permissions.json')
            $hasPermBackup = $true
        }
        if (Test-Path $configsDir) {
            Copy-Item -Recurse -Force $configsDir (Join-Path $backupRoot 'configs')
            $hasConfigsBackup = $true
        } elseif (Test-Path $legacyDataDir) {
            Copy-Item -Recurse -Force $legacyDataDir (Join-Path $backupRoot 'configs')
            $hasConfigsBackup = $true
        }
        if (Test-Path $backupsDir) {
            Copy-Item -Recurse -Force $backupsDir (Join-Path $backupRoot 'backups')
            $hasBackupsBackup = $true
        }
    }

    foreach ($flatFile in @('bridge.json', 'signatures.json', 'helios_bridge.log')) {
        $p = Join-Path $BinDir $flatFile
        if (Test-Path $p) { Remove-Item -Force $p }
    }
    if (Test-Path $HeliosDir) {
        Remove-Item -Recurse -Force $HeliosDir
    }

    Expand-Archive -Path $ManagedZip -DestinationPath $BinDir -Force

    if ($hasPermBackup) {
        Copy-Item -Force (Join-Path $backupRoot 'permissions.json') $permFile
    }
    if ($hasConfigsBackup) {
        if (Test-Path $configsDir) { Remove-Item -Recurse -Force $configsDir }
        Copy-Item -Recurse -Force (Join-Path $backupRoot 'configs') $configsDir
    }
    if ($hasBackupsBackup) {
        if (Test-Path $backupsDir) { Remove-Item -Recurse -Force $backupsDir }
        Copy-Item -Recurse -Force (Join-Path $backupRoot 'backups') $backupsDir
    }
    if (Test-Path $backupRoot) {
        Remove-Item -Recurse -Force $backupRoot
    }
}

$engineIni = Join-Path $ServerDir 'Icarus\Saved\Config\WindowsServer\Engine.ini'
if (Test-Path $engineIni) {
    $iniText = Get-Content $engineIni -Raw
    if ($iniText -notmatch '(?m)^\[Core\.Log\]') {
        $logBlock = @"

[Core.Log]
LogIcarusStateRecorderComponent=Warning
LogPluginManager=Warning
LogInit=Warning
LogPakFile=Warning
LogShaderLibrary=Warning
LogForecasting=Warning
LogAISpawnBehaviour=Warning
LogIcarusGraphicsSettings=Warning
LogConsoleManager=Warning
LogUObjectGlobals=Warning
LogDLSS=Warning
LogStreaming=Warning
LogMemory=Warning
LogAssetRegistry=Warning
LogOnline=Warning
LogLocalSessionSubsystem=Warning
LogDedicatedServerEntry=Warning
LogHeliosMod=Display
"@
        Add-Content -Path $engineIni -Value $logBlock -Encoding UTF8
    }
}

Write-Host "==> Starting Icarus Dedicated Server ($ServerName) on UDP $Port / QueryPort $QueryPort..." -ForegroundColor Cyan
$proc = Start-Process -FilePath $ExePath -WorkingDirectory $BinDir `
    -ArgumentList '-log', '-nullrhi', "-PORT=$Port", "-QueryPort=$QueryPort", "-SteamServerName=`"$ServerName`"" `
    -PassThru

$adminUrl = 'http://127.0.0.1:27846'
$appSettingsPath = Join-Path $HeliosDir 'appsettings.json'
$adminToken = 'dev-admin-token'
if (Test-Path $appSettingsPath) {
    try {
        $appCfg = Get-Content $appSettingsPath -Raw | ConvertFrom-Json
        if ($appCfg.Helios.AdminApiUrl) { $adminUrl = $appCfg.Helios.AdminApiUrl.TrimEnd('/') }
        if ($appCfg.Helios.AdminApiToken) { $adminToken = $appCfg.Helios.AdminApiToken }
    } catch {}
}

$headers = @{ Authorization = "Bearer $adminToken" }
$deadline = (Get-Date).AddSeconds($TimeoutSeconds)
$ready = $false
$stateResp = $null

Write-Host "==> Waiting up to ${TimeoutSeconds}s for HeliosMod bridge + all symbols..." -ForegroundColor Cyan
while ((Get-Date) -lt $deadline) {
    if ($proc.HasExited) {
        throw "IcarusServer exited prematurely with code $($proc.ExitCode). Check $HeliosDir\logs\helios_bridge.log"
    }

    try {
        $resp = Invoke-RestMethod -Uri "$adminUrl/api/state" -Headers $headers -TimeoutSec 2
        if ($resp.bridgeConnected -and ($resp.state.mode -in @('Lobby', 'InProspect'))) {
            $symProps = @($resp.symbolsResolved.PSObject.Properties)
            $total = $symProps.Count
            $resolved = ($symProps | Where-Object { [bool]$_.Value }).Count
            if ($total -gt 0 -and $resolved -eq $total) {
                $stateResp = $resp
                $ready = $true
                break
            }
        }
    } catch {
        # Daemon or Admin API still starting up.
    }
    Start-Sleep -Milliseconds 500
}

if (-not $ready) {
    Write-Host "Server process started (PID $($proc.Id)), but HeliosMod did not report all symbols + Lobby within ${TimeoutSeconds}s." -ForegroundColor Yellow
    Write-Host "Check logs:" -ForegroundColor Yellow
    Write-Host "  - $(Join-Path $HeliosDir 'logs\helios_bridge.log')"
    Write-Host "  - $(Join-Path $HeliosDir 'logs\helios_daemon.log')"
    exit 1
}

$pluginsResp = Invoke-RestMethod -Uri "$adminUrl/api/plugins" -Headers $headers -TimeoutSec 3
$pluginList = ($pluginsResp.plugins | ForEach-Object { "$($_.manifest.id) v$($_.manifest.version)" }) -join ', '
$symCount = @($stateResp.symbolsResolved.PSObject.Properties).Count

Write-Host ''
Write-Host 'HeliosMod Local Test Server is LIVE!' -ForegroundColor Green
Write-Host ("  Server PID    : {0}" -f $proc.Id)
Write-Host ("  Server Name   : {0}" -f $ServerName)
Write-Host ("  Connect (UDP) : 127.0.0.1:{0}  (QueryPort: {1})" -f $Port, $QueryPort)
Write-Host ("  Join Password : (none)")
Write-Host ("  Admin Password: (see ServerSettings.ini -> AdminPassword)")
Write-Host ("  Mode          : {0}  (Build: {1}, Symbols: {2}/{2})" -f $stateResp.state.mode, $stateResp.serverBuild, $symCount)
Write-Host ("  Admin API     : {0}  (Bearer token from helios\appsettings.json)" -f $adminUrl)
Write-Host ("  Plugins ({0})   : {1}" -f $pluginsResp.plugins.Count, $pluginList)
Write-Host '  Logs:'
Write-Host ("    - {0}" -f (Join-Path $HeliosDir 'logs\helios_bridge.log'))
Write-Host ("    - {0}" -f (Join-Path $HeliosDir 'logs\helios_daemon.log'))
Write-Host ("  Stop command  : .\scripts\stop-local-server.ps1")
