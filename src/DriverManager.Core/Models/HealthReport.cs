namespace DriverManager.Core.Models;

public sealed class HealthReport
{
    public int TotalPnpDrivers { get; init; }
    public int TotalStorePackages { get; init; }
    public int TotalKernelDrivers { get; init; }
    public int TotalPrinterDrivers { get; init; }
    public int DevicesWithError { get; init; }
    public int UnsignedDrivers { get; init; }
    public int DuplicatePackages { get; init; }
    public int ResourceConflicts { get; init; }
    public long DriverStoreBytes { get; init; }
    public DateTime GeneratedAt { get; init; }
}
