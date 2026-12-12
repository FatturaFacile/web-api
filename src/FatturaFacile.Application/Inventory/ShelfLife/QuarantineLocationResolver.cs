// <copyright file="QuarantineLocationResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Finds the virtual bin of a warehouse that holds stock which must not be picked (the legacy "QuarantineLocationResolver"): a
/// "quarantine" zone for suspect or blocked goods, a "scrap_expired" zone for expired goods awaiting disposal. A missing zone is created
/// with one aisle, one rack and one bin, so a warehouse needs no set-up before the sweep can run.
/// </summary>
/// <param name="binZones">The bins with their zones.</param>
/// <param name="bins">The bins.</param>
/// <param name="racks">The racks.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="zones">The zones.</param>
/// <param name="executor">Runs the query.</param>
public sealed class QuarantineLocationResolver(
    BinZoneReader binZones,
    IRepository<WarehouseBin> bins,
    IRepository<WarehouseRack> racks,
    IRepository<WarehouseAisle> aisles,
    IRepository<WarehouseZone> zones,
    IQueryExecutor executor)
{
    /// <summary>
    /// The zone type of the quarantine area.
    /// </summary>
    public const string Quarantine = "quarantine";

    /// <summary>
    /// The zone type of the area of expired goods.
    /// </summary>
    public const string ScrapExpired = "scrap_expired";

    private static readonly string[] ScrapFirst = [ScrapExpired, Quarantine];

    private static readonly string[] QuarantineFirst = [Quarantine, ScrapExpired];

    private readonly Dictionary<(Guid Warehouse, string ZoneType), WarehouseBin> _created = [];

    /// <summary>
    /// Gets the bin that holds the stock of a kind of zone in a warehouse, creating it when the warehouse has none.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="zoneType">The zone type to prefer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin.</returns>
    public Task<WarehouseBin> BinForAsync(Guid warehouseId, string zoneType, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zoneType);
        return BinForCoreAsync(warehouseId, zoneType, cancellationToken);
    }

    private async Task<WarehouseBin> BinForCoreAsync(Guid warehouseId, string zoneType, CancellationToken cancellationToken)
    {
        if (_created.TryGetValue((warehouseId, zoneType), out var made))
        {
            return made;
        }

        foreach (var type in string.Equals(zoneType, ScrapExpired, StringComparison.Ordinal) ? ScrapFirst : QuarantineFirst)
        {
            var found = await executor.ToListAsync(
                binZones.Rows().Where(b => b.WarehouseId == warehouseId && b.ZoneType == type).OrderBy(b => b.BinCreatedAt).ThenBy(b => b.BinId).Select(b => b.BinId).Take(1),
                cancellationToken).ConfigureAwait(false);
            if (found.Count > 0)
            {
                return await bins.GetByIdAsync(found[0], cancellationToken).ConfigureAwait(false) ?? throw FatturaFacile.Domain.Exceptions.EntityNotFoundException.For(nameof(WarehouseBin), found[0]);
            }
        }

        var created = await CreateAsync(warehouseId, zoneType, cancellationToken).ConfigureAwait(false);
        _created[(warehouseId, zoneType)] = created;
        return created;
    }

    private async Task<WarehouseBin> CreateAsync(Guid warehouseId, string zoneType, CancellationToken cancellationToken)
    {
        var scrap = string.Equals(zoneType, ScrapExpired, StringComparison.Ordinal);
        var code = scrap ? "SCRAP" : "QRN";
        var zone = new WarehouseZone(warehouseId, code, scrap ? "Scrap / expired goods" : "Quarantine");
        zone.SetType(zoneType);
        var aisle = new WarehouseAisle(zone.Id, "V1");
        var rack = new WarehouseRack(aisle.Id, "V1");
        var bin = new WarehouseBin(rack.Id, code + "-VIRTUAL", $"{code}-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}");
        bin.SetTypes(Quarantine, WarehouseBin.DefaultStorageType);
        await zones.AddAsync(zone, cancellationToken).ConfigureAwait(false);
        await aisles.AddAsync(aisle, cancellationToken).ConfigureAwait(false);
        await racks.AddAsync(rack, cancellationToken).ConfigureAwait(false);
        await bins.AddAsync(bin, cancellationToken).ConfigureAwait(false);
        return bin;
    }
}
