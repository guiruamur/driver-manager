using System.Text.Json;
using DriverManager.Core.Models;
using DriverManager.Core.Services;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class BackupServiceTests
{
    private readonly string _backupsRoot = Path.Combine(Path.GetTempPath(), $"dm-bak-{Guid.NewGuid():N}");

    public void Dispose()
    {
        if (Directory.Exists(_backupsRoot)) Directory.Delete(_backupsRoot, recursive: true);
    }

    [Fact]
    public async Task BackupPackage_creates_folder_with_manifest_when_export_succeeds()
    {
        Directory.CreateDirectory(_backupsRoot);

        var service = new BackupService(
            backupsRoot: _backupsRoot,
            export: (oem, dest, _) =>
            {
                Directory.CreateDirectory(dest);
                File.WriteAllText(Path.Combine(dest, oem), "exported content");
                return Task.FromResult((ExitCode: 0, StdOut: "ok", StdErr: ""));
            },
            install: (_, _, _) => Task.FromResult((ExitCode: 0, StdOut: "", StdErr: "")),
            clock: () => new DateTime(2026, 5, 10, 14, 30, 12, DateTimeKind.Utc));

        var package = new StoreDriverPackage
        {
            Name = "NVIDIA driver",
            OemInfName = "oem47.inf",
            OriginalInfName = "nvlt.inf",
            Provider = "NVIDIA",
            Version = "31.0.15"
        };

        var result = await service.BackupPackageAsync("oem47.inf", package, "manual");

        result.IsSuccess.Should().BeTrue();
        var manifest = result.Value;
        manifest.OemInfName.Should().Be("oem47.inf");
        manifest.Provider.Should().Be("NVIDIA");

        Directory.Exists(manifest.FolderPath).Should().BeTrue();
        File.Exists(Path.Combine(manifest.FolderPath, "manifest.json")).Should().BeTrue();
        File.Exists(Path.Combine(manifest.FolderPath, "oem47.inf")).Should().BeTrue();

        Dispose();
    }

    [Fact]
    public async Task BackupPackage_returns_failure_when_export_fails()
    {
        Directory.CreateDirectory(_backupsRoot);

        var service = new BackupService(
            backupsRoot: _backupsRoot,
            export: (_, _, _) => Task.FromResult((ExitCode: 1, StdOut: "", StdErr: "kaboom")),
            install: (_, _, _) => Task.FromResult((ExitCode: 0, StdOut: "", StdErr: "")),
            clock: () => DateTime.UtcNow);

        var result = await service.BackupPackageAsync("oem47.inf",
            new StoreDriverPackage { Name = "X", OemInfName = "oem47.inf", OriginalInfName = "x.inf" },
            "manual");

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("kaboom");
        Directory.GetDirectories(_backupsRoot).Should().BeEmpty(because: "no debe quedar carpeta basura tras un fallo");

        Dispose();
    }

    [Fact]
    public async Task ListBackups_reads_manifests_from_subdirectories()
    {
        Directory.CreateDirectory(_backupsRoot);
        var folder1 = Path.Combine(_backupsRoot, "2026-01-01_x");
        Directory.CreateDirectory(folder1);
        File.WriteAllText(Path.Combine(folder1, "manifest.json"), JsonSerializer.Serialize(new BackupManifest
        {
            Timestamp = "2026-01-01T00:00:00Z",
            OemInfName = "oem10.inf",
            OriginalInfName = "x.inf",
            Reason = "manual",
            FolderPath = folder1
        }));

        var folder2 = Path.Combine(_backupsRoot, "garbage_no_manifest");
        Directory.CreateDirectory(folder2);

        var service = new BackupService(
            backupsRoot: _backupsRoot,
            export: (_, _, _) => Task.FromResult((0, "", "")),
            install: (_, _, _) => Task.FromResult((0, "", "")),
            clock: () => DateTime.UtcNow);

        var result = await service.ListBackupsAsync();
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value[0].OemInfName.Should().Be("oem10.inf");

        Dispose();
    }
}
