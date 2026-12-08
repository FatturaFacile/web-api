// <copyright file="BezugsteuerDetectorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat;
using FatturaFacile.Domain.Enums;

namespace FatturaFacile.UnitTests.Application.SwissVat;

public sealed class BezugsteuerDetectorTests
{
    [Theory]
    [InlineData("DE", 0, true)]
    [InlineData("de", -1, true)]
    [InlineData("CH", 0, false)]
    [InlineData(" li ", 0, false)]
    [InlineData("DE", 1, false)]
    [InlineData("", 0, false)]
    [InlineData(null, 0, false)]
    public void IsSubjectToBezugsteuer_NeedsAForeignSupplierWithoutSwissVat(string? country, int tax, bool expected) =>
        Assert.Equal(expected, BezugsteuerDetector.IsSubjectToBezugsteuer(country, tax));

    [Theory]
    [InlineData("Adobe licence", BezugsteuerCategory.SoftwareCloud)]
    [InlineData("Beratung Q1", BezugsteuerCategory.Consulting)]
    [InlineData("Sviluppo applicativo", BezugsteuerCategory.ItServices)]
    [InlineData("Werbung online", BezugsteuerCategory.Marketing)]
    [InlineData("VoIP traffic", BezugsteuerCategory.Telecom)]
    [InlineData("Trademark fee", BezugsteuerCategory.Royalties)]
    [InlineData("Chairs", BezugsteuerCategory.OtherCrossBorderService)]
    [InlineData(" ", BezugsteuerCategory.OtherCrossBorderService)]
    [InlineData(null, BezugsteuerCategory.OtherCrossBorderService)]
    public void InferCategory_UsesTheKeywords(string? text, BezugsteuerCategory expected) =>
        Assert.Equal(expected, BezugsteuerDetector.InferCategory(text));

    [Fact]
    public void Evaluate_BuildsADetectedEntry()
    {
        var entry = BezugsteuerDetector.Evaluate("ACME", " de ", "1", new DateOnly(2026, 1, 1), "SaaS", 100m, 0m, SwissVatMethod.Effective)!;

        Assert.Equal(("DE", 8.1m, 8.1m, 8.1m, "383", BezugsteuerStatus.Detected), (entry.SupplierCountry, entry.VatRatePercent, entry.TaxAmountChf, entry.DeductibleInputTaxChf, entry.AfcBox, entry.Status));
        Assert.Equal(0m, BezugsteuerDetector.Evaluate("ACME", "DE", "1", new DateOnly(2026, 1, 1), "x", 100m, 0m, SwissVatMethod.Saldosteuersatz)!.DeductibleInputTaxChf);
    }

    [Theory]
    [InlineData("CH", 100)]
    [InlineData("DE", 0)]
    public void Evaluate_IgnoresDomesticOrEmptyInvoices(string country, int net) =>
        Assert.Null(BezugsteuerDetector.Evaluate("ACME", country, "1", new DateOnly(2026, 1, 1), "x", net, 0m, SwissVatMethod.Effective));
}
