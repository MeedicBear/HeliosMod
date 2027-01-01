using System.Text;
using System.Text.Json;
using HeliosMod.Core.Configuration;
using Microsoft.Extensions.Options;

namespace HeliosMod.Core.Logging;

public sealed record AuditEntry(
    DateTimeOffset TimestampUtc,
    string SenderId,
    string SenderName,
    bool IsConsole,
    string Command,
    string RawInput,
    string? Permission,
    bool Permitted,
    bool Succeeded,
    string? Error);

/// <summary>
/// Writes structured JSONL audit records for privileged commands with automatic size-based rotation.
/// </summary>
public sealed class AuditLogService(IOptions<DaemonConfig> config)
{
    private readonly object _lock = new();

    public string AuditFilePath => Path.Combine(config.Value.LogsDirectory, "audit.log");

    public void Record(AuditEntry entry)
    {
        var cfg = config.Value;
        if (!cfg.AuditLogEnabled) return;

        var line = JsonSerializer.Serialize(entry) + Environment.NewLine;
        lock (_lock)
        {
            try
            {
                var dir = Path.GetDirectoryName(AuditFilePath);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                RotateIfNeeded(AuditFilePath, Math.Max(64 * 1024, cfg.MaxLogFileSizeBytes), Math.Max(1, cfg.MaxRetainedLogFiles));
                File.AppendAllText(AuditFilePath, line, new UTF8Encoding(false));
            }
            catch
            {
                // Audit logging must never disrupt command execution.
            }
        }
    }

    public static void RotateIfNeeded(string filePath, long maxBytes, int maxFiles)
    {
        if (!File.Exists(filePath)) return;
        var info = new FileInfo(filePath);
        if (info.Length < maxBytes) return;

        for (var i = maxFiles; i >= 1; i--)
        {
            var src = i == 1 ? filePath : $"{filePath}.{i - 1}";
            var dst = $"{filePath}.{i}";
            if (!File.Exists(src)) continue;
            if (i == maxFiles && File.Exists(dst))
            {
                File.Delete(dst);
            }
            File.Move(src, dst, overwrite: true);
        }
    }
}
