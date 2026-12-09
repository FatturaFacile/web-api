// <copyright file="SwissSettlementDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SwissSettlementDocumentsTests
{
    private const string Boxes = /*lang=json,strict*/ "[{\"code\":\"200\",\"amount\":\"1220.00\"},{\"code\":\"399\",\"amount\":\"81.50\"},{\"code\":\"999\",\"amount\":\"5.00\"}]";

    [Fact]
    public void Boxes_ReadsTheStoredBoxesWithTheirLabels()
    {
        var boxes = SwissSettlementDocuments.Boxes(Settlement(Boxes));

        Assert.Equal(
            [("200", "Total consideration", 1220m), ("399", "Total tax due", 81.5m), ("999", "Box", 5m)],
            boxes.Select(b => (b.Code, b.Label, b.Amount)));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("")]
    public void Boxes_RefusesASettlementWithoutBoxes(string json)
    {
        var error = Assert.Throws<RequestValidationException>(() => SwissSettlementDocuments.Boxes(Settlement(json)));

        Assert.Contains("country", error.Errors.Keys);
    }

    [Fact]
    public void Boxes_RefusesAMissingSettlement() =>
        Assert.Throws<ArgumentNullException>(() => SwissSettlementDocuments.Boxes(null!));

    [Fact]
    public void Csv_ListsABoxPerRow()
    {
        var file = SwissSettlementDocuments.Csv(Settlement(Boxes));

        var lines = Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(("text/csv", "swiss-vat-2026-Q1.csv"), (file.ContentType, file.FileName));
        Assert.Equal(["box,description,amount", "200,\"Total consideration\",1220.00", "399,\"Total tax due\",81.50", "999,\"Box\",5.00"], lines);
    }

    [Fact]
    public void Pdf_IsAPdfWithThePeriodAndTheBoxes()
    {
        var file = SwissSettlementDocuments.Pdf(Settlement(Boxes));

        var text = Encoding.Latin1.GetString(file.Content.Span);
        Assert.Equal(("application/pdf", "swiss-vat-2026-Q1.pdf"), (file.ContentType, file.FileName));
        Assert.StartsWith("%PDF-1.4", text, StringComparison.Ordinal);
        Assert.Contains("Swiss VAT statement", text, StringComparison.Ordinal);
        Assert.Contains("Period: 2026-Q1 \\(2026-01-01 to 2026-03-31\\)", text, StringComparison.Ordinal);
        Assert.Contains("399  Total tax due: 81.50", text, StringComparison.Ordinal);
    }

    [Fact]
    public void EstvXml_CarriesThePeriodTheUidAndTheBoxes()
    {
        var file = SwissSettlementDocuments.EstvXml(Settlement(Boxes), "CHE-123.456.789 MWST");

        var root = XDocument.Parse(Encoding.UTF8.GetString(file.Content.Span)).Root!;
        Assert.Equal(("application/xml", "swiss-vat-2026-Q1.xml"), (file.ContentType, file.FileName));
        Assert.Equal(("2026-Q1", "2026-01-01", "2026-03-31", "CHF"), (root.Attribute("period")!.Value, root.Attribute("from")!.Value, root.Attribute("to")!.Value, root.Attribute("currency")!.Value));
        Assert.Equal("CHE-123.456.789 MWST", root.Element("Uid")!.Value);
        Assert.Equal(["200", "399", "999"], root.Element("Boxes")!.Elements("Box").Select(b => b.Attribute("code")!.Value));
        Assert.Equal("81.50", root.Element("Boxes")!.Elements("Box").Single(b => string.Equals(b.Attribute("code")!.Value, "399", StringComparison.Ordinal)).Attribute("amount")!.Value);
    }

    [Fact]
    public void EstvXml_WritesAnEmptyUidWhenTheCompanyHasNone()
    {
        var file = SwissSettlementDocuments.EstvXml(Settlement(Boxes), null);

        Assert.Equal(string.Empty, XDocument.Parse(Encoding.UTF8.GetString(file.Content.Span)).Root!.Element("Uid")!.Value);
    }

    private static VatSettlement Settlement(string estvBoxesJson)
    {
        var settlement = new VatSettlement("quarterly", 2026, 1, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), "CH", "CHF", null);
        settlement.ApplyCalculation(new VatSettlementFigures { EstvBoxesJson = estvBoxesJson }, null);
        return settlement;
    }
}
