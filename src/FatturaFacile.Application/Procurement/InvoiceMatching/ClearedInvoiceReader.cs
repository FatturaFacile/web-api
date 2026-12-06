// <copyright file="ClearedInvoiceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Reads what the other cleared invoices of an order billed: the quantity per order line, and the value of the invoices that
/// were matched as a whole (without lines).
/// </summary>
/// <param name="runs">The matching runs.</param>
/// <param name="matchLines">The lines of the matching runs.</param>
public sealed class ClearedInvoiceReader(IRepository<InvoiceMatchingRun> runs, IRepository<InvoiceMatchLine> matchLines)
{
    /// <summary>
    /// Reads the billing of the other cleared invoices of an order.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="invoiceId">The invoice being matched, whose own run does not count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity billed per order line and the value billed as a whole.</returns>
    public Task<(IReadOnlyDictionary<Guid, decimal> Quantities, decimal HeaderValue)> ReadAsync(Guid orderId, Guid invoiceId, CancellationToken cancellationToken) =>
        ReadCoreAsync(orderId, invoiceId, cancellationToken);

    private async Task<(IReadOnlyDictionary<Guid, decimal> Quantities, decimal HeaderValue)> ReadCoreAsync(Guid orderId, Guid invoiceId, CancellationToken cancellationToken)
    {
        var clearing = InvoiceMatchStatuses.Clearing;
        var otherRuns = await runs.ListAsync(r => r.PurchaseOrderId == orderId && r.PassiveInvoiceId != invoiceId && r.IsCurrent && clearing.Contains(r.Status), cancellationToken).ConfigureAwait(false);
        var runIds = otherRuns.Select(r => r.Id).ToList();
        var billed = await matchLines.ListAsync(l => runIds.Contains(l.RunId), cancellationToken).ConfigureAwait(false);
        var quantities = billed
            .Where(l => l.PurchaseOrderLineId is not null)
            .GroupBy(l => l.PurchaseOrderLineId!.Value)
            .ToDictionary(g => g.Key, g => MatchAmounts.Round(g.Sum(l => l.InvoicedQuantity), 4));
        var header = billed
            .Where(l => l.PurchaseOrderLineId is null && l.PassiveInvoiceLineId is null)
            .Sum(l => MatchAmounts.Round(l.InvoicedQuantity * l.InvoicedUnitPrice, 2));
        return (quantities, MatchAmounts.Round(header, 2));
    }
}
