// <copyright file="CustomerLedgerSynchronizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Writes the sub-ledger of a customer (table "customer_ledger_entries") from the issued invoices, credit notes and recorded
/// payments. Laravel writes the entries while the documents are posted; the migrated invoicing does not, so the ledger is
/// completed the first time it is read: an entry is created once per document (the entry number carries the id of the
/// source), and the collected amount of the invoice entries follows the invoices. Nothing posts to the general ledger (B3).
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="payments">The payments of the invoices.</param>
/// <param name="ledger">The ledger entries.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CustomerLedgerSynchronizer(
    IRepository<Invoice> invoices,
    IRepository<InvoicePayment> payments,
    IRepository<CustomerLedgerEntry> ledger,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    private const int DefaultDueDays = 30;
    private readonly HashSet<Guid> _synced = [];

    /// <summary>
    /// Completes the ledger of a customer, once per scope, and saves the changes.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the ledger is saved.</returns>
    public Task SyncAsync(Guid customerId, CancellationToken cancellationToken) =>
        SyncAsync(customerId, persist: true, cancellationToken);

    /// <summary>
    /// Completes the ledger of a customer, once per scope, returning the customer's ledger entries.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="persist">Whether to commit staged ledger changes immediately.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger entries of the customer, including staged additions and refreshed cleared amounts.</returns>
    public async Task<IReadOnlyList<CustomerLedgerEntry>> SyncAsync(Guid customerId, bool persist, CancellationToken cancellationToken)
    {
        if (!_synced.Add(customerId))
        {
            return await ledger.ListAsync(e => e.CustomerId == customerId, cancellationToken).ConfigureAwait(false);
        }

        var documents = (await invoices.ListAsync(
                i => i.ContactId == customerId
                    && (i.Status == InvoiceStatuses.Approved || i.Status == InvoiceStatuses.Posted)
                    && i.InvoiceType != InvoiceTypes.Proforma,
                cancellationToken).ConfigureAwait(false))
            .Where(i => !i.IsSelfInvoice)
            .ToList();
        var existing = await ledger.ListAsync(e => e.CustomerId == customerId, cancellationToken).ConfigureAwait(false);
        var numbers = existing.Select(e => e.EntryNumber).ToHashSet(StringComparer.Ordinal);
        var balance = existing.OrderByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id).FirstOrDefault()?.BalanceAfter ?? 0m;
        var ids = documents.ConvertAll(d => d.Id);
        var paid = await payments.ListAsync(p => ids.Contains(p.InvoiceId) && p.Type == InvoicePayment.TypePayment, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;

        List<PendingLedgerEntry> missing =
        [
            .. documents.Where(d => !numbers.Contains(NumberOf(d))).Select(d => new PendingLedgerEntry(d.Date, d.IsCreditNote ? 1 : 0, d, Payment: null)),
            .. paid.Where(p => !numbers.Contains(PaymentNumber(p))).Select(p => new PendingLedgerEntry(p.PaidAt, 2, documents.First(d => d.Id == p.InvoiceId), p)),
        ];
        List<CustomerLedgerEntry> added = [];
        foreach (var pending in missing.OrderBy(m => m.Date).ThenBy(m => m.Order))
        {
            var entry = pending.Payment is null
                ? DocumentEntry(pending.Invoice, pending.Date, ref balance, now)
                : PaymentEntry(pending.Invoice, pending.Payment, ref balance, now);
            await ledger.AddAsync(entry, cancellationToken).ConfigureAwait(false);
            added.Add(entry);
        }

        var refreshed = await RefreshClearedAsync(documents, existing, now, cancellationToken).ConfigureAwait(false);
        if (persist && (added.Count > 0 || refreshed))
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return [.. existing, .. added];
    }

    private static string NumberOf(Invoice invoice) =>
        (invoice.IsCreditNote ? "CLE-CN-" : "CLE-INV-") + invoice.Id.ToString("N", CultureInfo.InvariantCulture);

    private static string PaymentNumber(InvoicePayment payment) => "CLE-PAY-" + payment.Id.ToString("N", CultureInfo.InvariantCulture);

    private static CustomerLedgerEntry DocumentEntry(Invoice invoice, DateOnly date, ref decimal balance, DateTime now)
    {
        var gross = invoice.AmountDue;
        balance = Math.Round(balance + (invoice.IsCreditNote ? -gross : gross), 2, MidpointRounding.AwayFromZero);
        var entry = new CustomerLedgerEntry(invoice.ContactId, NumberOf(invoice), date, invoice.IsCreditNote ? CustomerLedgerEntry.TypeCreditNote : CustomerLedgerEntry.TypeInvoice);
        entry.AssignTenant(invoice.TenantId);
        entry.LinkJournalEntry(invoice.JournalEntryId);
        entry.Fill(new CustomerLedgerEntryDetails(
            invoice.Id,
            invoice.IsCreditNote ? invoice.DueDate ?? date : invoice.DueDate ?? date.AddDays(DefaultDueDays),
            invoice.InvoiceNumber,
            invoice.IsCreditNote ? 0m : gross,
            invoice.IsCreditNote ? gross : 0m,
            balance,
            invoice.Currency,
            invoice.ExchangeRate,
            (invoice.IsCreditNote ? "Credit note issued: " : "Customer invoice posted: ") + invoice.InvoiceNumber));
        if (!invoice.IsCreditNote)
        {
            entry.Clear(Math.Min(gross, invoice.TotalPaid), now);
        }
        else
        {
            entry.Clear(gross, now);
        }

        return entry;
    }

    private static CustomerLedgerEntry PaymentEntry(Invoice invoice, InvoicePayment received, ref decimal balance, DateTime now)
    {
        balance = Math.Round(balance - received.Amount, 2, MidpointRounding.AwayFromZero);
        var entry = new CustomerLedgerEntry(invoice.ContactId, PaymentNumber(received), received.PaidAt, CustomerLedgerEntry.TypePayment);
        entry.AssignTenant(invoice.TenantId);
        entry.LinkJournalEntry(received.JournalEntryId);
        entry.Fill(new CustomerLedgerEntryDetails(
            invoice.Id,
            DueDate: null,
            received.Reference ?? invoice.InvoiceNumber,
            Debit: 0m,
            received.Amount,
            balance,
            invoice.Currency,
            invoice.ExchangeRate,
            "Customer payment received: " + (received.Reference ?? invoice.InvoiceNumber)));
        entry.Clear(received.Amount, now);
        return entry;
    }

    private async Task<bool> RefreshClearedAsync(List<Invoice> documents, IReadOnlyList<CustomerLedgerEntry> existing, DateTime now, CancellationToken cancellationToken)
    {
        var changed = false;
        foreach (var entry in existing.Where(e => string.Equals(e.EntryType, CustomerLedgerEntry.TypeInvoice, StringComparison.Ordinal) && e.InvoiceId is not null))
        {
            var invoice = documents.FirstOrDefault(d => d.Id == entry.InvoiceId);
            var collected = invoice is null ? entry.ClearedAmount : Math.Min(entry.DebitAmount, invoice.TotalPaid);
            if (collected == entry.ClearedAmount)
            {
                continue;
            }

            var tracked = await ledger.GetByIdAsync(entry.Id, cancellationToken).ConfigureAwait(false);
            tracked?.Clear(collected, now);
            if (!ReferenceEquals(tracked, entry))
            {
                entry.Clear(collected, now);
            }

            changed = true;
        }

        return changed;
    }
}
