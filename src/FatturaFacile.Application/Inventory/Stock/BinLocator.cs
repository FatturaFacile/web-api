// <copyright file="BinLocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// Resolves the location tree (zone, aisle, rack) of bins, which is how a bin knows its warehouse.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="racks">The racks.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="zones">The zones.</param>
public sealed class BinLocator(IRepository<WarehouseBin> bins, IRepository<WarehouseRack> racks, IRepository<WarehouseAisle> aisles, IRepository<WarehouseZone> zones)
{
    /// <summary>
    /// Locates bins.
    /// </summary>
    /// <param name="binIds">The bins.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The location of every bin that exists, by bin.</returns>
    public Task<IReadOnlyDictionary<Guid, BinLocation>> LocateAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(binIds);
        return LocateCoreAsync(binIds, cancellationToken);
    }

    /// <summary>
    /// Lists the bins of a warehouse.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the bins.</returns>
    public async Task<IReadOnlyList<Guid>> BinIdsOfWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken)
    {
        var zoneRows = await zones.ListAsync(z => z.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false);
        var zoneIds = zoneRows.Select(z => z.Id).ToArray();
        var aisleRows = await aisles.ListAsync(a => zoneIds.Contains(a.WarehouseZoneId), cancellationToken).ConfigureAwait(false);
        var aisleIds = aisleRows.Select(a => a.Id).ToArray();
        var rackRows = await racks.ListAsync(r => aisleIds.Contains(r.WarehouseAisleId), cancellationToken).ConfigureAwait(false);
        var rackIds = rackRows.Select(r => r.Id).ToArray();
        var binRows = await bins.ListAsync(b => rackIds.Contains(b.WarehouseRackId), cancellationToken).ConfigureAwait(false);
        return [.. binRows.Select(b => b.Id)];
    }

    private async Task<IReadOnlyDictionary<Guid, BinLocation>> LocateCoreAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken)
    {
        if (binIds.Count == 0)
        {
            return new Dictionary<Guid, BinLocation>();
        }

        var ids = binIds.ToArray();
        var binRows = await bins.ListAsync(b => ids.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        var rackIds = binRows.Select(b => b.WarehouseRackId).Distinct().ToArray();
        var rackRows = (await racks.ListAsync(r => rackIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        var aisleIds = rackRows.Values.Select(r => r.WarehouseAisleId).Distinct().ToArray();
        var aisleRows = (await aisles.ListAsync(a => aisleIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var zoneIds = aisleRows.Values.Select(a => a.WarehouseZoneId).Distinct().ToArray();
        var zoneRows = (await zones.ListAsync(z => zoneIds.Contains(z.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(z => z.Id);

        var result = new Dictionary<Guid, BinLocation>();
        foreach (var bin in binRows)
        {
            if (rackRows.TryGetValue(bin.WarehouseRackId, out var rack)
                && aisleRows.TryGetValue(rack.WarehouseAisleId, out var aisle)
                && zoneRows.TryGetValue(aisle.WarehouseZoneId, out var zone))
            {
                result[bin.Id] = new BinLocation(bin.Id, zone.WarehouseId, zone.Id, zone.Code, zone.ZoneType, aisle.Code, rack.Code);
            }
        }

        return result;
    }
}
