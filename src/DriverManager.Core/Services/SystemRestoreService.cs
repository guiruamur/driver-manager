using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class SystemRestoreService : ISystemRestoreService
{
    private readonly Func<string, CancellationToken, Task<(int ExitCode, string StdOut, string StdErr)>> _runPowerShell;

    public SystemRestoreService(
        Func<string, CancellationToken, Task<(int ExitCode, string StdOut, string StdErr)>> runPowerShell)
    {
        _runPowerShell = runPowerShell;
    }

    public async Task<Result<bool>> CreateRestorePointAsync(string description, CancellationToken ct = default)
    {
        try
        {
            var safe = description.Replace("'", "''");
            var script =
                $"Checkpoint-Computer -Description '{safe}' -RestorePointType MODIFY_SETTINGS";
            var r = await _runPowerShell(script, ct);
            if (r.ExitCode != 0)
                return Result<bool>.Failure(string.IsNullOrWhiteSpace(r.StdErr) ? r.StdOut : r.StdErr);
            return Result<bool>.Success(true);
        }
        catch (OperationCanceledException)
        {
            return Result<bool>.Failure("Operación cancelada por el usuario.");
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure(ex.Message);
        }
    }
}
