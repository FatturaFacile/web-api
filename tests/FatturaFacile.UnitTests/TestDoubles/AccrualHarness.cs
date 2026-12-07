// <copyright file="AccrualHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The real accrual and deferral services on in-memory repositories, built on the <see cref="JournalHarness"/>: the calendar of the
/// tenant stands at 2026-12-20, so the current fiscal year is 2026 and its cut-off 2026-12-31; the periods of 2027 are open too (its fiscal year record is not kept, so 2026 is the latest year).
/// </summary>
public sealed class AccrualHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AccrualHarness"/> class.
    /// </summary>
    public AccrualHarness()
    {
        Expense = Ledger.AddAccount("6000", type: LedgerAccountTypes.Expense);
        Prepaid = Ledger.AddAccount("1300", type: LedgerAccountTypes.Asset);
        Deferred = Ledger.AddAccount("2300", type: LedgerAccountTypes.Liability);
        Ledger.FiscalYears.Items.Remove(Ledger.AddCalendarYear(2027));
        Calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new DateOnly(2026, 12, 20));
        Poster = new AccrualJournalPoster(Journals.Manual, Journals.Periods);
        Service = new AccrualService(Journals.Accruals, Ledger.Accounts, Poster, Journals.Currency);
        Sources = new AccrualSourceReader(Invoices, InvoiceItems, PassiveInvoices, PassiveLines, Journals.Entries, Journals.Lines, Ledger.Accounts);
        Schedule = new AccrualScheduleService(Ledger.FiscalYears, Ledger.Accounts, Journals.Accruals, Journals.Entries, Sources, Journals.PostingAccounts, Journals.Currency, Calendar.Object);
        Closing = new AccrualClosingService(Schedule, Poster, Journals.Posting, Journals.Accruals, Ledger.Accounts, Journals.Entries, Ledger.UnitOfWork.Object, Ledger.ActorService);
        Exporter = new AccrualReconciliationExporter(Schedule);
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
    /// Gets the sales invoices.
    /// </summary>
    public InMemoryRepository<Invoice> Invoices { get; } = new();

    /// <summary>
    /// Gets the sales invoice lines.
    /// </summary>
    public InMemoryRepository<InvoiceItem> InvoiceItems { get; } = new();

    /// <summary>
    /// Gets the supplier invoices.
    /// </summary>
    public InMemoryRepository<PassiveInvoice> PassiveInvoices { get; } = new();

    /// <summary>
    /// Gets the supplier invoice lines.
    /// </summary>
    public InMemoryRepository<PassiveInvoiceLine> PassiveLines { get; } = new();

    /// <summary>
    /// Gets the calendar double.
    /// </summary>
    public Mock<ITenantCalendar> Calendar { get; } = new();

    /// <summary>
    /// Gets the expense account 6000.
    /// </summary>
    public LedgerAccount Expense { get; }

    /// <summary>
    /// Gets the asset account 1300 (prepaid expenses and accrued revenue).
    /// </summary>
    public LedgerAccount Prepaid { get; }

    /// <summary>
    /// Gets the liability account 2300 (deferred revenue and accrued expenses).
    /// </summary>
    public LedgerAccount Deferred { get; }

    /// <summary>
    /// Gets the entry poster.
    /// </summary>
    public AccrualJournalPoster Poster { get; }

    /// <summary>
    /// Gets the accrual service.
    /// </summary>
    public AccrualService Service { get; }

    /// <summary>
    /// Gets the source reader.
    /// </summary>
    public AccrualSourceReader Sources { get; }

    /// <summary>
    /// Gets the schedule service.
    /// </summary>
    public AccrualScheduleService Schedule { get; }

    /// <summary>
    /// Gets the closing service.
    /// </summary>
    public AccrualClosingService Closing { get; }

    /// <summary>
    /// Gets the reconciliation exporter.
    /// </summary>
    public AccrualReconciliationExporter Exporter { get; }

    /// <summary>
    /// Registers the default posting accounts of the four accrual types and of the sales revenue and purchase expense roles.
    /// </summary>
    public void AddDefaults()
    {
        Add(PostingAccountRoles.SalesRevenue, Journals.Credit);
        Add(PostingAccountRoles.PurchaseExpense, Expense);
        Add(PostingAccountRoles.PrepaidExpense, Prepaid);
        Add(PostingAccountRoles.AccruedRevenue, Prepaid);
        Add(PostingAccountRoles.DeferredRevenue, Deferred);
        Add(PostingAccountRoles.AccruedExpense, Deferred);
    }

    /// <summary>
    /// Builds a draft of a manual accrual: 1200 over the coverage 2026-11-01 to 2027-02-28, cut off on 2026-12-31.
    /// </summary>
    /// <param name="type">The accrual type.</param>
    /// <returns>The draft, on accounts that fit the type.</returns>
    public AccrualDraft Draft(string type = AccrualTypes.PrepaidExpense)
    {
        var income = string.Equals(AccrualTypes.IncomeAccountTypes(type)[0], LedgerAccountTypes.Revenue, StringComparison.Ordinal) ? Journals.Credit : Expense;
        var balance = string.Equals(AccrualTypes.BalanceAccountTypes(type)[0], LedgerAccountTypes.Asset, StringComparison.Ordinal) ? Prepaid : Deferred;
        return new AccrualDraft(type, "Insurance", 1200m, new DateOnly(2026, 11, 1), new DateOnly(2027, 2, 28), new DateOnly(2026, 12, 31), income.Id, balance.Id, CostCenterId: null);
    }

    /// <summary>
    /// Adds an approved sales invoice with one line that carries competence dates.
    /// </summary>
    /// <param name="number">The invoice number.</param>
    /// <param name="lineTotal">The net amount of the line.</param>
    /// <param name="start">The first day of the competence.</param>
    /// <param name="end">The last day of the competence.</param>
    /// <param name="type">The invoice type.</param>
    /// <param name="date">The invoice date.</param>
    /// <param name="approved">Whether the invoice is approved; a draft is not a candidate.</param>
    /// <returns>The invoice and its line.</returns>
    public (Invoice Invoice, InvoiceItem Item) AddSalesLine(string number, decimal lineTotal, DateOnly start, DateOnly end, string type = InvoiceTypes.Standard, DateOnly? date = null, bool approved = true)
    {
        var invoice = new Invoice(Guid.NewGuid(), number, type, date ?? new DateOnly(2026, 11, 15), "EUR");
        if (approved)
        {
            invoice.Approve();
        }

        var item = new InvoiceItem(invoice.Id, "Support " + number, 1m, lineTotal, 22m);
        item.SetAmounts(0m, lineTotal);
        item.SetCompetencePeriod(start, end);
        Invoices.Items.Add(invoice);
        InvoiceItems.Items.Add(item);
        return (invoice, item);
    }

    /// <summary>
    /// Adds a supplier invoice with one line that carries competence dates.
    /// </summary>
    /// <param name="number">The invoice number.</param>
    /// <param name="lineTotal">The net amount of the line.</param>
    /// <param name="start">The first day of the competence.</param>
    /// <param name="end">The last day of the competence.</param>
    /// <returns>The invoice and its line.</returns>
    public (PassiveInvoice Invoice, PassiveInvoiceLine Line) AddPassiveLine(string number, decimal lineTotal, DateOnly start, DateOnly end)
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), number, new DateOnly(2026, 11, 20));
        var line = new PassiveInvoiceLine(invoice.Id, 1, "Rent " + number, lineTotal, lineTotal, 22m);
        line.SetCompetence(start, end);
        PassiveInvoices.Items.Add(invoice);
        PassiveLines.Items.Add(line);
        return (invoice, line);
    }

    /// <summary>
    /// Posts a journal of two lines whose income statement line (the expense account, or the revenue account) and whose
    /// offsetting asset line carry competence dates.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="start">The first day of the competence.</param>
    /// <param name="end">The last day of the competence.</param>
    /// <param name="lineDescription">The description of the income statement line.</param>
    /// <param name="revenue">Whether the income statement line is a credit on the revenue account instead of a debit on the expense account.</param>
    /// <param name="status">The status of the journal.</param>
    /// <param name="journalType">The journal type.</param>
    /// <param name="sourceType">The type of the source document, if any.</param>
    /// <returns>The journal.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test helper whose optional parameters each switch one aspect of the journal.")]
    public Task<PostedJournal> PostCompetenceJournalAsync(
        decimal amount,
        DateOnly start,
        DateOnly end,
        string? lineDescription = null,
        bool revenue = false,
        string status = JournalStatuses.Posted,
        string journalType = JournalTypes.Standard,
        string? sourceType = null)
    {
        var date = new DateOnly(2026, 11, 10);
        var income = revenue
            ? new JournalPostingLine { AccountId = Journals.Credit.Id, CreditAmount = amount, Description = lineDescription, CompetenceStartDate = start, CompetenceEndDate = end }
            : new JournalPostingLine { AccountId = Expense.Id, DebitAmount = amount, Description = lineDescription, CompetenceStartDate = start, CompetenceEndDate = end };
        var offset = revenue
            ? new JournalPostingLine { AccountId = Journals.Debit.Id, DebitAmount = amount, CompetenceStartDate = start, CompetenceEndDate = end }
            : new JournalPostingLine { AccountId = Journals.Debit.Id, CreditAmount = amount, CompetenceStartDate = start, CompetenceEndDate = end };
        var request = Journals.Request(date, amount, status) with
        {
            JournalType = journalType,
            SourceDocumentType = sourceType,
            Lines = [income, offset],
        };
        return Journals.Posting.CreateAndPostAsync(request, Ledger.UserId, CancellationToken.None);
    }

    private void Add(string role, LedgerAccount account) =>
        Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(role, account.Id));
}
