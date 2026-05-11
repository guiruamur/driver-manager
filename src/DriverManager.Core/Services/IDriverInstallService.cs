using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Instala y desinstala paquetes de drivers delegando en pnputil.
/// Devuelve un <see cref="Core.Models.Result{T}"/> con la salida del proceso para diagnóstico.
/// </summary>
public interface IDriverInstallService
{
    Task<Result<InstallResult>> InstallInfAsync(string infPath, CancellationToken ct = default);
    Task<Result<UninstallResult>> UninstallPackageAsync(string oemInfName, CancellationToken ct = default);
}

public sealed record InstallResult(string InfPath, string Stdout);
public sealed record UninstallResult(string OemInfName, string Stdout);
