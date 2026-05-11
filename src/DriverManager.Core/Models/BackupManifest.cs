namespace DriverManager.Core.Models;

public sealed class BackupManifest
{
    public required string Timestamp { get; init; }
    public required string OemInfName { get; init; }
    public string? OriginalInfName { get; init; }
    public string? Provider { get; init; }
    public string? Version { get; init; }
    public string? ClassName { get; init; }
    public IReadOnlyList<string> HardwareIds { get; init; } = [];
    public required string Reason { get; init; }
    public required string FolderPath { get; init; }
}
