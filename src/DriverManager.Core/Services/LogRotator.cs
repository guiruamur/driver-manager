namespace DriverManager.Core.Services;

public static class LogRotator
{
    public const long DefaultMaxBytes = 10L * 1024 * 1024; // 10 MB
    public const int DefaultGenerations = 3;

    public static void RotateIfNeeded(string logPath, long maxBytes = DefaultMaxBytes, int generations = DefaultGenerations)
    {
        if (!File.Exists(logPath)) return;
        var size = new FileInfo(logPath).Length;
        if (size < maxBytes) return;

        // delete oldest, shift down
        for (var i = generations; i >= 1; i--)
        {
            var older = $"{logPath}.{i}";
            var newer = i == 1 ? logPath : $"{logPath}.{i - 1}";

            if (i == generations && File.Exists(older))
            {
                File.Delete(older);
                continue;
            }

            if (File.Exists(newer))
            {
                if (File.Exists(older)) File.Delete(older);
                File.Move(newer, older);
            }
        }
    }
}
