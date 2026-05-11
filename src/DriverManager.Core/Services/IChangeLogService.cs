using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Persiste y recupera el historial de operaciones realizadas por el usuario
/// (instalaciones, desinstalaciones, backups) en un archivo de log local.
/// </summary>
public interface IChangeLogService
{
    Task AppendAsync(ChangeLogEntry entry, CancellationToken ct = default);
    Task<IReadOnlyList<ChangeLogEntry>> ReadAllAsync(CancellationToken ct = default);
}
