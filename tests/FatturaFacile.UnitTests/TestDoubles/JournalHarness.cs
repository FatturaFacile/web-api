// <copyright file="JournalHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The real journal services of the general ledger on in-memory repositories, built on the <see cref="LedgerHarness"/>: a 2026
/// fiscal year with its twelve periods is open, the clock stands at 2027-01-15.
/// </summary>
public sealed class JournalHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="JournalHarness"/> class.
    /// </summary>
    public JournalHarness()
    {
        Year = Ledger.AddCalendarYear(2026);
        Debit = Ledger.AddAccount("1100");
        Credit = Ledger.AddAccount("4000", type: LedgerAccountTypes.Revenue);
        var rates = new InvoiceExchangeRateFreezer(Ledger.Tenants, Ledger.TenantProvider.Object, ExchangeRates);
        Currency = new AccountingCurrency(Ledger.Tenants, Ledger.TenantProvider.Object, rates);
        Locks = new PeriodLockChecker(Ledger.PeriodLocks);
        Periods = new FiscalPeriodResolver(Ledger.FiscalPeriods, Ledger.Guard);
        PostingAccounts = new LedgerPostingAccounts(Ledger.Resolver, Ledger.Tenants, Ledger.TenantProvider.Object);
        Numbers = new JournalNumberAssigner(Sequences);
        Subledgers = new JournalSubledgerWriter(Ledger.CustomerItems, Ledger.SupplierItems);
        Posting = new JournalPostingService(Ledger.FiscalPeriods, Entries, Lines, Ledger.Accounts, Ledger.Guard, Currency, PostingAccounts, Numbers, Subledgers, Ledger.Clock.Object);
        Manual = new ManualJournalService(Posting, Ledger.Accounts, Ledger.LedgerSettings, Entries, Ledger.ActorService);
        Recurring = new RecurringJournalService(RecurringJournals, Runs, Entries, Manual, Posting, Periods);
        Reversals = new ScheduledReversalService(Entries, Posting, Ledger.ActorService, Accruals);
        Balances = new LedgerBalanceReader(Lines, Entries, Ledger.Accounts, Ledger.Executor);
    }

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger { get; } = new();

    /// <summary>
    /// Gets the journals.
    /// </summary>
    public InMemoryRepository<JournalEntry> Entries { get; } = new();

    /// <summary>
    /// Gets the journal lines.
    /// </summary>
    public InMemoryRepository<JournalLine> Lines { get; } = new();

    /// <summary>
    /// Gets the journal number sequences.
    /// </summary>
    public InMemoryRepository<JournalNumberSequence> Sequences { get; } = new();

    /// <summary>
    /// Gets the recurring journals.
    /// </summary>
    public InMemoryRepository<RecurringJournal> RecurringJournals { get; } = new();

    /// <summary>
    /// Gets the recurring journal runs.
    /// </summary>
    public InMemoryRepository<RecurringJournalRun> Runs { get; } = new();

    /// <summary>
    /// Gets the accruals and deferrals.
    /// </summary>
    public InMemoryRepository<Accrual> Accruals { get; } = new();

    /// <summary>
    /// Gets the exchange rates.
    /// </summary>
    public InMemoryRepository<ExchangeRate> ExchangeRates { get; } = new();

    /// <summary>
    /// Gets the fiscal year 2026.
    /// </summary>
    public FiscalYear Year { get; }

    /// <summary>
    /// Gets the asset account 1100.
    /// </summary>
    public LedgerAccount Debit { get; }

    /// <summary>
    /// Gets the revenue account 4000.
    /// </summary>
    public LedgerAccount Credit { get; }

    /// <summary>
    /// Gets the accounting currency.
    /// </summary>
    public AccountingCurrency Currency { get; }

    /// <summary>
    /// Gets the period lock checker.
    /// </summary>
    public PeriodLockChecker Locks { get; }

    /// <summary>
    /// Gets the fiscal period resolver.
    /// </summary>
    public FiscalPeriodResolver Periods { get; }

    /// <summary>
    /// Gets the posting account resolver.
    /// </summary>
    public LedgerPostingAccounts PostingAccounts { get; }

    /// <summary>
    /// Gets the journal number assigner.
    /// </summary>
    public JournalNumberAssigner Numbers { get; }

    /// <summary>
    /// Gets the subledger writer.
    /// </summary>
    public JournalSubledgerWriter Subledgers { get; }

    /// <summary>
    /// Gets the posting service.
    /// </summary>
    public JournalPostingService Posting { get; }

    /// <summary>
    /// Gets the manual journal service.
    /// </summary>
    public ManualJournalService Manual { get; }

    /// <summary>
    /// Gets the recurring journal service.
    /// </summary>
    public RecurringJournalService Recurring { get; }

    /// <summary>
    /// Gets the scheduled reversal service.
    /// </summary>
    public ScheduledReversalService Reversals { get; }

    /// <summary>
    /// Gets the balance reader.
    /// </summary>
    public LedgerBalanceReader Balances { get; }

    /// <summary>
    /// Builds a balanced two-line request on <see cref="Debit"/> and <see cref="Credit"/>.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="status">The status.</param>
    /// <returns>The request.</returns>
    public JournalPostingRequest Request(DateOnly date, decimal amount = 100m, string status = JournalStatuses.Posted)
    {
        var period = Ledger.FiscalPeriods.Items.First(p => p.StartDate <= date && p.EndDate >= date);
        return new JournalPostingRequest
        {
            FiscalPeriodId = period.Id,
            PostingDate = date,
            Description = "Sale",
            Status = status,
            Lines =
            [
                new JournalPostingLine { AccountId = Debit.Id, DebitAmount = amount },
                new JournalPostingLine { AccountId = Credit.Id, CreditAmount = amount },
            ],
        };
    }

    /// <summary>
    /// Posts a balanced journal.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="status">The status.</param>
    /// <returns>The journal.</returns>
    public Task<PostedJournal> PostAsync(DateOnly date, decimal amount = 100m, string status = JournalStatuses.Posted) =>
        Posting.CreateAndPostAsync(Request(date, amount, status), Ledger.UserId, CancellationToken.None);

    /// <summary>
    /// Posts a sale and its settlement: two journals whose lines on <see cref="Debit"/> cancel each other out, so they can be lettered.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <returns>The identifiers of the two lines on <see cref="Debit"/>.</returns>
    public async Task<IReadOnlyList<Guid>> PostCancellingLinesAsync(DateOnly date)
    {
        var sale = await PostAsync(date);
        var settlement = await Posting.CreateAndPostAsync(
            Request(date) with
            {
                Description = "Settlement",
                Lines =
                [
                    new JournalPostingLine { AccountId = Credit.Id, DebitAmount = 100m },
                    new JournalPostingLine { AccountId = Debit.Id, CreditAmount = 100m },
                ],
            },
            Ledger.UserId,
            CancellationToken.None);
        return [sale.Lines.Single(l => l.AccountId == Debit.Id).Id, settlement.Lines.Single(l => l.AccountId == Debit.Id).Id];
    }
}
