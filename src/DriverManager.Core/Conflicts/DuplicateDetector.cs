using DriverManager.Core.Models;

namespace DriverManager.Core.Conflicts;

public static class DuplicateDetector
{
    public static IReadOnlyList<StoreDriverPackage> Detect(IEnumerable<StoreDriverPackage> input)
    {
        var packages = input.ToList();
        var groups = packages.GroupBy(p => (p.OriginalInfName.ToLowerInvariant(), p.ClassGuid?.ToLowerInvariant())).ToList();

        var result = new List<StoreDriverPackage>(packages.Count);
        foreach (var g in groups)
        {
            var members = g.ToList();
            if (members.Count == 1)
            {
                result.Add(members[0]);
                continue;
            }

            var newest = members
                .OrderByDescending(p => p.Date ?? DateTime.MinValue)
                .ThenByDescending(p => p.Version, StringComparer.Ordinal)
                .First();

            foreach (var p in members)
            {
                result.Add(new StoreDriverPackage
                {
                    Name = p.Name,
                    Provider = p.Provider,
                    Version = p.Version,
                    Date = p.Date,
                    Signature = p.Signature,
                    Signer = p.Signer,
                    Status = p.Status,
                    OemInfName = p.OemInfName,
                    OriginalInfName = p.OriginalInfName,
                    ClassGuid = p.ClassGuid,
                    ClassName = p.ClassName,
                    SizeBytes = p.SizeBytes,
                    IsDuplicate = true,
                    IsCandidateForCleanup = !ReferenceEquals(p, newest)
                });
            }
        }
        return result;
    }
}
