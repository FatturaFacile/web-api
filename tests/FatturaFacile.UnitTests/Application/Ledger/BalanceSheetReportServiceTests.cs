// <copyright file="BalanceSheetReportServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class BalanceSheetReportServiceTests
{
    private static readonly DateOnly AsOf = new(2026, 12, 31);

    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task BuildAsync_BalancesAssetsAgainstLiabilitiesEquityAndTheCurrentResult()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 5), _harness.Cash, _harness.Capital, 500m);
        _ = _harness.AddPair(new DateOnly(2026, 1, 6), _harness.Wip, _harness.Payable, 200m);
        _ = _harness.AddPair(new DateOnly(2026, 2, 6), _harness.Cash, _harness.Sales, 300m);
        _ = _harness.AddPair(new DateOnly(2026, 3, 6), _harness.Expense, _harness.Cash, 50m);

        var report = await _harness.Balance.BuildAsync(AsOf, null, null, null, CancellationToken.None);

        Assert.Equal(("statutory", "EUR", "EUR", null, "2026-12-31", null), (report.Ledger, report.Currency, report.PresentationCurrency, report.PresentationRate, report.AsOf, report.CompareAsOf));
        Assert.Equal(["1100", "1500"], report.Assets.Lines.Select(l => l.AccountCode));
        Assert.Equal("200.0000", report.Liabilities.Total);
        Assert.Equal("500.0000", report.Equity.Total);
        Assert.Equal("250.0000", report.CurrentResult);
        Assert.Equal(("950.0000", "950.0000"), (report.TotalAssets, report.TotalLiabilitiesAndEquity));
        Assert.True(report.IsBalanced);
        Assert.Equal((null, null, null), (report.CompareCurrentResult, report.CompareTotalAssets, report.CompareTotalLiabilitiesAndEquity));
        Assert.Null(report.Assets.CompareTotal);
    }

    [Fact]
    public async Task BuildAsync_ClosingJournalsMoveTheResultIntoEquity()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 5), _harness.Cash, _harness.Sales, 300m);
        _ = _harness.AddEntry(new DateOnly(2026, 12, 31), [new Leg(_harness.Sales, Debit: 300m), new Leg(_harness.Capital, Credit: 300m)], journalType: JournalTypes.Closing);

        var report = await _harness.Balance.BuildAsync(AsOf, null, null, null, CancellationToken.None);

        Assert.Equal(("0.0000", "300.0000"), (report.CurrentResult, report.Equity.Total));
        Assert.True(report.IsBalanced);
    }

    [Fact]
    public async Task BuildAsync_ReportsAnUnbalancedLedger()
    {
        _ = _harness.AddEntry(new DateOnly(2026, 1, 5), [new Leg(_harness.Cash, Debit: 10m)]);

        Assert.False((await _harness.Balance.BuildAsync(AsOf, null, null, null, CancellationToken.None)).IsBalanced);
    }

    [Fact]
    public async Task BuildAsync_ComparesWithAnEarlierDate()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 5), _harness.Cash, _harness.Capital, 500m);
        _ = _harness.AddPair(new DateOnly(2026, 6, 5), _harness.Cash, _harness.Sales, 300m);

        var report = await _harness.Balance.BuildAsync(AsOf, new DateOnly(2026, 3, 31), null, null, CancellationToken.None);

        Assert.Equal("2026-03-31", report.CompareAsOf);
        Assert.Equal(("800.0000", "500.0000"), (report.TotalAssets, report.CompareTotalAssets));
        Assert.Equal(("300.0000", "0.0000"), (report.CurrentResult, report.CompareCurrentResult));
        Assert.Equal("500.0000", report.CompareTotalLiabilitiesAndEquity);
        Assert.Equal("500.0000", report.Assets.CompareTotal);
    }

    [Fact]
    public async Task BuildAsync_ReadsTheRequestedBook()
    {
        _ = _harness.AddEntry(new DateOnly(2026, 1, 5), [new Leg(_harness.Cash, Debit: 10m), new Leg(_harness.Capital, Credit: 10m)], ledger: JournalTypes.TaxLedger);

        var tax = await _harness.Balance.BuildAsync(AsOf, null, null, "tax", CancellationToken.None);
        var statutory = await _harness.Balance.BuildAsync(AsOf, null, null, null, CancellationToken.None);

        Assert.Equal(("tax", "10.0000"), (tax.Ledger, tax.TotalAssets));
        Assert.Equal("0.0000", statutory.TotalAssets);
    }

    [Fact]
    public async Task BuildAsync_TranslatesIntoThePresentationCurrency()
    {
        _harness.AddUsdRate(AsOf, 2m);
        _ = _harness.AddPair(new DateOnly(2026, 1, 5), _harness.Cash, _harness.Capital, 500m);

        var report = await _harness.Balance.BuildAsync(AsOf, null, "USD", null, CancellationToken.None);

        Assert.Equal(("USD", "2.000000", "250.0000"), (report.PresentationCurrency, report.PresentationRate, report.TotalAssets));
    }
}
