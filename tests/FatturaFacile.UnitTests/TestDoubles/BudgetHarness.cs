// <copyright file="BudgetHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The real budget services on in-memory repositories, built on the <see cref="JournalHarness"/> (fiscal year 2026 with its twelve
/// periods): a revenue account 4000 (credit normal) and an expense account 6000 (debit normal) exist.
/// </summary>
public sealed class BudgetHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BudgetHarness"/> class.
    /// </summary>
    public BudgetHarness()
    {
        Journals.Credit.SetNormalBalance(NormalBalances.Credit);
        Expense = Ledger.AddAccount("6000", type: LedgerAccountTypes.Expense);
        Store = new LedgerBudgetStore(Budgets, Lines);
        Actuals = new BudgetActualsReader(Journals.Lines, Journals.Entries, Ledger.FiscalPeriods, Ledger.Executor);
        Variance = new BudgetVarianceService(Store, Actuals, Ledger.Accounts);
        Forecast = new BudgetForecastService(Store, Actuals, Ledger.Accounts);
    }

    /// <summary>
    /// Gets the journal harness.
    /// </summary>
    public JournalHarness Journals { get; } = new();

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger => Journals.Ledger;

    /// <summary>
    /// Gets the budgets.
    /// </summary>
    public InMemoryRepository<LedgerBudget> Budgets { get; } = new();

    /// <summary>
    /// Gets the budget lines.
    /// </summary>
    public InMemoryRepository<LedgerBudgetLine> Lines { get; } = new();

    /// <summary>
    /// Gets the expense account 6000.
    /// </summary>
    public LedgerAccount Expense { get; }

    /// <summary>
    /// Gets the revenue account 4000.
    /// </summary>
    public LedgerAccount Revenue => Journals.Credit;

    /// <summary>
    /// Gets the budget store.
    /// </summary>
    public LedgerBudgetStore Store { get; }

    /// <summary>
    /// Gets the actual postings reader.
    /// </summary>
    public BudgetActualsReader Actuals { get; }

    /// <summary>
    /// Gets the variance service.
    /// </summary>
    public BudgetVarianceService Variance { get; }

    /// <summary>
    /// Gets the forecast service.
    /// </summary>
    public BudgetForecastService Forecast { get; }

    /// <summary>
    /// Gets the unit of work double of the ledger harness.
    /// </summary>
    public IUnitOfWork UnitOfWork => Ledger.UnitOfWork.Object;

    /// <summary>
    /// Adds a budget to the repository.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="version">The version.</param>
    /// <param name="yearId">The fiscal year, 2026 when missing.</param>
    /// <returns>The budget.</returns>
    public LedgerBudget AddBudget(string name = "Plan", int version = 1, Guid? yearId = null)
    {
        var budget = new LedgerBudget(yearId ?? Journals.Year.Id, name, version);
        Budgets.Items.Add(budget);
        return budget;
    }

    /// <summary>
    /// Adds a budget line to the repository.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="account">The account.</param>
    /// <param name="period">The period.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="costCenterId">The cost center, if any.</param>
    /// <returns>The line.</returns>
    public LedgerBudgetLine AddLine(LedgerBudget budget, LedgerAccount account, int period, decimal amount, Guid? costCenterId = null)
    {
        ArgumentNullException.ThrowIfNull(budget);
        ArgumentNullException.ThrowIfNull(account);
        var line = new LedgerBudgetLine(budget.Id, account.Id, costCenterId, period, amount);
        Lines.Items.Add(line);
        return line;
    }

    /// <summary>
    /// Adds a journal with one line straight to the repositories (the other side is not needed to read actuals).
    /// </summary>
    /// <param name="account">The account.</param>
    /// <param name="period">The period number of the journal; 13 is the adjustment period of the year.</param>
    /// <param name="debit">The debit.</param>
    /// <param name="credit">The credit.</param>
    /// <param name="options">What differs from a posted statutory journal.</param>
    /// <returns>The journal.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test helper whose optional values each switch one aspect.")]
    public JournalEntry AddPosting(LedgerAccount account, int period, decimal debit, decimal credit, PostingOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(account);
        var o = options ?? new PostingOptions();
        var fiscalPeriod = Ledger.FiscalPeriods.Items.FirstOrDefault(p => p.FiscalYearId == (o.YearId ?? Journals.Year.Id) && p.PeriodNumber == period)
            ?? Ledger.AddPeriod(Ledger.FiscalYears.Items.Single(y => y.Id == (o.YearId ?? Journals.Year.Id)), period);
        var entry = new JournalEntry(fiscalPeriod.Id, "JE-" + Guid.NewGuid().ToString("N")[..8], fiscalPeriod.StartDate, fiscalPeriod.StartDate, "Posting", o.LedgerType, o.JournalType);
        if (o.SourceType is not null)
        {
            entry.LinkSource(o.SourceType, sourceId: null, documentNumber: null, batchId: null, recurringJournalId: null, workflowInstanceId: null);
        }

        if (string.Equals(o.Status, JournalStatuses.Draft, StringComparison.Ordinal))
        {
            entry.Hold(JournalStatuses.Draft);
        }
        else
        {
            entry.Post(Ledger.Now, Ledger.UserId);
            if (string.Equals(o.Status, JournalStatuses.Reversed, StringComparison.Ordinal))
            {
                entry.MarkReversed(fiscalPeriod.StartDate, Guid.NewGuid(), Ledger.Now, Ledger.UserId);
            }
        }

        var line = new JournalLine(entry.Id, fiscalPeriod.StartDate, 1, account.Id, "Line", debit, credit, "EUR", 1m, o.FunctionalDebit ?? debit, o.FunctionalCredit ?? credit);
        line.Dimension(o.CostCenterId, profitCenterId: null, projectId: null);
        Journals.Entries.Items.Add(entry);
        Journals.Lines.Items.Add(line);
        return entry;
    }

    /// <summary>
    /// What differs from a posted statutory journal.
    /// </summary>
    public sealed record PostingOptions
    {
        /// <summary>
        /// Gets the status: posted, draft or reversed.
        /// </summary>
        public string Status { get; init; } = JournalStatuses.Posted;

        /// <summary>
        /// Gets the book.
        /// </summary>
        public string LedgerType { get; init; } = JournalTypes.StatutoryLedger;

        /// <summary>
        /// Gets the journal type.
        /// </summary>
        public string JournalType { get; init; } = JournalTypes.Standard;

        /// <summary>
        /// Gets the type of the source document.
        /// </summary>
        public string? SourceType { get; init; }

        /// <summary>
        /// Gets the cost center of the line.
        /// </summary>
        public Guid? CostCenterId { get; init; }

        /// <summary>
        /// Gets the fiscal year of the period.
        /// </summary>
        public Guid? YearId { get; init; }

        /// <summary>
        /// Gets the debit in the accounting currency, when it differs from the debit.
        /// </summary>
        public decimal? FunctionalDebit { get; init; }

        /// <summary>
        /// Gets the credit in the accounting currency, when it differs from the credit.
        /// </summary>
        public decimal? FunctionalCredit { get; init; }
    }
}
