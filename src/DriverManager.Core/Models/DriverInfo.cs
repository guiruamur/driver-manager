namespace DriverManager.Core.Models;

public abstract class DriverInfo
{
    public required string Name { get; init; }
    public string? Provider { get; init; }
    public string? Version { get; init; }
    public DateTime? Date { get; init; }
    public SignatureStatus Signature { get; init; } = SignatureStatus.Unknown;
    public string? Signer { get; init; }
    public DriverStatus Status { get; init; } = DriverStatus.Unknown;
}
