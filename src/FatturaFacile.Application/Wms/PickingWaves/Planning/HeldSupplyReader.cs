// <copyright file="HeldSupplyReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>Reads the bins, lots and quantities the active reservations of a sales order hold.</summary>
/// <param name="reservations">The reservations.</param>
/// <param name="reservationLines">The reservation lines.</param>
/// <param name="quants">The stock records.</param>
/// <param name="stockItems">The stock items.</param>
public sealed class HeldSupplyReader(
    IRepository<StockReservation> reservations,
    IRepository<StockReservationLine> reservationLines,
    IRepository<StockQuant> quants,
    IRepository<StockItem> stockItems)
{
    /// <summary>Reads the held stock of an order, attributed to its open lines.</summary>
    /// <param name="salesOrderId">The order.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="lines">The lines of the order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The held quantities.</returns>
    public Task<IReadOnlyList<PickSupplyRow>> ReadAsync(Guid salesOrderId, Guid warehouseId, IReadOnlyList<SalesOrderItem> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return ReadCoreAsync(salesOrderId, warehouseId, lines, cancellationToken);
    }

    private static void Attribute(List<PickSupplyRow> rows, Dictionary<Guid, decimal> room, IEnumerable<SalesOrderItem> lines, decimal quantity, Func<Guid, decimal, PickSupplyRow> create)
    {
        var left = quantity;
        foreach (var line in lines.OrderBy(l => l.Position).ThenBy(l => l.Id))
        {
            var take = Math.Min(left, room[line.Id]);
            if (take > 0m)
            {
                rows.Add(create(line.Id, take));
                room[line.Id] -= take;
                left -= take;
            }
        }
    }

    private async Task<IReadOnlyList<PickSupplyRow>> ReadCoreAsync(Guid salesOrderId, Guid warehouseId, IReadOnlyList<SalesOrderItem> lines, CancellationToken cancellationToken)
    {
        var held = await reservations.ListAsync(
            r => r.ReservedForType == SalesOrderStockReserver.ReservedForType && r.ReservedForId == salesOrderId && r.WarehouseId == warehouseId && r.Status == StockReservation.Active,
            cancellationToken).ConfigureAwait(false);
        if (held.Count == 0)
        {
            return [];
        }

        var reservationIds = held.Select(r => r.Id).ToList();
        var shares = await reservationLines.ListAsync(l => reservationIds.Contains(l.StockReservationId), cancellationToken).ConfigureAwait(false);
        var quantIds = shares.Select(l => l.StockQuantId).Distinct().ToList();
        var stock = (await quants.ListAsync(q => quantIds.Contains(q.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(q => q.Id);
        var itemIds = held.Select(r => r.StockItemId).Distinct().ToList();
        var products = (await stockItems.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false))
            .Where(i => i.ProductId is not null)
            .ToDictionary(i => i.Id, i => i.ProductId!.Value);
        var itemByReservation = held.ToDictionary(r => r.Id, r => r.StockItemId);
        var room = lines.ToDictionary(l => l.Id, l => l.QuantityReserved);
        var rows = new List<PickSupplyRow>();
        foreach (var share in shares.OrderBy(s => s.Id))
        {
            var itemId = itemByReservation[share.StockReservationId];
            if (stock.TryGetValue(share.StockQuantId, out var quant) && products.TryGetValue(itemId, out var productId))
            {
                Attribute(rows, room, lines.Where(l => l.ProductId == productId), share.Quantity, (lineId, quantity) => new PickSupplyRow(lineId, productId, itemId, quant.WarehouseBinId, quant.LotId, quantity));
            }
        }

        return rows;
    }
}
