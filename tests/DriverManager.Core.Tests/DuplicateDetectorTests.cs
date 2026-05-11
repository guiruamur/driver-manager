using DriverManager.Core.Conflicts;
using DriverManager.Core.Models;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class DuplicateDetectorTests
{
    private static StoreDriverPackage Make(string oem, string orig, string classGuid, DateTime date) =>
        new()
        {
            Name = orig,
            OemInfName = oem,
            OriginalInfName = orig,
            ClassGuid = classGuid,
            Date = date
        };

    [Fact]
    public void Detects_duplicates_grouped_by_original_inf_and_class()
    {
        var packages = new[]
        {
            Make("oem10.inf", "nv.inf", "{display}", new DateTime(2023, 1, 1)),
            Make("oem11.inf", "nv.inf", "{display}", new DateTime(2024, 1, 1)),
            Make("oem12.inf", "nv.inf", "{display}", new DateTime(2024, 6, 1)),  // newest
            Make("oem20.inf", "rtl.inf", "{net}", new DateTime(2024, 1, 1))      // unique
        };

        var result = DuplicateDetector.Detect(packages);

        result.Should().HaveCount(4);
        result.Single(x => x.OemInfName == "oem12.inf").IsDuplicate.Should().BeTrue();
        result.Single(x => x.OemInfName == "oem12.inf").IsCandidateForCleanup.Should().BeFalse();
        result.Single(x => x.OemInfName == "oem10.inf").IsCandidateForCleanup.Should().BeTrue();
        result.Single(x => x.OemInfName == "oem11.inf").IsCandidateForCleanup.Should().BeTrue();
        result.Single(x => x.OemInfName == "oem20.inf").IsDuplicate.Should().BeFalse();
    }

    [Fact]
    public void Single_package_is_never_marked_as_duplicate()
    {
        var packages = new[]
        {
            Make("oem10.inf", "nv.inf", "{display}", DateTime.Now)
        };

        var result = DuplicateDetector.Detect(packages);
        result.Single().IsDuplicate.Should().BeFalse();
        result.Single().IsCandidateForCleanup.Should().BeFalse();
    }

    [Fact]
    public void Treats_different_class_as_different_groups()
    {
        var packages = new[]
        {
            Make("oem10.inf", "x.inf", "{display}", DateTime.Now),
            Make("oem11.inf", "x.inf", "{net}", DateTime.Now)
        };

        DuplicateDetector.Detect(packages).Should().AllSatisfy(p => p.IsDuplicate.Should().BeFalse());
    }
}
