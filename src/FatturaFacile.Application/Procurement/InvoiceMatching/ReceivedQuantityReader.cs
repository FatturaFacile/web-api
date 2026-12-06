// <copyright file="ReceivedQuantityReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Reads the goods physically received on an order: accepted less returned to the supplier, per order line.
/// </summary>
/// <param name="receipts">The goods receipts.</param>
/// <param name="receiptLines">The goods receipt lines.</param>
public sealed class ReceivedQuantityReader(IRepository<PurchaseReceipt> receipts, IRepository<PurchaseReceiptLine> receiptLines)
{
    /// <summary>
    /// Reads the quantities received on an order.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity received of every order line that has some.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> ReadAsync(Guid orderId, CancellationToken cancellationToken) => ReadCoreAsync(orderId, cancellationToken);

    private async Task<IReadOnlyDictionary<Guid, decimal>> ReadCoreAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var receiptIds = (await receipts.ListAsync(r => r.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToList();
        var rows = await receiptLines.ListAsync(l => receiptIds.Contains(l.PurchaseReceiptId), cancellationToken).ConfigureAwait(false);
        var received = new Dictionary<Guid, decimal>();
        foreach (var row in rows)
        {
            var net = MatchAmounts.Round(row.QuantityAccepted - row.QuantityReturned, 4);
            received[row.PurchaseOrderLineId] = Math.Max(MatchAmounts.Round(received.GetValueOrDefault(row.PurchaseOrderLineId) + net, 4), 0m);
        }

        return received;
    }
}
