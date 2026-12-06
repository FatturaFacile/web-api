// <copyright file="AccrualSourceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Reads the lines that carry competence dates from the sales invoices, the supplier invoices and the posted manual journals
/// (Laravel "AccrualScheduleService", parts 1 to 3): the candidates of the year-end accruals and deferrals schedule.
/// </summary>
/// <param name="invoices">The sales invoice repository.</param>
/// <param name="invoiceItems">The sales invoice line repository.</param>
/// <param name="passiveInvoices">The supplier invoice repository.</param>
/// <param name="passiveLines">The supplier invoice line repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="journalLines">The journal line repository.</param>
/// <param name="accounts">The account repository.</param>
public sealed class AccrualSourceReader(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<PassiveInvoice> passiveInvoices,
    IRepository<PassiveInvoiceLine> passiveLines,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> journalLines,
    IRepository<LedgerAccount> accounts)
{
    private const string Cost = "cost";
    private const string Revenue = "revenue";
    private const string IssuedStatus = "issued";

    private static readonly string[] SalesStatuses = [IssuedStatus, InvoiceStatuses.Posted, InvoiceStatuses.Paid, InvoiceStatuses.Approved];
    private static readonly string[] ExcludedJournalTypes = [JournalTypes.Closing, JournalTypes.Reversing, JournalTypes.Adjusting];
    private static readonly string[] AccrualJournalSources = ["sales_invoice", "credit_note", "vendor_invoice", "vendor_credit_note", JournalTypes.AccrualSource];

    /// <summary>
    /// Reads every candidate line of the tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines of the sales invoices, the supplier invoices and the journals, in that order.</returns>
    public async Task<IReadOnlyList<AccrualSourceLine>> ReadAsync(CancellationToken cancellationToken)
    {
        var result = new List<AccrualSourceLine>();
        result.AddRange(await SalesLinesAsync(cancellationToken).ConfigureAwait(false));
        result.AddRange(await PassiveLinesAsync(cancellationToken).ConfigureAwait(false));
        result.AddRange(await JournalLinesAsync(cancellationToken).ConfigureAwait(false));
        return result;
    }

    private static decimal Net(decimal lineTotal, decimal? rate) =>
        AccrualAmounts.Round2(Math.Abs(lineTotal) * (rate is > 0m ? rate.Value : 1m));

    private static bool IsManualEntry(JournalEntry entry) =>
        !ExcludedJournalTypes.Contains(entry.JournalType)
        && (entry.SourceDocumentType is null || !AccrualJournalSources.Contains(entry.SourceDocumentType));

    private static bool IsIncomeType(string type) =>
        string.Equals(type, LedgerAccountTypes.Revenue, StringComparison.Ordinal)
        || string.Equals(type, LedgerAccountTypes.Expense, StringComparison.Ordinal)
        || string.Equals(type, LedgerAccountTypes.Cogs, StringComparison.Ordinal);

    private async Task<List<AccrualSourceLine>> SalesLinesAsync(CancellationToken cancellationToken)
    {
        var items = await invoiceItems.ListAsync(i => i.CompetenceStartDate != null && i.CompetenceEndDate != null, cancellationToken).ConfigureAwait(false);
        var ids = items.Select(i => i.InvoiceId).Distinct().ToList();
        var documents = (await invoices.ListAsync(i => ids.Contains(i.Id) && i.InvoiceType != InvoiceTypes.Proforma && SalesStatuses.Contains(i.Status), cancellationToken).ConfigureAwait(false))
            .ToDictionary(i => i.Id);
        var lines = new List<AccrualSourceLine>();
        foreach (var item in items)
        {
            if (!documents.TryGetValue(item.InvoiceId, out var invoice))
            {
                continue;
            }

            var isCreditNote = string.Equals(invoice.InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal)
                || string.Equals(invoice.DocumentType, PassiveInvoiceStatuses.CreditNoteDocumentType, StringComparison.Ordinal);
            var net = Net(item.LineTotal, invoice.ExchangeRate);
            if (net > 0m)
            {
                lines.Add(new AccrualSourceLine(
                    AccrualSourceTypes.SalesInvoiceLine,
                    "sales_invoice",
                    invoice.Id,
                    item.Id,
                    invoice.InvoiceNumber,
                    invoice.Date,
                    item.Description,
                    net,
                    item.CompetenceStartDate!.Value,
                    item.CompetenceEndDate!.Value,
                    isCreditNote ? Cost : Revenue,
                    AccountId: null,
                    CostCenterId: null));
            }
        }

        return lines;
    }

    private async Task<List<AccrualSourceLine>> PassiveLinesAsync(CancellationToken cancellationToken)
    {
        var items = await passiveLines.ListAsync(l => l.CompetenceStartDate != null && l.CompetenceEndDate != null, cancellationToken).ConfigureAwait(false);
        var ids = items.Select(l => l.PassiveInvoiceId).Distinct().ToList();
        var documents = (await passiveInvoices.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var lines = new List<AccrualSourceLine>();
        foreach (var item in items)
        {
            if (!documents.TryGetValue(item.PassiveInvoiceId, out var invoice))
            {
                continue;
            }

            var isCreditNote = string.Equals(invoice.DocumentType, PassiveInvoiceStatuses.CreditNoteDocumentType, StringComparison.Ordinal);
            var net = Net(item.LineTotal, invoice.ExchangeRate);
            if (net > 0m)
            {
                lines.Add(new AccrualSourceLine(
                    AccrualSourceTypes.PassiveInvoiceLine,
                    "passive_invoice",
                    invoice.Id,
                    item.Id,
                    invoice.InvoiceNumber,
                    invoice.Date,
                    item.Description,
                    net,
                    item.CompetenceStartDate!.Value,
                    item.CompetenceEndDate!.Value,
                    isCreditNote ? Revenue : Cost,
                    item.CostAccountId ?? invoice.CostAccountId,
                    invoice.CostCenterId));
            }
        }

        return lines;
    }

    private async Task<List<AccrualSourceLine>> JournalLinesAsync(CancellationToken cancellationToken)
    {
        var items = await journalLines.ListAsync(l => l.CompetenceStartDate != null && l.CompetenceEndDate != null, cancellationToken).ConfigureAwait(false);
        var entryIds = items.Select(l => l.JournalEntryId).Distinct().ToList();
        var documents = (await entries.ListAsync(e => entryIds.Contains(e.Id) && e.Status == JournalStatuses.Posted, cancellationToken).ConfigureAwait(false))
            .Where(IsManualEntry)
            .ToDictionary(e => e.Id);
        var types = (await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, a => a.AccountType);
        var lines = new List<AccrualSourceLine>();
        foreach (var line in items)
        {
            if (!documents.TryGetValue(line.JournalEntryId, out var entry) || !types.TryGetValue(line.AccountId, out var type) || !IsIncomeType(type))
            {
                continue;
            }

            var isDebit = line.LedgerDebit() > 0m;
            var amount = AccrualAmounts.Round2(isDebit ? line.LedgerDebit() : line.LedgerCredit());
            if (amount > 0m)
            {
                lines.Add(new AccrualSourceLine(
                    AccrualSourceTypes.JournalLine,
                    "journal_entry",
                    entry.Id,
                    line.Id,
                    entry.EntryNumber,
                    entry.PostingDate,
                    line.Description.Length > 0 ? line.Description : entry.Description,
                    amount,
                    line.CompetenceStartDate!.Value,
                    line.CompetenceEndDate!.Value,
                    string.Equals(type, LedgerAccountTypes.Revenue, StringComparison.Ordinal) ? Revenue : Cost,
                    line.AccountId,
                    line.CostCenterId));
            }
        }

        return lines;
    }
}
