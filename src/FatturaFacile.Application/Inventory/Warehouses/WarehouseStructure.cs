// <copyright file="WarehouseStructure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// The zones, aisles, racks and bins of some warehouses.
/// </summary>
/// <param name="Zones">The zones.</param>
/// <param name="Aisles">The aisles.</param>
/// <param name="Racks">The racks.</param>
/// <param name="Bins">The bins.</param>
public sealed record WarehouseStructure(
    IReadOnlyList<WarehouseZone> Zones,
    IReadOnlyList<WarehouseAisle> Aisles,
    IReadOnlyList<WarehouseRack> Racks,
    IReadOnlyList<WarehouseBin> Bins)
{
    /// <summary>
    /// Gets the aisles of a zone, ordered by code.
    /// </summary>
    /// <param name="zoneId">The zone.</param>
    /// <returns>The aisles.</returns>
    public IReadOnlyList<WarehouseAisle> AislesOf(Guid zoneId) => [.. Aisles.Where(a => a.WarehouseZoneId == zoneId).OrderBy(a => a.Code, StringComparer.Ordinal)];

    /// <summary>
    /// Gets the racks of an aisle, ordered by code.
    /// </summary>
    /// <param name="aisleId">The aisle.</param>
    /// <returns>The racks.</returns>
    public IReadOnlyList<WarehouseRack> RacksOf(Guid aisleId) => [.. Racks.Where(r => r.WarehouseAisleId == aisleId).OrderBy(r => r.Code, StringComparer.Ordinal)];

    /// <summary>
    /// Gets the bins of a rack, ordered by code.
    /// </summary>
    /// <param name="rackId">The rack.</param>
    /// <returns>The bins.</returns>
    public IReadOnlyList<WarehouseBin> BinsOf(Guid rackId) => [.. Bins.Where(b => b.WarehouseRackId == rackId).OrderBy(b => b.Code, StringComparer.Ordinal)];

    /// <summary>
    /// Gets the bins of a zone.
    /// </summary>
    /// <param name="zoneId">The zone.</param>
    /// <returns>The bins.</returns>
    public IReadOnlyList<WarehouseBin> BinsOfZone(Guid zoneId)
    {
        var racks = AislesOf(zoneId).SelectMany(a => RacksOf(a.Id)).Select(r => r.Id).ToHashSet();
        return [.. Bins.Where(b => racks.Contains(b.WarehouseRackId))];
    }

    /// <summary>
    /// Gets the zone, aisle and rack that hold a bin.
    /// </summary>
    /// <param name="bin">The bin.</param>
    /// <returns>The path, or <see langword="null"/> when the bin hangs off nothing.</returns>
    public (WarehouseZone Zone, WarehouseAisle Aisle, WarehouseRack Rack)? PathOf(WarehouseBin bin)
    {
        ArgumentNullException.ThrowIfNull(bin);
        var rack = Racks.FirstOrDefault(r => r.Id == bin.WarehouseRackId);
        var aisle = rack is null ? null : Aisles.FirstOrDefault(a => a.Id == rack.WarehouseAisleId);
        var zone = aisle is null ? null : Zones.FirstOrDefault(z => z.Id == aisle.WarehouseZoneId);
        return zone is null ? null : (zone, aisle!, rack!);
    }
}
