using DriverManager.Core.Models;

namespace DriverManager.Os.EventLog;

public interface IEventLogReaderAdapter
{
    IEnumerable<EventLogEntry> Query(EventLogQuery query);
}

public sealed class EventLogQuery
{
    public DateTime? Since { get; init; }
    public DateTime? Until { get; init; }
    public IReadOnlyList<EventLevel> Levels { get; init; } = [];
    public int MaxResults { get; init; } = 500;
}
