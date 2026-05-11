using System.IO.Compression;

namespace DriverManager.Os.FileSystem;

public static class ZipExtractor
{
    public static string ExtractToTemp(string zipPath)
    {
        if (!File.Exists(zipPath)) throw new FileNotFoundException(zipPath);
        var dest = Path.Combine(Path.GetTempPath(), $"DriverManager-extract-{Guid.NewGuid():N}");
        Directory.CreateDirectory(dest);
        ZipFile.ExtractToDirectory(zipPath, dest);
        return dest;
    }
}
