namespace DriverManager.Core.Models;

public sealed record DiscoveredInf(
    string FullPath,
    string FileName,
    string? ClassName,
    string? Version);
