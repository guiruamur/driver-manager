using System.Text;
using System.Text.Json;
using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class ChangeLogService : IChangeLogService
{
    private readonly string _logPath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public ChangeLogService(string logPath)
    {
        _logPath = logPath;
    }

    public async Task AppendAsync(ChangeLogEntry entry, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_logPath)!);
            LogRotator.RotateIfNeeded(_logPath);
            var json = JsonSerializer.Serialize(entry);
            await File.AppendAllTextAsync(_logPath, json + Environment.NewLine, Encoding.UTF8, ct);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IReadOnlyList<ChangeLogEntry>> ReadAllAsync(CancellationToken ct = default)
    {
        if (!File.Exists(_logPath)) return Array.Empty<ChangeLogEntry>();

        var entries = new List<ChangeLogEntry>();
        var lines = await File.ReadAllLinesAsync(_logPath, Encoding.UTF8, ct);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            try
            {
                var entry = JsonSerializer.Deserialize<ChangeLogEntry>(line);
                if (entry is not null) entries.Add(entry);
            }
            catch (JsonException)
            {
                // skip corrupted line
            }
        }
        return entries;
    }
}
