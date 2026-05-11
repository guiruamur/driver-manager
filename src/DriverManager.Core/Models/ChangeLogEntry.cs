namespace DriverManager.Core.Models;

public enum ChangeAction
{
    Install,
    Uninstall,
    BackupManual,
    BackupAutomatic,
    Restore,
    DeleteBackup,
    RestorePointCreated
}

public enum ChangeResult
{
    Success,
    Failure,
    Cancelled
}

public sealed class ChangeLogEntry
{
    public required string Ts { get; init; }            // ISO 8601 UTC
    public required ChangeAction Action { get; init; }
    public required string Target { get; init; }
    public string? Backup { get; init; }
    public required ChangeResult Result { get; init; }
    public long DurationMs { get; init; }
    public string? Detail { get; init; }
}
