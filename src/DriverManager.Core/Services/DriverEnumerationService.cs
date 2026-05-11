using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class DriverEnumerationService : IDriverEnumerationService
{
    private readonly Func<IReadOnlyList<PnPDriver>> _pnpProvider;

    public DriverEnumerationService(Func<IReadOnlyList<PnPDriver>> pnpProvider)
    {
        _pnpProvider = pnpProvider;
    }

    public async Task<Result<IReadOnlyList<PnPDriver>>> GetPnpDriversAsync(CancellationToken ct = default)
    {
        try
        {
            return await Task.Run(() =>
            {
                ct.ThrowIfCancellationRequested();
                var drivers = _pnpProvider();
                ct.ThrowIfCancellationRequested();
                return Result<IReadOnlyList<PnPDriver>>.Success(drivers);
            }, ct);
        }
        catch (OperationCanceledException)
        {
            return Result<IReadOnlyList<PnPDriver>>.Failure("Operación cancelada por el usuario.");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<PnPDriver>>.Failure(ex.Message);
        }
    }
}
