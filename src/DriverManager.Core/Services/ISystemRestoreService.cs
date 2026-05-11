using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Crea puntos de restauración del sistema vía PowerShell antes de operaciones destructivas
/// como desinstalar drivers, permitiendo deshacer cambios si algo falla.
/// </summary>
public interface ISystemRestoreService
{
    Task<Result<bool>> CreateRestorePointAsync(string description, CancellationToken ct = default);
}
