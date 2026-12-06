// <copyright file="ThreeWayMatchValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Reads the values a three-way match compares: the price tolerance, the value of the goods received and the net of the invoices
/// already cleared against the order.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="settings">The procurement settings.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="receiptLines">The goods receipt lines.</param>
/// <param name="orderLines">The purchase order lines.</param>
/// <param name="logs">The match logs.</param>
public sealed class ThreeWayMatchValues(
    IRepository<Supplier> suppliers,
    ProcurementSettingsService settings,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReceiptLine> receiptLines,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<ThreeWayMatchLog> logs)
{
    /// <summary>
    /// Determines whether a failed match blocks the payment of the invoice (the "block invoice on mismatch" setting).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the invoice is blocked.</returns>
    public async Task<bool> BlocksOnMismatchAsync(CancellationToken cancellationToken) =>
        (await settings.ForTenantAsync(cancellationToken).ConfigureAwait(false)).BlockInvoiceOnMismatch;

    /// <summary>
    /// Reads the price tolerance of a supplier.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The percent and the amount.</returns>
    public Task<(decimal Percent, decimal Amount)> ToleranceAsync(Guid supplierId, CancellationToken cancellationToken) =>
        ToleranceCoreAsync(supplierId, cancellationToken);

    /// <summary>
    /// Reads the value of the goods received on an order and not returned, at the order price.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The value.</returns>
    public Task<decimal> ReceivedValueAsync(Guid orderId, CancellationToken cancellationToken) => ReceivedValueCoreAsync(orderId, cancellationToken);

    /// <summary>
    /// Reads the net of the other invoices of the order already matched or approved.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="invoiceId">The invoice being matched, whose own logs do not count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The net.</returns>
    public Task<decimal> AlreadyInvoicedAsync(Guid orderId, Guid invoiceId, CancellationToken cancellationToken) =>
        AlreadyInvoicedCoreAsync(orderId, invoiceId, cancellationToken);

    private async Task<(decimal Percent, decimal Amount)> ToleranceCoreAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.GetByIdAsync(supplierId, cancellationToken).ConfigureAwait(false);
        var tolerance = await settings.PriceToleranceAsync(supplier, cancellationToken).ConfigureAwait(false);
        return (tolerance.Percent, tolerance.Amount);
    }

    private async Task<decimal> ReceivedValueCoreAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var receiptIds = (await receipts.ListAsync(r => r.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToList();
        var rows = await receiptLines.ListAsync(l => receiptIds.Contains(l.PurchaseReceiptId), cancellationToken).ConfigureAwait(false);
        var lineIds = rows.Select(l => l.PurchaseOrderLineId).Distinct().ToList();
        var prices = (await orderLines.ListAsync(l => lineIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id, l => l.UnitPrice);
        return MatchAmounts.Round(rows.Sum(row => MatchAmounts.Round(MatchAmounts.Round(row.QuantityAccepted - row.QuantityReturned, 4) * prices.GetValueOrDefault(row.PurchaseOrderLineId), 2)), 2);
    }

    private async Task<decimal> AlreadyInvoicedCoreAsync(Guid orderId, Guid invoiceId, CancellationToken cancellationToken)
    {
        var clearing = ThreeWayMatchStatuses.Clearing;
        var rows = await logs.ListAsync(l => l.PurchaseOrderId == orderId && l.PassiveInvoiceId != invoiceId && clearing.Contains(l.MatchStatus), cancellationToken).ConfigureAwait(false);
        var total = rows.GroupBy(l => l.PassiveInvoiceId).Sum(g => g.OrderByDescending(l => l.EvaluatedAt).First().InvoiceTotalAmount);
        return MatchAmounts.Round(total, 2);
    }
}
