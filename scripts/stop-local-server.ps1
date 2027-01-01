#Requires -Version 5.1
$ErrorActionPreference = 'Stop'

$servers = Get-Process -Name 'IcarusServer-Win64-Shipping' -ErrorAction SilentlyContinue
if ($servers) {
    foreach ($p in $servers) {
        Write-Host "Stopping IcarusServer-Win64-Shipping (PID $($p.Id))..." -ForegroundColor Cyan
        Stop-Process -Id $p.Id -Force
    }
    Start-Sleep -Milliseconds 1000
} else {
    Write-Host 'IcarusServer-Win64-Shipping is not running.' -ForegroundColor Gray
}

# HeliosMod.Daemon should exit automatically via Windows Job Object (KILL_ON_JOB_CLOSE).
$daemons = Get-Process -Name 'HeliosMod.Daemon' -ErrorAction SilentlyContinue
if ($daemons) {
    Write-Host 'Cleaning up remaining HeliosMod.Daemon process(es)...' -ForegroundColor Yellow
    $daemons | Stop-Process -Force
    Start-Sleep -Milliseconds 300
}

$remaining = Get-Process -Name 'IcarusServer-Win64-Shipping', 'HeliosMod.Daemon' -ErrorAction SilentlyContinue
if ($remaining) {
    Write-Host "WARNING: Remaining processes detected: $(($remaining | ForEach-Object { "$($_.ProcessName):$($_.Id)" }) -join ', ')" -ForegroundColor Red
    exit 1
}

Write-Host 'Local HeliosMod Icarus server stopped cleanly (0 orphan processes).' -ForegroundColor Green
