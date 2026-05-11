using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Enumera los dispositivos PnP presentes en el equipo, mapeando códigos de error
/// a un modelo legible. La fuente real es SetupAPI vía P/Invoke.
/// </summary>
public interface IDriverEnumerationService
{
    Task<Result<IReadOnlyList<PnPDriver>>> GetPnpDriversAsync(CancellationToken ct = default);
}
