// <copyright file="WmsBinDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.Common;

/// <summary>
/// Finds bins together with the zone and the warehouse they lie in, walking bin, rack, aisle and zone.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="racks">The racks.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="zones">The zones.</param>
/// <param name="executor">The query executor.</param>
public sealed class WmsBinDirectory(
    IRepository<WarehouseBin> bins,
    IRepository<WarehouseRack> racks,
    IRepository<WarehouseAisle> aisles,
    IRepository<WarehouseZone> zones,
    IQueryExecutor executor)
{
    /// <summary>Gets the identifiers of the bins of a warehouse, as a query a subquery can use.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <returns>The query.</returns>
    public IQueryable<Guid> BinIdsOf(Guid warehouseId) =>
        from bin in bins.Query()
        join rack in racks.Query() on bin.WarehouseRackId equals rack.Id
        join aisle in aisles.Query() on rack.WarehouseAisleId equals aisle.Id
        join zone in zones.Query() on aisle.WarehouseZoneId equals zone.Id
        where zone.WarehouseId == warehouseId
        select bin.Id;

    /// <summary>Reads the bins of a warehouse.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bins.</returns>
    public Task<IReadOnlyList<WmsBinPlacement>> OfWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken) =>
        PlacementsAsync(warehouseId, binId: null, cancellationToken);

    /// <summary>Reads one bin.</summary>
    /// <param name="binId">The bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin, or null when it does not exist in the company.</returns>
    public async Task<WmsBinPlacement?> FindAsync(Guid binId, CancellationToken cancellationToken)
    {
        var rows = await PlacementsAsync(warehouseId: null, binId, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0 ? null : rows[0];
    }

    private Task<IReadOnlyList<WmsBinPlacement>> PlacementsAsync(Guid? warehouseId, Guid? binId, CancellationToken cancellationToken)
    {
        var query =
            from bin in bins.Query()
            join rack in racks.Query() on bin.WarehouseRackId equals rack.Id
            join aisle in aisles.Query() on rack.WarehouseAisleId equals aisle.Id
            join zone in zones.Query() on aisle.WarehouseZoneId equals zone.Id
            where (warehouseId == null || zone.WarehouseId == warehouseId) && (binId == null || bin.Id == binId)
            select new WmsBinPlacement(bin.Id, bin.Code, bin.Barcode, bin.BinType, bin.IsLocked, bin.PickSequence, zone.Id, zone.WarehouseId);
        return executor.ToListAsync(query, cancellationToken);
    }
}
