// <copyright file="WarehouseBinResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// Finds the bins a warehouse keeps for the stock movements of the transfer orders (the legacy "WarehouseDefaultBinResolver" and
/// "TransitBinResolver"): the bin that takes goods when none is named, and the transit bin the stock waits on while it travels. A
/// warehouse without them gets a virtual one.
/// </summary>
/// <param name="binZones">The reader of the bins with their zone.</param>
/// <param name="bins">The bins.</param>
/// <param name="racks">The racks.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="zones">The zones.</param>
/// <param name="executor">The query executor.</param>
public sealed class WarehouseBinResolver(
    BinZoneReader binZones,
    IRepository<WarehouseBin> bins,
    IRepository<WarehouseRack> racks,
    IRepository<WarehouseAisle> aisles,
    IRepository<WarehouseZone> zones,
    IQueryExecutor executor)
{
    /// <summary>
    /// The code of the virtual bin that takes goods when a warehouse has no other.
    /// </summary>
    public const string DefaultCode = "DEFAULT";

    /// <summary>
    /// The code of the virtual bin that holds stock in transit.
    /// </summary>
    public const string TransitCode = "TRANSIT";

    /// <summary>
    /// The type of the zone of the transit bin.
    /// </summary>
    public const string TransitZoneType = "transit";

    private readonly Dictionary<(Guid Warehouse, string Code), WarehouseBin> _created = [];

    /// <summary>
    /// Gets the bin that takes goods when none is named: the first bin by code outside the quarantine, transit and scrap zones.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin.</returns>
    public Task<WarehouseBin> DefaultAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        return DefaultCoreAsync(warehouse, cancellationToken);
    }

    /// <summary>
    /// Gets the transit bin of a warehouse.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin.</returns>
    public Task<WarehouseBin> TransitAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        return TransitCoreAsync(warehouse, cancellationToken);
    }

    private async Task<WarehouseBin?> FindAsync(Guid warehouseId, bool transit, CancellationToken cancellationToken)
    {
        string[] blocked = [.. WarehouseZone.BlockedTypes];
        var rows = binZones.Rows().Where(b => b.WarehouseId == warehouseId);
        rows = transit ? rows.Where(b => b.ZoneType == TransitZoneType) : rows.Where(b => !blocked.Contains(b.ZoneType));
        var found = await executor.ToListAsync(rows.OrderBy(b => b.BinCode).ThenBy(b => b.BinCreatedAt).ThenBy(b => b.BinId).Select(b => b.BinId).Take(1), cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : await bins.GetByIdAsync(found[0], cancellationToken).ConfigureAwait(false);
    }

    private async Task<WarehouseBin> DefaultCoreAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        if (_created.TryGetValue((warehouse.Id, DefaultCode), out var made))
        {
            return made;
        }

        var existing = await FindAsync(warehouse.Id, transit: false, cancellationToken).ConfigureAwait(false);
        return existing ?? await CreateAsync(warehouse, DefaultCode, "Default", WarehouseZone.StorageType, WarehouseBin.StorageBinType, cancellationToken).ConfigureAwait(false);
    }

    private async Task<WarehouseBin> TransitCoreAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        if (_created.TryGetValue((warehouse.Id, TransitCode), out var made))
        {
            return made;
        }

        var existing = await FindAsync(warehouse.Id, transit: true, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return existing;
        }

        _ = await DefaultCoreAsync(warehouse, cancellationToken).ConfigureAwait(false);
        return await CreateAsync(warehouse, TransitCode, "In transit", TransitZoneType, "transit", cancellationToken).ConfigureAwait(false);
    }

    private async Task<WarehouseBin> CreateAsync(Warehouse warehouse, string code, string name, string zoneType, string binType, CancellationToken cancellationToken)
    {
        var barcode = warehouse.Code + "-" + code;
        if (await bins.AnyAsync(b => b.Barcode == barcode, cancellationToken).ConfigureAwait(false))
        {
            barcode += "-" + warehouse.Id.ToString("N")[^8..].ToUpperInvariant();
        }

        var zone = new WarehouseZone(warehouse.Id, code, name);
        zone.SetType(zoneType);
        var aisle = new WarehouseAisle(zone.Id, code);
        var rack = new WarehouseRack(aisle.Id, code);
        var bin = new WarehouseBin(rack.Id, code, barcode);
        bin.SetTypes(binType, WarehouseBin.DefaultStorageType);
        await zones.AddAsync(zone, cancellationToken).ConfigureAwait(false);
        await aisles.AddAsync(aisle, cancellationToken).ConfigureAwait(false);
        await racks.AddAsync(rack, cancellationToken).ConfigureAwait(false);
        await bins.AddAsync(bin, cancellationToken).ConfigureAwait(false);
        _created[(warehouse.Id, code)] = bin;
        return bin;
    }
}
