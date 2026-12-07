// <copyright file="ReportHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AuditTrail;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The real ledger report services on in-memory repositories, built on the <see cref="JournalHarness"/> (2026 fiscal year, tenant
/// currency EUR). Journals are added straight to the repositories so that every status, book, type and timestamp can be chosen.
/// </summary>
public sealed class ReportHarness
{
    private int _counter;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportHarness"/> class.
    /// </summary>
    public ReportHarness()
    {
        Cash = Journals.Debit;
        Sales = Journals.Credit;
        Expense = Ledger.AddAccount("6000", type: LedgerAccountTypes.Expense);
        Cogs = Ledger.AddAccount("5000", type: LedgerAccountTypes.Cogs);
        Payable = Ledger.AddAccount("2000", type: LedgerAccountTypes.Liability);
        Capital = Ledger.AddAccount("3000", type: LedgerAccountTypes.Equity);
        Wip = Ledger.AddAccount("1500", type: LedgerAccountTypes.Wip);
        Reader = new LedgerReportReader(Journals.Lines, Journals.Entries, Ledger.Accounts, Ledger.Executor);
        Scales = new PresentationScaleResolver(Journals.Currency);
        Trial = new TrialBalanceReportService(Reader, Scales);
        Income = new IncomeStatementReportService(Reader, Scales);
        Balance = new BalanceSheetReportService(Reader, Scales);
        AccountLedger = new AccountLedgerReportService(Reader, Journals.Currency);
        Dimensions = new DimensionReportService(Reader, Ledger.CostCenters, Ledger.ProfitCenters, Journals.Currency);
        Audit = new AuditTrailReader(Journals.Entries);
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
    /// Gets the asset account 1100.
    /// </summary>
    public LedgerAccount Cash { get; }

    /// <summary>
    /// Gets the revenue account 4000.
    /// </summary>
    public LedgerAccount Sales { get; }

    /// <summary>
    /// Gets the expense account 6000.
    /// </summary>
    public LedgerAccount Expense { get; }

    /// <summary>
    /// Gets the cost of goods sold account 5000.
    /// </summary>
    public LedgerAccount Cogs { get; }

    /// <summary>
    /// Gets the liability account 2000.
    /// </summary>
    public LedgerAccount Payable { get; }

    /// <summary>
    /// Gets the equity account 3000.
    /// </summary>
    public LedgerAccount Capital { get; }

    /// <summary>
    /// Gets the work in progress account 1500.
    /// </summary>
    public LedgerAccount Wip { get; }

    /// <summary>
    /// Gets the postings reader.
    /// </summary>
    public LedgerReportReader Reader { get; }

    /// <summary>
    /// Gets the presentation currency resolver.
    /// </summary>
    public PresentationScaleResolver Scales { get; }

    /// <summary>
    /// Gets the trial balance service.
    /// </summary>
    public TrialBalanceReportService Trial { get; }

    /// <summary>
    /// Gets the income statement service.
    /// </summary>
    public IncomeStatementReportService Income { get; }

    /// <summary>
    /// Gets the balance sheet service.
    /// </summary>
    public BalanceSheetReportService Balance { get; }

    /// <summary>
    /// Gets the account ledger service.
    /// </summary>
    public AccountLedgerReportService AccountLedger { get; }

    /// <summary>
    /// Gets the dimension report service.
    /// </summary>
    public DimensionReportService Dimensions { get; }

    /// <summary>
    /// Gets the audit trail reader.
    /// </summary>
    public AuditTrailReader Audit { get; }

    /// <summary>
    /// Adds a journal with its lines to the repositories.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="legs">The lines.</param>
    /// <param name="ledger">The book.</param>
    /// <param name="journalType">The journal type.</param>
    /// <param name="status">The status: posted, reversed, draft or pending_approval.</param>
    /// <param name="sourceType">The type of the source document, if any.</param>
    /// <param name="description">The description of the journal.</param>
    /// <returns>The journal.</returns>
    public JournalEntry AddEntry(
        DateOnly date,
        IReadOnlyList<Leg> legs,
        string ledger = JournalTypes.StatutoryLedger,
        string journalType = JournalTypes.Standard,
        string status = JournalStatuses.Posted,
        string? sourceType = null,
        string description = "Journal")
    {
        _counter++;
        var number = "JE-" + _counter.ToString("0000", System.Globalization.CultureInfo.InvariantCulture);
        var entry = new JournalEntry(Guid.NewGuid(), number, date, date, description, ledger, journalType);
        entry.LinkSource(sourceType, sourceId: null, documentNumber: null, batchId: null, recurringJournalId: null, workflowInstanceId: null);
        entry.SetTotal(legs.Sum(l => l.Debit));
        switch (status)
        {
            case JournalStatuses.Posted:
                entry.Post(Ledger.Now, Ledger.UserId);
                break;
            case JournalStatuses.Reversed:
                entry.Post(Ledger.Now, Ledger.UserId);
                entry.MarkReversed(date, Guid.NewGuid(), Ledger.Now, Ledger.UserId);
                break;
            default:
                entry.Hold(status);
                break;
        }

        Journals.Entries.Items.Add(entry);
        var line = 0;
        foreach (var leg in legs)
        {
            line++;
            var row = new JournalLine(entry.Id, date, line, leg.Account.Id, leg.Description, leg.Debit, leg.Credit, "EUR", 1m, leg.FunctionalDebit, leg.FunctionalCredit);
            row.Dimension(leg.CostCenterId, leg.ProfitCenterId, leg.ProjectId);
            Journals.Lines.Items.Add(row);
        }

        return entry;
    }

    /// <summary>
    /// Adds a balanced journal of two lines.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="debit">The account debited.</param>
    /// <param name="credit">The account credited.</param>
    /// <param name="amount">The amount.</param>
    /// <returns>The journal.</returns>
    public JournalEntry AddPair(DateOnly date, LedgerAccount debit, LedgerAccount credit, decimal amount) =>
        AddEntry(date, [new Leg(debit, Debit: amount), new Leg(credit, Credit: amount)]);

    /// <summary>
    /// Adds a USD to EUR exchange rate valid on a day.
    /// </summary>
    /// <param name="date">The day.</param>
    /// <param name="rate">The euros per dollar.</param>
    public void AddUsdRate(DateOnly date, decimal rate) =>
        Journals.ExchangeRates.Items.Add(new ExchangeRate("USD", "EUR", date, rate));
}
