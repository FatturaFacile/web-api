// <copyright file="SupplierLeadTimeReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Reads the days between a purchase order and the receipt of its products, from the purchase and procurement receipts.</summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="orderItems">The order lines.</param>
/// <param name="goodsReceipts">The goods receipts.</param>
/// <param name="goodsReceiptItems">The goods receipt lines.</param>
/// <param name="receipts">The procurement receipts.</param>
/// <param name="receiptLines">The procurement receipt lines.</param>
public sealed class SupplierLeadTimeReader(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderItem> orderItems,
    IRepository<GoodsReceipt> goodsReceipts,
    IRepository<GoodsReceiptItem> goodsReceiptItems,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReceiptLine> receiptLines)
{
    /// <summary>Reads the lead times of the receipts since a day.</summary>
    /// <param name="since">The first receipt day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lead times in days by product.</returns>
    public async Task<ILookup<Guid, int>> ReadAsync(DateOnly since, CancellationToken cancellationToken)
    {
        var goods = await goodsReceipts.ListAsync(r => r.Date >= since && r.PurchaseOrderId != null, cancellationToken).ConfigureAwait(false);
        var procured = await receipts.ListAsync(r => r.ReceivedDate >= since, cancellationToken).ConfigureAwait(false);
        var orderIds = goods.Select(r => r.PurchaseOrderId!.Value).Concat(procured.Select(r => r.PurchaseOrderId)).Distinct().ToArray();
        var ordered = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.Date);
        List<(Guid Product, int Days)> days = [];

        var goodsById = goods.ToDictionary(r => r.Id);
        var goodsIds = goodsById.Keys.ToArray();
        foreach (var item in await goodsReceiptItems.ListAsync(i => goodsIds.Contains(i.GoodsReceiptId) && i.ProductId != null, cancellationToken).ConfigureAwait(false))
        {
            var receipt = goodsById[item.GoodsReceiptId];
            if (ordered.TryGetValue(receipt.PurchaseOrderId!.Value, out var date))
            {
                days.Add((item.ProductId!.Value, Math.Max(0, receipt.Date.DayNumber - date.DayNumber)));
            }
        }

        var procuredById = procured.ToDictionary(r => r.Id);
        var procuredIds = procuredById.Keys.ToArray();
        var lines = await receiptLines.ListAsync(l => procuredIds.Contains(l.PurchaseReceiptId), cancellationToken).ConfigureAwait(false);
        var lineIds = lines.Select(l => l.PurchaseOrderLineId).Distinct().ToArray();
        var products = (await orderItems.ListAsync(i => lineIds.Contains(i.Id) && i.ProductId != null, cancellationToken).ConfigureAwait(false))
            .ToDictionary(i => i.Id, i => i.ProductId!.Value);
        foreach (var line in lines)
        {
            var receipt = procuredById[line.PurchaseReceiptId];
            if (products.TryGetValue(line.PurchaseOrderLineId, out var product) && ordered.TryGetValue(receipt.PurchaseOrderId, out var date))
            {
                days.Add((product, Math.Max(0, receipt.ReceivedDate.DayNumber - date.DayNumber)));
            }
        }

        return days.ToLookup(d => d.Product, d => d.Days);
    }
}
