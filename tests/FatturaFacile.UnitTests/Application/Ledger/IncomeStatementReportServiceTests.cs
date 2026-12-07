// <copyright file="IncomeStatementReportServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class IncomeStatementReportServiceTests
{
    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task BuildAsync_SplitsRevenueCostOfGoodsSoldAndExpensesIntoProfits()
    {
        Seed(new DateOnly(2026, 3, 10), 1000m, 400m, 100m);
        _ = _harness.AddEntry(new DateOnly(2026, 12, 31), [new Leg(_harness.Sales, Debit: 1000m), new Leg(_harness.Capital, Credit: 1000m)], journalType: JournalTypes.Closing);

        var report = await _harness.Income.BuildAsync(Query(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), CancellationToken.None);

        Assert.Equal(("statutory", "EUR", "EUR"), (report.Ledger, report.Currency, report.PresentationCurrency));
        Assert.Equal(("2026-01-01", "2026-12-31", null, null), (report.From, report.To, report.CompareFrom, report.CompareTo));
        Assert.Equal("1000.0000", report.Revenue.Total);
        Assert.Equal("400.0000", report.CostOfGoodsSold.Total);
        Assert.Equal("100.0000", report.Expenses.Total);
        Assert.Equal(("600.0000", "500.0000"), (report.GrossProfit, report.NetIncome));
        Assert.Equal((null, null), (report.CompareGrossProfit, report.CompareNetIncome));
        Assert.Equal("4000", Assert.Single(report.Revenue.Lines).AccountCode);
    }

    [Fact]
    public async Task BuildAsync_PutsTheComparisonRangeNextToTheFigures()
    {
        Seed(new DateOnly(2026, 3, 10), 1000m, 400m, 100m);
        Seed(new DateOnly(2025, 3, 10), 500m, 100m, 50m);

        var query = Query(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)) with { CompareFrom = new DateOnly(2025, 1, 1), CompareTo = new DateOnly(2025, 12, 31) };
        var report = await _harness.Income.BuildAsync(query, CancellationToken.None);

        Assert.Equal(("2025-01-01", "2025-12-31"), (report.CompareFrom, report.CompareTo));
        Assert.Equal("500.0000", report.Revenue.CompareTotal);
        Assert.Equal("500.0000", report.Revenue.Lines[0].CompareAmount);
        Assert.Equal(("400.0000", "350.0000"), (report.CompareGrossProfit, report.CompareNetIncome));
    }

    [Fact]
    public async Task BuildAsync_FiltersByDimension()
    {
        var cost = Guid.NewGuid();
        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Cash, Debit: 70m), new Leg(_harness.Sales, Credit: 70m, CostCenterId: cost)]);
        _ = _harness.AddPair(new DateOnly(2026, 3, 10), _harness.Cash, _harness.Sales, 1000m);

        var report = await _harness.Income.BuildAsync(Query(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)) with { CostCenterId = cost }, CancellationToken.None);

        Assert.Equal("70.0000", report.Revenue.Total);
    }

    [Fact]
    public async Task BuildAsync_TranslatesIntoThePresentationCurrency()
    {
        _harness.AddUsdRate(new DateOnly(2026, 12, 31), 2m);
        Seed(new DateOnly(2026, 3, 10), 1000m, 400m, 100m);

        var report = await _harness.Income.BuildAsync(Query(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)) with { PresentationCurrency = "USD" }, CancellationToken.None);

        Assert.Equal(("USD", "2.000000", "300.0000", "250.0000"), (report.PresentationCurrency, report.PresentationRate, report.GrossProfit, report.NetIncome));
    }

    [Fact]
    public async Task BuildAsync_RejectsANullQuery() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Income.BuildAsync(null!, CancellationToken.None));

    private static GetIncomeStatementReportQuery Query(DateOnly from, DateOnly to) => new() { From = from, To = to };

    private void Seed(DateOnly date, decimal revenue, decimal cogs, decimal expense)
    {
        _ = _harness.AddPair(date, _harness.Cash, _harness.Sales, revenue);
        _ = _harness.AddPair(date, _harness.Cogs, _harness.Cash, cogs);
        _ = _harness.AddPair(date, _harness.Expense, _harness.Cash, expense);
    }
}
