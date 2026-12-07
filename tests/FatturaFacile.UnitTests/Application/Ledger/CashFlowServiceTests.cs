// <copyright file="CashFlowServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CashFlowServiceTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task BuildAsync_BuildsTheStatementOfAPeriodFromThePostings()
    {
        _harness.Classify();
        _harness.SeedYear();
        var period = _harness.Period(1);

        var statement = await _harness.CashFlow.BuildAsync(new CashFlowScope(period.Id, FiscalYearId: null, period.StartDate, period.EndDate), presentationCurrency: null, CancellationToken.None);

        Assert.Equal((period.Id, null), (statement.FiscalPeriodId, statement.FiscalYearId));
        Assert.Equal(("350.0000", "200.0000", "-200.0000", "1000.0000"), (statement.NetIncome, statement.Operating.Total, statement.Investing.Total, statement.Financing.Total));
        Assert.Equal(("1000.0000", "0.0000", "1000.0000", true), (statement.NetCashChange, statement.OpeningCash, statement.ClosingCash, statement.IsReconciled));
    }

    [Fact]
    public async Task BuildAsync_StartsFromTheCashOfTheEarlierPostings()
    {
        _harness.Classify();
        _harness.SeedYear();
        var february = _harness.Period(2);

        var statement = await _harness.CashFlow.BuildAsync(new CashFlowScope(february.Id, FiscalYearId: null, february.StartDate, february.EndDate), presentationCurrency: null, CancellationToken.None);

        Assert.Equal(("1000.0000", "1000.0000", "0.0000"), (statement.OpeningCash, statement.ClosingCash, statement.CashMovement));
        Assert.Equal("0.0000", statement.NetIncome);
    }

    [Fact]
    public async Task BuildAsync_LeavesOutTheClosingJournalsOfTheYear()
    {
        _harness.Classify();
        _harness.SeedYear();
        _ = _harness.Reports.AddEntry(
            new DateOnly(2026, 12, 31),
            [new Leg(_harness.Reports.Sales, Debit: 500m), new Leg(_harness.Reports.Capital, Credit: 500m)],
            journalType: JournalTypes.Closing);

        var statement = await _harness.CashFlow.BuildAsync(new CashFlowScope(null, _harness.Year.Id, _harness.Year.StartDate, _harness.Year.EndDate), presentationCurrency: null, CancellationToken.None);

        Assert.Equal(("350.0000", "1000.0000", (Guid?)_harness.Year.Id), (statement.NetIncome, statement.Financing.Total, statement.FiscalYearId));
    }

    [Fact]
    public async Task BuildAsync_TranslatesIntoThePresentationCurrency()
    {
        _harness.Classify();
        _harness.SeedYear();
        _harness.Reports.AddUsdRate(new DateOnly(2026, 1, 31), 2m);
        var period = _harness.Period(1);

        var statement = await _harness.CashFlow.BuildAsync(new CashFlowScope(period.Id, null, period.StartDate, period.EndDate), "USD", CancellationToken.None);

        Assert.Equal(("USD", "175.0000", "500.0000"), (statement.PresentationCurrency, statement.NetIncome, statement.NetCashChange));
    }

    [Fact]
    public async Task BuildAsync_RejectsANullScope() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.CashFlow.BuildAsync(null!, null, CancellationToken.None));
}
