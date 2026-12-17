// <copyright file="WarehouseLocations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The storage bins of a warehouse, through the zone, aisle and rack hierarchy.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="racks">The racks.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="zones">The zones.</param>
/// <param name="executor">The query executor.</param>
public sealed class WarehouseLocations(
    IRepository<WarehouseBin> bins,
    IRepository<WarehouseRack> racks,
    IRepository<WarehouseAisle> aisles,
    IRepository<WarehouseZone> zones,
    IQueryExecutor executor)
{
    /// <summary>
    /// Lists the bins of a warehouse by code.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="limit">The most bins to return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bins.</returns>
    public Task<IReadOnlyList<WarehouseLocation>> ListAsync(Guid warehouseId, int limit, CancellationToken cancellationToken) =>
        executor.ToListAsync(Query(warehouseId).Take(limit), cancellationToken);

    /// <summary>
    /// Finds which of some bins belong to a warehouse.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="ids">The bins to check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the bins that belong to the warehouse.</returns>
    public Task<IReadOnlyList<Guid>> BelongingAsync(Guid warehouseId, IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);

        // Filtered on the bin itself: EF cannot filter on a member of the constructed location.
        var belonging =
            from bin in bins.Query()
            join rack in racks.Query() on bin.WarehouseRackId equals rack.Id
            join aisle in aisles.Query() on rack.WarehouseAisleId equals aisle.Id
            join zone in zones.Query() on aisle.WarehouseZoneId equals zone.Id
            where zone.WarehouseId == warehouseId && ids.Contains(bin.Id)
            select bin.Id;
        return executor.ToListAsync(belonging, cancellationToken);
    }

    private IQueryable<WarehouseLocation> Query(Guid warehouseId) =>
        from bin in bins.Query()
        join rack in racks.Query() on bin.WarehouseRackId equals rack.Id
        join aisle in aisles.Query() on rack.WarehouseAisleId equals aisle.Id
        join zone in zones.Query() on aisle.WarehouseZoneId equals zone.Id
        where zone.WarehouseId == warehouseId
        orderby bin.Code // Before the projection: EF cannot order by a member of a constructed record.
        select new WarehouseLocation(bin.Id, bin.Code, zone.Code + "-" + aisle.Code + "-" + rack.Code + "-" + bin.Code, zone.ZoneType);
}
