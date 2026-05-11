using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverManager.App.Services;
using DriverManager.Core.Models;
using DriverManager.Core.Services;
using DriverManager.Os.FileSystem;

namespace DriverManager.App.Dialogs;

public sealed partial class InstallDialogViewModel : ObservableObject
{
    private readonly IDriverInstallService _installer;
    private readonly IDialogService _dialogs;
    private readonly IChangeLogService _log;

    public ObservableCollection<InfRow> Rows { get; } = new();

    [ObservableProperty] private string? _statusMessage;
    [ObservableProperty] private bool _isWorking;
    [ObservableProperty] private string? _loadedFromPath;

    public InstallDialogViewModel(IDriverInstallService installer, IDialogService dialogs, IChangeLogService log)
    {
        _installer = installer;
        _dialogs = dialogs;
        _log = log;
    }

    [RelayCommand]
    private void BrowseForFile()
    {
        var path = _dialogs.PickInfFile();
        if (path is null) return;
        LoadInf(path);
    }

    [RelayCommand]
    private void BrowseForZip()
    {
        var path = _dialogs.PickZipFile();
        if (path is null) return;
        LoadFromZip(path);
    }

    [RelayCommand]
    private void BrowseForFolder()
    {
        var path = _dialogs.PickFolder();
        if (path is null) return;
        LoadFromFolder(path);
    }

    public void HandleDroppedPaths(IEnumerable<string> paths)
    {
        foreach (var p in paths)
        {
            if (Directory.Exists(p)) { LoadFromFolder(p); return; }
            if (File.Exists(p))
            {
                var ext = Path.GetExtension(p).ToLowerInvariant();
                if (ext == ".inf") { LoadInf(p); return; }
                if (ext == ".zip") { LoadFromZip(p); return; }
            }
        }
        StatusMessage = "El elemento soltado no es un .inf, .zip o carpeta.";
    }

    private void LoadInf(string path)
    {
        Rows.Clear();
        Rows.Add(new InfRow(path, Path.GetFileName(path), null, null) { IsSelected = true });
        LoadedFromPath = path;
        StatusMessage = $"1 archivo INF cargado: {Path.GetFileName(path)}";
    }

    private void LoadFromFolder(string folder)
    {
        var found = InfDiscovery.Discover(folder).ToList();
        Rows.Clear();
        foreach (var d in found)
            Rows.Add(new InfRow(d.FullPath, d.FileName, d.ClassName, d.Version) { IsSelected = true });
        LoadedFromPath = folder;
        StatusMessage = found.Count == 0
            ? "No se encontraron archivos .inf en la carpeta."
            : $"{found.Count} archivos INF encontrados en la carpeta.";
    }

    private void LoadFromZip(string zipPath)
    {
        try
        {
            var extracted = ZipExtractor.ExtractToTemp(zipPath);
            LoadFromFolder(extracted);
            LoadedFromPath = zipPath;
        }
        catch (Exception ex)
        {
            _dialogs.ShowError("Error al extraer ZIP", ex.Message);
        }
    }

    [RelayCommand]
    private async Task InstallSelectedAsync(CancellationToken ct)
    {
        var selected = Rows.Where(r => r.IsSelected).ToList();
        if (selected.Count == 0) { StatusMessage = "No hay nada seleccionado."; return; }

        IsWorking = true;
        var ok = 0;
        var fail = 0;
        foreach (var row in selected)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            row.Result = "Instalando...";
            var r = await _installer.InstallInfAsync(row.Path, ct);
            await _log.AppendAsync(new ChangeLogEntry
            {
                Ts = DateTime.UtcNow.ToString("o"),
                Action = ChangeAction.Install,
                Target = row.Path,
                Result = r.IsSuccess ? ChangeResult.Success : ChangeResult.Failure,
                DurationMs = sw.ElapsedMilliseconds,
                Detail = r.IsFailure ? r.Error : null
            }, ct);
            if (r.IsSuccess) { row.Result = "OK"; ok++; }
            else { row.Result = r.Error ?? "Error"; fail++; }
        }
        IsWorking = false;
        StatusMessage = $"Instalación finalizada: {ok} OK, {fail} fallaron.";
    }
}

public sealed partial class InfRow : ObservableObject
{
    public string Path { get; }
    public string FileName { get; }
    public string? ClassName { get; }
    public string? Version { get; }

    [ObservableProperty] private bool _isSelected;
    [ObservableProperty] private string? _result;

    public InfRow(string path, string fileName, string? className, string? version)
    {
        Path = path;
        FileName = fileName;
        ClassName = className;
        Version = version;
    }
}
