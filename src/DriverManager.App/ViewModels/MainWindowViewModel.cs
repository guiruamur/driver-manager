using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverManager.App.Dialogs;
using DriverManager.App.Services;
using DriverManager.App.Views;
using DriverManager.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DriverManager.App.ViewModels;

public sealed partial class MainWindowViewModel : ObservableObject
{
    private readonly IServiceProvider _services;
    private readonly IDialogService _dialogs;
    private readonly IExportService _export;
    private readonly AppDataLocator _locator;

    public DashboardViewModel Dashboard { get; }
    public DevicesTabViewModel Devices { get; }
    public PnpTabViewModel PnpTab { get; }
    public StoreTabViewModel StoreTab { get; }
    public KernelTabViewModel KernelTab { get; }
    public PrinterTabViewModel PrinterTab { get; }
    public EventLogTabViewModel EventLogTab { get; }
    public HistoryTabViewModel HistoryTab { get; }

    [ObservableProperty] private string _statusText = "Listo.";

    public MainWindowViewModel(
        IServiceProvider services,
        IDialogService dialogs,
        IExportService export,
        AppDataLocator locator,
        DashboardViewModel dashboard,
        DevicesTabViewModel devices,
        PnpTabViewModel pnpTab,
        StoreTabViewModel storeTab,
        KernelTabViewModel kernelTab,
        PrinterTabViewModel printerTab,
        EventLogTabViewModel eventLogTab,
        HistoryTabViewModel historyTab)
    {
        _services = services;
        _dialogs = dialogs;
        _export = export;
        _locator = locator;
        Dashboard = dashboard;
        Devices = devices;
        PnpTab = pnpTab;
        StoreTab = storeTab;
        KernelTab = kernelTab;
        PrinterTab = printerTab;
        EventLogTab = eventLogTab;
        HistoryTab = historyTab;
    }

    [RelayCommand]
    private void OpenInstallDialog()
    {
        var vm = _services.GetRequiredService<InstallDialogViewModel>();
        var dlg = new InstallDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
        dlg.ShowDialog();
        _ = StoreTab.LoadCommand.ExecuteAsync(null);
        _ = PnpTab.LoadCommand.ExecuteAsync(null);
        _ = HistoryTab.LoadCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private void OpenBackupsWindow()
    {
        var vm = _services.GetRequiredService<BackupsViewModel>();
        var window = new BackupsWindow(vm) { Owner = System.Windows.Application.Current.MainWindow };
        _ = vm.LoadCommand.ExecuteAsync(null);
        window.ShowDialog();
    }

    [RelayCommand]
    private async Task ExportAllAsync(CancellationToken ct)
    {
        var dir = _locator.GetExportsDirectory();
        var stamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        var pnpCsv = System.IO.Path.Combine(dir, $"pnp_{stamp}.csv");
        var storeCsv = System.IO.Path.Combine(dir, $"store_{stamp}.csv");
        var jsonAll = System.IO.Path.Combine(dir, $"all_{stamp}.json");

        var p = await _export.ExportPnpToCsvAsync(PnpTab.Drivers.ToList(), pnpCsv, ct);
        var s = await _export.ExportStoreToCsvAsync(StoreTab.Packages.ToList(), storeCsv, ct);

        var payload = new
        {
            generatedAt = DateTime.UtcNow,
            pnp = PnpTab.Drivers,
            store = StoreTab.Packages,
            kernel = KernelTab.Drivers,
            printers = PrinterTab.Drivers
        };
        var j = await _export.ExportToJsonAsync(payload, jsonAll, ct);

        if (p.IsFailure || s.IsFailure || j.IsFailure)
            _dialogs.ShowError("Error al exportar",
                string.Join("\n", new[] { p.Error, s.Error, j.Error }.Where(e => !string.IsNullOrEmpty(e))!));
        else
            _dialogs.ShowInfo("Exportación completada", $"Archivos guardados en:\n{dir}");
    }
}
