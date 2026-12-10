// <copyright file="QuoteMarginSimulatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Cpq;

namespace FatturaFacile.UnitTests.Application.Sales.Cpq;

public sealed class QuoteMarginSimulatorTests
{
    private static readonly MarginLine[] Lines = [new(1m, 100m, 0m, 50m, 0m)];

    [Fact]
    public void Discount_AppliesTheGivenPercentageAndClampsItToTheRange()
    {
        var ten = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.DiscountPercent, 10m, 0m, 0m);
        var negative = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.DiscountPercent, -5m, 0m, 0m);
        var all = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.DiscountPercent, 100m, 0m, 0m);

        Assert.Equal((100m, 90m, 10m, true), (ten.Current.NetTotal, ten.Simulated.NetTotal, ten.GlobalDiscountPercent, ten.Achievable));
        Assert.Equal(0m, negative.GlobalDiscountPercent);
        Assert.Equal((0m, false), (all.Simulated.NetTotal, all.Achievable));
        Assert.Equal(QuoteSimulationModes.DiscountPercent, ten.Mode);
    }

    [Fact]
    public void TargetMargin_FindsTheDiscountThatReachesIt()
    {
        var result = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.TargetMarginPercent, 20m, 0m, 0m);

        Assert.Equal(37.5m, result.GlobalDiscountPercent);
        Assert.Equal(62.5m, result.Simulated.NetTotal);
        Assert.Equal(20m, result.Simulated.MarginPercent);
        Assert.True(result.Achievable);
    }

    [Fact]
    public void TargetMargin_RoundsTheDiscountToTheCent()
    {
        var result = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.TargetMarginPercent, 40m, 0m, 0m);

        Assert.Equal(16.67m, result.GlobalDiscountPercent);
        Assert.Equal(40m, result.Simulated.MarginPercent);
        Assert.True(result.Achievable);
    }

    [Fact]
    public void TargetMargin_AHigherMarginThanThePriceAllowsNeedsNoDiscountAndIsNotAchievable()
    {
        var higher = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.TargetMarginPercent, 60m, 0m, 0m);
        var impossible = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.TargetMarginPercent, 100m, 0m, 0m);

        Assert.Equal((0m, false), (higher.GlobalDiscountPercent, higher.Achievable));
        Assert.Equal((100m, false), (impossible.GlobalDiscountPercent, impossible.Achievable));
        Assert.Null(impossible.Simulated.MarginPercent);
    }

    [Fact]
    public void TargetPrice_FindsTheDiscountThatReachesItAndKeepsTheSurcharge()
    {
        var plain = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.TargetTotalPrice, 80m, 0m, 0m);
        var surcharged = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.TargetTotalPrice, 70m, 20m, 0m);
        var above = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.TargetTotalPrice, 150m, 0m, 0m);
        var below = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.TargetTotalPrice, 10m, 20m, 0m);

        Assert.Equal((20m, 80m, true), (plain.GlobalDiscountPercent, plain.Simulated.NetTotal, plain.Achievable));
        Assert.Equal((50m, 70m, true), (surcharged.GlobalDiscountPercent, surcharged.Simulated.NetTotal, surcharged.Achievable));
        Assert.Equal((0m, true), (above.GlobalDiscountPercent, above.Achievable));
        Assert.Equal((100m, 20m), (below.GlobalDiscountPercent, below.Simulated.NetTotal));
        Assert.False(below.Achievable);
    }

    [Fact]
    public void TargetPrice_OnAQuoteWithoutLinesNeedsNoDiscount()
    {
        var result = QuoteMarginSimulator.Simulate([], QuoteSimulationModes.TargetTotalPrice, 10m, 0m, 0m);

        Assert.Equal(0m, result.GlobalDiscountPercent);
    }

    [Fact]
    public void SetupCostCountsAsCost()
    {
        var result = QuoteMarginSimulator.Simulate(Lines, QuoteSimulationModes.DiscountPercent, 0m, 0m, 10m);

        Assert.Equal(60m, result.Current.CostTotal);
        Assert.Equal(40m, result.Current.MarginAmount);
    }

    [Fact]
    public void Simulate_RefusesAnUnsupportedModeAndNullLines()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => QuoteMarginSimulator.Simulate(Lines, "bogus", 1m, 0m, 0m));
        Assert.Throws<ArgumentNullException>(() => QuoteMarginSimulator.Simulate(null!, QuoteSimulationModes.DiscountPercent, 1m, 0m, 0m));
    }

    [Fact]
    public void Modes_AreRecognised()
    {
        Assert.All(QuoteSimulationModes.All, mode => Assert.True(QuoteSimulationModes.IsSupported(mode)));
        Assert.False(QuoteSimulationModes.IsSupported("bogus"));
        Assert.False(QuoteSimulationModes.IsSupported(null));
    }
}
