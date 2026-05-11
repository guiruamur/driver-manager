using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class PrinterDriverService : IPrinterDriverService
{
    private readonly Func<IReadOnlyList<PrinterDriver>> _provider;

    public PrinterDriverService(Func<IReadOnlyList<PrinterDriver>> provider)
    {
        _provider = provider;
    }

    public async Task<Result<IReadOnlyList<PrinterDriver>>> GetPrinterDriversAsync(CancellationToken ct = default)
    {
        try
        {
            return await Task.Run(() =>
            {
                ct.ThrowIfCancellationRequested();
                var drivers = _provider();
                ct.ThrowIfCancellationRequested();
                return Result<IReadOnlyList<PrinterDriver>>.Success(drivers);
            }, ct);
        }
        catch (OperationCanceledException)
        {
            return Result<IReadOnlyList<PrinterDriver>>.Failure("Operación cancelada.");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<PrinterDriver>>.Failure(ex.Message);
        }
    }
}
