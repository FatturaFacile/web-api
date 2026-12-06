// <copyright file="JournalPeriodCloseReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class JournalPeriodCloseReaderTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();
    private readonly JournalPeriodCloseReader _reader;

    public JournalPeriodCloseReaderTests()
    {
        _reader = new JournalPeriodCloseReader(
            _harness.Entries,
            _harness.Lines,
            _harness.Ledger.Accounts,
            _harness.RecurringJournals,
            _harness.Ledger.CustomerItems,
            _harness.Ledger.SupplierItems,
            _harness.Currency,
            _harness.Ledger.Executor);
    }

    private FiscalPeriod March2026 => _harness.Ledger.FiscalPeriods.Items.Single(p => p.PeriodNumber == 3);

    [Fact]
    public async Task ReadAsync_NullPeriod_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _reader.ReadAsync(null!, CancellationToken.None));

    [Fact]
    public async Task ReadAsync_AnEmptyLedgerBlocksNothing() =>
        Assert.Equal(PeriodCloseFindings.None, await _reader.ReadAsync(March2026, CancellationToken.None));

    [Fact]
    public async Task ReadAsync_CountsDraftsAndJournalsWaitingForApproval()
    {
        _ = await _harness.PostAsync(March, status: JournalStatuses.Draft);
        var waiting = await _harness.PostAsync(March, status: JournalStatuses.Draft);
        waiting.Entry.Submit(_harness.Ledger.Now, Guid.NewGuid());
        _ = await _harness.PostAsync(March);

        var findings = await _reader.ReadAsync(March2026, CancellationToken.None);

        Assert.Equal((1, 1, 0, 0, 0, 0), (findings.Drafts, findings.PendingApprovals, findings.RecurringDue, findings.ReversalsDue, findings.UnbalancedEntries, findings.ControlDifferences));
    }

    [Fact]
    public async Task ReadAsync_CountsTheReversalsThatFallInThePeriodAndTheRecurringTemplatesDue()
    {
        _ = await _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { AutoReverseOn = new DateOnly(2026, 3, 31) }, actor: null, CancellationToken.None);
        _ = await _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { AutoReverseOn = new DateOnly(2026, 4, 1) }, actor: null, CancellationToken.None);
        _harness.RecurringJournals.Items.Add(new RecurringJournal("Rent", "Rent", "monthly", new DateOnly(2026, 3, 1), endDate: null, reverseNextDay: false, "[]"));
        _harness.RecurringJournals.Items.Add(new RecurringJournal("Later", "Later", "monthly", new DateOnly(2026, 8, 1), endDate: null, reverseNextDay: false, "[]"));

        var findings = await _reader.ReadAsync(March2026, CancellationToken.None);

        Assert.Equal((1, 1), (findings.ReversalsDue, findings.RecurringDue));
    }

    [Fact]
    public async Task ReadAsync_CountsAnEntryThatDoesNotBalance()
    {
        var entry = new JournalEntry(March2026.Id, "JE-X", March, March, "Skewed", "statutory", "standard");
        entry.Post(_harness.Ledger.Now, by: null);
        _harness.Entries.Items.Add(entry);
        _harness.Lines.Items.Add(new JournalLine(entry.Id, March, 1, _harness.Debit.Id, "x", 10m, 0m, "EUR", 1m, 10m, 0m));

        var findings = await _reader.ReadAsync(March2026, CancellationToken.None);

        Assert.Equal(1, findings.UnbalancedEntries);
    }

    [Fact]
    public async Task ReadAsync_ACustomerControlAccountThatMatchesItsOpenItemsHasNoDifference()
    {
        var receivable = ReceivableAccount();
        var customer = Guid.NewGuid();
        _ = await _harness.Posting.CreateAndPostAsync(
            _harness.Request(March) with
            {
                Lines =
                [
                    new JournalPostingLine { AccountId = receivable.Id, DebitAmount = 100m, PartnerType = "customer", PartnerId = customer },
                    new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 100m },
                ],
            },
            actor: null,
            CancellationToken.None);

        var findings = await _reader.ReadAsync(March2026, CancellationToken.None);

        Assert.Equal(0, findings.ControlDifferences);
    }

    [Fact]
    public async Task ReadAsync_ACustomerControlAccountThatDiffersFromItsOpenItemsIsReported()
    {
        var receivable = ReceivableAccount();
        _ = await _harness.Posting.CreateAndPostAsync(
            _harness.Request(March) with
            {
                Lines =
                [
                    new JournalPostingLine { AccountId = receivable.Id, DebitAmount = 100m },
                    new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 100m },
                ],
            },
            actor: null,
            CancellationToken.None);

        var findings = await _reader.ReadAsync(March2026, CancellationToken.None);

        Assert.Equal(1, findings.ControlDifferences);
    }

    [Fact]
    public async Task ReadAsync_AForeignCurrencyItemIsConvertedAtTheRateOfItsOpeningLine()
    {
        var payable = _harness.Ledger.AddAccount("2000", type: LedgerAccountTypes.Liability);
        payable.SetReconciliation(isReconciliation: true, "supplier");
        var supplier = Guid.NewGuid();
        _ = await _harness.Posting.CreateAndPostAsync(
            _harness.Request(March) with
            {
                Lines =
                [
                    new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 90m },
                    new JournalPostingLine { AccountId = payable.Id, CreditAmount = 100m, Currency = "USD", ExchangeRate = 0.9m, PartnerType = "supplier", PartnerId = supplier },
                ],
            },
            actor: null,
            CancellationToken.None);

        var findings = await _reader.ReadAsync(March2026, CancellationToken.None);

        Assert.Equal(0, findings.ControlDifferences);
    }

    private LedgerAccount ReceivableAccount()
    {
        var receivable = _harness.Ledger.AddAccount("1200");
        receivable.SetReconciliation(isReconciliation: true, "customer");
        return receivable;
    }
}
