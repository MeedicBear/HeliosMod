#Requires -Version 5.1
param(
    [string]$SteamCmdPath = '',
    [string]$ServerDir = '',
    [switch]$SkipUpdate,
    [string]$ReportPath = '',
    [int]$TimeoutSeconds = 35
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
if (-not $SteamCmdPath) { $SteamCmdPath = Join-Path $RepoRoot 'recon\steamcmd\steamcmd.exe' }
if (-not $ServerDir) { $ServerDir = Join-Path $RepoRoot 'recon\icarus-server' }
if (-not $ReportPath) { $ReportPath = Join-Path $RepoRoot 'recon\canary-report.json' }

$BinDir = Join-Path $ServerDir 'Icarus\Binaries\Win64'
$ExePath = Join-Path $BinDir 'IcarusServer-Win64-Shipping.exe'
$AcfPath = Join-Path $ServerDir 'steamapps\appmanifest_2089300.acf'

$buildId = 'unknown'
$passed = $false
$bridgeMode = 'unknown'
$serverStateMode = 'unknown'
$symbolsResolved = @{}
$missingSymbols = @()
$errors = @()

try {
    if (-not $SkipUpdate) {
        if (-not (Test-Path $SteamCmdPath)) { throw "SteamCMD not found at $SteamCmdPath" }
        Write-Host '==> Updating Icarus Dedicated Server (App ID 2089300)...' -ForegroundColor Cyan
        & $SteamCmdPath +force_install_dir $ServerDir +login anonymous +app_update 2089300 validate +quit
        if ($LASTEXITCODE -ne 0) { $errors += "SteamCMD returned exit code $LASTEXITCODE" }
    }

    if (Test-Path $AcfPath) {
        $m = Select-String -Path $AcfPath -Pattern '"buildid"\s+"(\d+)"' | Select-Object -First 1
        if ($m) { $buildId = $m.Matches[0].Groups[1].Value }
    }

    if (-not (Test-Path $ExePath)) { throw "IcarusServer executable not found at $ExePath" }

    Write-Host "==> Deploying HeliosMod native bridge to $BinDir..." -ForegroundColor Cyan
    Copy-Item -Force (Join-Path $RepoRoot 'native\out\dwmapi.dll') $BinDir
    Copy-Item -Force (Join-Path $RepoRoot 'native\out\helios_bridge.dll') $BinDir
    Copy-Item -Force (Join-Path $RepoRoot 'native\config\bridge.json') $BinDir
    Copy-Item -Force (Join-Path $RepoRoot 'native\config\signatures.json') $BinDir

    $bridgeCfg = Get-Content (Join-Path $BinDir 'bridge.json') -Raw | ConvertFrom-Json
    $uri = [Uri]("ws://$($bridgeCfg.bindAddress):$($bridgeCfg.port)$($bridgeCfg.path)")
    $authHeader = "Bearer $($bridgeCfg.authToken)"

    Write-Host "==> Starting IcarusServer-Win64-Shipping.exe (buildid=$buildId)..." -ForegroundColor Cyan
    $proc = Start-Process -FilePath $ExePath -WorkingDirectory $BinDir `
        -ArgumentList '-log','-nullrhi','-PORT=17777','-QueryPort=27015','-SteamServerName="HeliosMod Canary"' `
        -PassThru -WindowStyle Hidden

    try {
        $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
        $ws = $null
        while ((Get-Date) -lt $deadline) {
            if ($proc.HasExited) { throw "IcarusServer exited prematurely with code $($proc.ExitCode)" }
            try {
                $candidate = New-Object System.Net.WebSockets.ClientWebSocket
                $candidate.Options.SetRequestHeader('Authorization', $authHeader)
                $cts = New-Object System.Threading.CancellationTokenSource 2000
                $candidate.ConnectAsync($uri, $cts.Token).GetAwaiter().GetResult()
                $ws = $candidate
                break
            } catch {
                if ($candidate) { $candidate.Dispose() }
                Start-Sleep -Milliseconds 500
            }
        }
        if (-not $ws) { throw "Timed out connecting to HeliosMod bridge at $uri" }

        $buf = New-Object byte[] 32768
        $allGreen = $false
        $waitCts = New-Object System.Threading.CancellationTokenSource ([Math]::Max(5000, [int](($deadline - (Get-Date)).TotalMilliseconds)))
        while ((Get-Date) -lt $deadline -and -not $allGreen) {
            $res = $ws.ReceiveAsync([ArraySegment[byte]]::new($buf), $waitCts.Token).GetAwaiter().GetResult()
            if ($res.MessageType -eq [System.Net.WebSockets.WebSocketMessageType]::Close) { break }
            $text = [System.Text.Encoding]::UTF8.GetString($buf, 0, $res.Count)
            $msg = $text | ConvertFrom-Json
            if ($msg.method -eq 'bridge.hello') {
                $bridgeMode = [string]$msg.params.mode
                $symbolsResolved = @{}
                $missingSymbols = @()
                foreach ($prop in $msg.params.symbolsResolved.PSObject.Properties) {
                    $symbolsResolved[$prop.Name] = [bool]$prop.Value
                    if (-not [bool]$prop.Value) { $missingSymbols += $prop.Name }
                }
                if ($bridgeMode -eq 'live' -and $missingSymbols.Count -eq 0 -and $symbolsResolved.Count -gt 0) {
                    $allGreen = $true
                }
            }
        }

        # Verify live Game Thread RPC
        $reqBytes = [System.Text.Encoding]::UTF8.GetBytes('{"jsonrpc":"2.0","id":"canary-state","method":"server.getState","params":{}}')
        $sendCts = New-Object System.Threading.CancellationTokenSource 3000
        $ws.SendAsync([ArraySegment[byte]]::new($reqBytes), [System.Net.WebSockets.WebSocketMessageType]::Text, $true, $sendCts.Token).GetAwaiter().GetResult()

        for ($i = 0; $i -lt 10; $i++) {
            $recvCts = New-Object System.Threading.CancellationTokenSource 5000
            $res = $ws.ReceiveAsync([ArraySegment[byte]]::new($buf), $recvCts.Token).GetAwaiter().GetResult()
            $msg = [System.Text.Encoding]::UTF8.GetString($buf, 0, $res.Count) | ConvertFrom-Json
            if ($msg.id -eq 'canary-state' -and $msg.result) {
                $serverStateMode = [string]$msg.result.mode
                break
            }
        }

        try {
            $ws.CloseOutputAsync([System.Net.WebSockets.WebSocketCloseStatus]::NormalClosure, 'done', [System.Threading.CancellationToken]::None).GetAwaiter().GetResult()
        } catch {}
        $ws.Dispose()

        $passed = ($bridgeMode -eq 'live') -and ($missingSymbols.Count -eq 0) -and ($symbolsResolved.Count -gt 0) -and ($serverStateMode -in @('Lobby','InProspect'))
    }
    finally {
        if ($proc -and -not $proc.HasExited) {
            Stop-Process -Id $proc.Id -Force
        }
        Start-Sleep -Milliseconds 500
        Get-Process -Name 'IcarusServer-Win64-Shipping' -ErrorAction SilentlyContinue | Stop-Process -Force
    }
}
catch {
    $errors += $_.Exception.Message
}

$orphans = (Get-Process -Name 'IcarusServer-Win64-Shipping' -ErrorAction SilentlyContinue | Measure-Object).Count
$report = [ordered]@{
    timestampUtc    = (Get-Date).ToUniversalTime().ToString('o')
    steamBuildId    = $buildId
    passed          = $passed
    bridgeMode      = $bridgeMode
    serverStateMode = $serverStateMode
    totalSymbols    = $symbolsResolved.Count
    resolvedCount   = ($symbolsResolved.Count - $missingSymbols.Count)
    missingSymbols  = $missingSymbols
    symbolsResolved = $symbolsResolved
    orphanProcesses = $orphans
    errors          = $errors
}

$reportDir = Split-Path -Parent $ReportPath
if ($reportDir) { New-Item -ItemType Directory -Force -Path $reportDir | Out-Null }
$report | ConvertTo-Json -Depth 5 | Set-Content -Path $ReportPath -Encoding UTF8

Write-Host ($report | ConvertTo-Json -Depth 5)
if (-not $passed) { exit 1 }
exit 0
