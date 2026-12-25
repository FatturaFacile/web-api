// <copyright file="DssCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticsDss;

namespace FatturaFacile.UnitTests.Application.AnalyticsDss;

/// <summary>Tests of the pure calculators.</summary>
public sealed class DssCalculatorTests
{
    /// <summary>The rows are ranked by profit, and the Pareto cut-off is where 80 percent of the profit is reached.</summary>
    [Fact]
    public void Profitability_RanksAndCutsOff()
    {
        var result = DssProfitabilityCalculator.Calculate(
        [
            new DssProfitabilityInput { Key = "loss", Label = "Loss", GrossRevenue = 100m, Cogs = 150m },
            new DssProfitabilityInput { Key = "big", Label = "Big", GrossRevenue = 1000m, Discounts = 100m, Cogs = 100m, DirectOpex = 50m, AllocatedOverhead = 25m, Depreciation = 25m, AveragePaymentDelayDays = 365m },
            new DssProfitabilityInput { Key = "small", Label = "Small", GrossRevenue = 100m, Cogs = 50m },
        ]);

        Assert.Equal(["big", "small", "loss"], result.Rows.Select(r => r.Key));
        Assert.Equal(54m, result.Rows[0].PaymentDelayCost);
        Assert.Equal(646m, result.Rows[0].NetOperatingProfit);
        Assert.Equal(1, result.ParetoCutoffRank);
        Assert.True(result.Rows[0].InParetoCore);
        Assert.False(result.Rows[1].InParetoCore);
        Assert.True(result.Rows[2].IsValueDestroying);
        Assert.Equal(646m, result.Totals["net_operating_profit"]);
        Assert.Equal(100m, result.Curve[^1].CumulativeProfitPct);
        Assert.Equal(100m, result.Curve[^1].EntityPct);
    }

    /// <summary>No entity gives an empty matrix.</summary>
    [Fact]
    public void Profitability_WithoutEntities_IsEmpty()
    {
        var result = DssProfitabilityCalculator.Calculate([]);

        Assert.Empty(result.Rows);
        Assert.Equal(0, result.ParetoCutoffRank);
        Assert.Equal(0m, result.Totals["net_margin_pct"]);
    }

    /// <summary>Both bridges start at the baseline and close on the actual.</summary>
    [Fact]
    public void Variance_BridgesClose()
    {
        var result = DssVarianceEngine.Decompose(new DssVarianceSide(10m, 100m, 60m, 100m), new DssVarianceSide(12m, 110m, 65m, 130m), 5m, 8m);

        Assert.Equal(300m, result.Summary["baseline_ebitda"]);
        Assert.Equal(415m, result.Summary["actual_ebitda"]);
        Assert.Equal(115m, result.Summary["delta"]);
        Assert.Equal(1328m, result.Summary["actual_revenue"]);
        Assert.Equal(["baseline", "volume", "price", "cogs", "opex", "fx", "actual"], result.EbitdaBridge.Select(s => s.Key));
        Assert.Equal(result.EbitdaBridge[^1].Value, result.EbitdaBridge[^2].Cumulative);
        Assert.Equal(result.RevenueBridge[^1].Value, result.RevenueBridge[^2].Cumulative);
    }

    /// <summary>The cash conversion cycle, the burn rate and the runway come from balances and movements.</summary>
    [Fact]
    public void CashConversion_ComputesCycleAndRunway()
    {
        var balances = new DssMovements(0m, 0m, 0m, 0m, 600m, 100m, 50m, 200m);
        var period = new DssMovements(1000m, 500m, 0m, 0m, -300m, 0m, 0m, 0m);

        var result = DssCashConversion.Calculate(balances, period, 100);

        Assert.Equal(10m, result.DsoDays);
        Assert.Equal(40m, result.DioDays);
        Assert.Equal(10m, result.DpoDays);
        Assert.Equal(40m, result.CccDays);
        Assert.Equal(850m, result.WorkingCapital);
        Assert.Equal(18m, result.WorkingCapitalRatio);
        Assert.Equal(-30m, result.FreeCashFlowYieldPct);
        Assert.Equal(90m, result.BurnRateMonthly);
        Assert.Equal(6.67m, result.RunwayMonths);
    }

    /// <summary>Without revenue, cost or liabilities the ratios are absent or zero.</summary>
    [Fact]
    public void CashConversion_WithoutActivity_HasNoRatios()
    {
        var nothing = new DssMovements(0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m);

        var result = DssCashConversion.Calculate(nothing, nothing, 0);

        Assert.Equal(0m, result.CccDays);
        Assert.Null(result.WorkingCapitalRatio);
        Assert.Null(result.FreeCashFlowYieldPct);
        Assert.Null(result.RunwayMonths);
    }

    /// <summary>A closing line never counts in the income statement.</summary>
    [Fact]
    public void Movements_LeaveOutClosingIncomeLines()
    {
        var day = new DateOnly(2026, 1, 1);
        DssFact[] facts =
        [
            new DssFact { Category = DssCategory.Revenue, Date = day, Amount = -100m },
            new DssFact { Category = DssCategory.Revenue, Date = day, Amount = 100m, IsClosing = true },
            new DssFact { Category = DssCategory.Cash, Date = day, Amount = 40m, IsClosing = true },
            new DssFact { Category = DssCategory.Opex, Date = day.AddMonths(1), Amount = 10m },
        ];

        var movements = DssLedgerMath.Movements(facts, day, day.AddMonths(2));

        Assert.Equal(100m, movements.Revenue);
        Assert.Equal(40m, movements.Cash);
        Assert.Equal(2, DssLedgerMath.Monthly(facts, day, day.AddMonths(2)).Count);
    }

    /// <summary>A comparison gives the change and whether it is an improvement.</summary>
    [Fact]
    public void Kpi_Against_ComparesBothWays()
    {
        var kpi = DssKpiDto.Of("financial", "revenue", "currency", 120m);

        Assert.True(kpi.Against(100m).Favorable);
        Assert.Equal(20m, kpi.Against(100m).DeltaPct);
        Assert.False(kpi.Against(100m, lowerIsBetter: true).Favorable);
        Assert.Null(kpi.Against(0m).DeltaPct);
        Assert.Null(kpi.Against(null).Favorable);
        Assert.False(DssKpiDto.Of("efficiency", "on_time_delivery_pct", "percent", null).Available);
        Assert.Null(DssLineVarianceDto.Of(0m, 5m).DeltaPct);
        Assert.Equal(50m, DssLineVarianceDto.Of(10m, 15m).DeltaPct);
    }
}
