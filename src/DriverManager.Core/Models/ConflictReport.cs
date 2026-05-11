namespace DriverManager.Core.Models;

public enum ConflictKind
{
    DeviceError,
    DuplicatePackage,
    UnsignedDriver,
    ResourceConflict
}

public sealed class ConflictItem
{
    public required ConflictKind Kind { get; init; }
    public required string Subject { get; init; }       // device name / package name
    public required string Description { get; init; }
    public string? RecommendedAction { get; init; }
    public string? IdentifierForFix { get; init; }     // e.g. oemNN.inf or DeviceInstanceId
}

public sealed class ConflictReport
{
    public IReadOnlyList<ConflictItem> Items { get; init; } = [];
    public DateTime GeneratedAt { get; init; }
    public int Count => Items.Count;
}
