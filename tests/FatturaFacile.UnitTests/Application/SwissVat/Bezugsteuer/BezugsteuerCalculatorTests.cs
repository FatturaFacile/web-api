// <copyright file="BezugsteuerCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Bezugsteuer;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Bezugsteuer;

public sealed class BezugsteuerCalculatorTests
{
    [Fact]
    public void Compute_UsesTheStandardRateAndTheFiveCentRounding()
    {
        var settings = SwissVatConfigValues.Defaults with { RoundingMode = "standard_001" };

        var figures = BezugsteuerCalculator.Compute(100.2m, new DateOnly(2026, 1, 1), null, settings);

        Assert.Equal((8.1m, 8.1m, 8.1m, "383"), (figures.RatePercent, figures.TaxAmountChf, figures.DeductibleInputTaxChf, figures.AfcBox));
    }

    [Fact]
    public void Compute_RoundsTheRequestedRate_AndDeductsNothingUnderTheFlatRate()
    {
        var settings = SwissVatConfigValues.Defaults with { AccountingMethod = "saldosteuersatz" };

        var figures = BezugsteuerCalculator.Compute(1000m, new DateOnly(2023, 1, 1), 2.555m, settings);

        Assert.Equal((2.56m, 25.6m, 0m, "382"), (figures.RatePercent, figures.TaxAmountChf, figures.DeductibleInputTaxChf, figures.AfcBox));
        Assert.Throws<ArgumentNullException>(() => BezugsteuerCalculator.Compute(1m, new DateOnly(2026, 1, 1), null, null!));
    }

    [Fact]
    public void Categories_RoundTripThroughTheirKeys()
    {
        foreach (var category in Enum.GetValues<BezugsteuerCategory>())
        {
            Assert.Equal(category, BezugsteuerCalculator.CategoryOf(BezugsteuerCalculator.CategoryKey(category)));
        }

        Assert.Equal(SwissVatVocabulary.ServiceOther, BezugsteuerCalculator.CategoryKey((BezugsteuerCategory)999));
        Assert.Equal(BezugsteuerCategory.OtherCrossBorderService, BezugsteuerCalculator.CategoryOf(null));
    }

    [Theory]
    [InlineData("confirmed", BezugsteuerStatus.Confirmed)]
    [InlineData("excluded", BezugsteuerStatus.Excluded)]
    [InlineData("declared", BezugsteuerStatus.Declared)]
    [InlineData("detected", BezugsteuerStatus.Detected)]
    [InlineData(null, BezugsteuerStatus.Detected)]
    public void StatusOf_MapsTheStoredStatus(string? status, BezugsteuerStatus expected) =>
        Assert.Equal(expected, BezugsteuerCalculator.StatusOf(status));

    [Fact]
    public void Dto_FormatsTheAmounts()
    {
        var entry = new SwissVatHarness().AddEntry(new DateOnly(2026, 2, 5));

        var dto = SwissVatBezugsteuerDto.From(entry);

        Assert.Equal(("2026-02-05", "100.00", "1.000000", "100.00", "8.10", "8.10", "confirmed"), (dto.InvoiceDate, dto.OriginalNetAmount, dto.ExchangeRate, dto.NetAmountChf, dto.VatRatePercent, dto.TaxAmountChf, dto.Status));
        Assert.NotNull(dto.ConfirmedAt);
        Assert.Throws<ArgumentNullException>(() => SwissVatBezugsteuerDto.From(null!));
    }
}
