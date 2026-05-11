namespace DriverManager.Core.Services;

public sealed class AppDataLocator
{
    private readonly string _exeDir;
    private readonly Func<string, bool> _isWritable;
    private readonly Func<string> _localAppDataProvider;
    private string? _resolved;

    public AppDataLocator(
        string exeDir,
        Func<string, bool>? isWritable = null,
        Func<string>? localAppDataProvider = null)
    {
        _exeDir = exeDir;
        _isWritable = isWritable ?? IsDirectoryWritable;
        _localAppDataProvider = localAppDataProvider ??
            (() => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
    }

    public bool UsingFallback { get; private set; }

    public string GetDataDirectory()
    {
        if (_resolved is not null) return _resolved;

        if (_isWritable(_exeDir))
        {
            _resolved = Path.Combine(_exeDir, "data");
        }
        else
        {
            _resolved = Path.Combine(_localAppDataProvider(), "DriverManager");
            UsingFallback = true;
        }
        Directory.CreateDirectory(_resolved);
        return _resolved;
    }

    public string GetBackupsDirectory()
    {
        var path = Path.Combine(GetDataDirectory(), "backups");
        Directory.CreateDirectory(path);
        return path;
    }

    public string GetExportsDirectory()
    {
        var path = Path.Combine(GetDataDirectory(), "exports");
        Directory.CreateDirectory(path);
        return path;
    }

    public string GetLogsDirectory()
    {
        var path = Path.Combine(GetDataDirectory(), "logs");
        Directory.CreateDirectory(path);
        return path;
    }

    private static bool IsDirectoryWritable(string dir)
    {
        try
        {
            if (!Directory.Exists(dir)) return false;
            var probe = Path.Combine(dir, $".dm-write-{Guid.NewGuid():N}.tmp");
            File.WriteAllText(probe, "");
            File.Delete(probe);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
