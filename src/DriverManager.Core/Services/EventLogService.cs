using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class EventLogService : IEventLogService
{
    private readonly Func<DateTime?, DateTime?, IReadOnlyList<EventLevel>, int, IEnumerable<EventLogEntry>> _query;

    public EventLogService(
        Func<DateTime?, DateTime?, IReadOnlyList<EventLevel>, int, IEnumerable<EventLogEntry>> query)
    {
        _query = query;
    }

    public async Task<Result<IReadOnlyList<EventLogEntry>>> QueryRecentAsync(
        DateTime? since = null, DateTime? until = null,
        IReadOnlyList<EventLevel>? levels = null,
        int maxResults = 500,
        CancellationToken ct = default)
    {
        try
        {
            return await Task.Run(() =>
            {
                ct.ThrowIfCancellationRequested();
                var entries = _query(since, until, levels ?? Array.Empty<EventLevel>(), maxResults).ToList();
                ct.ThrowIfCancellationRequested();
                return Result<IReadOnlyList<EventLogEntry>>.Success((IReadOnlyList<EventLogEntry>)entries);
            }, ct);
        }
        catch (OperationCanceledException)
        {
            return Result<IReadOnlyList<EventLogEntry>>.Failure("Operación cancelada por el usuario.");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<EventLogEntry>>.Failure(ex.Message);
        }
    }
}
