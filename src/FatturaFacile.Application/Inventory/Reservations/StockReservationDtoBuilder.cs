// <copyright file="StockReservationDtoBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// Builds the DTOs of stock reservations with their item, warehouse and the stock records that hold the quantity.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="lines">The reservation lines.</param>
/// <param name="quants">The stock records.</param>
public sealed class StockReservationDtoBuilder(
    IRepository<StockItem> items,
    IRepository<Warehouse> warehouses,
    IRepository<StockReservationLine> lines,
    IRepository<StockQuant> quants)
{
    /// <summary>
    /// Builds the DTOs of reservations, in the order given.
    /// </summary>
    /// <param name="reservations">The reservations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<StockReservationDto>> BuildAsync(IReadOnlyList<StockReservation> reservations, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(reservations);
        return BuildCoreAsync(reservations, cancellationToken);
    }

    private static StockReservationDto Map(StockReservation reservation, ReservationItemDto? item, ReservationWarehouseDto? warehouse, IReadOnlyList<ReservationAllocationDto> allocations) =>
        new(
            reservation.Id,
            reservation.StockItemId,
            reservation.WarehouseId,
            reservation.ReservedForType,
            reservation.ReservedForId,
            reservation.Quantity,
            reservation.Status,
            reservation.ExpiresAt,
            reservation.ReservedByUserId,
            reservation.LotId,
            item,
            warehouse,
            allocations,
            reservation.CreatedAt);

    private async Task<IReadOnlyList<StockReservationDto>> BuildCoreAsync(IReadOnlyList<StockReservation> reservations, CancellationToken cancellationToken)
    {
        if (reservations.Count == 0)
        {
            return [];
        }

        var reservationIds = reservations.Select(r => r.Id).ToArray();
        var itemIds = reservations.Select(r => r.StockItemId).Distinct().ToArray();
        var warehouseIds = reservations.Select(r => r.WarehouseId).Distinct().ToArray();
        var itemById = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var warehouseById = (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id);
        var held = await lines.ListAsync(l => reservationIds.Contains(l.StockReservationId), cancellationToken).ConfigureAwait(false);
        var quantIds = held.Select(l => l.StockQuantId).Distinct().ToArray();
        var quantById = (await quants.ListAsync(q => quantIds.Contains(q.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(q => q.Id);
        var linesByReservation = held.ToLookup(l => l.StockReservationId);

        var result = new List<StockReservationDto>(reservations.Count);
        foreach (var reservation in reservations)
        {
            var allocations = new List<ReservationAllocationDto>();
            foreach (var line in linesByReservation[reservation.Id].OrderBy(l => l.Id))
            {
                if (quantById.TryGetValue(line.StockQuantId, out var quant))
                {
                    allocations.Add(new ReservationAllocationDto(quant.Id, quant.WarehouseBinId, quant.LotId, line.Quantity));
                }
            }

            ReservationItemDto? item = null;
            if (itemById.TryGetValue(reservation.StockItemId, out var stockItem))
            {
                item = new ReservationItemDto(stockItem.Id, stockItem.Sku, stockItem.Name, stockItem.Uom, stockItem.TrackingType);
            }

            ReservationWarehouseDto? warehouse = null;
            if (warehouseById.TryGetValue(reservation.WarehouseId, out var found))
            {
                warehouse = new ReservationWarehouseDto(found.Id, found.Code, found.Name, found.WarehouseType);
            }

            result.Add(Map(reservation, item, warehouse, allocations));
        }

        return result;
    }
}
