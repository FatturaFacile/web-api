// <copyright file="AccountLedgerReportServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccountLedgerReportServiceTests
{
    private static readonly ReportFilter Statutory = ReportFilter.From(null, null, null, null);

    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task BuildAsync_StartsFromTheBalanceOfEarlierPostingsAndRuns()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 10), _harness.Cash, _harness.Sales, 100m);
        _ = _harness.AddPair(new DateOnly(2026, 2, 10), _harness.Cash, _harness.Sales, 40m);
        _ = _harness.AddPair(new DateOnly(2026, 2, 20), _harness.Sales, _harness.Cash, 15m);

        var report = await _harness.AccountLedger.BuildAsync(_harness.Cash, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28), 1, 100, Statutory, CancellationToken.None);

        Assert.Equal(("1100", "Account 1100", "asset", "statutory", "EUR"), (report.AccountCode, report.AccountName, report.AccountType, report.Ledger, report.Currency));
        Assert.Equal(("2026-02-01", "2026-02-28"), (report.From, report.To));
        Assert.Equal(("100.0000", "40.0000", "15.0000", "125.0000"), (report.OpeningBalance, report.TotalDebit, report.TotalCredit, report.ClosingBalance));
        Assert.Equal(["140.0000", "125.0000"], report.Lines.Select(l => l.Balance));
        Assert.Equal(("2026-02-10", "40.0000", "0.0000"), (report.Lines[0].PostingDate, report.Lines[0].Debit, report.Lines[0].Credit));
        Assert.Equal((1, 100, 2), (report.Page, report.PerPage, report.Total));
    }

    [Fact]
    public async Task BuildAsync_PagesTheLinesButKeepsTheRunningBalanceOfTheWholeRange()
    {
        _ = _harness.AddPair(new DateOnly(2026, 2, 1), _harness.Cash, _harness.Sales, 1m);
        _ = _harness.AddPair(new DateOnly(2026, 2, 2), _harness.Cash, _harness.Sales, 2m);
        _ = _harness.AddPair(new DateOnly(2026, 2, 3), _harness.Cash, _harness.Sales, 4m);

        var second = await _harness.AccountLedger.BuildAsync(_harness.Cash, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28), 2, 2, Statutory, CancellationToken.None);
        var beyond = await _harness.AccountLedger.BuildAsync(_harness.Cash, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28), 3, 2, Statutory, CancellationToken.None);

        Assert.Equal("7.0000", Assert.Single(second.Lines).Balance);
        Assert.Equal((2, 2, 3), (second.Page, second.PerPage, second.Total));
        Assert.Empty(beyond.Lines);
    }

    [Fact]
    public async Task BuildAsync_FromTheFirstDayThereIsNoOpeningBalance()
    {
        _ = _harness.AddPair(new DateOnly(2026, 2, 1), _harness.Cash, _harness.Sales, 5m);

        var report = await _harness.AccountLedger.BuildAsync(_harness.Cash, DateOnly.MinValue, new DateOnly(2026, 2, 28), 1, 100, Statutory, CancellationToken.None);

        Assert.Equal(("0.0000", "5.0000"), (report.OpeningBalance, report.ClosingBalance));
    }

    [Fact]
    public async Task BuildAsync_RejectsNullInputs()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.AccountLedger.BuildAsync(null!, DateOnly.MinValue, DateOnly.MaxValue, 1, 1, Statutory, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.AccountLedger.BuildAsync(_harness.Cash, DateOnly.MinValue, DateOnly.MaxValue, 1, 1, null!, CancellationToken.None));
    }
}
