using System.IO.Compression;

namespace HeliosMod.Core.Ops;

public sealed record BackupEntry(string FilePath, string FileName, long SizeBytes, DateTimeOffset CreatedAtUtc);
public sealed record BackupResult(string BackupPath, long FileSizeBytes, int PrunedCount);

/// <summary>
/// Creates timestamped zip backups of Icarus prospect JSON saves and prunes old archives.
/// </summary>
public sealed class ProspectBackupService
{
    public BackupResult CreateBackup(string sourceDirectory, string backupDirectory, int maxBackupsToKeep = 10, string? label = null)
    {
        if (!Directory.Exists(sourceDirectory))
        {
            throw new DirectoryNotFoundException($"Prospect source directory not found: {sourceDirectory}");
        }

        Directory.CreateDirectory(backupDirectory);

        var stamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fff");
        var sanitizedLabel = SanitizeLabel(label);
        var baseName = string.IsNullOrEmpty(sanitizedLabel) ? $"prospects-{stamp}" : $"prospects-{stamp}-{sanitizedLabel}";
        var archivePath = Path.Combine(backupDirectory, $"{baseName}.zip");
        var suffix = 1;
        while (File.Exists(archivePath))
        {
            archivePath = Path.Combine(backupDirectory, $"{baseName}-{suffix++}.zip");
        }

        var tempArchivePath = $"{archivePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            ZipFile.CreateFromDirectory(sourceDirectory, tempArchivePath, CompressionLevel.Optimal, includeBaseDirectory: false);
            File.Move(tempArchivePath, archivePath, overwrite: true);
        }
        catch
        {
            try { if (File.Exists(tempArchivePath)) File.Delete(tempArchivePath); } catch { }
            throw;
        }
        var info = new FileInfo(archivePath);

        var pruned = 0;
        if (maxBackupsToKeep > 0)
        {
            var archives = ListBackups(backupDirectory);
            foreach (var old in archives.Skip(maxBackupsToKeep))
            {
                File.Delete(old.FilePath);
                pruned++;
            }
        }

        return new BackupResult(archivePath, info.Length, pruned);
    }

    public IReadOnlyList<BackupEntry> ListBackups(string backupDirectory)
    {
        if (!Directory.Exists(backupDirectory))
        {
            return [];
        }

        return Directory.EnumerateFiles(backupDirectory, "prospects-*.zip")
            .Select(path =>
            {
                var fi = new FileInfo(path);
                return new BackupEntry(fi.FullName, fi.Name, fi.Length, fi.CreationTimeUtc);
            })
            // Filenames embed UTC timestamps (yyyyMMdd-HHmmss-fff), ensuring deterministic ordering on Linux too.
            .OrderByDescending(e => e.FileName, StringComparer.OrdinalIgnoreCase)
            .ThenByDescending(e => e.CreatedAtUtc)
            .ToList();
    }

    private static string SanitizeLabel(string? label)
    {
        if (string.IsNullOrWhiteSpace(label)) return string.Empty;
        var chars = label.Trim()
            .Where(c => char.IsAsciiLetterOrDigit(c) || c == '-' || c == '_')
            .Take(32)
            .ToArray();
        return new string(chars);
    }
}
