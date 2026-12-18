// <copyright file="FinancialEvmTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Evm;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The earned value formulas of the profitability module.</summary>
public sealed class FinancialEvmTests
{
    /// <summary>A project over cost forecasts the budget divided by the CPI.</summary>
    [Fact]
    public void Compute_OverCost_ForecastsBudgetOverCpi()
    {
        var figures = FinancialEvm.Compute(1000m, 0.5m, 0.4m, 600m, manualEtc: null);

        Assert.Equal(1000m, figures.BudgetAtCompletion);
        Assert.Equal(400m, figures.PlannedValue);
        Assert.Equal(500m, figures.EarnedValue);
        Assert.Equal(-100m, figures.CostVariance);
        Assert.Equal(100m, figures.ScheduleVariance);
        Assert.Equal(0.8333m, figures.CostPerformanceIndex);
        Assert.Equal(1.25m, figures.SchedulePerformanceIndex);
        Assert.Equal(1200m, figures.EstimateAtCompletion);
        Assert.Equal(600m, figures.EstimateToComplete);
        Assert.Equal(-200m, figures.VarianceAtCompletion);
        Assert.Equal(60m, figures.BudgetAbsorptionPercent);
        Assert.Null(figures.ManualEtcOverride);
    }

    /// <summary>Without cost or planned value the indices are undefined and the forecast is the budget.</summary>
    [Fact]
    public void Compute_NothingSpent_LeavesIndicesUndefined()
    {
        var figures = FinancialEvm.Compute(1000m, 0m, 0m, 0m, manualEtc: null);

        Assert.Null(figures.CostPerformanceIndex);
        Assert.Null(figures.SchedulePerformanceIndex);
        Assert.Equal(1000m, figures.EstimateAtCompletion);
        Assert.Equal(1000m, figures.EstimateToComplete);
        Assert.Equal(0m, figures.BudgetAbsorptionPercent);
    }

    /// <summary>Cost without progress cannot be extrapolated: the forecast never falls below the spend.</summary>
    [Fact]
    public void Compute_CostWithoutProgress_ForecastsTheLargerOfBudgetAndCost()
    {
        var figures = FinancialEvm.Compute(100m, 0m, 0.5m, 150m, manualEtc: null);

        Assert.Equal(0m, figures.CostPerformanceIndex);
        Assert.Equal(150m, figures.EstimateAtCompletion);
        Assert.Equal(0m, figures.EstimateToComplete);
        Assert.Equal(-50m, figures.VarianceAtCompletion);
        Assert.Equal(150m, figures.BudgetAbsorptionPercent);
    }

    /// <summary>A manual estimate replaces the formula: the estimate at completion is the cost plus the estimate.</summary>
    [Fact]
    public void Compute_ManualEtc_ReplacesTheFormula()
    {
        var figures = FinancialEvm.Compute(1000m, 0.5m, 0.5m, 400m, manualEtc: 250m);

        Assert.Equal(650m, figures.EstimateAtCompletion);
        Assert.Equal(250m, figures.EstimateToComplete);
        Assert.Equal(350m, figures.VarianceAtCompletion);
        Assert.Equal(250m, figures.ManualEtcOverride);
    }

    /// <summary>Negative inputs and ratios beyond 0..1 are clamped; without budget there is no absorption.</summary>
    [Fact]
    public void Compute_ClampsInputs()
    {
        var figures = FinancialEvm.Compute(-5m, 3m, -1m, -9m, manualEtc: -4m);

        Assert.Equal(0m, figures.BudgetAtCompletion);
        Assert.Equal(0m, figures.EarnedValue);
        Assert.Equal(0m, figures.ActualCost);
        Assert.Equal(0m, figures.EstimateToComplete);
        Assert.Null(figures.BudgetAbsorptionPercent);
        Assert.Equal(-4m, figures.ManualEtcOverride);

        var full = FinancialEvm.Compute(100m, 3m, 3m, 50m, manualEtc: null);
        Assert.Equal(100m, full.EarnedValue);
        Assert.Equal(100m, full.PlannedValue);
    }

    /// <summary>The margin is the revenue minus the cost, in percent of the revenue when there is revenue.</summary>
    [Fact]
    public void Margin_IsRevenueMinusCost()
    {
        var (amount, percent) = FinancialEvm.Margin(200m, 150m);
        var (loss, none) = FinancialEvm.Margin(0m, 40m);

        Assert.Equal(50m, amount);
        Assert.Equal(25m, percent);
        Assert.Equal(-40m, loss);
        Assert.Null(none);
    }

    /// <summary>The breaches are indices under 0.90 and absorption over 80 percent, critical from 0.75 and from 100 percent.</summary>
    [Fact]
    public void Breaches_ListWarningsAndCriticals()
    {
        var none = FinancialEvm.Breaches(1m, null, 80m);
        var warnings = FinancialEvm.Breaches(0.89m, 0.9m, 81m);
        var criticals = FinancialEvm.Breaches(0.74m, 0.5m, 100m);

        Assert.Empty(none);
        Assert.Equal(["cpi", "absorption"], warnings.Select(b => b.Metric));
        Assert.All(warnings, b => Assert.Equal("warning", b.Severity));
        Assert.Equal(["cpi", "spi", "absorption"], criticals.Select(b => b.Metric));
        Assert.All(criticals, b => Assert.Equal("critical", b.Severity));
        Assert.Equal(0.9m, criticals[0].Threshold);
        Assert.Equal(80m, criticals[2].Threshold);
    }

    /// <summary>The traffic light is green from 1.00, amber from 0.90 and red below; an undefined index is green.</summary>
    /// <param name="index">The index.</param>
    /// <param name="expected">The light.</param>
    [Theory]
    [InlineData(null, "green")]
    [InlineData("1.5", "green")]
    [InlineData("1", "green")]
    [InlineData("0.95", "amber")]
    [InlineData("0.9", "amber")]
    [InlineData("0.8999", "red")]
    public void TrafficLight_RatesTheIndex(string? index, string expected)
    {
        decimal? value = index is null ? null : decimal.Parse(index, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expected, FinancialEvm.TrafficLight(value));
    }
}
