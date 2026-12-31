// <copyright file="TrustListParserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Infrastructure.ElectronicSignature;

namespace FatturaFacile.IntegrationTests.ElectronicSignature;

/// <summary>The reader of an ETSI trusted list.</summary>
public sealed class TrustListParserTests
{
    private const string Types = "http://uri.etsi.org/TrstSvc/Svctype/";
    private const string Statuses = "http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/";

    [Fact]
    public void Parse_KeepsTheQualifiedServicesInForce()
    {
        var services = Service("CA/QC", "granted", "AQID", "not base64!", "  ")
            + Service("TSA/QTST", "accredited", "BAUG")
            + Service("CA/QC", "recognisedatnationallevel", "BwgJ")
            + Service("CA/QC", "withdrawn", "CgsM")
            + Service("TSA", "granted", "DQ4P")
            + "<ServiceInformation><X509Certificate>EBES</X509Certificate></ServiceInformation>"
            + $"<ServiceInformation><ServiceTypeIdentifier>{Types}CA/QC</ServiceTypeIdentifier><X509Certificate>ExQV</X509Certificate></ServiceInformation>";
        var providers = "<TrustServiceProvider><TSPName><Name>  </Name><Name> Provider </Name></TSPName>" + services + "</TrustServiceProvider>"
            + "<TrustServiceProvider>" + Service("CA/QC", "granted", "FhcY") + "</TrustServiceProvider>";

        var list = Parse("<TrustServiceStatusList xmlns=\"http://uri.etsi.org/02231/v2#\">" + providers + "</TrustServiceStatusList>");

        Assert.Equal(["AQID", "BAUG", "BwgJ", "FhcY"], list.Certificates.Select(c => Convert.ToBase64String(c.Der.Span)));
        Assert.Equal(["Provider", "Provider", "Provider", null], list.Certificates.Select(c => c.ProviderName));
        Assert.Equal(Types + "TSA/QTST", list.Certificates[1].ServiceType);
        Assert.Empty(list.Pointers);
    }

    [Fact]
    public void Parse_FollowsOnlyTheAbsoluteXmlPointers()
    {
        var pointers = Pointer("https://lists.example.org/a.xml", "application/vnd.etsi.tsl+xml")
            + Pointer("https://lists.example.org/a.pdf", "application/pdf")
            + Pointer("https://lists.example.org/b.xml", mime: null)
            + Pointer("relative.xml", mime: null)
            + Pointer(location: null, mime: null);

        var list = Parse("<TrustServiceStatusList>" + pointers + "</TrustServiceStatusList>");

        Assert.Equal(["https://lists.example.org/a.xml", "https://lists.example.org/b.xml"], list.Pointers.Select(p => p.ToString()));
        Assert.Empty(list.Certificates);
    }

    [Theory]
    [InlineData("<TrustServiceStatusList>", "The trusted list is not a valid XML document")]
    [InlineData("<!DOCTYPE a [<!ENTITY x \"y\">]><TrustServiceStatusList>&x;</TrustServiceStatusList>", "The trusted list is not a valid XML document")]
    [InlineData("<html/>", "The document is not a trusted list.")]
    public void Parse_RefusesWhatIsNotATrustedList(string xml, string message)
    {
        var failure = Assert.Throws<UpstreamFailureException>(() => Parse(xml));

        Assert.Equal("signature_trust_list_invalid", failure.Code);
        Assert.StartsWith(message, failure.Message, StringComparison.Ordinal);
    }

    private static TrustListDocument Parse(string xml)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));
        return TrustListParser.Parse(stream);
    }

    private static string Service(string type, string status, params string[] certificates) =>
        $"<ServiceInformation><ServiceTypeIdentifier>{Types}{type}</ServiceTypeIdentifier>"
        + string.Concat(certificates.Select(c => $"<X509Certificate>{c}</X509Certificate>"))
        + $"<ServiceStatus>{Statuses}{status}</ServiceStatus></ServiceInformation>";

    private static string Pointer(string? location, string? mime) =>
        "<OtherTSLPointer>"
        + (location is null ? string.Empty : $"<TSLLocation> {location} </TSLLocation>")
        + (mime is null ? string.Empty : $"<MimeType>{mime}</MimeType>")
        + "</OtherTSLPointer>";
}
