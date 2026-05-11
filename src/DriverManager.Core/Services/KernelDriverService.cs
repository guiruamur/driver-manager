using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class KernelDriverService : IKernelDriverService
{
    private readonly Func<IReadOnlyList<KernelDriver>> _provider;

    public KernelDriverService(Func<IReadOnlyList<KernelDriver>> provider)
    {
        _provider = provider;
    }

    public async Task<Result<IReadOnlyList<KernelDriver>>> GetKernelDriversAsync(CancellationToken ct = default)
    {
        try
        {
            return await Task.Run(() =>
            {
                ct.ThrowIfCancellationRequested();
                var drivers = _provider();
                ct.ThrowIfCancellationRequested();
                return Result<IReadOnlyList<KernelDriver>>.Success(drivers);
            }, ct);
        }
        catch (OperationCanceledException)
        {
            return Result<IReadOnlyList<KernelDriver>>.Failure("Operación cancelada por el usuario.");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<KernelDriver>>.Failure(ex.Message);
        }
    }
}
