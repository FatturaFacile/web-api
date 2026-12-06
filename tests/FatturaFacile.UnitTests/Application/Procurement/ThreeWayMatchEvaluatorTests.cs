// <copyright file="ThreeWayMatchEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ThreeWayMatching;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ThreeWayMatchEvaluatorTests
{
    [Fact]
    public void Evaluate_WithTheValueOfTheGoodsReceived_IsMatched()
    {
        var outcome = ThreeWayMatchEvaluator.Evaluate((100m, 100m, 0m, 100m), (0m, 0m));

        Assert.Equal(ThreeWayMatchStatuses.Matched, outcome.Status);
        Assert.Equal(100m, outcome.ValueToInvoice);
        Assert.Equal(0m, outcome.Variance);
    }

    [Fact]
    public void Evaluate_WithinTheTolerance_IsMatched()
    {
        var outcome = ThreeWayMatchEvaluator.Evaluate((100m, 100m, 0m, 103m), (5m, 0m));

        Assert.Equal(ThreeWayMatchStatuses.Matched, outcome.Status);
        Assert.Equal(3m, outcome.Variance);
        Assert.Equal(5m, outcome.Allowed);
    }

    [Fact]
    public void Evaluate_AboveTheGoodsReceivedButWithinTheOrder_IsAPriceVariance()
    {
        var outcome = ThreeWayMatchEvaluator.Evaluate((200m, 100m, 0m, 120m), (5m, 0m));

        Assert.Equal(ThreeWayMatchStatuses.PriceVariance, outcome.Status);
        Assert.Equal(20m, outcome.Variance);
        Assert.Equal(20m, outcome.VariancePercent);
    }

    [Fact]
    public void Evaluate_BeyondTheOrderedValue_IsAQuantityVariance()
    {
        var outcome = ThreeWayMatchEvaluator.Evaluate((100m, 100m, 0m, 130m), (5m, 0m));

        Assert.Equal(ThreeWayMatchStatuses.QuantityVariance, outcome.Status);
    }

    [Fact]
    public void Evaluate_CountsWhatWasAlreadyInvoiced()
    {
        var outcome = ThreeWayMatchEvaluator.Evaluate((100m, 100m, 60m, 40m), (0m, 0m));

        Assert.Equal(ThreeWayMatchStatuses.Matched, outcome.Status);
        Assert.Equal(40m, outcome.ValueToInvoice);
    }

    [Fact]
    public void Discrepancies_OfAMatch_IsAnEmptyArray() =>
        Assert.Equal("[]", ThreeWayMatchEvaluator.Discrepancies(new ThreeWayMatchOutcome(ThreeWayMatchStatuses.Matched, 100m, 0m, 0m, 0m), (100m, 100m)));

    [Theory]
    [InlineData(ThreeWayMatchStatuses.QuantityVariance, "Invoiced beyond the ordered value")]
    [InlineData(ThreeWayMatchStatuses.PriceVariance, "Invoiced beyond the value of the goods received")]
    public void Discrepancies_DescribeTheVariance(string status, string issue)
    {
        var json = ThreeWayMatchEvaluator.Discrepancies(new ThreeWayMatchOutcome(status, 100m, 30m, 5m, 30m), (100m, 130m));

        Assert.Contains(issue, json, StringComparison.Ordinal);
        Assert.Contains("\"variance_amount\":\"30.00\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Discrepancies_RejectsANullOutcome() => _ = Assert.Throws<ArgumentNullException>(() => ThreeWayMatchEvaluator.Discrepancies(null!, (0m, 0m)));
}
