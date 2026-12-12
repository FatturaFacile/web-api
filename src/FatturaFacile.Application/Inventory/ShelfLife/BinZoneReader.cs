// <copyright file="BinZoneReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Reads every bin with its rack, aisle, zone and warehouse as one query.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="racks">The racks.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="zones">The zones.</param>
public sealed class BinZoneReader(IRepository<WarehouseBin> bins, IRepository<WarehouseRack> racks, IRepository<WarehouseAisle> aisles, IRepository<WarehouseZone> zones)
{
    /// <summary>
    /// Builds the query over the bins.
    /// </summary>
    /// <returns>The query.</returns>
    public IQueryable<BinZoneRow> Rows() =>
        from b in bins.Query()
        join r in racks.Query() on b.WarehouseRackId equals r.Id
        join a in aisles.Query() on r.WarehouseAisleId equals a.Id
        join z in zones.Query() on a.WarehouseZoneId equals z.Id
        select new BinZoneRow { BinId = b.Id, BinCode = b.Code, BinCreatedAt = b.CreatedAt, ZoneType = z.ZoneType, WarehouseId = z.WarehouseId };
}
