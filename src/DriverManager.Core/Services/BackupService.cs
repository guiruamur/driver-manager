using System.Text.Json;
using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class BackupService : IBackupService
{
    private readonly string _backupsRoot;
    private readonly Func<string, string, CancellationToken, Task<(int ExitCode, string StdOut, string StdErr)>> _export;
    private readonly Func<string, string, CancellationToken, Task<(int ExitCode, string StdOut, string StdErr)>> _install;
    private readonly Func<DateTime> _clock;

    public BackupService(
        string backupsRoot,
        Func<string, string, CancellationToken, Task<(int ExitCode, string StdOut, string StdErr)>> export,
        Func<string, string, CancellationToken, Task<(int ExitCode, string StdOut, string StdErr)>> install,
        Func<DateTime> clock)
    {
        _backupsRoot = backupsRoot;
        _export = export;
        _install = install;
        _clock = clock;
    }

    public async Task<Result<BackupManifest>> BackupPackageAsync(
        string oemInfName, StoreDriverPackage package, string reason, CancellationToken ct = default)
    {
        Directory.CreateDirectory(_backupsRoot);
        var ts = _clock().ToUniversalTime();
        var safeName = SafeName(package.Provider ?? package.OriginalInfName);
        var folderName = $"{ts:yyyy-MM-dd_HH-mm-ss}_{safeName}";
        var folderPath = Path.Combine(_backupsRoot, folderName);

        try
        {
            var r = await _export(oemInfName, folderPath, ct);
            if (r.ExitCode != 0)
            {
                if (Directory.Exists(folderPath))
                    Directory.Delete(folderPath, recursive: true);

                var msg = string.IsNullOrWhiteSpace(r.StdErr) ? r.StdOut : r.StdErr;
                return Result<BackupManifest>.Failure($"Export del driver falló (código {r.ExitCode}): {msg}");
            }

            var manifest = new BackupManifest
            {
                Timestamp = ts.ToString("o"),
                OemInfName = oemInfName,
                OriginalInfName = package.OriginalInfName,
                Provider = package.Provider,
                Version = package.Version,
                ClassName = package.ClassName,
                Reason = reason,
                FolderPath = folderPath
            };

            await File.WriteAllTextAsync(
                Path.Combine(folderPath, "manifest.json"),
                JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }),
                ct);

            return Result<BackupManifest>.Success(manifest);
        }
        catch (OperationCanceledException)
        {
            if (Directory.Exists(folderPath)) Directory.Delete(folderPath, recursive: true);
            return Result<BackupManifest>.Failure("Operación cancelada por el usuario.");
        }
        catch (Exception ex)
        {
            if (Directory.Exists(folderPath)) Directory.Delete(folderPath, recursive: true);
            return Result<BackupManifest>.Failure(ex.Message);
        }
    }

    public Task<Result<IReadOnlyList<BackupManifest>>> ListBackupsAsync(CancellationToken ct = default)
    {
        try
        {
            if (!Directory.Exists(_backupsRoot))
                return Task.FromResult(Result<IReadOnlyList<BackupManifest>>.Success(
                    (IReadOnlyList<BackupManifest>)Array.Empty<BackupManifest>()));

            var manifests = new List<BackupManifest>();
            foreach (var dir in Directory.EnumerateDirectories(_backupsRoot))
            {
                var manifestPath = Path.Combine(dir, "manifest.json");
                if (!File.Exists(manifestPath)) continue;
                try
                {
                    var json = File.ReadAllText(manifestPath);
                    var manifest = JsonSerializer.Deserialize<BackupManifest>(json);
                    if (manifest is not null) manifests.Add(manifest);
                }
                catch
                {
                    // skip corrupted manifest
                }
            }
            manifests.Sort((a, b) => string.Compare(b.Timestamp, a.Timestamp, StringComparison.Ordinal));
            return Task.FromResult(Result<IReadOnlyList<BackupManifest>>.Success((IReadOnlyList<BackupManifest>)manifests));
        }
        catch (Exception ex)
        {
            return Task.FromResult(Result<IReadOnlyList<BackupManifest>>.Failure(ex.Message));
        }
    }

    public async Task<Result<int>> RestoreFromBackupAsync(BackupManifest manifest, CancellationToken ct = default)
    {
        if (!Directory.Exists(manifest.FolderPath))
            return Result<int>.Failure("Carpeta de backup no encontrada.");

        var infs = Directory.EnumerateFiles(manifest.FolderPath, "*.inf", SearchOption.AllDirectories).ToList();
        if (infs.Count == 0)
            return Result<int>.Failure("No se encontró ningún .inf en la carpeta de backup.");

        var installed = 0;
        foreach (var inf in infs)
        {
            ct.ThrowIfCancellationRequested();
            var r = await _install(inf, manifest.FolderPath, ct);
            if (r.ExitCode == 0) installed++;
        }
        return installed > 0
            ? Result<int>.Success(installed)
            : Result<int>.Failure("No se pudo restaurar ningún .inf.");
    }

    public Task<Result<bool>> DeleteBackupAsync(BackupManifest manifest, CancellationToken ct = default)
    {
        try
        {
            if (Directory.Exists(manifest.FolderPath))
                Directory.Delete(manifest.FolderPath, recursive: true);
            return Task.FromResult(Result<bool>.Success(true));
        }
        catch (Exception ex)
        {
            return Task.FromResult(Result<bool>.Failure(ex.Message));
        }
    }

    private static string SafeName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return new string(name.Select(c => invalid.Contains(c) ? '_' : c).ToArray())
            .Replace(" ", "_");
    }
}
