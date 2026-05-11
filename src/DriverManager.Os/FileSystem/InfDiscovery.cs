using System.Text.RegularExpressions;
using DriverManager.Core.Models;

namespace DriverManager.Os.FileSystem;

public static class InfDiscovery
{
    private static readonly Regex ClassRegex = new(
        @"^\s*Class\s*=\s*(?<v>[^\s;]+)", RegexOptions.IgnoreCase | RegexOptions.Multiline);
    private static readonly Regex VersionRegex = new(
        @"^\s*DriverVer\s*=\s*(?<v>[^;\r\n]+)", RegexOptions.IgnoreCase | RegexOptions.Multiline);

    public static IEnumerable<DiscoveredInf> Discover(string directory)
    {
        if (!Directory.Exists(directory)) yield break;

        var files = Directory.EnumerateFiles(directory, "*.inf", SearchOption.AllDirectories);
        foreach (var file in files)
        {
            string? content = null;
            try { content = File.ReadAllText(file); } catch { /* skip unreadable */ }

            string? className = null;
            string? version = null;
            if (content is not null)
            {
                var classMatch = ClassRegex.Match(content);
                if (classMatch.Success) className = classMatch.Groups["v"].Value.Trim();
                var verMatch = VersionRegex.Match(content);
                if (verMatch.Success) version = verMatch.Groups["v"].Value.Trim();
            }

            yield return new DiscoveredInf(file, Path.GetFileName(file), className, version);
        }
    }
}
