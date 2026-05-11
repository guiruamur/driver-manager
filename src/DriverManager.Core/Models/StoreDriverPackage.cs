namespace DriverManager.Core.Models;

public sealed class StoreDriverPackage : DriverInfo
{
    public required string OemInfName { get; init; }       // "oem47.inf"
    public required string OriginalInfName { get; init; }  // "nvlt.inf"
    public string? ClassGuid { get; init; }
    public string? ClassName { get; init; }
    public long SizeBytes { get; init; }
    public bool IsDuplicate { get; init; }
    public bool IsCandidateForCleanup { get; init; }
}
