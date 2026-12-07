// <copyright file="TrialBalanceReportServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class TrialBalanceReportServiceTests
{
    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task BuildAsync_ShowsMovementsAndClosingBalancesOfTheRange()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Sales, 100m);
        _ = _harness.AddPair(new DateOnly(2026, 2, 15), _harness.Cash, _harness.Sales, 40m);

        var report = await _harness.Trial.BuildAsync(Query(new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28)), CancellationToken.None);

        Assert.Equal(("statutory", "EUR", "EUR", 4), (report.Ledger, report.Currency, report.PresentationCurrency, report.Columns));
        Assert.Null(report.PresentationRate);
        Assert.Equal(("2026-02-01", "2026-02-28"), (report.From, report.To));
        Assert.Equal(["1100", "4000"], report.Rows.Select(r => r.AccountCode));
        Assert.Equal(("40.0000", "0.0000", "140.0000", "0.0000"), (report.Rows[0].Debit, report.Rows[0].Credit, report.Rows[0].BalanceDebit, report.Rows[0].BalanceCredit));
        Assert.Equal(("0.0000", "40.0000", "0.0000", "140.0000"), (report.Rows[1].Debit, report.Rows[1].Credit, report.Rows[1].BalanceDebit, report.Rows[1].BalanceCredit));
        Assert.True(report.IsBalanced);
        Assert.Null(report.Comparison);
    }

    [Fact]
    public async Task BuildAsync_TwoColumnsShowOnlyTheBalances()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Sales, 100m);

        var report = await _harness.Trial.BuildAsync(Query(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)) with { Columns = 2 }, CancellationToken.None);

        Assert.Equal(2, report.Columns);
        Assert.Null(report.Rows[0].Debit);
        Assert.Equal("100.0000", report.Rows[0].BalanceDebit);
    }

    [Fact]
    public async Task BuildAsync_AddsTheComparisonRange()
    {
        _ = _harness.AddPair(new DateOnly(2025, 12, 15), _harness.Cash, _harness.Sales, 10m);
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Sales, 100m);

        var query = Query(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)) with { CompareFrom = new DateOnly(2025, 12, 1), CompareTo = new DateOnly(2025, 12, 31) };
        var report = await _harness.Trial.BuildAsync(query, CancellationToken.None);

        Assert.NotNull(report.Comparison);
        Assert.Equal(("2025-12-01", "2025-12-31"), (report.Comparison.From, report.Comparison.To));
        Assert.Equal("10.0000", report.Comparison.Rows[0].BalanceDebit);
    }

    [Fact]
    public async Task BuildAsync_AComparisonNeedsBothDates()
    {
        var query = Query(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)) with { CompareFrom = new DateOnly(2025, 12, 1) };

        Assert.Null((await _harness.Trial.BuildAsync(query, CancellationToken.None)).Comparison);
    }

    [Fact]
    public async Task BuildAsync_ReportsAnUnbalancedLedger()
    {
        _ = _harness.AddEntry(new DateOnly(2026, 1, 15), [new Leg(_harness.Cash, Debit: 100m)]);

        var report = await _harness.Trial.BuildAsync(Query(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)), CancellationToken.None);

        Assert.False(report.IsBalanced);
    }

    [Fact]
    public async Task BuildAsync_FromTheFirstDayThereIsNoOpeningBalance()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Sales, 100m);

        var report = await _harness.Trial.BuildAsync(Query(DateOnly.MinValue, new DateOnly(2026, 1, 31)), CancellationToken.None);

        Assert.Equal("100.0000", report.Rows[0].BalanceDebit);
    }

    [Fact]
    public async Task BuildAsync_FiltersByBookAndDimension()
    {
        var cost = Guid.NewGuid();
        _ = _harness.AddEntry(new DateOnly(2026, 1, 15), [new Leg(_harness.Cash, Debit: 5m, CostCenterId: cost), new Leg(_harness.Sales, Credit: 5m, CostCenterId: cost)], ledger: "tax");
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Sales, 100m);

        var report = await _harness.Trial.BuildAsync(Query(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)) with { Ledger = "tax", CostCenterId = cost }, CancellationToken.None);

        Assert.Equal("tax", report.Ledger);
        Assert.Equal("5.0000", report.Rows[0].BalanceDebit);
    }

    [Fact]
    public async Task BuildAsync_TranslatesIntoThePresentationCurrency()
    {
        _harness.AddUsdRate(new DateOnly(2026, 1, 31), 2m);
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Sales, 100m);

        var report = await _harness.Trial.BuildAsync(Query(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)) with { PresentationCurrency = "USD" }, CancellationToken.None);

        Assert.Equal(("EUR", "USD", "2.000000"), (report.Currency, report.PresentationCurrency, report.PresentationRate));
        Assert.Equal("50.0000", report.Rows[0].BalanceDebit);
    }

    [Fact]
    public async Task BuildAsync_RejectsANullQuery() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Trial.BuildAsync(null!, CancellationToken.None));

    private static GetTrialBalanceReportQuery Query(DateOnly from, DateOnly to) => new() { From = from, To = to };
}
