using DriverManager.Core.Services;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class ErrorTranslatorTests
{
    [Fact]
    public void Translate_known_pnputil_messages()
    {
        ErrorTranslator.Translate("Access is denied.")
            .Should().Contain("Acceso denegado");
        ErrorTranslator.Translate("The driver package was not found.")
            .Should().Contain("no encontrado");
        ErrorTranslator.Translate("The driver is in use.")
            .Should().Contain("en uso");
    }

    [Fact]
    public void Translate_passes_through_unknown_messages_with_marker()
    {
        var result = ErrorTranslator.Translate("Some random new error from Windows 12");
        result.Should().Contain("Some random new error from Windows 12");
    }

    [Fact]
    public void Translate_handles_null_or_empty()
    {
        ErrorTranslator.Translate(null).Should().NotBeNullOrEmpty();
        ErrorTranslator.Translate("").Should().NotBeNullOrEmpty();
    }
}
