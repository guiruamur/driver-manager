using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverManager.App.Services;
using DriverManager.Core.Models;
using DriverManager.Core.Services;

namespace DriverManager.App.ViewModels;

public sealed partial class BackupsViewModel : ObservableObject
{
    private readonly IBackupService _backups;
    private readonly IDialogService _dialogs;
    private readonly IChangeLogService _log;

    public ObservableCollection<BackupManifest> Items { get; } = new();

    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string? _errorMessage;
    [ObservableProperty] private BackupManifest? _selected;

    public BackupsViewModel(IBackupService backups, IDialogService dialogs, IChangeLogService log)
    {
        _backups = backups;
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
            var result = await _backups.ListBackupsAsync(ct);
            if (result.IsFailure) { ErrorMessage = result.Error; return; }
            Items.Clear();
            foreach (var m in result.Value) Items.Add(m);
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task RestoreSelectedAsync(CancellationToken ct)
    {
        if (Selected is null) return;
        if (!_dialogs.Confirm("Restaurar backup",
                $"Se reinstalará el driver desde el backup {Selected.OemInfName} ({Selected.Provider}). ¿Continuar?")) return;

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var r = await _backups.RestoreFromBackupAsync(Selected, ct);
        await _log.AppendAsync(new ChangeLogEntry
        {
            Ts = DateTime.UtcNow.ToString("o"),
            Action = ChangeAction.Restore,
            Target = Selected.OemInfName,
            Backup = Selected.FolderPath,
            Result = r.IsSuccess ? ChangeResult.Success : ChangeResult.Failure,
            DurationMs = sw.ElapsedMilliseconds,
            Detail = r.IsFailure ? r.Error : null
        }, ct);
        if (r.IsFailure) _dialogs.ShowError("Error al restaurar", r.Error!);
        else _dialogs.ShowInfo("Restauración completada", $"Se reinstalaron {r.Value} archivos INF.");
    }

    [RelayCommand]
    private async Task DeleteSelectedAsync(CancellationToken ct)
    {
        if (Selected is null) return;
        if (!_dialogs.Confirm("Eliminar backup",
                $"¿Eliminar permanentemente el backup {Selected.OemInfName}? Esta acción no se puede deshacer.")) return;

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var r = await _backups.DeleteBackupAsync(Selected, ct);
        await _log.AppendAsync(new ChangeLogEntry
        {
            Ts = DateTime.UtcNow.ToString("o"),
            Action = ChangeAction.DeleteBackup,
            Target = Selected.OemInfName,
            Backup = Selected.FolderPath,
            Result = r.IsSuccess ? ChangeResult.Success : ChangeResult.Failure,
            DurationMs = sw.ElapsedMilliseconds,
            Detail = r.IsFailure ? r.Error : null
        }, ct);
        if (r.IsFailure) _dialogs.ShowError("Error al eliminar", r.Error!);
        else { Items.Remove(Selected); Selected = null; }
    }
}
