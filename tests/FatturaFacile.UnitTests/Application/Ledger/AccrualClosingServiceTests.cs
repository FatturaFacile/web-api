// <copyright file="AccrualClosingServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccrualClosingServiceTests
{
    private static readonly DateOnly Start = new(2026, 11, 1);
    private static readonly DateOnly End = new(2027, 2, 28);

    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task GenerateClosingEntriesAsync_PostsTheEntryOfEveryPendingItemAndStoresItsAccrual()
    {
        var sales = Seed();

        var result = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);

        Assert.Equal(("2026-12-31", "2027-01-01"), (result.CutoffDate, result.ReversalDate));
        Assert.Equal(2, result.Posted.Count);
        Assert.Empty(result.Skipped);
        Assert.Empty(result.Failed);
        Assert.Empty(result.Reversals.Reversed);
        var closed = result.Posted.Single(p => string.Equals(p.AccrualType, AccrualTypes.DeferredRevenue, StringComparison.Ordinal));
        Assert.Equal((AccrualSourceTypes.SalesInvoiceLine + ":" + sales.Id.ToString("D"), "590.0000", JournalStatuses.Posted), (closed.ItemKey, closed.Amount, closed.Status));
        var accrual = _harness.Journals.Accruals.Items.Single(a => a.Id == closed.AccrualId);
        Assert.Equal((AccrualSourceTypes.SalesInvoiceLine, sales.Id, closed.JournalEntryId), (accrual.SourceType, accrual.SourceLineId, accrual.JournalEntryId));
        Assert.Equal((new DateOnly(2026, 12, 31), new DateOnly(2027, 1, 1), 610m, 61), (accrual.CutoffDate, accrual.ReversalDate, accrual.RecognizedAmount, accrual.PeriodDays));
        Assert.Equal((_harness.Journals.Year.Id, 120, 59), (accrual.FiscalYearId, accrual.CoverageDays, accrual.AccruedDays));
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_ASecondRunSkipsWhatIsAlreadyPosted()
    {
        _ = Seed();
        _ = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);

        var second = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);

        Assert.Empty(second.Posted);
        Assert.Equal(2, second.Skipped.Count);
        Assert.All(second.Skipped, s => Assert.Equal(AccrualErrors.AlreadyPosted, s.Reason));
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_AnAccrualStoredWithoutItsEntryIsNotPostedTwice()
    {
        _harness.AddDefaults();
        var (invoice, sales) = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        var stored = new Accrual(AccrualTypes.DeferredRevenue, "Stored", 590m, Start, End, new DateOnly(2026, 12, 31), 120, 59, 590m, _harness.Journals.Credit.Id, _harness.Deferred.Id, new DateOnly(2027, 1, 1));
        stored.LinkSource(AccrualSourceTypes.SalesInvoiceLine, "sales_invoice", invoice.Id, sales.Id, "FA-1");
        _harness.Journals.Accruals.Items.Add(stored);

        var result = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);

        Assert.Empty(result.Posted);
        Assert.Equal(AccrualErrors.AlreadyPosted, Assert.Single(result.Skipped).Reason);
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_OnlyTheSelectedItemsArePosted()
    {
        var sales = Seed();

        var result = await _harness.Closing.GenerateClosingEntriesAsync(
            new GenerateAccrualClosingEntriesCommand { ItemKeys = [new AccrualItemKey(AccrualSourceTypes.SalesInvoiceLine, sales.Id)] },
            CancellationToken.None);

        Assert.Equal(AccrualTypes.DeferredRevenue, Assert.Single(result.Posted).AccrualType);
        Assert.Empty(result.Skipped);
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_AnEmptySelectionMeansEveryItem()
    {
        _ = Seed();

        var result = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand { ItemKeys = [] }, CancellationToken.None);

        Assert.Equal(2, result.Posted.Count);
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_ABalanceSheetAccountOfTheCommandReplacesTheDefault()
    {
        _ = Seed();
        var other = _harness.Ledger.AddAccount("2400", type: LedgerAccountTypes.Liability);
        var command = new GenerateAccrualClosingEntriesCommand
        {
            BalanceSheetAccounts = new Dictionary<string, Guid?>(StringComparer.Ordinal) { [AccrualTypes.DeferredRevenue] = other.Id, [AccrualTypes.PrepaidExpense] = null },
        };

        var result = await _harness.Closing.GenerateClosingEntriesAsync(command, CancellationToken.None);

        Assert.Equal(2, result.Posted.Count);
        Assert.Equal(other.Id, _harness.Journals.Accruals.Items.Single(a => string.Equals(a.AccrualType, AccrualTypes.DeferredRevenue, StringComparison.Ordinal)).BalanceSheetAccountId);
        Assert.Equal(_harness.Prepaid.Id, _harness.Journals.Accruals.Items.Single(a => string.Equals(a.AccrualType, AccrualTypes.PrepaidExpense, StringComparison.Ordinal)).BalanceSheetAccountId);
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_ReportsAnItemWithoutAnIncomeAccount()
    {
        _ = _harness.AddSalesLine("FA-1", 1200m, Start, End);

        var result = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);

        Assert.Empty(result.Posted);
        Assert.Equal(AccrualErrors.MissingIncomeAccount(AccrualTypes.DeferredRevenue), Assert.Single(result.Failed).Message);
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_ReportsAnItemWithoutABalanceSheetAccount()
    {
        _harness.Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.SalesRevenue, _harness.Journals.Credit.Id));
        _ = _harness.AddSalesLine("FA-1", 1200m, Start, End);

        var result = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);

        Assert.Equal(AccrualErrors.MissingBalanceAccount(AccrualTypes.DeferredRevenue), Assert.Single(result.Failed).Message);
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_ReportsAnIncomeAccountOfTheWrongType()
    {
        _harness.Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.SalesRevenue, _harness.Prepaid.Id));
        _harness.Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.DeferredRevenue, _harness.Deferred.Id));
        _ = _harness.AddSalesLine("FA-1", 1200m, Start, End);

        var result = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);

        Assert.Equal("For deferred_revenue the income statement account must be of type revenue.", Assert.Single(result.Failed).Message);
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_ReportsABalanceSheetAccountOfTheWrongType()
    {
        _ = Seed();
        var command = new GenerateAccrualClosingEntriesCommand
        {
            ItemKeys = [new AccrualItemKey(AccrualSourceTypes.SalesInvoiceLine, _harness.InvoiceItems.Items[0].Id)],
            BalanceSheetAccounts = new Dictionary<string, Guid?>(StringComparer.Ordinal) { [AccrualTypes.DeferredRevenue] = _harness.Journals.Debit.Id },
        };

        var result = await _harness.Closing.GenerateClosingEntriesAsync(command, CancellationToken.None);

        Assert.Equal("For deferred_revenue the balance sheet account must be of type liability.", Assert.Single(result.Failed).Message);
        Assert.Empty(_harness.Journals.Accruals.Added);
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_ReportsAnEntryThatCannotBePostedAndGoesOn()
    {
        _ = Seed();
        var december = _harness.Ledger.FiscalPeriods.Items.First(p => p.StartDate == new DateOnly(2026, 12, 1));
        _harness.Ledger.PeriodLocks.Items.Add(new PeriodLock(december.Id, PeriodLockChecker.GeneralLedger, Guid.NewGuid(), _harness.Ledger.Now));

        var result = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand { AutoGenerateReversals = true }, CancellationToken.None);

        Assert.Empty(result.Posted);
        Assert.Equal(2, result.Failed.Count);
        Assert.Empty(result.Reversals.Reversed);
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_CanReverseWhatItPostedStraightAway()
    {
        _ = Seed();

        var result = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand { AutoGenerateReversals = true }, CancellationToken.None);

        Assert.Equal(2, result.Reversals.Reversed.Count);
        Assert.All(result.Reversals.Reversed, r => Assert.Equal("2027-01-01", r.ReversalDate));
        Assert.All(_harness.Journals.Accruals.Items, a => Assert.Equal(AccrualItemStatuses.Reversed, a.Status));
    }

    [Fact]
    public async Task GenerateClosingEntriesAsync_AFiscalYearThatDoesNotExistIsNotFoundAndANullCommandIsRejected()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand { FiscalYearId = Guid.NewGuid() }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Closing.GenerateClosingEntriesAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task GenerateReversalsAsync_ReversesThePostedClosingEntriesOfTheYearOnTheirReversalDate()
    {
        _ = Seed();
        _ = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);

        var result = await _harness.Closing.GenerateReversalsAsync(new GenerateAccrualReversalsCommand(), CancellationToken.None);

        Assert.Equal(2, result.Reversed.Count);
        Assert.Empty(result.Skipped);
        Assert.Empty(result.Failed);
        var first = result.Reversed[0];
        var accrual = _harness.Journals.Accruals.Items.Single(a => a.Id == first.AccrualId);
        Assert.Equal((accrual.JournalEntryId, accrual.ReversalJournalEntryId, "2027-01-01", AccrualItemStatuses.Reversed), (first.ClosingJournalEntryId, first.ReversalJournalEntryId, first.ReversalDate, accrual.Status));
        Assert.Equal(JournalStatuses.Reversed, _harness.Journals.Entries.Items.Single(e => e.Id == first.ClosingJournalEntryId).Status);
        Assert.Contains("Opening reversal (", _harness.Journals.Entries.Items.Single(e => e.Id == first.ReversalJournalEntryId).Description, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GenerateReversalsAsync_ASecondRunSkipsTheReversalsAlreadyPosted()
    {
        _ = Seed();
        _ = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);
        _ = await _harness.Closing.GenerateReversalsAsync(new GenerateAccrualReversalsCommand { FiscalYearId = _harness.Journals.Year.Id }, CancellationToken.None);

        var second = await _harness.Closing.GenerateReversalsAsync(new GenerateAccrualReversalsCommand { Year = 2026 }, CancellationToken.None);

        Assert.Empty(second.Reversed);
        Assert.Equal(2, second.Skipped.Count);
    }

    [Fact]
    public async Task GenerateReversalsAsync_TheSelectedAccrualsAreReversedOnTheGivenDate()
    {
        _ = Seed();
        var closed = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);
        var selected = closed.Posted[0].AccrualId;

        var result = await _harness.Closing.GenerateReversalsAsync(
            new GenerateAccrualReversalsCommand { AccrualIds = [selected], ReversalDate = new DateOnly(2027, 1, 5) },
            CancellationToken.None);

        var reversed = Assert.Single(result.Reversed);
        Assert.Equal((selected, "2027-01-05"), (reversed.AccrualId, reversed.ReversalDate));
    }

    [Fact]
    public async Task GenerateReversalsAsync_SkipsAMissingAnAlreadyReversedAndAnUnpostedEntry()
    {
        var missing = AddAccrual(Guid.NewGuid());
        var reversedByEntry = await _harness.Journals.PostAsync(new DateOnly(2026, 3, 31));
        _ = await _harness.Journals.Posting.ReverseAsync(reversedByEntry.Entry.Id, new DateOnly(2026, 4, 1), "Test", actor: null, CancellationToken.None);
        var alreadyReversed = AddAccrual(reversedByEntry.Entry.Id);
        var draft = await _harness.Journals.PostAsync(new DateOnly(2026, 3, 31), status: JournalStatuses.Draft);
        var unposted = AddAccrual(draft.Entry.Id);

        var result = await _harness.Closing.GenerateReversalsAsync(new GenerateAccrualReversalsCommand { AccrualIds = [missing.Id, alreadyReversed.Id, unposted.Id] }, CancellationToken.None);

        Assert.Empty(result.Reversed);
        Assert.Equal(
            [(missing.Id, AccrualErrors.NoClosingEntry), (alreadyReversed.Id, AccrualErrors.ReversalAlreadyPosted), (unposted.Id, AccrualErrors.ClosingNotPosted(JournalStatuses.Draft))],
            result.Skipped.Select(s => (s.AccrualId, s.Reason)));
    }

    [Fact]
    public async Task GenerateReversalsAsync_ReportsAReversalThatCannotBePosted()
    {
        _ = Seed();
        _ = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);
        var january = _harness.Ledger.FiscalPeriods.Items.First(p => p.StartDate == new DateOnly(2027, 1, 1));
        _harness.Ledger.PeriodLocks.Items.Add(new PeriodLock(january.Id, PeriodLockChecker.GeneralLedger, Guid.NewGuid(), _harness.Ledger.Now));

        var result = await _harness.Closing.GenerateReversalsAsync(new GenerateAccrualReversalsCommand(), CancellationToken.None);

        Assert.Empty(result.Reversed);
        Assert.Equal(2, result.Failed.Count);
        Assert.All(result.Failed, f => Assert.False(string.IsNullOrEmpty(f.Message)));
    }

    [Fact]
    public async Task GenerateReversalsAsync_WithoutAccrualsDoesNothingAndRejectsANullCommand()
    {
        var result = await _harness.Closing.GenerateReversalsAsync(new GenerateAccrualReversalsCommand(), CancellationToken.None);

        Assert.Empty(result.Reversed);
        Assert.Empty(result.Skipped);
        Assert.Empty(result.Failed);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Closing.GenerateReversalsAsync(null!, CancellationToken.None));
    }

    private InvoiceItem Seed()
    {
        _harness.AddDefaults();
        var (_, sales) = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        _ = _harness.AddPassiveLine("FT-1", 600m, Start, End);
        return sales;
    }

    private Accrual AddAccrual(Guid journalEntryId)
    {
        var accrual = new Accrual(AccrualTypes.PrepaidExpense, "Stored", 590m, Start, End, new DateOnly(2026, 12, 31), 120, 59, 590m, _harness.Expense.Id, _harness.Prepaid.Id, new DateOnly(2027, 1, 1));
        accrual.LinkJournal(journalEntryId);
        _harness.Journals.Accruals.Items.Add(accrual);
        return accrual;
    }
}
