using System.Globalization;
using System.Xml.Linq;

namespace DriverManager.Os.Pnputil;

public static class PnputilXmlParser
{
    public static IEnumerable<PnputilEntry> Parse(string xml)
    {
        if (string.IsNullOrWhiteSpace(xml)) return [];
        try
        {
            var doc = XDocument.Parse(xml);
            return doc.Descendants("Driver").Select(BuildEntry).ToList();
        }
        catch (System.Xml.XmlException)
        {
            return [];
        }
    }

    private static PnputilEntry BuildEntry(XElement el)
    {
        string? E(string name) => el.Element(name)?.Value;

        var oem = el.Attribute("DriverName")?.Value ?? "";
        var orig = E("OriginalName") ?? "";
        var provider = E("ProviderName");
        var className = E("ClassName");
        var classGuid = E("ClassGuid");
        var signer = E("SignerName");

        string? version = null;
        DateTime? date = null;
        var rawVer = E("DriverVersion");
        if (!string.IsNullOrWhiteSpace(rawVer))
        {
            var parts = rawVer.Split(' ', 2);
            if (parts.Length == 2 &&
                DateTime.TryParseExact(parts[0], "MM/dd/yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var parsedDate))
            {
                date = parsedDate;
                version = parts[1];
            }
            else
            {
                version = rawVer;
            }
        }

        return new PnputilEntry(oem, orig, provider, className, classGuid, version, date, signer);
    }
}
