// <copyright file="SalesDemandReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// Reads the demand from the sales orders that are neither draft, cancelled nor rejected. An order line has no warehouse of its own:
/// it takes the warehouse of the order, else of the delivery notes of the order, else the primary (or only) warehouse.
/// </summary>
/// <param name="orders">The sales orders.</param>
/// <param name="items">The order lines.</param>
/// <param name="notes">The delivery notes.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class SalesDemandReader(
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> items,
    IRepository<DeliveryNote> notes,
    IRepository<Warehouse> warehouses)
{
    /// <summary>Reads the demand of a window.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="productId">A product, or every one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines that have a product and a warehouse.</returns>
    public async Task<IReadOnlyList<SalesDemandLine>> ReadAsync(DateOnly from, DateOnly to, Guid? productId, CancellationToken cancellationToken)
    {
        string[] excluded = [SalesOrderStatus.Draft, SalesOrderStatus.Cancelled, SalesOrderStatus.Rejected];
        var found = await orders.ListAsync(
            o => o.Date >= from && o.Date <= to
                && !excluded.Contains(o.Status),
            cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return [];
        }

        var ids = found.Select(o => o.Id).ToArray();
        var lines = await items.ListAsync(
            i => ids.Contains(i.SalesOrderId) && i.ProductId != null && (productId == null || i.ProductId == productId),
            cancellationToken).ConfigureAwait(false);
        var delivered = (await notes.ListAsync(n => n.WarehouseId != null && n.SalesOrderId != null && ids.Contains(n.SalesOrderId.Value), cancellationToken).ConfigureAwait(false))
            .OrderBy(n => n.Date)
            .ThenBy(n => n.Id)
            .GroupBy(n => n.SalesOrderId!.Value)
            .ToDictionary(g => g.Key, g => g.First().WarehouseId!.Value);
        var fallback = await DefaultWarehouseAsync(cancellationToken).ConfigureAwait(false);
        var byOrder = found.ToDictionary(o => o.Id);
        List<SalesDemandLine> demand = [];
        foreach (var line in lines)
        {
            var order = byOrder[line.SalesOrderId];
            var warehouse = order.WarehouseId ?? (delivered.TryGetValue(order.Id, out var shipped) ? shipped : fallback);
            if (warehouse is { } id)
            {
                demand.Add(new SalesDemandLine(line.ProductId!.Value, id, order.Date, line.Quantity));
            }
        }

        return demand;
    }

    private async Task<Guid?> DefaultWarehouseAsync(CancellationToken cancellationToken)
    {
        var active = await warehouses.ListAsync(w => w.IsActive && !w.IsVirtual, cancellationToken).ConfigureAwait(false);
        var primary = active.Where(w => w.IsPrimary).OrderBy(w => w.Id).FirstOrDefault();
        return primary?.Id ?? (active.Count == 1 ? active[0].Id : null);
    }
}
