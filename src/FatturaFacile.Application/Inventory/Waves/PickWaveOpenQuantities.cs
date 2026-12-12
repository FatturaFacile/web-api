// <copyright file="PickWaveOpenQuantities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Works out what a sales order still needs picked: the open quantity of its stocked lines minus what its pick lists (not cancelled)
/// already take.
/// </summary>
/// <param name="orderItems">The sales order lines.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="lists">The pick lists.</param>
/// <param name="lines">The pick lines.</param>
public sealed class PickWaveOpenQuantities(
    IRepository<SalesOrderItem> orderItems,
    IRepository<StockItem> stockItems,
    IRepository<StockPickList> lists,
    IRepository<StockPickLine> lines)
{
    /// <summary>
    /// Gets the pick requests of an order.
    /// </summary>
    /// <param name="orderId">The sales order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item and quantity to pick, by item.</returns>
    public async Task<IReadOnlyList<(Guid StockItemId, decimal Quantity, Guid? LotId)>> RequestsAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var items = await orderItems.ListAsync(i => i.SalesOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var productIds = items.Where(i => i.ProductId != null).Select(i => i.ProductId!.Value).Distinct().ToArray();
        var stock = (await stockItems.ListAsync(s => s.ProductId != null && productIds.Contains(s.ProductId.Value), cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.ProductId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderBy(s => s.Id).First().Id);
        var open = items
            .Where(i => i.ProductId is { } p && stock.ContainsKey(p))
            .GroupBy(i => stock[i.ProductId!.Value])
            .ToDictionary(g => g.Key, g => g.Sum(i => i.OpenQuantity));

        var earlier = await lists.ListAsync(
            l => l.OriginDocumentType == SalesOrderStockReserver.ReservedForType && l.OriginDocumentId == orderId && l.Status != StockPickList.Cancelled,
            cancellationToken).ConfigureAwait(false);
        var earlierIds = earlier.Select(l => l.Id).ToArray();
        var picked = earlierIds.Length == 0
            ? []
            : (await lines.ListAsync(l => earlierIds.Contains(l.StockPickListId) && l.Status != StockPickLine.Cancelled, cancellationToken).ConfigureAwait(false))
                .GroupBy(l => l.StockItemId)
                .ToDictionary(g => g.Key, g => g.Sum(l => l.QuantityToPick));
        return
        [
            .. open
                .Select(pair => (StockItemId: pair.Key, Quantity: InventoryMath.Quantity(pair.Value - picked.GetValueOrDefault(pair.Key)), LotId: (Guid?)null))
                .Where(r => r.Quantity > 0m)
                .OrderBy(r => r.StockItemId),
        ];
    }
}
