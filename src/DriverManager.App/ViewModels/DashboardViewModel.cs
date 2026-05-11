using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverManager.App.Services;
using DriverManager.Core.Models;
using DriverManager.Core.Services;

namespace DriverManager.App.ViewModels;

public sealed partial class DashboardViewModel : ObservableObject
{
    private readonly IDriverEnumerationService _pnp;
    private readonly IDriverStoreService _store;
    private readonly IKernelDriverService _kernel;
    private readonly IPrinterDriverService _printers;
    private readonly IHealthReportService _health;
    private readonly IConflictAnalysisService _conflicts;
    private readonly ISystemRestoreService _restore;
    private readonly IDialogService _dialogs;
    private readonly IChangeLogService _log;

    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string? _errorMessage;
    [ObservableProperty] private HealthReport? _report;

    public ObservableCollection<ConflictItem> Conflicts { get; } = new();

    public DashboardViewModel(
        IDriverEnumerationService pnp,
        IDriverStoreService store,
        IKernelDriverService kernel,
        IPrinterDriverService printers,
        IHealthReportService health,
        IConflictAnalysisService conflicts,
        ISystemRestoreService restore,
        IDialogService dialogs,
        IChangeLogService log)
    {
        _pnp = pnp;
        _store = store;
        _kernel = kernel;
        _printers = printers;
        _health = health;
        _conflicts = conflicts;
        _restore = restore;
        _dialogs = dialogs;
        _log = log;
    }

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct)
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var pnpRes = await _pnp.GetPnpDriversAsync(ct);
            var storeRes = await _store.GetPackagesAsync(ct);
            var kernelRes = await _kernel.GetKernelDriversAsync(ct);
            var printersRes = await _printers.GetPrinterDriversAsync(ct);

            // Build report from whatever succeeded; fall back to empty for failures
            var pnpData = pnpRes.IsSuccess ? pnpRes.Value : Array.Empty<PnPDriver>() as IReadOnlyList<PnPDriver>;
            var storeData = storeRes.IsSuccess ? storeRes.Value : Array.Empty<StoreDriverPackage>() as IReadOnlyList<StoreDriverPackage>;
            var kernelData = kernelRes.IsSuccess ? kernelRes.Value : Array.Empty<KernelDriver>() as IReadOnlyList<KernelDriver>;
            var printersData = printersRes.IsSuccess ? printersRes.Value : Array.Empty<PrinterDriver>() as IReadOnlyList<PrinterDriver>;

            Report = _health.Build(pnpData, storeData, kernelData, printersData);

            var report = _conflicts.Analyze(pnpData, storeData);
            Conflicts.Clear();
            foreach (var c in report.Items) Conflicts.Add(c);

            // Surface failures as warning text without blanking the report
            var failures = new[]
            {
                pnpRes.IsFailure ? $"PnP: {pnpRes.Error}" : null,
                storeRes.IsFailure ? $"Store: {storeRes.Error}" : null,
                kernelRes.IsFailure ? $"Kernel: {kernelRes.Error}" : null,
                printersRes.IsFailure ? $"Printers: {printersRes.Error}" : null
            }.Where(s => s is not null).ToArray();

            if (failures.Length > 0)
                ErrorMessage = string.Join(" / ", failures!);
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task CreateRestorePointAsync(CancellationToken ct)
    {
        if (!_dialogs.Confirm("Punto de restauración",
                "Se creará un punto de restauración de Windows. Puede tardar 10-30 segundos. ¿Continuar?")) return;

        IsLoading = true;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var description = $"Driver Manager - {DateTime.Now:yyyy-MM-dd HH:mm}";
        try
        {
            var r = await _restore.CreateRestorePointAsync(description, ct);
            await _log.AppendAsync(new ChangeLogEntry
            {
                Ts = DateTime.UtcNow.ToString("o"),
                Action = ChangeAction.RestorePointCreated,
                Target = description,
                Result = r.IsSuccess ? ChangeResult.Success : ChangeResult.Failure,
                DurationMs = sw.ElapsedMilliseconds,
                Detail = r.IsFailure ? r.Error : null
            }, ct);

            if (r.IsFailure)
                _dialogs.ShowError("No se pudo crear el punto de restauración", ErrorTranslator.Translate(r.Error));
            else
                _dialogs.ShowInfo("Punto de restauración creado", $"Descripción: {description}");
        }
        finally { IsLoading = false; }
    }
}
