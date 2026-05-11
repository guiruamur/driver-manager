using FluentAssertions;
using DriverManager.Core.Conflicts;
using Xunit;

namespace DriverManager.Core.Tests;

public class ProblemCodeMapperTests
{
    [Fact]
    public void MapFromInt_returns_known_code_for_known_value()
    {
        ProblemCodeMapper.MapFromInt(10).Should().Be(ProblemCode.CannotStart);
        ProblemCodeMapper.MapFromInt(28).Should().Be(ProblemCode.DeviceFailedDriverLoad);
        ProblemCodeMapper.MapFromInt(0).Should().Be(ProblemCode.None);
    }

    [Fact]
    public void MapFromInt_returns_Unknown_for_unrecognized_value()
    {
        ProblemCodeMapper.MapFromInt(7777).Should().Be(ProblemCode.Unknown);
    }

    [Fact]
    public void Describe_returns_spanish_description_for_known_code()
    {
        ProblemCodeMapper.Describe(ProblemCode.CannotStart)
            .Should().Be("El dispositivo no puede iniciar (código 10).");
    }

    [Fact]
    public void Describe_returns_generic_message_for_None()
    {
        ProblemCodeMapper.Describe(ProblemCode.None)
            .Should().Be("Sin problemas detectados.");
    }

    [Fact]
    public void Describe_returns_generic_message_for_Unknown()
    {
        ProblemCodeMapper.Describe(ProblemCode.Unknown)
            .Should().Contain("desconocido");
    }
}
