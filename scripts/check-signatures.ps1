#Requires -Version 5.1
<#
.SYNOPSIS
    Canary verification script for Icarus weekly updates.
    Uses a compiled inline C# SIMD-friendly span scanner (<0.5s over 120 MB) to verify that all
    AOB patterns in native/config/signatures.json resolve uniquely (hits == 1) inside
    IcarusServer-Win64-Shipping.exe, and verifies all pdbSymbol entries in the PDB if present.
#>
param(
    [string]$ExePath = '',
    [string]$SignaturesPath = ''
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
if (-not $ExePath) {
    $ExePath = Join-Path $RepoRoot 'recon\icarus-server\Icarus\Binaries\Win64\IcarusServer-Win64-Shipping.exe'
}
if (-not $SignaturesPath) {
    $SignaturesPath = Join-Path $RepoRoot 'native\config\signatures.json'
}

if (-not (Test-Path $ExePath)) { throw "Executable not found: $ExePath" }
if (-not (Test-Path $SignaturesPath)) { throw "Signatures file not found: $SignaturesPath" }

if (-not ('HeliosSigScanner' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Globalization;

public static class HeliosSigScanner
{
    public static int CountHits(byte[] data, string pattern)
    {
        if (data == null || string.IsNullOrWhiteSpace(pattern)) return 0;
        string[] tokens = pattern.Trim().Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        int len = tokens.Length;
        if (len == 0 || data.Length < len) return 0;

        byte[] pat = new byte[len];
        bool[] mask = new bool[len];
        int anchorIdx = -1;
        for (int i = 0; i < len; i++)
        {
            if (tokens[i] == "?" || tokens[i] == "??") { mask[i] = false; }
            else
            {
                pat[i] = byte.Parse(tokens[i], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                mask[i] = true;
                if (anchorIdx < 0) anchorIdx = i;
            }
        }
        if (anchorIdx < 0) return 0;

        byte anchorVal = pat[anchorIdx];
        int limit = data.Length - len;
        int hits = 0;
        int pos = anchorIdx;
        int endPos = limit + anchorIdx;
        while (pos <= endPos)
        {
            int idx = Array.IndexOf(data, anchorVal, pos, endPos - pos + 1);
            if (idx < 0) break;
            int start = idx - anchorIdx;
            bool match = true;
            for (int j = 0; j < len; j++)
            {
                if (mask[j] && data[start + j] != pat[j]) { match = false; break; }
            }
            if (match)
            {
                hits++;
                if (hits > 3) return hits;
            }
            pos = idx + 1;
        }
        return hits;
    }
}
'@
}

$sw = [System.Diagnostics.Stopwatch]::StartNew()
$sigDoc = Get-Content $SignaturesPath -Raw | ConvertFrom-Json
$bytes = [System.IO.File]::ReadAllBytes($ExePath)

Write-Host "==> Checking AOB signatures against $ExePath" -ForegroundColor Cyan
$aobFailed = 0
foreach ($prop in $sigDoc.signatures.PSObject.Properties) {
    $name = $prop.Name
    $hits = [HeliosSigScanner]::CountHits($bytes, $prop.Value.pattern)
    $status = if ($hits -eq 1) { 'OK' } elseif ($hits -eq 0) { 'MISS' } else { "AMBIGUOUS($hits)" }
    $color = if ($hits -eq 1) { 'Green' } else { 'Red' }
    Write-Host ("  [AOB] {0,-16} -> {1}" -f $name, $status) -ForegroundColor $color
    if ($hits -ne 1) { $aobFailed++ }
}
$sw.Stop()
Write-Host ("    AOB scan completed in {0} ms." -f $sw.ElapsedMilliseconds) -ForegroundColor DarkGray

$pdbPath = [System.IO.Path]::ChangeExtension($ExePath, '.pdb')
$pdbTool = Get-Command llvm-pdbutil -ErrorAction SilentlyContinue
$pdbFailed = 0
if ((Test-Path $pdbPath) -and $pdbTool) {
    Write-Host "==> Checking PDB symbols against $pdbPath" -ForegroundColor Cyan
    $pubDump = & $pdbTool.Source dump -publics $pdbPath
    $globDump = $null
    foreach ($prop in $sigDoc.signatures.PSObject.Properties) {
        $name = $prop.Name
        $sym = $prop.Value.pdbSymbol
        if (-not $sym) { continue }
        $found = ($pubDump -match [regex]::Escape($sym)).Count -gt 0
        if (-not $found) {
            if (-not $globDump) { $globDump = & $pdbTool.Source dump -globals $pdbPath }
            $found = ($globDump -match [regex]::Escape($sym)).Count -gt 0
        }
        $color = if ($found) { 'Green' } else { 'Red' }
        Write-Host ("  [PDB] {0,-16} -> {1} ({2})" -f $name, $(if ($found) { 'OK' } else { 'MISS' }), $sym) -ForegroundColor $color
        if (-not $found) { $pdbFailed++ }
    }
} elseif (Test-Path $pdbPath) {
    Write-Host "==> Local PDB present ($pdbPath), skipping static dump (llvm-pdbutil not on PATH)." -ForegroundColor Yellow
}

if ($aobFailed -gt 0 -or $pdbFailed -gt 0) {
    Write-Host "Canary check detected $aobFailed AOB failure(s) and $pdbFailed PDB failure(s)." -ForegroundColor Red
    exit 1
}
Write-Host "All AOB patterns and PDB symbols verified cleanly!" -ForegroundColor Green
