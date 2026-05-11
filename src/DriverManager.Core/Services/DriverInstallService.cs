using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class DriverInstallService : IDriverInstallService
{
    private readonly Func<string, CancellationToken, Task<(int ExitCode, string StdOut, string StdErr)>> _install;
    private readonly Func<string, CancellationToken, Task<(int ExitCode, string StdOut, string StdErr)>> _uninstall;

    public DriverInstallService(
        Func<string, CancellationToken, Task<(int ExitCode, string StdOut, string StdErr)>> install,
        Func<string, CancellationToken, Task<(int ExitCode, string StdOut, string StdErr)>> uninstall)
    {
        _install = install;
        _uninstall = uninstall;
    }

    public async Task<Result<InstallResult>> InstallInfAsync(string infPath, CancellationToken ct = default)
    {
        try
        {
            var r = await _install(infPath, ct);
            if (r.ExitCode != 0)
            {
                var msg = string.IsNullOrWhiteSpace(r.StdErr)
                    ? $"pnputil falló con código {r.ExitCode}: {r.StdOut}"
                    : $"pnputil falló con código {r.ExitCode}: {r.StdErr}";
                return Result<InstallResult>.Failure(msg);
            }
            return Result<InstallResult>.Success(new InstallResult(infPath, r.StdOut));
        }
        catch (OperationCanceledException)
        {
            return Result<InstallResult>.Failure("Operación cancelada por el usuario.");
        }
        catch (Exception ex)
        {
            return Result<InstallResult>.Failure(ex.Message);
        }
    }

    public async Task<Result<UninstallResult>> UninstallPackageAsync(string oemInfName, CancellationToken ct = default)
    {
        try
        {
            var r = await _uninstall(oemInfName, ct);
            if (r.ExitCode != 0)
            {
                var msg = string.IsNullOrWhiteSpace(r.StdErr)
                    ? $"pnputil falló con código {r.ExitCode}: {r.StdOut}"
                    : $"pnputil falló con código {r.ExitCode}: {r.StdErr}";
                return Result<UninstallResult>.Failure(msg);
            }
            return Result<UninstallResult>.Success(new UninstallResult(oemInfName, r.StdOut));
        }
        catch (OperationCanceledException)
        {
            return Result<UninstallResult>.Failure("Operación cancelada por el usuario.");
        }
        catch (Exception ex)
        {
            return Result<UninstallResult>.Failure(ex.Message);
        }
    }
}
