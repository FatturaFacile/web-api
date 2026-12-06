// <copyright file="ReceivableItemSynchronizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Keeps the open items of the receivables aligned with the invoices (Laravel "ReceivableItemService::syncInvoice"): every
/// issued invoice or debit note is split into one open item per installment, and the payments recorded on the invoice are
/// mirrored as allocations. A scope (one request) synchronizes a customer once.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="items">The open items.</param>
/// <param name="installments">The payment schedule of the invoices.</param>
/// <param name="reconciler">The reconciler that mirrors the payments.</param>
public sealed class ReceivableItemSynchronizer(
    IRepository<Invoice> invoices,
    IRepository<ReceivableOpenItem> items,
    InvoiceInstallmentScheduler installments,
    ReceivableReconciler reconciler)
{
    /// <summary>The fiscal document type of a debit note.</summary>
    public const string DebitNoteDocumentType = "TD05";

    private static readonly string[] IssuedStatuses = [InvoiceStatuses.Approved, InvoiceStatuses.Posted];

    private readonly HashSet<Guid> _syncedCustomers = [];
    private bool _syncedAll;

    /// <summary>
    /// Determines whether an invoice generates receivables: it is issued, and is neither a proforma, a credit note nor a
    /// self-invoice.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns><see langword="true"/> when its installments are receivables.</returns>
    public static bool IsReceivable(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return IsIssued(invoice)
            && !invoice.IsProforma
            && !invoice.IsCreditNote
            && !invoice.IsSelfInvoice;
    }

    /// <summary>
    /// Determines whether an invoice is issued: approved or posted.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns><see langword="true"/> when the invoice counts as sales.</returns>
    public static bool IsIssued(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return IssuedStatuses.Contains(invoice.Status, StringComparer.Ordinal);
    }

    /// <summary>
    /// Synchronizes the invoices of a customer, or of the whole tenant, once per scope.
    /// </summary>
    /// <param name="customerId">The customer, or <see langword="null"/> for every customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the open items are up to date.</returns>
    public async Task SyncAsync(Guid? customerId, CancellationToken cancellationToken)
    {
        if (_syncedAll || (customerId is { } known && _syncedCustomers.Contains(known)))
        {
            return;
        }

        var candidates = await invoices.ListAsync(
            i => (i.Status == InvoiceStatuses.Approved || i.Status == InvoiceStatuses.Posted)
                && (customerId == null || i.ContactId == customerId),
            cancellationToken).ConfigureAwait(false);
        foreach (var invoice in candidates.Where(IsReceivable))
        {
            await SyncInvoiceAsync(invoice, cancellationToken).ConfigureAwait(false);
        }

        if (customerId is { } customer)
        {
            _ = _syncedCustomers.Add(customer);
        }
        else
        {
            _syncedAll = true;
        }
    }

    /// <summary>
    /// Creates or refreshes the open items of an invoice, one per installment, and drops the ones the schedule no longer has.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the invoice is synchronized.</returns>
    public Task SyncInvoiceAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return SyncInvoiceCoreAsync(invoice, cancellationToken);
    }

    private async Task SyncInvoiceCoreAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var schedule = await installments.ScheduleOfAsync(invoice, cancellationToken).ConfigureAwait(false);
        var existing = await items.ListAsync(i => i.InvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        var type = string.Equals(invoice.DocumentType, DebitNoteDocumentType, StringComparison.Ordinal)
            ? ReceivableOpenItem.DocumentDebitNote
            : ReceivableOpenItem.DocumentInvoice;
        var valueDate = invoice.UpdatedAt is { } updated ? DateOnly.FromDateTime(updated) : (DateOnly?)null;
        foreach (var row in schedule.Installments)
        {
            var item = await ResolveAsync(existing, invoice, row.Sequence, cancellationToken).ConfigureAwait(false);
            item.Describe(invoice.ContactId, type, invoice.InvoiceNumber, invoice.Currency, row.Amount, invoice.Date, row.DueDate ?? invoice.Date);
            await reconciler.MirrorPaidTotalAsync(item, row.Paid, valueDate, cancellationToken).ConfigureAwait(false);
        }

        var kept = schedule.Installments.Select(r => r.Sequence).ToHashSet();
        foreach (var stale in existing.Where(e => !kept.Contains(e.Sequence)))
        {
            var tracked = await items.GetByIdAsync(stale.Id, cancellationToken).ConfigureAwait(false);
            if (tracked is not null)
            {
                items.Remove(tracked);
            }
        }
    }

    private async Task<ReceivableOpenItem> ResolveAsync(IReadOnlyList<ReceivableOpenItem> existing, Invoice invoice, int sequence, CancellationToken cancellationToken)
    {
        var found = existing.FirstOrDefault(e => e.Sequence == sequence);
        if (found is not null)
        {
            return await items.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false) ?? found;
        }

        var created = new ReceivableOpenItem(invoice.ContactId, invoice.Id, sequence);
        created.AssignTenant(invoice.TenantId);
        await items.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }
}
