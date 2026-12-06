// <copyright file="ConfirmationVarianceCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ConfirmationVarianceCalculatorTests
{
    [Fact]
    public void Calculate_ReportsNoVarianceForAnUnchangedLine()
    {
        var variance = ConfirmationVarianceCalculator.Calculate(Line(10m, 5m), 10m, 5m, TestDays.Of("2026-12-10"), TestDays.Of("2026-12-10"), reason: null);

        Assert.Equal((0m, 0m, 0m, 0m, 0m, 0), (variance.QuantityVariance, variance.QuantityVarianceBase, variance.PriceVariance, variance.PriceVariancePercent, variance.LineTotalVariance, variance.DeliveryDelayDays));
        Assert.False(ConfirmationVarianceCalculator.Differs(variance));
    }

    [Fact]
    public void Calculate_ComputesQuantityPriceAndTotalVariances()
    {
        var variance = ConfirmationVarianceCalculator.Calculate(Line(10m, 5m), 8m, 6m, requested: null, confirmed: null, "Short");

        Assert.Equal((-2m, 1m, 20m, 8m, "Short"), (variance.QuantityVariance, variance.PriceVariance, variance.PriceVariancePercent, variance.LineTotalVariance, variance.Reason));
        Assert.True(ConfirmationVarianceCalculator.Differs(variance));
    }

    [Fact]
    public void Calculate_ConvertsTheQuantityVarianceToBaseUnits()
    {
        var variance = ConfirmationVarianceCalculator.Calculate(Line(10m, 5m, factor: 12m), 11m, 5m, requested: null, confirmed: null, reason: null);

        Assert.Equal((1m, 12m), (variance.QuantityVariance, variance.QuantityVarianceBase));
    }

    [Fact]
    public void Calculate_HasNoPricePercentWhenTheOrderedPriceIsZero()
    {
        var variance = ConfirmationVarianceCalculator.Calculate(Line(10m, 0m), 10m, 3m, requested: null, confirmed: null, reason: null);

        Assert.Equal((3m, 0m), (variance.PriceVariance, variance.PriceVariancePercent));
    }

    [Theory]
    [InlineData("2026-12-10", "2026-12-15", 5)]
    [InlineData("2026-12-10", "2026-12-08", -2)]
    public void Calculate_MeasuresTheDeliveryDelayInDays(string requested, string confirmed, int days)
    {
        var variance = ConfirmationVarianceCalculator.Calculate(Line(10m, 5m), 10m, 5m, TestDays.Of(requested), TestDays.Of(confirmed), reason: null);

        Assert.Equal((TestDays.Of(requested), TestDays.Of(confirmed), days), (variance.RequestedDeliveryDate, variance.ConfirmedDeliveryDate, variance.DeliveryDelayDays));
    }

    [Fact]
    public void Calculate_HasNoDelayWhenADayIsMissing()
    {
        var withoutRequested = ConfirmationVarianceCalculator.Calculate(Line(10m, 5m), 10m, 5m, requested: null, TestDays.Of("2026-12-15"), reason: null);
        var withoutConfirmed = ConfirmationVarianceCalculator.Calculate(Line(10m, 5m), 10m, 5m, TestDays.Of("2026-12-15"), confirmed: null, reason: null);

        Assert.Equal((0, 0), (withoutRequested.DeliveryDelayDays, withoutConfirmed.DeliveryDelayDays));
    }

    [Fact]
    public void Calculate_RejectsAMissingLine() =>
        Assert.Throws<ArgumentNullException>(() => ConfirmationVarianceCalculator.Calculate(null!, 1m, 1m, null, null, null));

    [Fact]
    public void Differs_IsTrueForAQuantityAPriceOrALaterDelivery()
    {
        Assert.True(ConfirmationVarianceCalculator.Differs(Variance(quantity: 1m)));
        Assert.True(ConfirmationVarianceCalculator.Differs(Variance(price: -1m)));
        Assert.True(ConfirmationVarianceCalculator.Differs(Variance(delay: 1)));
    }

    [Fact]
    public void Differs_IsFalseForAnEarlierDelivery() => Assert.False(ConfirmationVarianceCalculator.Differs(Variance(delay: -3)));

    [Fact]
    public void Differs_RejectsAMissingVariance() => Assert.Throws<ArgumentNullException>(() => ConfirmationVarianceCalculator.Differs(null!));

    [Theory]
    [InlineData("0", "0", "0", false)]
    [InlineData("1", "0", "0", true)]
    [InlineData("-1", "0", "0", true)]
    [InlineData("0", "5", "5", false)]
    [InlineData("0", "5.01", "5", true)]
    [InlineData("0", "-5.01", "5", true)]
    [InlineData("0", "5", "4.9", true)]
    public void NeedsReview_ComparesTheVarianceWithTheTolerance(string quantity, string percent, string tolerance, bool expected)
    {
        var variance = Variance(quantity: Parse(quantity), percent: Parse(percent));

        Assert.Equal(expected, ConfirmationVarianceCalculator.NeedsReview(variance, Parse(tolerance)));
    }

    [Fact]
    public void NeedsReview_RejectsAMissingVariance() => Assert.Throws<ArgumentNullException>(() => ConfirmationVarianceCalculator.NeedsReview(null!, 0m));

    private static decimal Parse(string text) => decimal.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

    private static ConfirmationLineVariance Variance(decimal quantity = 0m, decimal price = 0m, decimal percent = 0m, int delay = 0) =>
        new(null, null, quantity, quantity, price, percent, 0m, delay, null);

    private static PurchaseOrderLine Line(decimal quantity, decimal price, decimal factor = 1m)
    {
        var line = new PurchaseOrderLine(Guid.NewGuid(), 1, "Line", quantity);
        line.ApplyTerms(new PurchaseOrderLineTerms
        {
            Uom = "PCE",
            BaseUom = "PCE",
            UomConversionFactor = factor,
            QuantityBaseOrdered = quantity * factor,
            UnitPrice = price,
            TaxRate = 22m,
            LineNetAmount = quantity * price,
            LineTaxAmount = 0m,
            LineTotalAmount = quantity * price,
        });
        return line;
    }
}
