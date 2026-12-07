// <copyright file="RatioCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class RatioCalculatorTests
{
    private static readonly RatioInputs Inputs = new(
        Revenue: 500m,
        CostOfGoodsSold: 200m,
        NetIncome: 350m,
        Cash: 1000m,
        Receivables: 200m,
        Inventory: 80m,
        OtherCurrentAssets: 0m,
        CurrentLiabilities: 80m,
        NonCurrentLiabilities: 20m,
        Equity: 1350m,
        TotalAssets: 1450m,
        Days: 365);

    [Fact]
    public void Build_ComputesTheAmountsAndTheRatios()
    {
        var year = Guid.NewGuid();

        var ratios = RatioCalculator.Build(year, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), "EUR", Inputs);

        Assert.Equal((year, "2026-01-01", "2026-12-31", "EUR"), (ratios.FiscalYearId, ratios.From, ratios.To, ratios.Currency));
        Assert.Equal("1280.0000", ratios.Amounts["current_assets"]);
        Assert.Equal("1200.0000", ratios.Amounts["working_capital"]);
        Assert.Equal("300.0000", ratios.Amounts["gross_profit"]);
        Assert.Equal("100.0000", ratios.Amounts["total_debt"]);
        Assert.Equal(["revenue", "gross_profit", "net_income", "current_assets", "current_liabilities", "working_capital", "total_assets", "total_debt", "equity"], ratios.Amounts.Keys);
        Assert.Equal(("16.0000", "15.0000", "12.5000"), (ratios.Liquidity["current_ratio"], ratios.Liquidity["quick_ratio"], ratios.Liquidity["cash_ratio"]));
        Assert.Equal(("0.6000", "0.7000", "0.2593", "0.2414"), (ratios.Profitability["gross_margin"], ratios.Profitability["net_margin"], ratios.Profitability["return_on_equity"], ratios.Profitability["return_on_assets"]));
        Assert.Equal(("0.0741", "0.9310"), (ratios.Leverage["debt_to_equity"], ratios.Leverage["equity_ratio"]));
        Assert.Equal(("0.3448", "146.0000", "146.0000"), (ratios.Efficiency["asset_turnover"], ratios.Efficiency["receivable_days"], ratios.Efficiency["inventory_days"]));
    }

    [Fact]
    public void Build_LeavesARatioEmptyWhenItsDenominatorIsZero()
    {
        var empty = new RatioInputs(0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, Days: 365);

        var ratios = RatioCalculator.Build(Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), "EUR", empty);

        Assert.All(ratios.Liquidity.Values, Assert.Null);
        Assert.All(ratios.Profitability.Values, Assert.Null);
        Assert.All(ratios.Leverage.Values, Assert.Null);
        Assert.All(ratios.Efficiency.Values, Assert.Null);
        Assert.Equal("0.0000", ratios.Amounts["revenue"]);
    }

    [Fact]
    public void Build_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => RatioCalculator.Build(Guid.NewGuid(), default, default, null!, Inputs));
        Assert.Throws<ArgumentNullException>(() => RatioCalculator.Build(Guid.NewGuid(), default, default, "EUR", null!));
    }
}
