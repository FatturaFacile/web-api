// <copyright file="AsnReceiptFollower.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Follows the goods receipts: a receipt that quotes the delivery note (or the number) of an announced shipment moves that
/// notice forward. Receipts without a matching reference are left alone: nothing is guessed. The changes are saved with the
/// receipt.
/// </summary>
/// <param name="store">The notices.</param>
/// <param name="desk">Applies the quantities.</param>
public sealed class AsnReceiptFollower(AsnStore store, AsnReceivingDesk desk)
{
    /// <summary>Books a receipt on the notices it quotes.</summary>
    /// <param name="receipt">The goods receipt.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task FollowAsync(PurchaseReceipt receipt, IReadOnlyList<PurchaseReceiptLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(lines);
        return FollowCoreAsync(receipt, lines, cancellationToken);
    }

    private async Task FollowCoreAsync(PurchaseReceipt receipt, IReadOnlyList<PurchaseReceiptLine> lines, CancellationToken cancellationToken)
    {
        var reference = receipt.SupplierDeliveryNoteRef?.Trim();
        if (string.IsNullOrEmpty(reference))
        {
            return;
        }

        var orderId = receipt.PurchaseOrderId;
        var statuses = SupplierAsnStatuses.InTransit.ToList();
        var candidates = await store.Asns.ListAsync(a => a.PurchaseOrderId == orderId && statuses.Contains(a.Status), cancellationToken).ConfigureAwait(false);
        foreach (var asn in candidates.Where(a => string.Equals(a.SupplierDdtNumber, reference, StringComparison.OrdinalIgnoreCase) || string.Equals(a.AsnNumber, reference, StringComparison.OrdinalIgnoreCase)))
        {
            _ = await desk.ApplyAsync(asn.Id, lines, receipt.Id, cancellationToken).ConfigureAwait(false);
        }
    }
}
