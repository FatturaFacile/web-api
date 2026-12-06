// <copyright file="PayableOpenItemSynchronizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Keeps the supplier open items in line with the received supplier invoices and credit notes (Laravel "OpenItemSyncService"):
/// one item per document, settled by what was paid (payments, cash discounts and credit notes offset). The sync is idempotent
/// and never touches the dispute and approval state of an item, which belongs to the supplier ledger. A scope (one request)
/// synchronizes a supplier once.
/// </summary>
/// <param name="invoices">The received documents.</param>
/// <param name="items">The open items.</param>
/// <param name="payments">The payments of the received documents.</param>
/// <param name="contacts">The suppliers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PayableOpenItemSynchronizer(
    IRepository<PassiveInvoice> invoices,
    IRepository<PayableOpenItem> items,
    IRepository<SupplierPayment> payments,
    IRepository<Contact> contacts,
    IUnitOfWork unitOfWork)
{
    private const int ChunkSize = 200;

    private static readonly string[] KeptStatuses =
    [
        PayableItemStatuses.InProposal,
        PayableItemStatuses.Authorized,
        PayableItemStatuses.Disputed,
        PayableItemStatuses.Blocked,
    ];

    private readonly HashSet<Guid> _syncedSuppliers = [];
    private bool _syncedAll;

    /// <summary>
    /// Synchronizes the unsettled documents of a supplier (or of every supplier) once per scope and saves the items.
    /// </summary>
    /// <param name="supplierId">The supplier, or <see langword="null"/> for every supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the items are saved.</returns>
    public async Task EnsureAsync(Guid? supplierId, CancellationToken cancellationToken)
    {
        if (_syncedAll || (supplierId is { } known && _syncedSuppliers.Contains(known)))
        {
            return;
        }

        var settledLater = (await items.ListAsync(i => i.PassiveInvoiceId != null && i.Status != PayableItemStatuses.Paid, cancellationToken).ConfigureAwait(false))
            .Select(i => i.PassiveInvoiceId!.Value)
            .ToList();
        var candidates = await invoices.ListAsync(
            i => i.PaymentStatus == PassiveInvoiceStatuses.Unpaid || i.PaymentStatus == PassiveInvoiceStatuses.PartiallyPaid || settledLater.Contains(i.Id),
            cancellationToken).ConfigureAwait(false);
        foreach (var chunk in candidates.Where(i => supplierId is null || i.SupplierId == supplierId).OrderBy(i => i.Id).Chunk(ChunkSize))
        {
            _ = await SyncChunkAsync(chunk, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (supplierId is { } supplier)
        {
            _ = _syncedSuppliers.Add(supplier);
        }
        else
        {
            _syncedAll = true;
        }
    }

    /// <summary>
    /// Creates or refreshes the open item of a received document; nothing is saved.
    /// </summary>
    /// <param name="invoice">The received document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked open item.</returns>
    public async Task<PayableOpenItem> SyncInvoiceAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        var synced = await SyncChunkAsync([invoice], cancellationToken).ConfigureAwait(false);
        return synced[0];
    }

    /// <summary>
    /// Refreshes the open item of a document-backed item from its received document; nothing is saved.
    /// </summary>
    /// <param name="item">The tracked open item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The refreshed item (the same instance); a manual item is returned as it is.</returns>
    public Task<PayableOpenItem> RefreshAsync(PayableOpenItem item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return RefreshCoreAsync(item, cancellationToken);
    }

    private static string? Iban(PassiveInvoice invoice, Contact? supplier)
    {
        var lines = string.IsNullOrEmpty(invoice.QrRawPayload)
            ? []
            : invoice.QrRawPayload.Trim().Split(["\r\n", "\r", "\n"], StringSplitOptions.None);
        var fromQr = lines.Length > 3 ? lines[3] : string.Empty;
        var fallback = string.IsNullOrEmpty(supplier?.Iban) ? supplier?.QrIban : supplier.Iban;
        var iban = string.IsNullOrEmpty(fromQr) ? fallback : fromQr;
        return string.IsNullOrEmpty(iban) ? null : iban.Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
    }

    private async Task<List<PayableOpenItem>> SyncChunkAsync(PassiveInvoice[] chunk, CancellationToken cancellationToken)
    {
        var ids = chunk.Select(i => i.Id).ToList();
        var supplierIds = chunk.Select(i => i.SupplierId).Distinct().ToList();
        var existing = await items.ListAsync(i => i.PassiveInvoiceId != null && ids.Contains(i.PassiveInvoiceId.Value), cancellationToken).ConfigureAwait(false);
        var suppliers = (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var discounts = (await payments.ListAsync(p => ids.Contains(p.PassiveInvoiceId) && p.Type == SupplierPayment.CashDiscountType, cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.PassiveInvoiceId)
            .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));
        var synced = new List<PayableOpenItem>(chunk.Length);
        foreach (var invoice in chunk)
        {
            var current = existing.FirstOrDefault(i => i.PassiveInvoiceId == invoice.Id);
            var tracked = current is null ? null : await items.GetByIdAsync(current.Id, cancellationToken).ConfigureAwait(false);
            synced.Add(await ApplyAsync(invoice, tracked, suppliers.GetValueOrDefault(invoice.SupplierId), discounts.GetValueOrDefault(invoice.Id), cancellationToken).ConfigureAwait(false));
        }

        return synced;
    }

    private async Task<PayableOpenItem> ApplyAsync(PassiveInvoice invoice, PayableOpenItem? tracked, Contact? supplier, decimal discountTaken, CancellationToken cancellationToken)
    {
        var original = PayableMoney.Round(Math.Abs(invoice.AmountDue));
        var paid = Math.Min(PayableMoney.Round(Math.Abs(invoice.TotalPaid)), original);
        var open = PayableMoney.Round(original - paid);
        var kept = tracked is not null && KeptStatuses.Contains(tracked.Status, StringComparer.Ordinal) ? tracked.Status : PayableItemStatuses.Open;
        var status = open <= 0m ? PayableItemStatuses.Paid : kept;
        var iban = Iban(invoice, supplier);
        var item = tracked;
        if (item is null)
        {
            item = new PayableOpenItem(invoice.SupplierId, invoice.Id);
            item.AssignTenant(invoice.TenantId);
            item.SetCreditorIban(iban);
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }
        else if (iban is not null && !PayableItemStatuses.IsReserved(item.Status))
        {
            item.SetCreditorIban(iban);
        }

        item.Describe(
            invoice.SupplierId,
            string.IsNullOrEmpty(invoice.QrRawPayload) ? PayableSources.ElectronicXml : PayableSources.SwissQr,
            invoice.IsCreditNote ? PayableKinds.CreditNote : PayableKinds.Invoice,
            invoice.InvoiceNumber,
            invoice.Date,
            invoice.DueDate ?? invoice.Date,
            string.IsNullOrWhiteSpace(invoice.Currency) ? "EUR" : invoice.Currency);
        item.ApplyLedger(original, paid, PayableMoney.Round(discountTaken), open, status);
        return item;
    }

    private async Task<PayableOpenItem> RefreshCoreAsync(PayableOpenItem item, CancellationToken cancellationToken)
    {
        if (item.PassiveInvoiceId is not { } invoiceId)
        {
            return item;
        }

        var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        return invoice is null ? item : await SyncInvoiceAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
