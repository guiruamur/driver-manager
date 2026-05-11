using System.Diagnostics;

namespace DriverManager.Os.Pnputil;

public sealed class Pnputil : IPnputil
{
    private readonly TimeSpan _timeout;

    public Pnputil(TimeSpan? timeout = null)
    {
        _timeout = timeout ?? TimeSpan.FromSeconds(60);
    }

    public Task<PnputilResult> EnumDriversAsync(CancellationToken ct = default)
    {
        return RunAsync("/enum-drivers /format xml", ct);
    }

    public Task<PnputilResult> AddDriverAsync(string infPath, bool installAfterAdd, CancellationToken ct = default)
    {
        var args = $"/add-driver \"{infPath}\"" + (installAfterAdd ? " /install" : "");
        return RunAsync(args, ct);
    }

    public Task<PnputilResult> DeleteDriverAsync(string oemInfName, bool force, CancellationToken ct = default)
    {
        var args = $"/delete-driver \"{oemInfName}\" /uninstall" + (force ? " /force" : "");
        return RunAsync(args, ct);
    }

    public Task<PnputilResult> ExportDriverAsync(string oemInfName, string destinationDir, CancellationToken ct = default)
    {
        Directory.CreateDirectory(destinationDir);
        var args = $"/export-driver \"{oemInfName}\" \"{destinationDir}\"";
        return RunAsync(args, ct);
    }

    public Task<PnputilResult> RawAsync(string args, CancellationToken ct = default) => RunAsync(args, ct);

    private async Task<PnputilResult> RunAsync(string args, CancellationToken ct)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "pnputil.exe",
            Arguments = args,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        using var process = new Process { StartInfo = psi };
        process.Start();

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(_timeout);

        var stdoutTask = process.StandardOutput.ReadToEndAsync(timeoutCts.Token);
        var stderrTask = process.StandardError.ReadToEndAsync(timeoutCts.Token);

        try
        {
            await process.WaitForExitAsync(timeoutCts.Token);
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(true); } catch { }
            throw;
        }

        return new PnputilResult(process.ExitCode, await stdoutTask, await stderrTask);
    }
}
