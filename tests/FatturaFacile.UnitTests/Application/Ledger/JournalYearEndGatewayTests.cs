// <copyright file="JournalYearEndGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class JournalYearEndGatewayTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();
    private readonly JournalYearEndGateway _gateway;

    public JournalYearEndGatewayTests()
    {
        _gateway = new JournalYearEndGateway(_harness.Posting, _harness.Balances, _harness.PostingAccounts, _harness.Entries, _harness.Lines, _harness.Ledger.PeriodLocks);
    }

    private FiscalPeriod ClosingPeriod => _harness.Ledger.FiscalPeriods.Items.Single(p => p.FiscalYearId == _harness.Year.Id && p.PeriodNumber == 12);

    [Fact]
    public async Task NetResultAsync_IsTheProfitOfTheIncomeAccounts()
    {
        _ = await _harness.PostAsync(March, 100m);

        Assert.Equal(100m, await _gateway.NetResultAsync(_harness.Year, LedgerBook.Statutory, CancellationToken.None));
        Assert.Equal(0m, await _gateway.NetResultAsync(_harness.Year, LedgerBook.Tax, CancellationToken.None));
    }

    [Fact]
    public async Task CloseAsync_WithoutIncomeEntries_ClosesNothing()
    {
        var result = await _gateway.CloseAsync(new YearEndClosingRequest(_harness.Year, ClosingPeriod, LedgerBook.Statutory, Revision: 0, _harness.Ledger.UserId), CancellationToken.None);

        Assert.Null(result.Journal);
        Assert.Equal(0m, result.NetIncome);
    }

    [Fact]
    public async Task CloseAsync_WithoutARetainedEarningsAccount_IsRefused()
    {
        _ = await _harness.PostAsync(March, 100m);

        await Assert.ThrowsAsync<RequestValidationException>(() => _gateway.CloseAsync(new YearEndClosingRequest(_harness.Year, ClosingPeriod, LedgerBook.Statutory, Revision: 0, _harness.Ledger.UserId), CancellationToken.None));
        Assert.Single(_harness.Entries.Items);
    }

    [Fact]
    public async Task CloseAsync_ClosesTheIncomeToRetainedEarningsOnce()
    {
        _ = await _harness.PostAsync(March, 100m);
        AddRetainedEarnings();
        var request = new YearEndClosingRequest(_harness.Year, ClosingPeriod, LedgerBook.Statutory, Revision: 0, _harness.Ledger.UserId);

        var closed = await _gateway.CloseAsync(request, CancellationToken.None);
        var again = await _gateway.CloseAsync(request, CancellationToken.None);

        Assert.NotNull(closed.Journal);
        Assert.Equal((100m, 2, "YE-CLOSE-FY2026", _harness.Year.EndDate), (closed.NetIncome, closed.Journal.LineCount, closed.Journal.EntryNumber, closed.Journal.PostingDate));
        Assert.Equal(closed.Journal.Id, again.Journal?.Id);
        var entry = _harness.Entries.Items.Single(e => e.Id == closed.Journal.Id);
        Assert.Equal((JournalTypes.Closing, JournalTypes.YearEndClosingSource, _harness.Year.Id), (entry.JournalType, entry.SourceDocumentType, entry.SourceDocumentId));
        Assert.Equal(100m, await _gateway.NetResultAsync(_harness.Year, LedgerBook.Statutory, CancellationToken.None));
        Assert.Equal(closed.Journal.Id, (await _gateway.FindClosingAsync(_harness.Year, LedgerBook.Statutory, CancellationToken.None))?.Id);
    }

    [Fact]
    public async Task CloseAsync_ALossComesOutOfRetainedEarnings()
    {
        var expense = _harness.Ledger.AddAccount("6000", type: LedgerAccountTypes.Expense);
        _ = await _harness.Posting.CreateAndPostAsync(
            _harness.Request(March) with
            {
                Lines =
                [
                    new JournalPostingLine { AccountId = expense.Id, DebitAmount = 30m },
                    new JournalPostingLine { AccountId = _harness.Debit.Id, CreditAmount = 30m },
                ],
            },
            actor: null,
            CancellationToken.None);
        AddRetainedEarnings();

        var closed = await _gateway.CloseAsync(new YearEndClosingRequest(_harness.Year, ClosingPeriod, LedgerBook.Statutory, Revision: 1, _harness.Ledger.UserId), CancellationToken.None);

        Assert.Equal(-30m, closed.NetIncome);
        Assert.Equal("YE-CLOSE-FY2026-R1", closed.Journal?.EntryNumber);
    }

    [Fact]
    public async Task CloseAsync_ATaxBookUsesItsOwnSourceAndSuffix()
    {
        _ = await _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { LedgerType = JournalTypes.TaxLedger }, actor: null, CancellationToken.None);
        AddRetainedEarnings();

        var closed = await _gateway.CloseAsync(new YearEndClosingRequest(_harness.Year, ClosingPeriod, LedgerBook.Tax, Revision: 0, _harness.Ledger.UserId), CancellationToken.None);

        Assert.Equal("YE-CLOSE-FY2026-TAX", closed.Journal?.EntryNumber);
        Assert.Equal(JournalTypes.YearEndClosingSource + "_tax", _harness.Entries.Items.Single(e => e.Id == closed.Journal!.Id).SourceDocumentType);
    }

    [Fact]
    public async Task OpenAsync_CarriesTheBalanceSheetIntoTheNextYear()
    {
        _ = await _harness.PostAsync(March, 100m);
        AddRetainedEarnings();
        _ = await _gateway.CloseAsync(new YearEndClosingRequest(_harness.Year, ClosingPeriod, LedgerBook.Statutory, Revision: 0, _harness.Ledger.UserId), CancellationToken.None);
        var next = _harness.Ledger.AddCalendarYear(2027);
        var first = _harness.Ledger.FiscalPeriods.Items.Single(p => p.FiscalYearId == next.Id && p.PeriodNumber == 1);
        var request = new YearEndOpeningRequest(_harness.Year, next, first, LedgerBook.Statutory, _harness.Ledger.UserId);

        var opened = await _gateway.OpenAsync(request, CancellationToken.None);
        var again = await _gateway.OpenAsync(request, CancellationToken.None);

        Assert.NotNull(opened);
        Assert.Equal((2, "OPEN-FY2027", next.StartDate), (opened.LineCount, opened.EntryNumber, opened.PostingDate));
        Assert.Equal(opened.Id, again?.Id);
        Assert.Equal(JournalTypes.Opening, _harness.Entries.Items.Single(e => e.Id == opened.Id).JournalType);
    }

    [Fact]
    public async Task OpenAsync_WithoutNextYearOrBalancesOpensNothingAndWithoutAPeriodIsRefused()
    {
        var empty = new YearEndOpeningRequest(_harness.Year, NextYear: null, FirstPeriod: null, LedgerBook.Statutory, _harness.Ledger.UserId);
        Assert.Null(await _gateway.OpenAsync(empty, CancellationToken.None));
        _ = await _harness.PostAsync(March, 100m);
        var next = _harness.Ledger.AddCalendarYear(2027);

        Assert.Null(await _gateway.OpenAsync(empty, CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _gateway.OpenAsync(new YearEndOpeningRequest(_harness.Year, next, FirstPeriod: null, LedgerBook.Statutory, _harness.Ledger.UserId), CancellationToken.None));
    }

    [Fact]
    public async Task ReverseAsync_ReversesTheClosingAndTheOpeningEntries()
    {
        _ = await _harness.PostAsync(March, 100m);
        AddRetainedEarnings();
        var closed = await _gateway.CloseAsync(new YearEndClosingRequest(_harness.Year, ClosingPeriod, LedgerBook.Statutory, Revision: 0, _harness.Ledger.UserId), CancellationToken.None);
        var next = _harness.Ledger.AddCalendarYear(2027);
        var first = _harness.Ledger.FiscalPeriods.Items.Single(p => p.FiscalYearId == next.Id && p.PeriodNumber == 1);
        var opened = await _gateway.OpenAsync(new YearEndOpeningRequest(_harness.Year, next, first, LedgerBook.Statutory, _harness.Ledger.UserId), CancellationToken.None);

        await _gateway.ReverseAsync(new YearEndReversalRequest(_harness.Year, closed.Journal!.Id, "Audit", _harness.Ledger.UserId), CancellationToken.None);

        Assert.Equal(JournalStatuses.Reversed, _harness.Entries.Items.Single(e => e.Id == closed.Journal.Id).Status);
        Assert.Equal(JournalStatuses.Reversed, _harness.Entries.Items.Single(e => e.Id == opened!.Id).Status);
        Assert.Null(await _gateway.FindClosingAsync(_harness.Year, LedgerBook.Statutory, CancellationToken.None));
    }

    [Fact]
    public async Task ReverseAsync_WithoutAClosingJournalReversesNothing()
    {
        await _gateway.ReverseAsync(new YearEndReversalRequest(_harness.Year, ClosingJournalId: null, "Audit", _harness.Ledger.UserId), CancellationToken.None);

        Assert.Empty(_harness.Entries.Items);
    }

    [Fact]
    public async Task Methods_RejectNullArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.NetResultAsync(null!, LedgerBook.Statutory, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.FindClosingAsync(null!, LedgerBook.Statutory, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.CloseAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.OpenAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.ReverseAsync(null!, CancellationToken.None));
    }

    private void AddRetainedEarnings()
    {
        var retained = _harness.Ledger.AddAccount("2900", type: LedgerAccountTypes.Equity);
        _harness.Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.RetainedEarnings, retained.Id));
    }
}
