// <copyright file="DssPeriodAndClassifierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticsDss;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.UnitTests.Application.AnalyticsDss;

/// <summary>Tests of the filter resolution, account classification and exchange rates.</summary>
public sealed class DssPeriodAndClassifierTests
{
    private static readonly DateOnly Today = new(2026, 5, 20);

    /// <summary>Every preset resolves from the reference day.</summary>
    /// <param name="preset">The preset.</param>
    /// <param name="from">The expected first day.</param>
    [Theory]
    [InlineData(null, "2026-01-01")]
    [InlineData("MTD", "2026-05-01")]
    [InlineData("QTD", "2026-04-01")]
    [InlineData("L12M", "2025-05-21")]
    public void Resolve_Preset_GivesTheRange(string? preset, string from)
    {
        var filter = DssPeriodResolver.Resolve(new DssFilterInput { PeriodPreset = preset }, Today);

        Assert.Equal(DssPeriodResolver.Parse(from), filter.From);
        Assert.Equal(Today, filter.To);
        Assert.Equal("CHF", filter.Currency);
        Assert.Equal((filter.From.AddYears(-1), Today.AddYears(-1)), filter.Comparison);
    }

    /// <summary>A custom range compares with the days right before it, or with itself for a budget.</summary>
    [Fact]
    public void Resolve_Custom_ComparesByBaseline()
    {
        var input = new DssFilterInput { PeriodPreset = "CUSTOM", DateFrom = "2026-03-11", DateTo = "2026-03-20", ComparisonBaseline = "PRIOR_PERIOD" };

        var filter = DssPeriodResolver.Resolve(input, Today);
        var budget = DssPeriodResolver.Resolve(input with { ComparisonBaseline = "BUDGET" }, Today);

        Assert.Equal(10, filter.Days);
        Assert.Equal((new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 10)), filter.Comparison);
        Assert.True(budget.IsBudget);
        Assert.Equal((budget.From, budget.To), budget.Comparison);
    }

    /// <summary>The first matching rule classifies an account.</summary>
    /// <param name="code">The code.</param>
    /// <param name="type">The type.</param>
    /// <param name="reconciliation">The reconciliation type.</param>
    /// <param name="expected">The category.</param>
    [Theory]
    [InlineData("3200", "revenue", null, DssCategory.Revenue)]
    [InlineData("4000", "expense", null, DssCategory.Cogs)]
    [InlineData("6800", "expense", null, DssCategory.Depreciation)]
    [InlineData("7900", "expense", null, DssCategory.Interest)]
    [InlineData("8900", "expense", null, DssCategory.Tax)]
    [InlineData("6500", "expense", null, DssCategory.Opex)]
    [InlineData("5000", "cogs", null, DssCategory.Cogs)]
    [InlineData("9999", "asset", ReconciliationTypes.SubledgerAr, DssCategory.Receivable)]
    [InlineData("9999", "liability", ReconciliationTypes.SubledgerAp, DssCategory.Payable)]
    [InlineData("9999", "asset", ReconciliationTypes.Inventory, DssCategory.Inventory)]
    [InlineData("1020", "asset", null, DssCategory.Cash)]
    [InlineData("2000", "liability", null, DssCategory.Payable)]
    [InlineData("1200", "asset", null, DssCategory.Inventory)]
    [InlineData("1020", "memo", null, DssCategory.Balance)]
    [InlineData("2800", "equity", null, DssCategory.Balance)]
    public void Classify_Account(string code, string type, string? reconciliation, DssCategory expected) =>
        Assert.Equal(expected, DssAccountClassifier.Classify(code, type, reconciliation));

    /// <summary>A rate is direct, inverse or through the euro, and the latest one before the day.</summary>
    [Fact]
    public void Rate_ResolvesDirectInverseAndPivot()
    {
        var fx = new DssFxRates(
        [
            new ExchangeRate("EUR", "CHF", new DateOnly(2026, 1, 1), 0.5m),
            new ExchangeRate("EUR", "CHF", new DateOnly(2026, 2, 1), 0.8m),
            new ExchangeRate("EUR", "USD", new DateOnly(2026, 1, 1), 2m),
        ]);
        var day = new DateOnly(2026, 3, 1);

        Assert.Equal(1m, fx.Rate("CHF", "chf", day));
        Assert.Equal(0.8m, fx.Rate("EUR", "CHF", day));
        Assert.Equal(0.5m, fx.Rate("EUR", "CHF", new DateOnly(2026, 1, 15)));
        Assert.Equal(1.25m, fx.Rate("CHF", "EUR", day));
        Assert.Equal(2.5m, fx.Rate("CHF", "USD", day));
        Assert.Null(fx.Rate("EUR", "CHF", new DateOnly(2025, 1, 1)));
    }
}
