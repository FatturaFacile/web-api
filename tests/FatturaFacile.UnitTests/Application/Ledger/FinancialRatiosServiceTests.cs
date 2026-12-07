// <copyright file="FinancialRatiosServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class FinancialRatiosServiceTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task BuildAsync_ComputesTheRatiosOfTheYear()
    {
        _harness.Classify();
        _harness.SeedYear();

        var ratios = await _harness.Ratios.BuildAsync(_harness.Year, CancellationToken.None);

        Assert.Equal((_harness.Year.Id, "2026-01-01", "2026-12-31", "EUR"), (ratios.FiscalYearId, ratios.From, ratios.To, ratios.Currency));
        Assert.Equal(("500.0000", "350.0000", "1280.0000", "1430.0000", "1350.0000", "80.0000"), (ratios.Amounts["revenue"], ratios.Amounts["net_income"], ratios.Amounts["current_assets"], ratios.Amounts["total_assets"], ratios.Amounts["equity"], ratios.Amounts["total_debt"]));
        Assert.Equal(("16.0000", "15.0000", "12.5000"), (ratios.Liquidity["current_ratio"], ratios.Liquidity["quick_ratio"], ratios.Liquidity["cash_ratio"]));
        Assert.Equal(("1.0000", "0.7000", "0.2593", "0.2448"), (ratios.Profitability["gross_margin"], ratios.Profitability["net_margin"], ratios.Profitability["return_on_equity"], ratios.Profitability["return_on_assets"]));
        Assert.Equal(("0.0593", "0.9441"), (ratios.Leverage["debt_to_equity"], ratios.Leverage["equity_ratio"]));
        Assert.Equal(("0.3497", "146.0000"), (ratios.Efficiency["asset_turnover"], ratios.Efficiency["receivable_days"]));
        Assert.Null(ratios.Efficiency["inventory_days"]);
    }

    [Fact]
    public async Task BuildAsync_GivesTheSameEquityOnceTheYearIsClosed()
    {
        _harness.Classify();
        _harness.SeedYear();
        var reports = _harness.Reports;
        _ = reports.AddEntry(
            new DateOnly(2026, 12, 31),
            [
                new Leg(reports.Sales, Debit: 500m),
                new Leg(reports.Expense, Credit: 100m),
                new Leg(_harness.Depreciation, Credit: 50m),
                new Leg(reports.Capital, Credit: 350m),
            ],
            journalType: JournalTypes.Closing);

        var ratios = await _harness.Ratios.BuildAsync(_harness.Year, CancellationToken.None);

        Assert.Equal(("350.0000", "1350.0000"), (ratios.Amounts["net_income"], ratios.Amounts["equity"]));
    }

    [Fact]
    public async Task BuildAsync_CountsAnEquityAccountWithoutAClassAsEquity()
    {
        _ = _harness.Reports.AddPair(new DateOnly(2026, 2, 1), _harness.Reports.Cash, _harness.Reports.Capital, 100m);

        var ratios = await _harness.Ratios.BuildAsync(_harness.Year, CancellationToken.None);

        Assert.Equal(("100.0000", "100.0000"), (ratios.Amounts["equity"], ratios.Amounts["total_assets"]));
        Assert.Null(ratios.Liquidity["current_ratio"]);
    }

    [Fact]
    public async Task BuildAsync_SplitsCurrentAndNonCurrentLiabilities()
    {
        _harness.Reports.Payable.SetReportingClass(ReportingClasses.NonCurrentLiability);
        _ = _harness.Reports.AddPair(new DateOnly(2026, 2, 1), _harness.Reports.Cash, _harness.Reports.Payable, 100m);

        var ratios = await _harness.Ratios.BuildAsync(_harness.Year, CancellationToken.None);

        Assert.Equal(("0.0000", "100.0000"), (ratios.Amounts["current_liabilities"], ratios.Amounts["total_debt"]));
    }

    [Fact]
    public async Task BuildAsync_RejectsANullYear() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Ratios.BuildAsync(null!, CancellationToken.None));
}
