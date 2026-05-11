using DriverManager.Os.Pnputil;
using FluentAssertions;
using Xunit;

namespace DriverManager.Os.Tests;

public class PnputilXmlParserTests
{
    [Fact]
    public void Parses_xml_output()
    {
        const string xml = """
        <?xml version="1.0" encoding="utf-8"?>
        <PnpUtil Version="10.0.26200" Command="/enum-drivers /format xml">
            <Driver DriverName="oem9.inf">
                <OriginalName>amdfendr.inf</OriginalName>
                <ProviderName>Advanced Micro Devices, Inc.</ProviderName>
                <ClassName>System</ClassName>
                <ClassGuid>{4d36e97d-e325-11ce-bfc1-08002be10318}</ClassGuid>
                <DriverVersion>10/28/2024 24.30.0.2</DriverVersion>
                <SignerName>Microsoft Windows Hardware Compatibility Publisher</SignerName>
                <CatalogAttributes>
                    <Attribute>Declarative</Attribute>
                </CatalogAttributes>
                <WhcpVersion>Unknown</WhcpVersion>
            </Driver>
            <Driver DriverName="oem10.inf">
                <OriginalName>x.inf</OriginalName>
                <ProviderName>X</ProviderName>
                <ClassName>Net</ClassName>
                <ClassGuid>{guid}</ClassGuid>
                <DriverVersion>01/15/2024 1.0.0.0</DriverVersion>
                <SignerName>Y</SignerName>
            </Driver>
        </PnpUtil>
        """;

        var parsed = PnputilXmlParser.Parse(xml).ToList();
        parsed.Should().HaveCount(2);
        parsed[0].OemInfName.Should().Be("oem9.inf");
        parsed[0].OriginalName.Should().Be("amdfendr.inf");
        parsed[0].Provider.Should().Be("Advanced Micro Devices, Inc.");
        parsed[0].ClassName.Should().Be("System");
        parsed[0].Date.Should().Be(new DateTime(2024, 10, 28));
        parsed[0].Version.Should().Be("24.30.0.2");
        parsed[0].Signer.Should().Contain("Microsoft");
        parsed[1].OemInfName.Should().Be("oem10.inf");
    }

    [Fact]
    public void Returns_empty_for_invalid_xml()
    {
        PnputilXmlParser.Parse("not xml").Should().BeEmpty();
        PnputilXmlParser.Parse("").Should().BeEmpty();
    }
}
