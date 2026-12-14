// <copyright file="ProrationCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// The proration of a cycle price, with the truncating arithmetic of the PHP "bcmath" functions.
/// </summary>
public sealed class ProrationCalculatorTests
{
    private static readonly DateOnly CycleStart = new(2026, 3, 1);
    private static readonly DateOnly CycleEnd = new(2026, 3, 31);

    [Fact]
    public void None_KeepsTheFullPriceTruncatedToFourDecimals()
    {
        var amount = ProrationCalculator.Prorate(100.123456m, ProrationModes.None, new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 12), CycleStart, CycleEnd);

        Assert.Equal(100.1234m, amount);
    }

    [Fact]
    public void AnEmptyPeriod_IsWorthNothing()
    {
        var amount = ProrationCalculator.Prorate(100m, ProrationModes.DailyExact, new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 5), CycleStart, CycleEnd);

        Assert.Equal(0m, amount);
    }

    [Theory]
    [InlineData(ProrationModes.DailyExact)]
    [InlineData(ProrationModes.ThirtyDayMonth)]
    public void ThePeriodOfAWholeCycle_IsTheFullPrice(string mode)
    {
        var amount = ProrationCalculator.Prorate(100m, mode, CycleStart, CycleEnd, CycleStart, CycleEnd);

        Assert.Equal(100m, amount);
    }

    [Fact]
    public void DailyExact_PaysTheDaysOfThePeriodOverTheDaysOfTheCycle()
    {
        var amount = ProrationCalculator.Prorate(100m, ProrationModes.DailyExact, CycleStart, new DateOnly(2026, 3, 15), CycleStart, CycleEnd);

        Assert.Equal(48.3870m, amount);
    }

    [Fact]
    public void DailyExact_WithAnInvertedCycle_IsWorthNothing()
    {
        var amount = ProrationCalculator.Prorate(100m, ProrationModes.DailyExact, CycleStart, new DateOnly(2026, 3, 15), CycleEnd, CycleStart);

        Assert.Equal(0m, amount);
    }

    [Theory]
    [InlineData("2026-03-01", "2026-03-15", "50.0000")]
    [InlineData("2026-02-10", "2026-02-28", "70.0000")]
    [InlineData("2026-01-31", "2026-03-15", "153.3333")]
    public void ThirtyDayMonth_CountsThirtyDaysToAMonth(string start, string end, string expected)
    {
        var amount = ProrationCalculator.Prorate(
            100m,
            ProrationModes.ThirtyDayMonth,
            DateOnly.Parse(start, CultureInfo.InvariantCulture),
            DateOnly.Parse(end, CultureInfo.InvariantCulture),
            CycleStart,
            CycleEnd);

        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), amount);
    }

    [Fact]
    public void AnUnknownMode_KeepsTheFullPrice()
    {
        var amount = ProrationCalculator.Prorate(100m, "mystery", new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 12), CycleStart, CycleEnd);

        Assert.Equal(100m, amount);
    }
}
