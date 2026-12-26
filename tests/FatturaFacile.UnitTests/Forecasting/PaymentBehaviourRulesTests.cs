// <copyright file="PaymentBehaviourRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Forecasting;
using FatturaFacile.Domain.Forecasting;

namespace FatturaFacile.UnitTests.Forecasting;

/// <summary>The delay statistics, the risk tiers and the normal quantiles.</summary>
public sealed class PaymentBehaviourRulesTests
{
    [Fact]
    public void Compute_WithoutHistory_IsOnTime() =>
        Assert.Equal(new DelayStatistics(0d, 0d, 1d, 0), PaymentDelayStatistics.Compute([], 90));

    [Fact]
    public void Compute_WeighsTheRecentInvoicesMore()
    {
        var statistics = PaymentDelayStatistics.Compute([new DelaySample(20, 0), new DelaySample(0, 90)], 90);

        Assert.Equal(20d / 1.5d, statistics.Mean, 6);
        Assert.Equal(0.5d / 1.5d, statistics.OnTimeProbability, 6);
        Assert.Equal(Math.Sqrt(((1d * Math.Pow(20d - (20d / 1.5d), 2)) + (0.5d * Math.Pow(20d / 1.5d, 2))) / 1.5d), statistics.StdDev, 6);
        Assert.Equal(2, statistics.Count);
    }

    [Fact]
    public void Compute_RejectsAHalfLifeBelowOneDay() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PaymentDelayStatistics.Compute([], 0));

    [Theory]
    [InlineData(41, 1, "critical", 3)]
    [InlineData(21, 1, "high", 2)]
    [InlineData(6, 1, "moderate", 1)]
    [InlineData(3, 0, "moderate", 1)]
    [InlineData(3, 1, "low", 0)]
    [InlineData(-4, 1, "low", 0)]
    public void Classify_DerivesTheTierAndItsWeight(int days, int onTime, string tier, int severity)
    {
        Assert.Equal(tier, PaymentRiskTiers.Classify(days, onTime));
        Assert.Equal(severity, PaymentRiskTiers.Severity(tier));
    }

    [Theory]
    [InlineData(0.5, 0d)]
    [InlineData(0.9, NormalDistribution.Z80)]
    [InlineData(0.1, -NormalDistribution.Z80)]
    [InlineData(0.99, 2.3263478740408408)]
    [InlineData(0.01, -2.3263478740408408)]
    public void Quantile_MatchesTheStandardNormal(double probability, double expected) =>
        Assert.Equal(expected, NormalDistribution.Quantile(probability), 6);

    [Theory]
    [InlineData(0d)]
    [InlineData(1d)]
    public void Quantile_RejectsTheBounds(double probability) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NormalDistribution.Quantile(probability));
}
