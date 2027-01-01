#Requires -Version 5.1
<#
.SYNOPSIS
  Generates ECDSA P-256 signing keys or signs dist/helios-manifest.json packages
  using the exact format verified by HeliosMod.Core.Ops.UpdateService.
#>
param(
    [switch]$GenerateKey,
    [string]$OutPrivateKey = '',
    [string]$OutPublicKey = '',
    [string]$ManifestPath = '',
    [string]$PrivateKeyPemPath = '',
    [string]$ArtifactsDir = ''
)

$ErrorActionPreference = 'Stop'

if ($GenerateKey) {
    if ([string]::IsNullOrWhiteSpace($OutPrivateKey) -or [string]::IsNullOrWhiteSpace($OutPublicKey)) {
        throw 'Specify both -OutPrivateKey and -OutPublicKey when using -GenerateKey.'
    }
    $ecdsa = [System.Security.Cryptography.ECDsa]::Create([System.Security.Cryptography.ECCurve+NamedCurves]::nistP256)
    try {
        $privPem = $ecdsa.ExportECPrivateKeyPem()
        $pubPem = $ecdsa.ExportSubjectPublicKeyInfoPem()
        [System.IO.File]::WriteAllText($OutPrivateKey, $privPem, [System.Text.UTF8Encoding]::new($false))
        [System.IO.File]::WriteAllText($OutPublicKey, $pubPem, [System.Text.UTF8Encoding]::new($false))
        Write-Host "Generated ECDSA P-256 keypair:" -ForegroundColor Green
        Write-Host "  Private: $OutPrivateKey (keep secret! Store in GitHub secret HELIOS_SIGNING_KEY_PEM)"
        Write-Host "  Public : $OutPublicKey (embed in appsettings.json TrustedPublicKeyPem)"
    } finally {
        $ecdsa.Dispose()
    }
    exit 0
}

if ([string]::IsNullOrWhiteSpace($ManifestPath)) {
    throw 'Specify -ManifestPath or use -GenerateKey.'
}
if (-not (Test-Path -LiteralPath $ManifestPath)) {
    throw "Manifest not found: $ManifestPath"
}

$privPemContent = $null
if (-not [string]::IsNullOrWhiteSpace($PrivateKeyPemPath)) {
    if (-not (Test-Path -LiteralPath $PrivateKeyPemPath)) {
        throw "Private key PEM not found: $PrivateKeyPemPath"
    }
    $privPemContent = [System.IO.File]::ReadAllText($PrivateKeyPemPath)
} elseif (-not [string]::IsNullOrWhiteSpace($env:HELIOS_SIGNING_KEY_PEM)) {
    $privPemContent = $env:HELIOS_SIGNING_KEY_PEM
} else {
    throw 'Provide -PrivateKeyPemPath or set HELIOS_SIGNING_KEY_PEM environment variable.'
}

if ([string]::IsNullOrWhiteSpace($ArtifactsDir)) {
    $ArtifactsDir = Split-Path -Parent (Resolve-Path -LiteralPath $ManifestPath).Path
}

$manifestJson = [System.IO.File]::ReadAllText($ManifestPath) | ConvertFrom-Json
$ecdsa = [System.Security.Cryptography.ECDsa]::Create()
try {
    $ecdsa.ImportFromPem($privPemContent)
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try {
        $signedCount = 0
        foreach ($prop in $manifestJson.packages.PSObject.Properties) {
            $pkg = $prop.Value
            $fileName = [System.IO.Path]::GetFileName($pkg.url)
            $zipPath = Join-Path $ArtifactsDir $fileName
            if (-not (Test-Path -LiteralPath $zipPath)) {
                Write-Warning "Skipping '$($prop.Name)': file not found at $zipPath"
                continue
            }
            $bytes = [System.IO.File]::ReadAllBytes($zipPath)
            $hash = [System.BitConverter]::ToString($sha.ComputeHash($bytes)).Replace('-', '').ToLowerInvariant()
            $sigBytes = $ecdsa.SignData($bytes, [System.Security.Cryptography.HashAlgorithmName]::SHA256)
            $sigB64 = [Convert]::ToBase64String($sigBytes)

            $pkg.sha256 = $hash
            if ($pkg.PSObject.Properties.Name -contains 'signatureEcdsaBase64') {
                $pkg.signatureEcdsaBase64 = $sigB64
            } else {
                $pkg | Add-Member -NotePropertyName 'signatureEcdsaBase64' -NotePropertyValue $sigB64
            }
            $signedCount++
            Write-Host "Signed $($prop.Name) ($fileName): sha256=$hash" -ForegroundColor Green
        }
        $updated = $manifestJson | ConvertTo-Json -Depth 8
        [System.IO.File]::WriteAllText($ManifestPath, $updated, [System.Text.UTF8Encoding]::new($false))
        Write-Host "Updated $ManifestPath ($signedCount package(s) signed)." -ForegroundColor Cyan
    } finally {
        $sha.Dispose()
    }
} finally {
    $ecdsa.Dispose()
}
