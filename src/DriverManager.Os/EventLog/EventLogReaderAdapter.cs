using System.Diagnostics.Eventing.Reader;
using DriverManager.Core.Models;
using CoreEventLevel = DriverManager.Core.Models.EventLevel;

namespace DriverManager.Os.EventLog;

public sealed class EventLogReaderAdapter : IEventLogReaderAdapter
{
    private static readonly string[] RelevantProviders =
    [
        "Microsoft-Windows-Kernel-PnP",
        "Microsoft-Windows-DriverFrameworks-UserMode",
        "Service Control Manager"
    ];

    public IEnumerable<EventLogEntry> Query(EventLogQuery query)
    {
        var providersClause = string.Join(" or ",
            RelevantProviders.Select(p => $"@Name='{p}'"));
        var levels = query.Levels.Count == 0
            ? new[] { CoreEventLevel.Critical, CoreEventLevel.Error, CoreEventLevel.Warning }
            : query.Levels.ToArray();
        var levelsClause = string.Join(" or ",
            levels.Select(l => $"Level={(int)l}"));

        var since = query.Since ?? DateTime.UtcNow.AddDays(-7);
        var until = query.Until ?? DateTime.UtcNow.AddSeconds(1);

        var xpath =
            $"*[System[Provider[{providersClause}] and ({levelsClause}) " +
            $"and TimeCreated[@SystemTime>='{since:o}' and @SystemTime<='{until:o}']]]";

        var entries = new List<EventLogEntry>();
        TryReadFromLog("System", xpath, query.MaxResults, entries);
        TryReadFromLog("Microsoft-Windows-Kernel-PnP/Configuration", xpath, query.MaxResults, entries);

        return entries
            .OrderByDescending(e => e.Timestamp)
            .Take(query.MaxResults);
    }

    private static void TryReadFromLog(string logName, string xpath, int max, List<EventLogEntry> output)
    {
        try
        {
            var query = new System.Diagnostics.Eventing.Reader.EventLogQuery(logName, PathType.LogName, xpath);
            using var reader = new EventLogReader(query);
            EventRecord? record;
            int read = 0;
            while ((record = reader.ReadEvent()) is not null && read < max)
            {
                using (record)
                {
                    output.Add(new EventLogEntry
                    {
                        Timestamp = record.TimeCreated ?? DateTime.UtcNow,
                        Level = MapLevel(record.Level),
                        LogName = logName,
                        ProviderName = record.ProviderName ?? "",
                        EventId = record.Id,
                        Message = SafeFormat(record),
                    });
                }
                read++;
            }
        }
        catch
        {
            // Log inaccesible o XPath inválido en esta versión: ignorar
        }
    }

    private static CoreEventLevel MapLevel(byte? level) => level switch
    {
        1 => CoreEventLevel.Critical,
        2 => CoreEventLevel.Error,
        3 => CoreEventLevel.Warning,
        4 => CoreEventLevel.Information,
        5 => CoreEventLevel.Verbose,
        _ => CoreEventLevel.Unknown
    };

    private static string? SafeFormat(EventRecord record)
    {
        try { return record.FormatDescription(); }
        catch { return null; }
    }
}
