using DriverManager.Core.Models;
using DriverManager.Core.Services;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class ChangeLogServiceTests
{
    [Fact]
    public async Task Append_then_read_returns_entries_in_order()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"dm-log-{Guid.NewGuid():N}");
        Directory.CreateDirectory(temp);
        var logPath = Path.Combine(temp, "changes.log");
        try
        {
            var service = new ChangeLogService(logPath);
            await service.AppendAsync(new ChangeLogEntry
            {
                Ts = "2026-05-10T14:00:00Z",
                Action = ChangeAction.Install,
                Target = "oem47.inf",
                Result = ChangeResult.Success,
                DurationMs = 1500
            });
            await service.AppendAsync(new ChangeLogEntry
            {
                Ts = "2026-05-10T14:30:00Z",
                Action = ChangeAction.Uninstall,
                Target = "oem48.inf",
                Backup = "data/backups/x",
                Result = ChangeResult.Success,
                DurationMs = 1840
            });

            var entries = await service.ReadAllAsync();
            entries.Should().HaveCount(2);
            entries[0].Action.Should().Be(ChangeAction.Install);
            entries[1].Backup.Should().Be("data/backups/x");
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }

    [Fact]
    public async Task ReadAll_on_missing_file_returns_empty()
    {
        var service = new ChangeLogService(Path.Combine(Path.GetTempPath(), $"dm-no-{Guid.NewGuid():N}.log"));
        var entries = await service.ReadAllAsync();
        entries.Should().BeEmpty();
    }

    [Fact]
    public async Task ReadAll_skips_corrupted_lines()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"dm-log-{Guid.NewGuid():N}");
        Directory.CreateDirectory(temp);
        var logPath = Path.Combine(temp, "changes.log");
        File.WriteAllText(logPath,
            "garbage line\n" +
            "{\"Ts\":\"2026-05-10T14:00:00Z\",\"Action\":0,\"Target\":\"x\",\"Result\":0,\"DurationMs\":0}\n" +
            "another garbage\n");
        try
        {
            var service = new ChangeLogService(logPath);
            var entries = await service.ReadAllAsync();
            entries.Should().HaveCount(1);
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }
}
