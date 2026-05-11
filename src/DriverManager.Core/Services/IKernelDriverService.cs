using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Enumera los drivers en modo kernel registrados como servicios de Windows.
/// Útil para detectar drivers potencialmente problemáticos o sin firma válida.
/// </summary>
public interface IKernelDriverService
{
    Task<Result<IReadOnlyList<KernelDriver>>> GetKernelDriversAsync(CancellationToken ct = default);
}
