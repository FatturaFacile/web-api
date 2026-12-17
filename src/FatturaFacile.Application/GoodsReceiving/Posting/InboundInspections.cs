// <copyright file="InboundInspections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>Opens the inbound inspections of a procurement receipt.</summary>
/// <param name="itemIndex">The stock items of order lines.</param>
/// <param name="automatic">The automatic inspections.</param>
public sealed class InboundInspections(OrderLineItemIndex itemIndex, AutomaticInspections automatic)
{
    private const string SourceType = "purchase_receipt";

    /// <summary>Opens the inspections of the accepted quantities of a receipt.</summary>
    /// <param name="order">The purchase order.</param>
    /// <param name="receipt">The procurement receipt.</param>
    /// <param name="received">The order lines with the quantity and lot received.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task OpenAsync(
        PurchaseOrder order,
        PurchaseReceipt receipt,
        IReadOnlyList<(PurchaseOrderLine Line, decimal Quantity, string? LotCode)> received,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(received);
        return OpenCoreAsync(order, receipt, received, cancellationToken);
    }

    private async Task OpenCoreAsync(
        PurchaseOrder order,
        PurchaseReceipt receipt,
        IReadOnlyList<(PurchaseOrderLine Line, decimal Quantity, string? LotCode)> received,
        CancellationToken cancellationToken)
    {
        var items = await itemIndex.ForLinesAsync([.. received.Select(x => x.Line).Distinct()], cancellationToken).ConfigureAwait(false);
        var goods = new List<InspectedGoods>();
        foreach (var (line, quantity, lot) in received)
        {
            if (items.GetValueOrDefault(line.Id)?.ProductId is { } product)
            {
                goods.Add(new InspectedGoods(product, quantity, string.IsNullOrWhiteSpace(lot) ? null : lot));
            }
        }

        _ = await automatic.OpenAsync(
            QualityInspectionVocabulary.InboundGoodsReceipt,
            new InspectionSource(SourceType, receipt.Id, receipt.ReceiptNumber, order.SupplierId),
            goods,
            cancellationToken).ConfigureAwait(false);
    }
}
