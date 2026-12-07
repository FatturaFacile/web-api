// <copyright file="ConsolidationTotalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationTotalsTests
{
    [Fact]
    public void Build_SumsEachSectionOnItsNaturalSide()
    {
        var totals = ConsolidationTotals.Build(
        [
            Movement("1000", LedgerAccountTypes.Asset, debit: 1000m),
            Movement("1300", LedgerAccountTypes.Wip, debit: 200m),
            Movement("2000", LedgerAccountTypes.Liability, credit: 400m),
            Movement("3000", LedgerAccountTypes.Equity, credit: 500m),
            Movement("4000", LedgerAccountTypes.Revenue, credit: 500m),
            Movement("5000", LedgerAccountTypes.Cogs, debit: 150m),
            Movement("6000", LedgerAccountTypes.Expense, debit: 50m),
        ]);

        Assert.Equal("1200.0000", totals["total_assets"]);
        Assert.Equal("400.0000", totals["total_liabilities"]);
        Assert.Equal("500.0000", totals["total_equity"]);
        Assert.Equal("500.0000", totals["revenue"]);
        Assert.Equal("150.0000", totals["cost_of_goods_sold"]);
        Assert.Equal("50.0000", totals["expenses"]);
        Assert.Equal("300.0000", totals["net_income"]);
        Assert.True((bool)totals["is_balanced"]);
    }

    [Fact]
    public void Build_FlagsAnUnbalancedConsolidation()
    {
        var totals = ConsolidationTotals.Build([Movement("1000", LedgerAccountTypes.Asset, debit: 100m), Movement("3000", LedgerAccountTypes.Equity, credit: 99.9m)]);

        Assert.False((bool)totals["is_balanced"]);
    }

    [Fact]
    public void Build_IgnoresAnImbalanceBelowTheCent()
    {
        var totals = ConsolidationTotals.Build([Movement("1000", LedgerAccountTypes.Asset, debit: 100.004m), Movement("3000", LedgerAccountTypes.Equity, credit: 100m)]);

        Assert.True((bool)totals["is_balanced"]);
    }

    [Fact]
    public void Build_ReportsZeroForNoMovements()
    {
        var totals = ConsolidationTotals.Build([]);

        Assert.Equal(8, totals.Count);
        Assert.Equal("0.0000", totals["total_assets"]);
        Assert.Equal("0.0000", totals["net_income"]);
        Assert.True((bool)totals["is_balanced"]);
    }

    [Fact]
    public void Build_RejectsNullMovements() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationTotals.Build(null!));

    private static AccountMovement Movement(string code, string type, decimal debit = 0m, decimal credit = 0m) =>
        new(Guid.NewGuid(), code, "Account " + code, type, debit, credit);
}
