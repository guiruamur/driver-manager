using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverManager.Core.Models;
using DriverManager.Core.Services;

namespace DriverManager.App.ViewModels;

public sealed partial class HistoryTabViewModel : ObservableObject
{
    private readonly IChangeLogService _log;

    public ObservableCollection<ChangeLogEntry> Entries { get; } = new();

    [ObservableProperty] private bool _isLoading;

    public HistoryTabViewModel(IChangeLogService log)
    {
        _log = log;
    }

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct)
    {
        IsLoading = true;
        try
        {
            var all = await _log.ReadAllAsync(ct);
            Entries.Clear();
            foreach (var e in all.OrderByDescending(x => x.Ts)) Entries.Add(e);
        }
        finally { IsLoading = false; }
    }
}
