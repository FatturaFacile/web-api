// <copyright file="PlmSupplyReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.WhereUsed;

/// <summary>Reads what is on order and in stock for manufacturing items.</summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="lines">The purchase order lines.</param>
/// <param name="quants">The stock.</param>
/// <param name="lots">The lots.</param>
public sealed class PlmSupplyReader(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderItem> lines,
    IRepository<StockQuant> quants,
    IRepository<StockLot> lots)
{
    private const int MaxOrders = 100;

    private static readonly string[] OpenStatuses =
    [
        PurchaseOrderStatus.Draft, PurchaseOrderStatus.PendingApproval, PurchaseOrderStatus.Approved,
        PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.PartiallyReceived,
    ];

    /// <summary>Lists the open purchase order lines of the products of the items.</summary>
    /// <param name="items">The items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines, the latest orders first.</returns>
    public Task<IReadOnlyList<OpenPurchaseOrderDto>> ListOpenPurchaseOrdersAsync(IReadOnlyCollection<ManufacturingItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return ListOpenPurchaseOrdersCoreAsync(items, cancellationToken);
    }

    /// <summary>Lists the stock of the inventory items of the items, with the lots.</summary>
    /// <param name="items">The items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock.</returns>
    public Task<IReadOnlyList<WarehouseStockDto>> ListStockAsync(IReadOnlyCollection<ManufacturingItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return ListStockCoreAsync(items, cancellationToken);
    }

    private async Task<IReadOnlyList<OpenPurchaseOrderDto>> ListOpenPurchaseOrdersCoreAsync(IReadOnlyCollection<ManufacturingItem> items, CancellationToken cancellationToken)
    {
        var byProduct = items.Where(i => i.ProductId is not null).GroupBy(i => i.ProductId!.Value).ToDictionary(g => g.Key, g => g.First());
        if (byProduct.Count == 0)
        {
            return [];
        }

        var productIds = byProduct.Keys.ToList();
        var open = (await lines.ListAsync(l => l.ProductId != null && productIds.Contains(l.ProductId.Value), cancellationToken).ConfigureAwait(false))
            .Where(l => l.OpenQuantity > 0m)
            .ToList();
        var orderIds = open.Select(l => l.PurchaseOrderId).Distinct().ToList();
        var byId = (await orders.ListAsync(o => orderIds.Contains(o.Id) && OpenStatuses.Contains(o.Status), cancellationToken).ConfigureAwait(false))
            .ToDictionary(o => o.Id);
        return
        [
            .. open.Where(l => byId.ContainsKey(l.PurchaseOrderId))
                .Select(l => (Line: l, Order: byId[l.PurchaseOrderId], Item: byProduct[l.ProductId!.Value]))
                .OrderByDescending(x => x.Order.Date).ThenBy(x => x.Order.OrderNumber, StringComparer.Ordinal)
                .Take(MaxOrders)
                .Select(x => new OpenPurchaseOrderDto
                {
                    PurchaseOrderId = x.Order.Id,
                    OrderNumber = x.Order.OrderNumber,
                    Status = x.Order.Status,
                    ItemCode = x.Item.ItemCode,
                    ItemName = x.Item.Name,
                    OpenQuantity = x.Line.OpenQuantity,
                    DeliveryDueDate = x.Order.DeliveryDueDate ?? x.Order.Date,
                }),
        ];
    }

    private async Task<IReadOnlyList<WarehouseStockDto>> ListStockCoreAsync(IReadOnlyCollection<ManufacturingItem> items, CancellationToken cancellationToken)
    {
        var byStock = items.Where(i => i.StockItemId is not null).GroupBy(i => i.StockItemId!.Value).ToDictionary(g => g.Key, g => g.First());
        if (byStock.Count == 0)
        {
            return [];
        }

        var stockIds = byStock.Keys.ToList();
        var stock = await quants.ListAsync(q => stockIds.Contains(q.StockItemId), cancellationToken).ConfigureAwait(false);
        var lotIds = stock.Where(q => q.LotId is not null).Select(q => q.LotId!.Value).Distinct().ToList();
        var byLot = (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        return
        [
            .. stock.Select(q =>
            {
                var item = byStock[q.StockItemId];
                var lot = q.LotId is { } lotId ? byLot.GetValueOrDefault(lotId) : null;
                return new WarehouseStockDto
                {
                    StockQuantId = q.Id,
                    MfgItemId = item.Id,
                    ItemCode = item.ItemCode,
                    ItemName = item.Name,
                    LotId = lot?.Id,
                    LotCode = lot?.LotNumber,
                    IsQuarantined = lot?.IsQuarantined ?? false,
                    QuantityOnHand = q.QuantityOnHand,
                    QuantityReserved = q.QuantityReserved,
                    QuantityAvailable = q.QuantityOnHand - q.QuantityReserved,
                };
            }).OrderBy(s => s.ItemCode, StringComparer.Ordinal).ThenBy(s => s.LotCode, StringComparer.Ordinal),
        ];
    }
}
