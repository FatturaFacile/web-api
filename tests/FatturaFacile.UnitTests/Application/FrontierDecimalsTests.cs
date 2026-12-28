// <copyright file="FrontierDecimalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The decimal arithmetic and the constants of the frontier documents.</summary>
public sealed class FrontierDecimalsTests
{
    /// <summary>Rounding is half away from zero.</summary>
    [Fact]
    public void Round_IsHalfAwayFromZero()
    {
        Assert.Equal(2.35m, FrontierDecimals.Round(2.345m));
        Assert.Equal(-2.35m, FrontierDecimals.Round(-2.345m));
        Assert.Equal(3m, FrontierDecimals.Round(2.5m, 0));
    }

    /// <summary>Amounts are written with two decimals, rates with six and trimmed numbers without trailing zeros.</summary>
    [Fact]
    public void Text_FollowsTheDocumentFormats()
    {
        Assert.Equal("1234.50", FrontierDecimals.Money(1234.5m));
        Assert.Equal("0.00", FrontierDecimals.Money(0m));
        Assert.Equal("1.050000", FrontierDecimals.Rate(1.05m));
        Assert.Equal("80", FrontierDecimals.Trimmed(80m));
        Assert.Equal("23.5", FrontierDecimals.Trimmed(23.5m));
        Assert.Equal("22.46", FrontierDecimals.Trimmed(22.456m));
        Assert.Equal("6.5", FrontierDecimals.Days(6.5m));
        Assert.Equal("7", FrontierDecimals.Days(7.00m));
    }

    /// <summary>The absolute value reads a deduction booked as negative as a positive amount.</summary>
    [Fact]
    public void Absolute_ReadsDeductionsAsPositive()
    {
        Assert.Equal(12.35m, FrontierDecimals.Absolute(-12.345m));
        Assert.Equal(12.35m, FrontierDecimals.Absolute(12.345m));
        Assert.Equal(0m, FrontierDecimals.Absolute(0m));
    }

    /// <summary>The larger of two values is returned.</summary>
    [Fact]
    public void Max_ReturnsTheLarger()
    {
        Assert.Equal(2m, FrontierDecimals.Max(1m, 2m));
        Assert.Equal(2m, FrontierDecimals.Max(2m, 1m));
        Assert.Equal(1m, FrontierDecimals.Max(1m, 1m));
    }

    /// <summary>Only the office and the trips in Switzerland are Swiss work and only leave is not effective work.</summary>
    [Fact]
    public void WorkLocations_ClassifyTheDays()
    {
        Assert.Equal(
            [true, false, true, false, false],
            PayrollFrontierWorkLocations.All.Select(PayrollFrontierWorkLocations.IsSwissWork));
        Assert.Equal(
            [true, true, true, true, false],
            PayrollFrontierWorkLocations.All.Select(PayrollFrontierWorkLocations.IsEffectiveWork));
        Assert.False(PayrollFrontierWorkLocations.IsSwissWork("elsewhere"));
    }

    /// <summary>The regimes and the sources are listed.</summary>
    [Fact]
    public void Vocabularies_AreListed()
    {
        Assert.Equal(["old", "new", "not_covered"], PayrollFrontierRegimes.All);
        Assert.Equal("manual", PayrollFrontierSources.Manual);
        Assert.Equal("attendance", PayrollFrontierSources.Attendance);
        Assert.Equal("Final", PayrollRunStatuses.Final);
        Assert.Equal("Draft", PayrollRunStatuses.Draft);
    }

    /// <summary>The second IRPEF rate is 35 % up to 2025 and 33 % from 2026; the other rules do not change.</summary>
    /// <param name="year">The tax year.</param>
    /// <param name="secondRate">The expected rate of the second bracket, in percent.</param>
    [Theory]
    [InlineData(2024, 35)]
    [InlineData(2025, 35)]
    [InlineData(2026, 33)]
    [InlineData(2027, 33)]
    public void StatutoryRules_DateTheSecondIrpefRate(int year, int secondRate)
    {
        var rules = new StatutoryFrontierRulesProvider().ForYear(year);

        Assert.Equal([23m, secondRate, 43m], rules.IrpefBrackets.Select(b => b.Rate));
        Assert.Equal([28000m, 50000m, null], rules.IrpefBrackets.Select(b => b.Upto));
        Assert.Equal(FrontierRules.Default.FranchigiaEur, rules.FranchigiaEur);
        Assert.Equal(FrontierRules.Default.BreachPercent, rules.BreachPercent);
    }

    /// <summary>The statutory rules of the current years are the defaults.</summary>
    [Fact]
    public void StatutoryRules_AreTheDefaults()
    {
        var rules = new StatutoryFrontierRulesProvider().ForYear(2026);

        Assert.Same(FrontierRules.Default, rules);
        Assert.Equal(["GR", "TI", "VS"], rules.BorderCantons);
        Assert.Equal(["A", "B", "C", "H"], rules.OldRegimeTariffs);
        Assert.Equal(["R", "S", "T", "U"], rules.NewRegimeTariffs);
        Assert.Equal(new DateOnly(2023, 7, 17), rules.TransitionalTo);
        Assert.Equal(45, rules.MaximumNightsAway);
        Assert.Equal(10000m, rules.FranchigiaEur);
        Assert.Equal(80m, rules.SwissSharePercent);
        Assert.Equal([23m, 33m, 43m], rules.IrpefBrackets.Select(b => b.Rate));
        Assert.Equal([28000m, 50000m, null], rules.IrpefBrackets.Select(b => b.Upto));
        Assert.Equal((20m, 23m, 25m), (rules.WarningPercent, rules.CriticalPercent, rules.BreachPercent));
        Assert.Null(rules.ChfEurRate);
    }

    /// <summary>The regime filter has a default and the statement options default to no income.</summary>
    [Fact]
    public void Options_HaveDefaults()
    {
        Assert.Equal("old", new FrontierFilter(null, null, null).RegimeOrDefault);
        Assert.Equal("old", new FrontierFilter(null, string.Empty, null).RegimeOrDefault);
        Assert.Equal("new", new FrontierFilter(null, "new", null).RegimeOrDefault);
        Assert.Equal(0m, new FrontierStatementOptions(null, null, null).OtherIncomeOrZero);
        Assert.Equal(5m, new FrontierStatementOptions(null, null, 5m).OtherIncomeOrZero);
    }

    /// <summary>The regime in force matches when it is the suggested one.</summary>
    [Fact]
    public void Classification_ComparesTheRegimes()
    {
        Assert.True(new FrontierClassification { SuggestedRegime = "old", EffectiveRegime = "old" }.RegimeMatches);
        Assert.False(new FrontierClassification { SuggestedRegime = "old", EffectiveRegime = "new" }.RegimeMatches);
    }
}
