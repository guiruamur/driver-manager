using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Exporta listas de drivers a CSV o JSON en una ruta de destino indicada por el usuario.
/// Se invoca desde los diálogos de exportación del panel principal.
/// </summary>
public interface IExportService
{
    Task<Result<string>> ExportPnpToCsvAsync(IReadOnlyList<PnPDriver> drivers, string destinationPath, CancellationToken ct = default);
    Task<Result<string>> ExportStoreToCsvAsync(IReadOnlyList<StoreDriverPackage> packages, string destinationPath, CancellationToken ct = default);
    Task<Result<string>> ExportToJsonAsync(object payload, string destinationPath, CancellationToken ct = default);
}
