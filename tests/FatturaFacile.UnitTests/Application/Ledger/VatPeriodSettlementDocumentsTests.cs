// <copyright file="VatPeriodSettlementDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatPeriodSettlementDocumentsTests
{
    private readonly VatPeriodHarness _harness = new();

    [Fact]
    public void Pdf_IsAPdfNamedAfterThePeriod()
    {
        var file = VatPeriodSettlementDocuments.Pdf(_harness.AddPeriod());

        Assert.Equal(("application/pdf", "vat-settlement-monthly-2026-03-01.pdf"), (file.ContentType, file.FileName));
        Assert.StartsWith("%PDF", Encoding.Latin1.GetString(file.Content.Span), StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_ASnapshotThatIsNotAnObjectStillGivesADocument()
    {
        var file = VatPeriodSettlementDocuments.Pdf(_harness.AddPeriod(calculationJson: "[]"));

        Assert.StartsWith("%PDF", Encoding.Latin1.GetString(file.Content.Span), StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_RefusesAMissingPeriod() =>
        Assert.Throws<ArgumentNullException>(() => VatPeriodSettlementDocuments.Pdf(null!));

    [Fact]
    public void Xml_WritesTheIdentityAndTheSnapshotAsElements()
    {
        var file = VatPeriodSettlementDocuments.Xml(_harness.AddPeriod());
        var root = XDocument.Parse(Encoding.UTF8.GetString(file.Content.Span)).Root!;
        var calculation = root.Element("Calculation")!;

        Assert.Equal(("application/xml", "vat-settlement-monthly-2026-03-01.xml", "VatSettlementPeriod"), (file.ContentType, file.FileName, root.Name.LocalName));
        Assert.Equal(("IT", "monthly", "2026-03-01", "2026-03-31", "LOCKED", "110.00"), (root.Element("Jurisdiction")!.Value, root.Element("PeriodType")!.Value, root.Element("PeriodFrom")!.Value, root.Element("PeriodTo")!.Value, root.Element("Status")!.Value, root.Element("PayableAmount")!.Value));
        Assert.Equal(("calculated", "110.00", "True", string.Empty), (calculation.Element("Status")!.Value, calculation.Element("PayableAmount")!.Value, calculation.Element("Flag")!.Value, calculation.Element("Details")!.Value));
        Assert.Equal("22.00", calculation.Element("RateBreakdown")!.Element("Item")!.Element("Rate")!.Value);
        Assert.Equal("1", calculation.Element("Nested")!.Element("FirstValue")!.Value);
    }

    [Fact]
    public void Xml_RefusesAMissingPeriod() =>
        Assert.Throws<ArgumentNullException>(() => VatPeriodSettlementDocuments.Xml(null!));
}
