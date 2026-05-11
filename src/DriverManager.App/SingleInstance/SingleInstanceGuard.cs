using System.Threading;

namespace DriverManager.App.SingleInstance;

public sealed class SingleInstanceGuard : IDisposable
{
    private const string MutexName = "Global\\DriverManager.App.SingleInstance.Mutex.v1";
    private Mutex? _mutex;

    public bool TryAcquire()
    {
        _mutex = new Mutex(initiallyOwned: true, MutexName, out var createdNew);
        return createdNew;
    }

    public void Dispose()
    {
        try { _mutex?.ReleaseMutex(); } catch { }
        _mutex?.Dispose();
        _mutex = null;
    }
}
