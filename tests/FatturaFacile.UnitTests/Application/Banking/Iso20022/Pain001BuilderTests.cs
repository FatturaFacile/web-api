// <copyright file="Pain001BuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;
using FatturaFacile.Application.Banking.Iso20022;

namespace FatturaFacile.UnitTests.Application.Banking.Iso20022;

public sealed class Pain001BuilderTests
{
    private static readonly DateTime Created = new(2026, 7, 5, 8, 30, 15, DateTimeKind.Utc);

    [Fact]
    public void Build_Version03Italian_WritesTheSepaDocument()
    {
        var xml = Pain001Builder.Build(Document(Pain001Builder.Version03, Pain001Builder.SchemeIt, Payment("INV-1", 100.5m), Payment("INV-2", 20m)));

        var root = XDocument.Parse(xml).Root!;
        var ns = XNamespace.Get("urn:iso:std:iso:20022:tech:xsd:pain.001.001.03");
        Assert.Equal(ns + "Document", root.Name);
        Assert.Equal(("MSG1", "2026-07-05T08:30:15", "2", "120.50"), (Text(root, "MsgId"), Text(root, "CreDtTm"), Text(root, "NbOfTxs"), Text(root, "CtrlSum")));
        Assert.Equal("SEPA", Text(root, "Cd"));
        Assert.Equal("SLEV", Text(root, "ChrgBr"));
        Assert.Equal("2026-07-06", root.Descendants(ns + "ReqdExctnDt").Single().Value);
        Assert.Equal("NOTPROVIDED", Text(root, "Id", "Othr"));
        Assert.Equal(2, root.Descendants(ns + "CdtTrfTxInf").Count());
        Assert.Equal("EUR", root.Descendants(ns + "InstdAmt").First().Attribute("Ccy")!.Value);
        Assert.StartsWith("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", xml, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_Version09Swiss_WritesTheDateElementAndNoSepaMarkers()
    {
        var xml = Pain001Builder.Build(Document(Pain001Builder.Version09, Pain001Builder.SchemeCh, Payment("INV-1", 10m)));

        var root = XDocument.Parse(xml).Root!;
        var ns = XNamespace.Get("urn:iso:std:iso:20022:tech:xsd:pain.001.001.09");
        Assert.Equal(ns + "Document", root.Name);
        Assert.Equal("2026-07-06", root.Descendants(ns + "ReqdExctnDt").Single().Element(ns + "Dt")!.Value);
        Assert.Empty(root.Descendants(ns + "SvcLvl"));
        Assert.Empty(root.Descendants(ns + "ChrgBr"));
    }

    [Fact]
    public void Build_CutsTheTextsToTheLengthsOfTheStandard()
    {
        var payment = new Pain001Payment(new string('e', 50), new string('n', 90), "IT60X0542811101000000123456", 1m, new string('r', 200));
        var document = Document(Pain001Builder.Version03, Pain001Builder.SchemeIt, payment) with { MessageId = new string('m', 50), DebtorName = new string('d', 90) };

        var root = XDocument.Parse(Pain001Builder.Build(document)).Root!;

        Assert.Equal(35, Text(root, "EndToEndId")!.Length);
        Assert.Equal(70, Text(root, "Nm", "Cdtr")!.Length);
        Assert.Equal(70, Text(root, "Nm", "Dbtr")!.Length);
        Assert.Equal(140, Text(root, "Ustrd")!.Length);
        Assert.Equal(35, Text(root, "MsgId")!.Length);
        Assert.Equal(35, Text(root, "PmtInfId")!.Length);
    }

    [Fact]
    public void Build_EscapesMarkupInTheTexts()
    {
        var payment = Payment("A", 1m) with { CreditorName = "Rossi & <Figli>" };

        var xml = Pain001Builder.Build(Document(Pain001Builder.Version03, Pain001Builder.SchemeIt, payment));

        Assert.Contains("Rossi &amp; &lt;Figli&gt;", xml, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_RejectsANullDocument() =>
        Assert.Throws<ArgumentNullException>(() => Pain001Builder.Build(null!));

    [Fact]
    public void NamespaceOf_AppendsTheVersion() =>
        Assert.Equal("urn:iso:std:iso:20022:tech:xsd:pain.001.001.09", Pain001Builder.NamespaceOf("09"));

    [Theory]
    [InlineData("1", "1.00")]
    [InlineData("10.005", "10.01")]
    [InlineData("0.004", "0.00")]
    public void Format_RoundsToTwoDecimalsWithAPoint(string amount, string expected) =>
        Assert.Equal(expected, Pain001Builder.Format(decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture)));

    [Fact]
    public void IsConsistent_IsTrueForABuiltDocumentAndFalseWhenTheBodyDisagrees()
    {
        var xml = Pain001Builder.Build(Document(Pain001Builder.Version03, Pain001Builder.SchemeIt, Payment("A", 5m), Payment("B", 6m)));

        Assert.True(Pain001Builder.IsConsistent(xml));
        Assert.False(Pain001Builder.IsConsistent(xml.Replace("<CtrlSum>11.00</CtrlSum>", "<CtrlSum>12.00</CtrlSum>", StringComparison.Ordinal)));
        Assert.False(Pain001Builder.IsConsistent(xml.Replace(">2</NbOfTxs>", ">3</NbOfTxs>", StringComparison.Ordinal)));
    }

    [Fact]
    public void IsConsistent_RejectsANullDocument() =>
        Assert.Throws<ArgumentNullException>(() => Pain001Builder.IsConsistent(null!));

    private static Pain001Payment Payment(string endToEnd, decimal amount) =>
        new(endToEnd, "Acme Srl", "IT60X0542811101000000123456", amount, "Invoice " + endToEnd);

    private static Pain001Document Document(string version, string scheme, params Pain001Payment[] payments) =>
        new("MSG1", Created, version, scheme, "Fattura Facile", "CH9300762011623852957", "EUR", new DateOnly(2026, 7, 6), payments);

    private static string? Text(XElement root, string name, string? parent = null)
    {
        var elements = root.Descendants().Where(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal));
        if (parent is not null)
        {
            elements = elements.Where(e => string.Equals(e.Parent!.Name.LocalName, parent, StringComparison.Ordinal));
        }

        return elements.FirstOrDefault()?.Value;
    }
}
