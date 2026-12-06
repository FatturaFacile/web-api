// <copyright file="MatchSummarizerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class MatchSummarizerTests
{
    private static readonly MatchTolerance[] Tolerances = [new MatchTolerance(1m, 0m, 0m, 0m)];

    [Fact]
    public void Summarize_CleanLinesAreMatched()
    {
        var result = MatchSummarizer.Summarize(InvoiceMatchTypes.ThreeWay, [Line(InvoiceMatchLineStatuses.Matched, grIr: 50m), Line(InvoiceMatchLineStatuses.Accepted, grIr: 25m)], (100m, 75m, 75m), "EUR", Tolerances);

        Assert.Equal(InvoiceMatchStatuses.Matched, result.Status);
        Assert.Equal((InvoiceMatchTypes.ThreeWay, 0, 2), (result.Type, result.Figures.DiscrepancyCount, result.Figures.LineCount));
        Assert.Equal((100m, 75m, 75m, 75m), (result.Figures.OrderedTotal, result.Figures.ReceivedTotal, result.Figures.InvoicedTotal, result.Figures.GrIrAmount));
        Assert.Equal(0m, result.Figures.PriceVarianceAmount);
        Assert.Equal("EUR", result.Figures.Currency);
        Assert.Same(Tolerances, result.Tolerances);
    }

    [Fact]
    public void Summarize_ALineWithinToleranceMakesTheRunWithinTolerance()
    {
        var result = MatchSummarizer.Summarize(InvoiceMatchTypes.TwoWay, [Line(InvoiceMatchLineStatuses.Matched), Line(InvoiceMatchLineStatuses.WithinTolerance, amountVariance: 1.5m)], (100m, 0m, 100m), "EUR", Tolerances);

        Assert.Equal(InvoiceMatchStatuses.WithinTolerance, result.Status);
        Assert.Equal(1.5m, result.Figures.VarianceAmount);
        Assert.Equal(1.5m, result.Figures.VariancePercent);
    }

    [Theory]
    [InlineData(InvoiceMatchLineStatuses.PriceVariance)]
    [InlineData(InvoiceMatchLineStatuses.QuantityVariance)]
    [InlineData(InvoiceMatchLineStatuses.NotReceived)]
    [InlineData(InvoiceMatchLineStatuses.Unmatched)]
    public void Summarize_ABlockingLineBlocksTheRun(string lineStatus)
    {
        var result = MatchSummarizer.Summarize(InvoiceMatchTypes.ThreeWay, [Line(InvoiceMatchLineStatuses.WithinTolerance), Line(lineStatus)], (100m, 100m, 100m), "EUR", Tolerances);

        Assert.Equal(InvoiceMatchStatuses.BlockedDiscrepancy, result.Status);
        Assert.Equal(1, result.Figures.DiscrepancyCount);
    }

    [Fact]
    public void Summarize_TheVarianceAddsTheAmountTheOverBilledQuantityAndTheUnmatchedInvoiceLines()
    {
        var lines = new[]
        {
            Line(InvoiceMatchLineStatuses.PriceVariance, amountVariance: 10m),
            Line(InvoiceMatchLineStatuses.QuantityVariance, quantityVariance: 2m, orderedUnitPrice: 5m),
            Line(InvoiceMatchLineStatuses.QuantityVariance, quantityVariance: -3m, orderedUnitPrice: 5m),
            new MatchLineResult(4, Guid.NewGuid(), null, "Extra", InvoiceMatchLineStatuses.Unmatched, Figures(invoicedQuantity: 3m, invoicedUnitPrice: 4m), null, ["Extra line"]),
            new MatchLineResult(5, null, Guid.NewGuid(), "Missing", InvoiceMatchLineStatuses.NotReceived, Figures(invoicedQuantity: 9m, invoicedUnitPrice: 9m), null, []),
        };

        var result = MatchSummarizer.Summarize(InvoiceMatchTypes.ThreeWay, lines, (200m, 100m, 100m), "CHF", Tolerances);

        Assert.Equal(32m, result.Figures.VarianceAmount);
        Assert.Equal(32m, result.Figures.VariancePercent);
        Assert.Equal("CHF", result.Figures.Currency);
        Assert.Equal(5, result.Figures.DiscrepancyCount);
    }

    [Fact]
    public void Summarize_ThePriceVarianceIsTheInvoiceNetNotClearedByTheGoodsReceived()
    {
        var result = MatchSummarizer.Summarize(InvoiceMatchTypes.ThreeWay, [Line(InvoiceMatchLineStatuses.Matched, grIr: 80m)], (100m, 80m, 100m), "EUR", Tolerances);
        var over = MatchSummarizer.Summarize(InvoiceMatchTypes.ThreeWay, [Line(InvoiceMatchLineStatuses.Matched, grIr: 120m)], (100m, 120m, 100m), "EUR", Tolerances);

        Assert.Equal(20m, result.Figures.PriceVarianceAmount);
        Assert.Equal(0m, over.Figures.PriceVarianceAmount);
    }

    [Fact]
    public void Summarize_TheVariancePercentIsClampedAndZeroWithoutAnInvoiceNet()
    {
        var huge = MatchSummarizer.Summarize(InvoiceMatchTypes.TwoWay, [Line(InvoiceMatchLineStatuses.PriceVariance, amountVariance: 5000m)], (0m, 0m, 1m), "EUR", Tolerances);
        var none = MatchSummarizer.Summarize(InvoiceMatchTypes.TwoWay, [Line(InvoiceMatchLineStatuses.PriceVariance, amountVariance: 5m)], (0m, 0m, 0m), "EUR", Tolerances);

        Assert.Equal(MatchAmounts.MaxPercent, huge.Figures.VariancePercent);
        Assert.Equal(0m, none.Figures.VariancePercent);
    }

    [Fact]
    public void Summarize_TheReasonsOfTheLinesAreMergedWithoutDuplicates()
    {
        var lines = new[]
        {
            new MatchLineResult(1, null, null, null, InvoiceMatchLineStatuses.Matched, Figures(), null, ["a", "b"]),
            new MatchLineResult(2, null, null, null, InvoiceMatchLineStatuses.Matched, Figures(), null, ["b", "c"]),
        };

        var result = MatchSummarizer.Summarize(InvoiceMatchTypes.TwoWay, lines, (0m, 0m, 0m), "EUR", []);

        Assert.Equal(["a", "b", "c"], result.Reasons);
    }

    [Fact]
    public void Summarize_NoLinesIsMatched()
    {
        var result = MatchSummarizer.Summarize(InvoiceMatchTypes.TwoWay, [], (0m, 0m, 0m), "EUR", []);

        Assert.Equal(InvoiceMatchStatuses.Matched, result.Status);
        Assert.Empty(result.Lines);
    }

    [Fact]
    public void Summarize_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => MatchSummarizer.Summarize(InvoiceMatchTypes.TwoWay, null!, (0m, 0m, 0m), "EUR", []));
        Assert.Throws<ArgumentNullException>(() => MatchSummarizer.Summarize(InvoiceMatchTypes.TwoWay, [], (0m, 0m, 0m), "EUR", null!));
    }

    private static InvoiceMatchLineFigures Figures(decimal amountVariance = 0m, decimal quantityVariance = 0m, decimal orderedUnitPrice = 0m, decimal grIr = 0m, decimal invoicedQuantity = 0m, decimal invoicedUnitPrice = 0m) =>
        new(true, 0m, 0m, 0m, invoicedQuantity, orderedUnitPrice, invoicedUnitPrice, quantityVariance, 0m, 0m, amountVariance, 0m, 0m, grIr);

    private static MatchLineResult Line(string status, decimal amountVariance = 0m, decimal quantityVariance = 0m, decimal orderedUnitPrice = 0m, decimal grIr = 0m) =>
        new(1, Guid.NewGuid(), Guid.NewGuid(), "Line", status, Figures(amountVariance, quantityVariance, orderedUnitPrice, grIr), null, []);
}
