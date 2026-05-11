namespace DriverManager.Core.Models;

public enum ServiceStartMode
{
    Boot = 0,
    System = 1,
    Auto = 2,
    Manual = 3,
    Disabled = 4,
    Unknown = 5
}

public sealed class KernelDriver : DriverInfo
{
    public required string ServiceName { get; init; }
    public string? DisplayName { get; init; }
    public string? BinaryPath { get; init; }
    public ServiceStartMode StartMode { get; init; } = ServiceStartMode.Unknown;
    public string? ServiceType { get; init; }
}
