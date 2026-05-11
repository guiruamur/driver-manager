using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverManager.Core.Models;
using DriverManager.Core.Services;

namespace DriverManager.App.ViewModels;

public sealed partial class EventLogTabViewModel : ObservableObject
{
    private readonly IEventLogService _service;

    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string? _errorMessage;
    [ObservableProperty] private DateTime _since = DateTime.Now.AddDays(-7);
    [ObservableProperty] private DateTime _until = DateTime.Now;
    [ObservableProperty] private bool _includeWarnings = true;
    [ObservableProperty] private bool _includeErrors = true;
    [ObservableProperty] private bool _includeCritical = true;
    [ObservableProperty] private EventLogEntry? _selected;

    public ObservableCollection<EventLogEntry> Entries { get; } = new();

    public EventLogTabViewModel(IEventLogService service)
    {
        _service = service;
    }

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct)
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var levels = new List<EventLevel>();
            if (IncludeCritical) levels.Add(EventLevel.Critical);
            if (IncludeErrors) levels.Add(EventLevel.Error);
            if (IncludeWarnings) levels.Add(EventLevel.Warning);

            var sinceUtc = Since.ToUniversalTime();
            var untilUtc = Until.ToUniversalTime();

            var result = await _service.QueryRecentAsync(sinceUtc, untilUtc, levels, 500, ct);
            if (result.IsFailure) { ErrorMessage = result.Error; return; }

            Entries.Clear();
            foreach (var e in result.Value) Entries.Add(e);
        }
        finally { IsLoading = false; }
    }
}
