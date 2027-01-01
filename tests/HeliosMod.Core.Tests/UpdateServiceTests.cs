using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HeliosMod.Core.Configuration;
using HeliosMod.Core.Ops;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace HeliosMod.Core.Tests;

public sealed class UpdateServiceTests
{
    [Fact]
    public void CompareSemVer_HandlesMajorMinorPatchAndPrefixes()
    {
        Assert.True(UpdateService.CompareSemVer("1.0.1", "1.0.0") > 0);
        Assert.True(UpdateService.CompareSemVer("v2.0.0", "1.9.9") > 0);
        Assert.Equal(0, UpdateService.CompareSemVer("v1.2.3-beta", "1.2.3"));
        Assert.True(UpdateService.CompareSemVer("1.0.0", "1.1.0") < 0);
    }

    [Fact]
    public async Task SignaturesUpdate_VerifiesSha256CreatesBackupAndRejectsMismatch()
    {
        var root = Path.Combine(Path.GetTempPath(), $"helios-upd-sig-{Guid.NewGuid():N}");
        var repoDir = Path.Combine(root, "repo");
        var heliosDir = Path.Combine(root, "helios");
        Directory.CreateDirectory(repoDir);
        Directory.CreateDirectory(heliosDir);

        try
        {
            await File.WriteAllTextAsync(Path.Combine(heliosDir, "signatures.json"), "{\"signatures\":{\"old\":{}}}");
            await File.WriteAllTextAsync(Path.Combine(heliosDir, "signatures.cache.json"), "{\"exeFingerprint\":\"old\"}");

            var newSigBytes = Encoding.UTF8.GetBytes("{\"serverBuild\":\"999\",\"signatures\":{\"GUObjectArray\":{\"pattern\":\"AA BB\"}}}");
            var sigHash = Convert.ToHexStringLower(SHA256.HashData(newSigBytes));
            await File.WriteAllBytesAsync(Path.Combine(repoDir, "signatures.json"), newSigBytes);

            var manifestPath = Path.Combine(repoDir, "helios-manifest.json");
            await File.WriteAllTextAsync(manifestPath, JsonSerializer.Serialize(new
            {
                schemaVersion = 1,
                channel = "stable",
                version = "1.0.0",
                signatures = new { serverBuild = "999", url = "signatures.json", sha256 = sigHash },
                packages = new { }
            }));

            var cfg = Options.Create(new DaemonConfig
            {
                AutoUpdate = new AutoUpdateConfig { Mode = "SignaturesOnly", ManifestUrl = new Uri(manifestPath).AbsoluteUri }
            });
            var svc = new UpdateService(cfg, NullLogger<UpdateService>.Instance, heliosDir, "1.0.0");

            var check = await svc.CheckForUpdatesAsync();
            Assert.True(check.Checked);
            Assert.False(check.UpdateAvailable);
            Assert.True(check.SignaturesUpdateAvailable);

            var res = await svc.StageUpdateAsync(signaturesOnly: true);
            Assert.True(res.Succeeded);
            Assert.True(File.Exists(Path.Combine(heliosDir, "signatures.json.bak")));
            Assert.False(File.Exists(Path.Combine(heliosDir, "signatures.cache.json")));
            Assert.Contains("AA BB", await File.ReadAllTextAsync(Path.Combine(heliosDir, "signatures.json")));

            // Tamper with signatures.json -> SHA-256 mismatch MUST reject.
            await File.WriteAllTextAsync(Path.Combine(repoDir, "signatures.json"), "{\"signatures\":{\"tampered\":{}}}");
            var badRes = await svc.StageUpdateAsync(signaturesOnly: true);
            Assert.False(badRes.Succeeded);
            Assert.Contains("SHA-256 mismatch", badRes.Message);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    [Fact]
    public async Task FullStage_CopiesOnlyAllowlistedArtifactsAndEnforcesEcdsaSignature()
    {
        var root = Path.Combine(Path.GetTempPath(), $"helios-upd-full-{Guid.NewGuid():N}");
        var repoDir = Path.Combine(root, "repo");
        var zipSrcDir = Path.Combine(root, "zipsrc");
        var heliosDir = Path.Combine(root, "helios");
        Directory.CreateDirectory(repoDir);
        Directory.CreateDirectory(heliosDir);

        try
        {
            // Populate fake release zip containing both allowed AND forbidden user files.
            void Put(string rel, string content)
            {
                var p = Path.Combine(zipSrcDir, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(p)!);
                File.WriteAllText(p, content);
            }
            Put("dwmapi.dll", "DO-NOT-STAGE");
            Put("helios_bridge.dll", "NEW-BRIDGE");
            Put("helios/signatures.json", "{\"signatures\":{}}");
            Put("helios/appsettings.json", "DO-NOT-OVERWRITE");
            Put("helios/bridge.json", "DO-NOT-OVERWRITE");
            Put("helios/permissions.json", "DO-NOT-OVERWRITE");
            Put("helios/configs/helios.teleport-home/homes.json", "DO-NOT-OVERWRITE");
            Put("helios/daemon/HeliosMod.Daemon.dll", "NEW-DAEMON");
            Put("helios/daemon/appsettings.json", "DO-NOT-OVERWRITE");
            Put("helios/daemon-linux/HeliosMod.Daemon", "NEW-LINUX-DAEMON");
            Put("helios/daemon-linux/appsettings.json", "DO-NOT-OVERWRITE");
            Put("helios/plugins/core-admin/HeliosMod.Plugin.CoreAdmin.dll", "NEW-PLUGIN");

            var zipPath = Path.Combine(repoDir, "release.zip");
            ZipFile.CreateFromDirectory(zipSrcDir, zipPath);
            var zipBytes = await File.ReadAllBytesAsync(zipPath);
            var zipHash = Convert.ToHexStringLower(SHA256.HashData(zipBytes));

            using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            var pubPem = ecdsa.ExportSubjectPublicKeyInfoPem();
            var sigB64 = Convert.ToBase64String(ecdsa.SignData(zipBytes, HashAlgorithmName.SHA256));

            var pkgKey = OperatingSystem.IsWindows() ? "managed-win64" : "pterodactyl";
            var daemonFolder = OperatingSystem.IsWindows() ? "daemon" : "daemon-linux";
            var manifestPath = Path.Combine(repoDir, "helios-manifest.json");
            var manifestObj = new
            {
                schemaVersion = 1,
                channel = "stable",
                version = "1.2.0",
                packages = new Dictionary<string, object>
                {
                    [pkgKey] = new { url = "release.zip", sha256 = zipHash, signatureEcdsaBase64 = sigB64 }
                }
            };
            await File.WriteAllTextAsync(manifestPath, JsonSerializer.Serialize(manifestObj));

            // 1) Wrong ECDSA key MUST fail!
            using var wrongKey = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            var badCfg = Options.Create(new DaemonConfig
            {
                AutoUpdate = new AutoUpdateConfig
                {
                    Mode = "Full",
                    ManifestUrl = new Uri(manifestPath).AbsoluteUri,
                    RequireSignature = true,
                    TrustedPublicKeyPem = wrongKey.ExportSubjectPublicKeyInfoPem()
                }
            });
            var badSvc = new UpdateService(badCfg, NullLogger<UpdateService>.Instance, heliosDir, "1.0.0");
            var badStage = await badSvc.StageUpdateAsync();
            Assert.False(badStage.Succeeded);
            Assert.Contains("ECDSA signature verification FAILED", badStage.Message);

            // 2) Valid ECDSA key succeeds and stages ONLY allowlisted artifacts.
            var goodCfg = Options.Create(new DaemonConfig
            {
                AutoUpdate = new AutoUpdateConfig
                {
                    Mode = "Full",
                    ManifestUrl = new Uri(manifestPath).AbsoluteUri,
                    RequireSignature = true,
                    TrustedPublicKeyPem = pubPem
                }
            });
            var goodSvc = new UpdateService(goodCfg, NullLogger<UpdateService>.Instance, heliosDir, "1.0.0");
            var stage = await goodSvc.StageUpdateAsync();
            Assert.True(stage.Succeeded);
            Assert.True(stage.RestartRequired);
            Assert.Equal("1.2.0", stage.StagedVersion);

            var pending = Path.Combine(heliosDir, "updates", "pending");
            Assert.True(File.Exists(Path.Combine(pending, "ready.flag")));
            Assert.True(File.Exists(Path.Combine(pending, "helios_bridge.dll")));
            Assert.True(File.Exists(Path.Combine(pending, "helios", "signatures.json")));
            Assert.True(Directory.Exists(Path.Combine(pending, "helios", daemonFolder)));
            Assert.True(File.Exists(Path.Combine(pending, "helios", "plugins", "core-admin", "HeliosMod.Plugin.CoreAdmin.dll")));

            // Forbidden files must NEVER be staged!
            Assert.False(File.Exists(Path.Combine(pending, "dwmapi.dll")));
            Assert.False(File.Exists(Path.Combine(pending, "helios", "appsettings.json")));
            Assert.False(File.Exists(Path.Combine(pending, "helios", "bridge.json")));
            Assert.False(File.Exists(Path.Combine(pending, "helios", "permissions.json")));
            Assert.False(File.Exists(Path.Combine(pending, "helios", daemonFolder, "appsettings.json")));
            Assert.False(Directory.Exists(Path.Combine(pending, "helios", "configs")));

            // Rollback returns false without rollback/, true once rollback/ exists.
            Assert.False(await goodSvc.RequestRollbackAsync());
            Directory.CreateDirectory(Path.Combine(heliosDir, "updates", "rollback"));
            Assert.True(await goodSvc.RequestRollbackAsync());
            Assert.True(File.Exists(Path.Combine(heliosDir, "updates", "force_rollback.flag")));
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }
}
