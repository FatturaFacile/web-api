// <copyright file="WarehouseLocationBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Adds bins to a warehouse, creating the zone, the aisle and the rack that hold them when they are missing (the legacy
/// "WarehouseLocationService::addBin"). The zones, aisles and racks created or found during one request are remembered so that a
/// bulk generation does not read them again for every bin.
/// </summary>
/// <param name="zones">The zones.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="racks">The racks.</param>
/// <param name="bins">The bins.</param>
public sealed class WarehouseLocationBuilder(
    IRepository<WarehouseZone> zones,
    IRepository<WarehouseAisle> aisles,
    IRepository<WarehouseRack> racks,
    IRepository<WarehouseBin> bins)
{
    private readonly Dictionary<(Guid Warehouse, string Code), WarehouseZone> _zones = [];
    private readonly Dictionary<(Guid Zone, string Code), WarehouseAisle> _aisles = [];
    private readonly Dictionary<(Guid Aisle, string Code), WarehouseRack> _racks = [];
    private readonly HashSet<Guid> _newRacks = [];

    /// <summary>
    /// Gets the bin type that a zone type implies: "packing" gives "staging", the types that are also bin types give themselves and
    /// anything else gives "storage".
    /// </summary>
    /// <param name="zoneType">The zone type.</param>
    /// <returns>The bin type.</returns>
    public static string BinTypeOfZone(string zoneType) => zoneType switch
    {
        "receiving" => "receiving",
        "picking" => "picking",
        "packing" => "staging",
        "shipping" => "shipping",
        "quarantine" => "quarantine",
        "transit" => "transit",
        _ => WarehouseBin.StorageBinType,
    };

    /// <summary>
    /// Adds one bin.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="spec">Where the bin goes and how it is set up.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin that was added.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The rack already has a bin with that code (422).</exception>
    public Task<WarehouseBin> AddBinAsync(Warehouse warehouse, WarehouseLocationSpec spec, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(spec);
        return AddBinCoreAsync(warehouse, spec, cancellationToken);
    }

    private async Task<WarehouseBin> AddBinCoreAsync(Warehouse warehouse, WarehouseLocationSpec spec, CancellationToken cancellationToken)
    {
        var zone = await ZoneAsync(warehouse, spec, cancellationToken).ConfigureAwait(false);
        var aisle = await AisleAsync(zone, spec.AisleCode, cancellationToken).ConfigureAwait(false);
        var rack = await RackAsync(aisle, spec.RackCode, cancellationToken).ConfigureAwait(false);
        if (!_newRacks.Contains(rack.Id) && await bins.AnyAsync(b => b.WarehouseRackId == rack.Id && b.Code == spec.BinCode, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryWarehouseErrors.BinCodeTaken(spec.BinCode);
        }

        var bin = new WarehouseBin(rack.Id, spec.BinCode, spec.Barcode);
        bin.SetTypes(spec.BinType ?? BinTypeOfZone(zone.ZoneType), spec.StorageType);
        bin.SetCapacity(spec.MaxQuantity, spec.MaxWeightKg, spec.MaxVolumeCbm, spec.MaxHandlingUnits);
        bin.SetGeometry(spec.PickSequence, spec.CoordX, spec.CoordY, spec.CoordZ, spec.LengthCm, spec.WidthCm, spec.HeightCm);
        bin.SetRules(spec.AllowMixedSkus, spec.AllowMixedLots, spec.IsHazmatAllowed, spec.MinTempC, spec.MaxTempC, spec.AbcVelocityClass);
        await bins.AddAsync(bin, cancellationToken).ConfigureAwait(false);
        return bin;
    }

    private async Task<WarehouseZone> ZoneAsync(Warehouse warehouse, WarehouseLocationSpec spec, CancellationToken cancellationToken)
    {
        var key = (warehouse.Id, spec.ZoneCode);
        if (_zones.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var warehouseId = warehouse.Id;
        var code = spec.ZoneCode;
        var zone = (await zones.ListAsync(z => z.WarehouseId == warehouseId && z.Code == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (zone is null)
        {
            zone = new WarehouseZone(warehouse.Id, spec.ZoneCode, spec.ZoneName ?? spec.ZoneCode);
            zone.SetType(spec.ZoneType);
            await zones.AddAsync(zone, cancellationToken).ConfigureAwait(false);
        }

        _zones[key] = zone;
        return zone;
    }

    private async Task<WarehouseAisle> AisleAsync(WarehouseZone zone, string code, CancellationToken cancellationToken)
    {
        var key = (zone.Id, code);
        if (_aisles.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var zoneId = zone.Id;
        var aisle = (await aisles.ListAsync(a => a.WarehouseZoneId == zoneId && a.Code == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (aisle is null)
        {
            aisle = new WarehouseAisle(zone.Id, code);
            await aisles.AddAsync(aisle, cancellationToken).ConfigureAwait(false);
        }

        _aisles[key] = aisle;
        return aisle;
    }

    private async Task<WarehouseRack> RackAsync(WarehouseAisle aisle, string code, CancellationToken cancellationToken)
    {
        var key = (aisle.Id, code);
        if (_racks.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var aisleId = aisle.Id;
        var rack = (await racks.ListAsync(r => r.WarehouseAisleId == aisleId && r.Code == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (rack is null)
        {
            rack = new WarehouseRack(aisle.Id, code);
            await racks.AddAsync(rack, cancellationToken).ConfigureAwait(false);
            _ = _newRacks.Add(rack.Id);
        }

        _racks[key] = rack;
        return rack;
    }
}
