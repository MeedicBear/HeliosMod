namespace HeliosMod.Core.Configuration;

public sealed class DaemonConfig
{
    public const string SectionName = "Helios";

    public string BridgeUrl { get; set; } = "ws://127.0.0.1:27845/bridge";
    public string BridgeAuthToken { get; set; } = "dev-helios-token";
    public int ReconnectDelayMs { get; set; } = 2000;
    public int RpcTimeoutMs { get; set; } = 5000;
    public string PluginsDirectory { get; set; } = "plugins";
    public string DataDirectory { get; set; } = "configs";
    public string PermissionsFile { get; set; } = "permissions.json";
    public string CommandPrefix { get; set; } = "/";
    public bool AdminApiEnabled { get; set; } = true;
    public string AdminApiUrl { get; set; } = "http://127.0.0.1:27846/";
    public string AdminApiToken { get; set; } = "dev-admin-token";
    public string ProspectsDirectory { get; set; } = "";
    public string BackupsDirectory { get; set; } = "backups";
    public int MaxBackupsToKeep { get; set; } = 15;
    public string DataPakPath { get; set; } = "";
    public bool WatchPluginsForChanges { get; set; } = false;
    public bool AuditLogEnabled { get; set; } = true;
    public string LogsDirectory { get; set; } = "logs";
    public long MaxLogFileSizeBytes { get; set; } = 5 * 1024 * 1024;
    public int MaxRetainedLogFiles { get; set; } = 5;
    public ScheduledBackupConfig ScheduledBackups { get; set; } = new();
    public ScheduledRestartConfig ScheduledRestarts { get; set; } = new();
    public AutoUpdateConfig AutoUpdate { get; set; } = new();
}

public sealed class ScheduledBackupConfig
{
    public bool Enabled { get; set; } = false;
    public int IntervalMinutes { get; set; } = 60;
    public int MaxBackupsToKeep { get; set; } = 24;
    public bool NotifyPlayers { get; set; } = true;
}

public sealed class ScheduledRestartConfig
{
    public bool Enabled { get; set; } = false;
    public double IntervalHours { get; set; } = 0;
    public List<string> DailyUtcTimes { get; set; } = [];
    public List<int> WarningMinutes { get; set; } = [15, 10, 5, 3, 1];
    public bool SaveBeforeRestart { get; set; } = true;
    public string Reason { get; set; } = "Scheduled server restart";
}

public sealed class AutoUpdateConfig
{
    /// <summary>Off | Notify | SignaturesOnly | Full</summary>
    public string Mode { get; set; } = "Notify";
    public string ManifestUrl { get; set; } = "";
    public string Channel { get; set; } = "stable";
    public bool CheckOnStartup { get; set; } = true;
    public int CheckIntervalMinutes { get; set; } = 360;
    public bool RequireSignature { get; set; } = false;
    public string TrustedPublicKeyPem { get; set; } = "";
}
