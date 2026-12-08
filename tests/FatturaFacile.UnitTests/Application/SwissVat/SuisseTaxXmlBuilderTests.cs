// <copyright file="SuisseTaxXmlBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;
using FatturaFacile.Application.SwissVat;
using FatturaFacile.Domain.Enums;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat;

public sealed class SuisseTaxXmlBuilderTests
{
    private static readonly XNamespace Ns = SuisseTaxXmlBuilder.ECh0217Ns;

    [Fact]
    public void Build_NullResult_Throws() => Assert.Throws<ArgumentNullException>(() => SuisseTaxXmlBuilder.Build(null!, null, "x", true));

    [Fact]
    public void Build_WritesTheHeaderAndAValidDocument()
    {
        var xml = SuisseTaxXmlBuilder.Build(Calculate(SwissVatMethod.Effective), "CHE116281710", "Muster SA", true, "050", "CHF");

        Assert.StartsWith("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", xml, StringComparison.Ordinal);
        var root = XDocument.Parse(xml).Root!;
        var header = root.Element(Ns + "header")!;
        Assert.Equal(
            ["uid", "companyName", "settlementMethod", "considerationBasis", "declarationForm", "periodFrom", "periodTo", "currency", "quadraturaPassed"],
            header.Elements().Select(e => e.Name.LocalName));
        Assert.Equal(SwissVatHarness.ValidUid, header.Element(Ns + "uid")!.Value);
        Assert.Equal("050", header.Element(Ns + "declarationForm")!.Value);
        Assert.Equal("2026-03-31", header.Element(Ns + "periodTo")!.Value);
        Assert.Equal(["303", "313", "343", "383"], root.Element(Ns + "taxCalculationSection")!.Elements(Ns + "rateBox").Select(e => e.Attribute("code")!.Value));
        Assert.Equal("1000.00", root.Element(Ns + "turnoverSection")!.Elements().First().Attribute("amount")!.Value);
        Assert.Empty(SuisseTaxXsdValidator.ValidateSchema(xml));
    }

    [Fact]
    public void Build_FlatRate_WithoutFormOrCompanyName_StaysValid()
    {
        var result = Calculate(SwissVatMethod.Saldosteuersatz) with { ConsiderationBasis = SwissVatConsiderationBasis.Received };

        var xml = SuisseTaxXmlBuilder.Build(result, null, " ", false);

        var header = XDocument.Parse(xml).Root!.Element(Ns + "header")!;
        Assert.Null(header.Element(Ns + "declarationForm"));
        Assert.Equal("Swiss Taxpayer", header.Element(Ns + "companyName")!.Value);
        Assert.Equal("saldosteuersatz", header.Element(Ns + "settlementMethod")!.Value);
        Assert.Equal("received", header.Element(Ns + "considerationBasis")!.Value);
        Assert.Equal("false", header.Element(Ns + "quadraturaPassed")!.Value);
        Assert.Empty(SuisseTaxXsdValidator.ValidateSchema(xml));
    }

    private static SwissVatCalculationResult Calculate(SwissVatMethod method) => SwissVatCalculator.Calculate(new SwissVatCalculationInput(
        new DateOnly(2026, 1, 1),
        new DateOnly(2026, 3, 31),
        method,
        SwissVatConsiderationBasis.Agreed,
        [new(1000m, 8.1m)],
        [],
        []));
}
