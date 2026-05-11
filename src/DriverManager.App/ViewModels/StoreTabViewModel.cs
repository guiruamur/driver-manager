using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverManager.App.Services;
using DriverManager.Core.Models;
using DriverManager.Core.Services;

namespace DriverManager.App.ViewModels;

public sealed partial class StoreTabViewModel : ObservableObject
{
    private readonly IDriverStoreService _service;
    private readonly IBackupService _backups;
    private readonly IDriverInstallService _installer;
    private readonly IDialogService _dialogs;
    private readonly IChangeLogService _log;

    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string? _errorMessage;
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private bool _showOnlyDuplicates;
    [ObservableProperty] private StoreDriverPackage? _selectedPackage;

    public ObservableCollection<StoreDriverPackage> Packages { get; } = new();
    public ICollectionView PackagesView { get; }

    public StoreTabViewModel(
        IDriverStoreService service,
        IBackupService backups,
        IDriverInstallService installer,
        IDialogService dialogs,
        IChangeLogService log)
    {
        _service = service;
        _backups = backups;
        _installer = installer;
        _dialogs = dialogs;
        _log = log;
        PackagesView = CollectionViewSource.GetDefaultView(Packages);
        PackagesView.Filter = Filter;
    }

    partial void OnSearchTextChanged(string value) => PackagesView.Refresh();
    partial void OnShowOnlyDuplicatesChanged(bool value) => PackagesView.Refresh();

    private bool Filter(object obj)
    {
        if (obj is not StoreDriverPackage p) return false;
        if (ShowOnlyDuplicates && !p.IsDuplicate) return false;
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var s = SearchText.Trim();
        return (p.Name?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false)
            || p.OemInfName.Contains(s, StringComparison.OrdinalIgnoreCase)
            || p.OriginalInfName.Contains(s, StringComparison.OrdinalIgnoreCase)
            || (p.Provider?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false);
    }

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct)
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var result = await _service.GetPackagesAsync(ct);
            if (result.IsFailure) { ErrorMessage = result.Error; return; }
            Packages.Clear();
            foreach (var p in result.Value.OrderBy(x => x.OriginalInfName).ThenByDescending(x => x.Date))
                Packages.Add(p);
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task UninstallSelectedAsync(CancellationToken ct)
    {
        if (SelectedPackage is null) return;

        var summary =
            $"Vas a desinstalar el paquete:\n\n" +
            $"  OEM: {SelectedPackage.OemInfName}\n" +
            $"  INF original: {SelectedPackage.OriginalInfName}\n" +
            $"  Fabricante: {SelectedPackage.Provider}\n" +
            $"  Versión: {SelectedPackage.Version}\n\n" +
            $"Antes se hará un backup automático en data/backups/.\n\n" +
            $"¿Continuar?";

        if (!_dialogs.Confirm("Confirmar desinstalación", summary)) return;

        IsLoading = true;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var backup = await _backups.BackupPackageAsync(
                SelectedPackage.OemInfName, SelectedPackage, "uninstall", ct);

            if (backup.IsFailure)
            {
                await _log.AppendAsync(new ChangeLogEntry
                {
                    Ts = DateTime.UtcNow.ToString("o"),
                    Action = ChangeAction.BackupAutomatic,
                    Target = SelectedPackage.OemInfName,
                    Result = ChangeResult.Failure,
                    DurationMs = sw.ElapsedMilliseconds,
                    Detail = backup.Error
                }, ct);
                _dialogs.ShowError("Backup falló — desinstalación abortada", backup.Error!);
                return;
            }

            await _log.AppendAsync(new ChangeLogEntry
            {
                Ts = DateTime.UtcNow.ToString("o"),
                Action = ChangeAction.BackupAutomatic,
                Target = SelectedPackage.OemInfName,
                Backup = backup.Value.FolderPath,
                Result = ChangeResult.Success,
                DurationMs = sw.ElapsedMilliseconds
            }, ct);

            sw.Restart();
            var uninstall = await _installer.UninstallPackageAsync(SelectedPackage.OemInfName, ct);
            if (uninstall.IsFailure)
            {
                await _log.AppendAsync(new ChangeLogEntry
                {
                    Ts = DateTime.UtcNow.ToString("o"),
                    Action = ChangeAction.Uninstall,
                    Target = SelectedPackage.OemInfName,
                    Backup = backup.Value.FolderPath,
                    Result = ChangeResult.Failure,
                    DurationMs = sw.ElapsedMilliseconds,
                    Detail = uninstall.Error
                }, ct);
                _dialogs.ShowError("Error al desinstalar", uninstall.Error!);
                return;
            }

            await _log.AppendAsync(new ChangeLogEntry
            {
                Ts = DateTime.UtcNow.ToString("o"),
                Action = ChangeAction.Uninstall,
                Target = SelectedPackage.OemInfName,
                Backup = backup.Value.FolderPath,
                Result = ChangeResult.Success,
                DurationMs = sw.ElapsedMilliseconds
            }, ct);

            _dialogs.ShowInfo("Desinstalación completada",
                $"Backup guardado en:\n{backup.Value.FolderPath}");
            await LoadAsync(ct);
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task BackupSelectedAsync(CancellationToken ct)
    {
        if (SelectedPackage is null) return;
        IsLoading = true;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var r = await _backups.BackupPackageAsync(
                SelectedPackage.OemInfName, SelectedPackage, "manual", ct);
            await _log.AppendAsync(new ChangeLogEntry
            {
                Ts = DateTime.UtcNow.ToString("o"),
                Action = ChangeAction.BackupManual,
                Target = SelectedPackage.OemInfName,
                Backup = r.IsSuccess ? r.Value.FolderPath : null,
                Result = r.IsSuccess ? ChangeResult.Success : ChangeResult.Failure,
                DurationMs = sw.ElapsedMilliseconds,
                Detail = r.IsFailure ? r.Error : null
            }, ct);
            if (r.IsFailure) _dialogs.ShowError("Error de backup", r.Error!);
            else _dialogs.ShowInfo("Backup creado", $"Guardado en:\n{r.Value.FolderPath}");
        }
        finally { IsLoading = false; }
    }
}
