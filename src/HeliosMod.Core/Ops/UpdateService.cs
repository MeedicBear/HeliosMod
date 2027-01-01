using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using HeliosMod.Core.Configuration;
using HeliosMod.Protocol.Rpc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HeliosMod.Core.Ops;

public sealed class UpdateManifest
{
    [JsonPropertyName("schemaVersion")] public int SchemaVersion { get; set; } = 1;
    [JsonPropertyName("channel")] public string Channel { get; set; } = "stable";
    [JsonPropertyName("version")] public string Version { get; set; } = "1.0.0";
    [JsonPropertyName("publishedAtUtc")] public DateTimeOffset? PublishedAtUtc { get; set; }
    [JsonPropertyName("releaseNotes")] public string? ReleaseNotes { get; set; }
    [JsonPropertyName("signatures")] public ManifestSignatureAsset? Signatures { get; set; }
    [JsonPropertyName("packages")] public Dictionary<string, ManifestPackageAsset> Packages { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class ManifestSignatureAsset
{
    [JsonPropertyName("serverBuild")] public string? ServerBuild { get; set; }
    [JsonPropertyName("url")] public string Url { get; set; } = "";
    [JsonPropertyName("sha256")] public string Sha256 { get; set; } = "";
}

public sealed class ManifestPackageAsset
{
    [JsonPropertyName("url")] public string Url { get; set; } = "";
    [JsonPropertyName("sha256")] public string Sha256 { get; set; } = "";
    [JsonPropertyName("signatureEcdsaBase64")] public string? SignatureEcdsaBase64 { get; set; }
}

/// <summary>
/// Checks release manifests, verifies SHA-256 (and optional ECDSA P-256) signatures, hot-updates
/// signatures.json, and stages full HeliosMod updates for pre-load atomic swap by dwmapi.dll
/// (Windows) or the Pterodactyl egg startup script (Linux/Wine).
/// Never overwrites user configs, permissions.json, appsettings.json, bridge.json, or backups.
/// </summary>
public sealed class UpdateService
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private static readonly HttpClient SharedHttp = new()
    {
        Timeout = TimeSpan.FromMinutes(3)
    };

    private readonly DaemonConfig _config;
    private readonly string _heliosRoot;
    private readonly string _currentVersion;
    private readonly ILogger<UpdateService> _logger;
    private readonly SemaphoreSlim _opLock = new(1, 1);

    private UpdateManifest? _lastManifest;
    private DateTimeOffset? _lastCheckedUtc;
    private string _lastMessage = "Not checked yet.";

    public UpdateService(
        IOptions<DaemonConfig> config,
        ILogger<UpdateService> logger,
        string? heliosRootOverride = null,
        string? currentVersionOverride = null)
    {
        _config = config.Value;
        _logger = logger;
        _heliosRoot = string.IsNullOrWhiteSpace(heliosRootOverride)
            ? Directory.GetCurrentDirectory()
            : Path.GetFullPath(heliosRootOverride);
        _currentVersion = !string.IsNullOrWhiteSpace(currentVersionOverride)
            ? currentVersionOverride
            : ResolveCurrentVersion();
    }

    public string CurrentVersion => _currentVersion;

    public UpdateStatusInfo GetStatus()
    {
        var upd = _config.AutoUpdate ?? new AutoUpdateConfig();
        var updatesDir = Path.Combine(_heliosRoot, "updates");
        var pendingMeta = Path.Combine(updatesDir, "pending", "pending.json");
        var readyFlag = Path.Combine(updatesDir, "pending", "ready.flag");
        string? pendingVer = null;

        if (File.Exists(readyFlag) && File.Exists(pendingMeta))
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(pendingMeta));
                if (doc.RootElement.TryGetProperty("version", out var vp))
                {
                    pendingVer = vp.GetString();
                }
            }
            catch { pendingVer = "staged"; }
        }

        var rollbackAvailable = Directory.Exists(Path.Combine(updatesDir, "rollback"));
        return new UpdateStatusInfo(
            _currentVersion,
            upd.Mode,
            upd.Channel,
            upd.ManifestUrl,
            _lastManifest?.Version,
            pendingVer,
            rollbackAvailable,
            _lastCheckedUtc,
            _lastMessage);
    }

    public async Task<UpdateCheckResult> CheckForUpdatesAsync(CancellationToken ct = default)
    {
        var upd = _config.AutoUpdate ?? new AutoUpdateConfig();
        if (string.IsNullOrWhiteSpace(upd.ManifestUrl))
        {
            _lastMessage = "AutoUpdate:ManifestUrl is not configured.";
            return new UpdateCheckResult(false, false, false, _currentVersion, null, null, _lastMessage);
        }

        await _opLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            var manifestBytes = await FetchBytesAsync(upd.ManifestUrl, ct).ConfigureAwait(false);
            var manifest = JsonSerializer.Deserialize<UpdateManifest>(manifestBytes, JsonOpts)
                ?? throw new InvalidDataException("Manifest JSON deserialized to null.");

            _lastManifest = manifest;
            _lastCheckedUtc = DateTimeOffset.UtcNow;

            var pkgAvailable = CompareSemVer(manifest.Version, _currentVersion) > 0;
            var sigAvailable = await IsSignatureUpdateAvailableAsync(manifest.Signatures, ct).ConfigureAwait(false);

            if (pkgAvailable)
            {
                _lastMessage = $"Update v{manifest.Version} available (current v{_currentVersion}).";
            }
            else if (sigAvailable)
            {
                _lastMessage = $"Updated signatures.json available (build {manifest.Signatures?.ServerBuild ?? "latest"}).";
            }
            else
            {
                _lastMessage = $"Up to date (v{_currentVersion}).";
            }

            return new UpdateCheckResult(true, pkgAvailable, sigAvailable, _currentVersion, manifest.Version, manifest.ReleaseNotes, _lastMessage);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _lastCheckedUtc = DateTimeOffset.UtcNow;
            _lastMessage = $"Update check failed: {ex.Message}";
            _logger.LogWarning("Update check failed: {Message}", ex.Message);
            return new UpdateCheckResult(false, false, false, _currentVersion, null, null, _lastMessage);
        }
        finally
        {
            _opLock.Release();
        }
    }

    public async Task<UpdateStageResult> StageUpdateAsync(bool signaturesOnly = false, CancellationToken ct = default)
    {
        var upd = _config.AutoUpdate ?? new AutoUpdateConfig();
        if (string.IsNullOrWhiteSpace(upd.ManifestUrl))
        {
            return new UpdateStageResult(false, false, null, "AutoUpdate:ManifestUrl is not configured.");
        }

        await _opLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            var manifestUri = new Uri(upd.ManifestUrl);
            var manifestBytes = await FetchBytesAsync(upd.ManifestUrl, ct).ConfigureAwait(false);
            var manifest = JsonSerializer.Deserialize<UpdateManifest>(manifestBytes, JsonOpts)
                ?? throw new InvalidDataException("Manifest JSON deserialized to null.");
            _lastManifest = manifest;
            _lastCheckedUtc = DateTimeOffset.UtcNow;

            if (signaturesOnly)
            {
                return await ApplySignaturesUpdateLockedAsync(manifest, manifestUri, ct).ConfigureAwait(false);
            }
            return await StageFullPackageLockedAsync(manifest, manifestUri, upd, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _lastMessage = $"Update failed: {ex.Message}";
            _logger.LogWarning("Update failed: {Message}", ex.Message);
            return new UpdateStageResult(false, false, null, _lastMessage);
        }
        finally
        {
            _opLock.Release();
        }
    }

    public Task<bool> RequestRollbackAsync(CancellationToken ct = default)
    {
        var updatesDir = Path.Combine(_heliosRoot, "updates");
        var rollbackDir = Path.Combine(updatesDir, "rollback");
        if (!Directory.Exists(rollbackDir))
        {
            return Task.FromResult(false);
        }

        Directory.CreateDirectory(updatesDir);
        File.WriteAllText(Path.Combine(updatesDir, "force_rollback.flag"), "requested\n");
        _lastMessage = "Rollback armed; restart server to revert to previous version.";
        _logger.LogWarning("{Message}", _lastMessage);
        return Task.FromResult(true);
    }

    private async Task<UpdateStageResult> ApplySignaturesUpdateLockedAsync(UpdateManifest manifest, Uri manifestUri, CancellationToken ct)
    {
        if (manifest.Signatures is null || string.IsNullOrWhiteSpace(manifest.Signatures.Url))
        {
            return new UpdateStageResult(false, false, null, "Manifest does not contain a signatures.json entry.");
        }

        var url = ResolveAssetUrl(manifestUri, manifest.Signatures.Url);
        var bytes = await FetchBytesAsync(url, ct).ConfigureAwait(false);
        VerifySha256(bytes, manifest.Signatures.Sha256, "signatures.json");

        using (var doc = JsonDocument.Parse(bytes))
        {
            if (!doc.RootElement.TryGetProperty("signatures", out _))
            {
                throw new InvalidDataException("Downloaded signatures.json is missing the 'signatures' object.");
            }
        }

        var targetPath = Path.Combine(_heliosRoot, "signatures.json");
        var backupPath = targetPath + ".bak";
        var tempPath = targetPath + $".{Guid.NewGuid():N}.tmp";
        await File.WriteAllBytesAsync(tempPath, bytes, ct).ConfigureAwait(false);
        if (File.Exists(targetPath))
        {
            File.Copy(targetPath, backupPath, overwrite: true);
        }
        File.Move(tempPath, targetPath, overwrite: true);

        // Drop cached PDB RVAs so next boot re-evaluates fresh AOB patterns first.
        var cachePath = Path.Combine(_heliosRoot, "signatures.cache.json");
        if (File.Exists(cachePath))
        {
            File.Delete(cachePath);
        }

        _lastMessage = $"Updated signatures.json ({manifest.Signatures.ServerBuild ?? manifest.Version}). Restart server to apply.";
        _logger.LogInformation("{Message}", _lastMessage);
        return new UpdateStageResult(true, true, $"sigs-{manifest.Signatures.ServerBuild ?? manifest.Version}", _lastMessage);
    }

    private async Task<UpdateStageResult> StageFullPackageLockedAsync(UpdateManifest manifest, Uri manifestUri, AutoUpdateConfig upd, CancellationToken ct)
    {
        var platformKey = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "managed-win64" : "pterodactyl";
        if (!manifest.Packages.TryGetValue(platformKey, out var pkg) || string.IsNullOrWhiteSpace(pkg.Url))
        {
            return new UpdateStageResult(false, false, null, $"Manifest does not contain package '{platformKey}'.");
        }

        var url = ResolveAssetUrl(manifestUri, pkg.Url);
        var zipBytes = await FetchBytesAsync(url, ct).ConfigureAwait(false);
        VerifySha256(zipBytes, pkg.Sha256, platformKey);

        if (upd.RequireSignature)
        {
            VerifyEcdsaSignature(zipBytes, pkg.SignatureEcdsaBase64, upd.TrustedPublicKeyPem);
        }

        var updatesDir = Path.Combine(_heliosRoot, "updates");
        var pendingDir = Path.Combine(updatesDir, "pending");
        var tempExtract = Path.Combine(updatesDir, $"extract-{Guid.NewGuid():N}");
        var tempZip = Path.Combine(updatesDir, $"download-{Guid.NewGuid():N}.zip");
        Directory.CreateDirectory(updatesDir);

        try
        {
            await File.WriteAllBytesAsync(tempZip, zipBytes, ct).ConfigureAwait(false);
            ExtractZipSafely(tempZip, tempExtract);

            if (Directory.Exists(pendingDir))
            {
                Directory.Delete(pendingDir, recursive: true);
            }
            Directory.CreateDirectory(pendingDir);

            // Strict allowlist: copy ONLY updatable runtime artifacts; NEVER touch configs, permissions,
            // appsettings.json, bridge.json, backups, logs, or dwmapi.dll.
            CopyIfFileExists(Path.Combine(tempExtract, "helios_bridge.dll"), Path.Combine(pendingDir, "helios_bridge.dll"));
            CopyIfFileExists(Path.Combine(tempExtract, "helios", "signatures.json"), Path.Combine(pendingDir, "helios", "signatures.json"));

            var daemonFolder = platformKey == "managed-win64" ? "daemon" : "daemon-linux";
            var stagedDaemonSrc = Path.Combine(tempExtract, "helios", daemonFolder);
            if (Directory.Exists(stagedDaemonSrc))
            {
                CopyDirectory(stagedDaemonSrc, Path.Combine(pendingDir, "helios", daemonFolder), skipFileNames: ["appsettings.json"]);
            }

            var stagedPluginsSrc = Path.Combine(tempExtract, "helios", "plugins");
            if (Directory.Exists(stagedPluginsSrc))
            {
                CopyDirectory(stagedPluginsSrc, Path.Combine(pendingDir, "helios", "plugins"));
            }

            var pendingMeta = JsonSerializer.Serialize(new
            {
                version = manifest.Version,
                platform = platformKey,
                sha256 = pkg.Sha256,
                stagedAtUtc = DateTimeOffset.UtcNow
            }, JsonOpts);
            await File.WriteAllTextAsync(Path.Combine(pendingDir, "pending.json"), pendingMeta, ct).ConfigureAwait(false);

            // Write ready.flag LAST so dwmapi.dll / egg script only swaps fully staged updates.
            await File.WriteAllTextAsync(Path.Combine(pendingDir, "ready.flag"), $"{manifest.Version}\n", ct).ConfigureAwait(false);

            _lastMessage = $"Update v{manifest.Version} staged and verified. Restart server to apply (auto-rollback armed).";
            _logger.LogInformation("{Message}", _lastMessage);
            return new UpdateStageResult(true, true, manifest.Version, _lastMessage);
        }
        finally
        {
            TryDeleteFile(tempZip);
            TryDeleteDir(tempExtract);
        }
    }

    private async Task<bool> IsSignatureUpdateAvailableAsync(ManifestSignatureAsset? sigAsset, CancellationToken ct)
    {
        if (sigAsset is null || string.IsNullOrWhiteSpace(sigAsset.Sha256)) return false;
        var localPath = Path.Combine(_heliosRoot, "signatures.json");
        if (!File.Exists(localPath)) return true;
        var localBytes = await File.ReadAllBytesAsync(localPath, ct).ConfigureAwait(false);
        var localHash = Convert.ToHexStringLower(SHA256.HashData(localBytes));
        return !string.Equals(localHash, sigAsset.Sha256.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<byte[]> FetchBytesAsync(string url, CancellationToken ct)
    {
        var uri = new Uri(url);
        if (uri.IsFile)
        {
            return await File.ReadAllBytesAsync(uri.LocalPath, ct).ConfigureAwait(false);
        }
        if (uri.Scheme != Uri.UriSchemeHttps && !uri.IsLoopback)
        {
            throw new InvalidOperationException($"Refusing insecure update URL scheme '{uri.Scheme}'. Use https:// or file://.");
        }
        return await SharedHttp.GetByteArrayAsync(uri, ct).ConfigureAwait(false);
    }

    private static string ResolveAssetUrl(Uri manifestUri, string assetUrl)
    {
        if (Uri.TryCreate(assetUrl, UriKind.Absolute, out var abs))
        {
            return abs.ToString();
        }
        return new Uri(manifestUri, assetUrl).ToString();
    }

    private static void VerifySha256(byte[] data, string expectedHex, string label)
    {
        if (string.IsNullOrWhiteSpace(expectedHex))
        {
            throw new InvalidDataException($"Missing SHA-256 hash for '{label}' in manifest.");
        }
        var actual = Convert.ToHexStringLower(SHA256.HashData(data));
        var expected = expectedHex.Trim().ToLowerInvariant();
        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(actual), Encoding.ASCII.GetBytes(expected)))
        {
            throw new InvalidDataException($"SHA-256 mismatch for '{label}': expected {expected}, got {actual}.");
        }
    }

    private static void VerifyEcdsaSignature(byte[] data, string? signatureBase64, string? publicKeyPem)
    {
        if (string.IsNullOrWhiteSpace(publicKeyPem))
        {
            throw new InvalidDataException("RequireSignature is enabled, but TrustedPublicKeyPem is empty.");
        }
        if (string.IsNullOrWhiteSpace(signatureBase64))
        {
            throw new InvalidDataException("Release package is missing ECDSA signature.");
        }
        using var ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(publicKeyPem);
        var sig = Convert.FromBase64String(signatureBase64);
        if (!ecdsa.VerifyData(data, sig, HashAlgorithmName.SHA256))
        {
            throw new InvalidDataException("Release package ECDSA signature verification FAILED.");
        }
    }

    private static void ExtractZipSafely(string zipPath, string destinationDir)
    {
        Directory.CreateDirectory(destinationDir);
        var destFull = Path.GetFullPath(destinationDir) + Path.DirectorySeparatorChar;
        using var archive = ZipFile.OpenRead(zipPath);
        foreach (var entry in archive.Entries)
        {
            if (string.IsNullOrEmpty(entry.Name)) continue; // directory entry
            var target = Path.GetFullPath(Path.Combine(destinationDir, entry.FullName));
            if (!target.StartsWith(destFull, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException($"Blocked unsafe zip entry path: {entry.FullName}");
            }
            var parent = Path.GetDirectoryName(target);
            if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);
            entry.ExtractToFile(target, overwrite: true);
        }
    }

    private static void CopyIfFileExists(string src, string dst)
    {
        if (!File.Exists(src)) return;
        var parent = Path.GetDirectoryName(dst);
        if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);
        File.Copy(src, dst, overwrite: true);
    }

    private static void CopyDirectory(string srcDir, string dstDir, string[]? skipFileNames = null)
    {
        Directory.CreateDirectory(dstDir);
        foreach (var file in Directory.EnumerateFiles(srcDir))
        {
            var name = Path.GetFileName(file);
            if (skipFileNames is not null && skipFileNames.Contains(name, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }
            File.Copy(file, Path.Combine(dstDir, name), overwrite: true);
        }
        foreach (var sub in Directory.EnumerateDirectories(srcDir))
        {
            CopyDirectory(sub, Path.Combine(dstDir, Path.GetFileName(sub)), skipFileNames);
        }
    }

    public static int CompareSemVer(string? a, string? b)
    {
        static (int Major, int Minor, int Patch) Parse(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return (0, 0, 0);
            var clean = s.Trim().TrimStart('v', 'V');
            var dash = clean.IndexOfAny(['-', '+']);
            if (dash >= 0) clean = clean[..dash];
            var parts = clean.Split('.');
            int maj = parts.Length > 0 && int.TryParse(parts[0], out var m0) ? m0 : 0;
            int min = parts.Length > 1 && int.TryParse(parts[1], out var m1) ? m1 : 0;
            int pat = parts.Length > 2 && int.TryParse(parts[2], out var m2) ? m2 : 0;
            return (maj, min, pat);
        }
        var va = Parse(a);
        var vb = Parse(b);
        var c = va.Major.CompareTo(vb.Major);
        if (c != 0) return c;
        c = va.Minor.CompareTo(vb.Minor);
        return c != 0 ? c : va.Patch.CompareTo(vb.Patch);
    }

    private static string ResolveCurrentVersion()
    {
        var asm = Assembly.GetEntryAssembly() ?? typeof(UpdateService).Assembly;
        var info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(info))
        {
            var plus = info.IndexOf('+');
            return plus > 0 ? info[..plus] : info;
        }
        var v = asm.GetName().Version;
        return v is not null ? $"{v.Major}.{v.Minor}.{Math.Max(0, v.Build)}" : "1.0.0";
    }

    private static void TryDeleteFile(string path) { try { if (File.Exists(path)) File.Delete(path); } catch { } }
    private static void TryDeleteDir(string path) { try { if (Directory.Exists(path)) Directory.Delete(path, recursive: true); } catch { } }
}
