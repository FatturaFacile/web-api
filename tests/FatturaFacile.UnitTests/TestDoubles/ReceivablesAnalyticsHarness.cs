// <copyright file="ReceivablesAnalyticsHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Analytics;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The repositories (in memory), the doubles and the real services of the receivables analytics tests. It builds on the
/// receivables harness: open items, invoices, limits, overrides, contacts, calendar and clock are shared with it. The ledger is
/// a mock that books every adjustment under <see cref="JournalEntryId"/>.
/// </summary>
public sealed class ReceivablesAnalyticsHarness
{
    public static readonly DateOnly Today = SalesFixtures.Today;

    private int _sequence;

    public ReceivablesAnalyticsHarness()
    {
        Sales = new SalesOrderHarness();
        Receivables = Sales.Receivables;
        Journal
            .Setup(j => j.PostAsync(It.IsAny<ProvisionJournalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(JournalEntryId);
        Aging = new ReceivableAgingReader(Receivables.Synchronizer, Receivables.Items, Receivables.Contacts, Receivables.Settings);
        Dso = new DsoReader(Receivables.Synchronizer, Receivables.Items, Receivables.Invoices, Receivables.Settings);
        Provisions = new BadDebtProvisionReader(Aging, Rates);
        Poster = new BadDebtProvisionPoster(Provisions, Postings, Journal.Object);
        Blocked = new BlockedCustomerFinder(Receivables.Limits, Receivables.ProfileRepository, Receivables.Enforcement);
        Dashboard = new ReceivablesDashboardBuilder(Aging, Dso, Provisions, Receivables.Exposure, Blocked, Receivables.Overrides, Sales.Clock.Object);
        AgingReport = new ReceivablesAgingReportBuilder(Receivables.Invoices, Receivables.Contacts, Receivables.Scheduler);
        Register = new SalesRegisterBuilder(Receivables.Invoices, JournalEntries, JournalLines, Receivables.Contacts);
    }

    public SalesOrderHarness Sales { get; }

    public ReceivablesHarness Receivables { get; }

    public Guid JournalEntryId { get; } = Guid.NewGuid();

    public Mock<IProvisionJournalPoster> Journal { get; } = new();

    public InMemoryRepository<ReceivableProvisionRate> Rates { get; } = new();

    public InMemoryRepository<ReceivableProvisionPosting> Postings { get; } = new();

    public InMemoryRepository<InvoiceItem> InvoiceItems { get; } = new();

    /// <summary>
    /// Gets the journal entries.
    /// </summary>
    public InMemoryRepository<JournalEntry> JournalEntries { get; } = new();

    /// <summary>
    /// Gets the journal lines.
    /// </summary>
    public InMemoryRepository<JournalLine> JournalLines { get; } = new();

    public ReceivableAgingReader Aging { get; }

    public DsoReader Dso { get; }

    public BadDebtProvisionReader Provisions { get; }

    public BadDebtProvisionPoster Poster { get; }

    public BlockedCustomerFinder Blocked { get; }

    public ReceivablesDashboardBuilder Dashboard { get; }

    public ReceivablesAgingReportBuilder AgingReport { get; }

    public SalesRegisterBuilder Register { get; }

    /// <summary>
    /// Makes the signed-in user a credit manager (an accountant of the tenant) or a plain member.
    /// </summary>
    /// <param name="role">The role of the user.</param>
    public void SetRole(string role) =>
        Receivables.Memberships.Items.Add(new TenantMembership(Receivables.Tenant.Id, Receivables.UserId, role));

    public Contact AddCustomer(string company, string? vatNumber = null)
    {
        var contact = Sales.AddContact(company);
        contact.SetFiscalIdentifiers(vatNumber, null, null, null);
        return contact;
    }

    /// <summary>
    /// Adds an open installment of a customer, due the given number of days before today.
    /// </summary>
    /// <param name="customer">The customer.</param>
    /// <param name="amount">The amount still to collect.</param>
    /// <param name="daysPastDue">The days past due (negative: due in the future).</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The item.</returns>
    public ReceivableOpenItem AddOpenItem(Guid customer, decimal amount, int daysPastDue = 0, string currency = "EUR")
    {
        _sequence++;
        var item = new ReceivableOpenItem(customer, invoiceId: null, _sequence);
        item.AssignTenant(Receivables.Tenant.Id);
        var due = Today.AddDays(-daysPastDue);
        item.Describe(customer, ReceivableOpenItem.DocumentInvoice, "INV-" + _sequence.ToString(System.Globalization.CultureInfo.InvariantCulture), currency, amount, due.AddDays(-30), due);
        Receivables.Items.Items.Add(item);
        return item;
    }

    /// <summary>
    /// Adds an invoice of the receivables harness (the one the synchronizer, the DSO and the reports read).
    /// </summary>
    /// <param name="customer">The customer.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="type">The invoice type.</param>
    /// <param name="status">The status: "posted" issues the invoice, "draft" leaves it a draft and any other value is a transition.</param>
    /// <param name="gross">The gross total.</param>
    /// <param name="tax">The tax total.</param>
    /// <param name="date">The invoice date.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The invoice.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Test builder with optional parameters.")]
    public Invoice AddInvoice(
        Guid customer,
        string number = "INV-2026-0001",
        string type = InvoiceTypes.Standard,
        string status = InvoiceStatuses.Posted,
        decimal gross = 122m,
        decimal tax = 22m,
        DateOnly? date = null,
        DateOnly? dueDate = null,
        string currency = "EUR")
    {
        var invoice = new Invoice(customer, number, type, date ?? Today.AddDays(-40), currency);
        invoice.AssignTenant(Receivables.Tenant.Id);
        invoice.SetTotals(gross - tax, 0m, gross - tax, tax, gross);
        invoice.SetDueDate(dueDate ?? Today.AddDays(-10));
        if (string.Equals(status, InvoiceStatuses.Posted, StringComparison.Ordinal) && !string.Equals(type, InvoiceTypes.Proforma, StringComparison.Ordinal))
        {
            invoice.Issue(SalesFixtures.Now, by: null);
        }
        else if (!string.Equals(status, InvoiceStatuses.Draft, StringComparison.Ordinal))
        {
            invoice.ChangeStatus(status);
        }

        invoice.StampCreated(SalesFixtures.Now, by: null);
        Receivables.Invoices.Items.Add(invoice);
        return invoice;
    }

    /// <summary>
    /// Adds the posted journal entry of a document with one VAT line per rate.
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <param name="lines">The rate, taxable amount and tax of each line; a negative tax is booked as a debit.</param>
    /// <returns>The entry.</returns>
    public JournalEntry AddVatPosting(Invoice invoice, params (decimal Rate, decimal Taxable, decimal Tax)[] lines)
    {
        var entry = new JournalEntry(Guid.NewGuid(), "JE-" + invoice.InvoiceNumber, invoice.Date, invoice.Date, "Posting", JournalTypes.StatutoryLedger, JournalTypes.Standard);
        var source = invoice.IsCreditNote ? JournalTypes.CreditNoteSource : JournalTypes.SalesInvoiceSource;
        entry.LinkSource(source, invoice.Id, invoice.InvoiceNumber, batchId: null, recurringJournalId: null, workflowInstanceId: null);
        entry.Post(SalesFixtures.Now, by: null);
        JournalEntries.Items.Add(entry);
        foreach (var (rate, taxable, tax) in lines)
        {
            var line = new JournalLine(entry.Id, invoice.Date, JournalLines.Items.Count + 1, Guid.NewGuid(), "VAT", 0m, Math.Abs(tax), invoice.Currency, 1m, 0m, Math.Abs(tax));
            line.Vat(vatCodeId: null, taxable, tax, rate, treatment: null);
            JournalLines.Items.Add(line);
        }

        return entry;
    }

    public InvoiceItem AddInvoiceItem(Invoice invoice, decimal lineTotal, decimal taxRate = 22m, string description = "Line")
    {
        var item = new InvoiceItem(invoice.Id, description, 1m, lineTotal, taxRate);
        item.AssignTenant(invoice.TenantId);
        item.SetAmounts(0m, lineTotal);
        InvoiceItems.Items.Add(item);
        return item;
    }

    public ReceivableProvisionRate AddRate(string key, decimal rate)
    {
        var row = new ReceivableProvisionRate(key, rate);
        row.AssignTenant(Receivables.Tenant.Id);
        Rates.Items.Add(row);
        return row;
    }

    public ReceivableProvisionPosting AddPosting(DateOnly asOf, decimal total, decimal previous, string currency = "EUR", DateTime? createdAt = null)
    {
        var posting = new ReceivableProvisionPosting(asOf, currency, total, previous);
        posting.AssignTenant(Receivables.Tenant.Id);
        posting.StampCreated(createdAt ?? SalesFixtures.Now, by: null);
        Postings.Items.Add(posting);
        return posting;
    }

    public CreditLimit AddLimit(Guid customer, decimal granted, CreditReactionPolicy policy = CreditReactionPolicy.BlockOrder, bool active = true, DateOnly? validTo = null)
    {
        var validFrom = Today.AddDays(-100);
        var limit = new CreditLimit(customer, "EUR", granted, validFrom);
        limit.AssignTenant(Receivables.Tenant.Id);
        limit.Apply(new CreditLimitTerms("EUR", granted, 0m, null, null, 0m, null, 0m, policy, validFrom, validTo, active, null));
        Receivables.Limits.Items.Add(limit);
        return limit;
    }

    public CustomerCreditProfile AddHold(Guid customer, string reason = "Manual hold")
    {
        var profile = new CustomerCreditProfile(customer);
        profile.AssignTenant(Receivables.Tenant.Id);
        profile.SetHold(hold: true, reason);
        Receivables.ProfileRepository.Items.Add(profile);
        return profile;
    }

    public CustomerCreditOverride AddOverride(Guid customer, DateTime? expiresAt = null, bool revoked = false)
    {
        var row = new CustomerCreditOverride(customer, CreditScope.Order.ToWire(), "Key account", Guid.NewGuid());
        row.AssignTenant(Receivables.Tenant.Id);
        row.ExpireAt(expiresAt);
        if (revoked)
        {
            row.Revoke(SalesFixtures.Now, by: null, "Revoked");
        }

        Receivables.Overrides.Items.Add(row);
        return row;
    }

    public GetReceivablesDashboardQueryHandler DashboardHandler() => new(Dashboard, Sales.Calendar.Object, Sales.UnitOfWork.Object);

    public GetReceivablesAgingQueryHandler AgingHandler() => new(Aging, Sales.Calendar.Object, Sales.UnitOfWork.Object);

    public GetReceivablesDsoQueryHandler DsoHandler() => new(Dso, Sales.Calendar.Object, Sales.UnitOfWork.Object);

    public GetBadDebtProvisionQueryHandler ProvisionHandler() => new(Provisions, Sales.Calendar.Object, Sales.UnitOfWork.Object);

    public SaveProvisionRatesCommandHandler SaveRatesHandler() => new(Receivables.Guard, Rates, Sales.UnitOfWork.Object);

    public PostBadDebtProvisionCommandHandler PostHandler() => new(Receivables.Guard, Sales.Calendar.Object, Poster, Sales.UnitOfWork.Object);

    public ListProvisionPostingsQueryHandler PostingsHandler() => new(Postings);

    public GetReceivablesAgingReportQueryHandler AgingReportHandler() => new(AgingReport, Sales.Calendar.Object);

    public GetSalesRegisterQueryHandler RegisterHandler() => new(Register);
}
