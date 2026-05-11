using FluentAssertions;
using DriverManager.Core.Models;
using Xunit;

namespace DriverManager.Core.Tests;

public class ResultTests
{
    [Fact]
    public void Success_returns_value_and_no_error()
    {
        var result = Result<int>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Value.Should().Be(42);
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Failure_returns_error_and_no_value()
    {
        var result = Result<int>.Failure("kaboom");

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("kaboom");
    }

    [Fact]
    public void Accessing_value_on_failure_throws()
    {
        var result = Result<int>.Failure("kaboom");

        Action act = () => _ = result.Value;
        act.Should().Throw<InvalidOperationException>();
    }
}
