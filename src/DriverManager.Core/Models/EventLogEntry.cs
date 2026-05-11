namespace DriverManager.Core.Models;

public enum EventLevel
{
    Critical = 1,
    Error = 2,
    Warning = 3,
    Information = 4,
    Verbose = 5,
    Unknown = 0
}

public sealed class EventLogEntry
{
    public required DateTime Timestamp { get; init; }
    public EventLevel Level { get; init; } = EventLevel.Unknown;
    public required string LogName { get; init; }
    public required string ProviderName { get; init; }
    public int EventId { get; init; }
    public string? Message { get; init; }
    public string? RelatedDevice { get; init; }
}
