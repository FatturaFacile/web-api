// <copyright file="WarehouseStructureReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Reads the location structure of warehouses.
/// </summary>
/// <param name="zones">The zones.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="racks">The racks.</param>
/// <param name="bins">The bins.</param>
public sealed class WarehouseStructureReader(
    IRepository<WarehouseZone> zones,
    IRepository<WarehouseAisle> aisles,
    IRepository<WarehouseRack> racks,
    IRepository<WarehouseBin> bins)
{
    /// <summary>
    /// Reads the structure of the given warehouses.
    /// </summary>
    /// <param name="warehouseIds">The warehouses.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The zones, aisles, racks and bins.</returns>
    public Task<WarehouseStructure> ReadAsync(IReadOnlyCollection<Guid> warehouseIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouseIds);
        return ReadCoreAsync(warehouseIds, cancellationToken);
    }

    private async Task<WarehouseStructure> ReadCoreAsync(IReadOnlyCollection<Guid> warehouseIds, CancellationToken cancellationToken)
    {
        var wanted = warehouseIds.ToList();
        var foundZones = await zones.ListAsync(z => wanted.Contains(z.WarehouseId), cancellationToken).ConfigureAwait(false);
        var zoneIds = foundZones.Select(z => z.Id).ToList();
        var foundAisles = await aisles.ListAsync(a => zoneIds.Contains(a.WarehouseZoneId), cancellationToken).ConfigureAwait(false);
        var aisleIds = foundAisles.Select(a => a.Id).ToList();
        var foundRacks = await racks.ListAsync(r => aisleIds.Contains(r.WarehouseAisleId), cancellationToken).ConfigureAwait(false);
        var rackIds = foundRacks.Select(r => r.Id).ToList();
        var foundBins = await bins.ListAsync(b => rackIds.Contains(b.WarehouseRackId), cancellationToken).ConfigureAwait(false);
        return new WarehouseStructure(
            [.. foundZones.OrderBy(z => z.Code, StringComparer.Ordinal)],
            foundAisles,
            foundRacks,
            [.. foundBins.OrderBy(b => b.Code, StringComparer.Ordinal)]);
    }
}
