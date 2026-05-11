using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Enumera los drivers de impresora instalados en el equipo vía WMI.
/// Se usa exclusivamente en la pestaña de impresoras del panel.
/// </summary>
public interface IPrinterDriverService
{
    Task<Result<IReadOnlyList<PrinterDriver>>> GetPrinterDriversAsync(CancellationToken ct = default);
}
