using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Consulta el Event Log de Windows filtrando por rango de fechas, nivel y cantidad máxima.
/// Se usa en la pestaña de registro de eventos para mostrar errores recientes de drivers.
/// </summary>
public interface IEventLogService
{
    Task<Result<IReadOnlyList<EventLogEntry>>> QueryRecentAsync(
        DateTime? since = null, DateTime? until = null,
        IReadOnlyList<EventLevel>? levels = null,
        int maxResults = 500,
        CancellationToken ct = default);
}
