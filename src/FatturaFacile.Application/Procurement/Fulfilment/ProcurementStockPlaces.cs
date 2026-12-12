// <copyright file="ProcurementStockPlaces.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The warehouse and the bins of the stock of a procurement receipt (Laravel "SupplierReceiptStockService::warehouseFor",
/// "receivingBin" and "quarantineBin"). A warehouse without a receiving or quarantine bin gets one.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="locations">The bins of a warehouse with their zone.</param>
/// <param name="zones">The zones.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="racks">The racks.</param>
/// <param name="bins">The bins.</param>
public sealed class ProcurementStockPlaces(
    IRepository<Warehouse> warehouses,
    WarehouseLocations locations,
    IRepository<WarehouseZone> zones,
    IRepository<WarehouseAisle> aisles,
    IRepository<WarehouseRack> racks,
    IRepository<WarehouseBin> bins)
{
    private const int MaxBins = 100_000;
    private const string QuarantineZone = "quarantine";
    private const string ReceivingZone = "receiving";

    /// <summary>
    /// Gets the warehouse given, or else the oldest active warehouse of the tenant.
    /// </summary>
    /// <param name="warehouseId">The warehouse of the request, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse, or <see langword="null"/> when there is none.</returns>
    public async Task<Warehouse?> WarehouseAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        if (warehouseId is { } id)
        {
            return await warehouses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        }

        var active = await warehouses.ListAsync(w => w.IsActive, cancellationToken).ConfigureAwait(false);
        return active.OrderBy(w => w.CreatedAt).ThenBy(w => w.Id).FirstOrDefault();
    }

    /// <summary>
    /// Gets the receiving bin: a bin of a receiving zone, else of a zone that is neither quarantine nor transit.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin.</returns>
    public Task<WarehouseBin> ReceivingAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        return ReceivingCoreAsync(warehouse, cancellationToken);
    }

    /// <summary>
    /// Gets the quarantine bin.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin.</returns>
    public Task<WarehouseBin> QuarantineAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        return QuarantineCoreAsync(warehouse, cancellationToken);
    }

    /// <summary>
    /// Gets a bin named by the request, which must belong to the warehouse.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin, or <see langword="null"/> when it is not a location of the warehouse.</returns>
    public Task<WarehouseBin?> NamedAsync(Warehouse warehouse, Guid binId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        return NamedCoreAsync(warehouse, binId, cancellationToken);
    }

    /// <summary>
    /// Gets a bin by identifier.
    /// </summary>
    /// <param name="binId">The bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin, or <see langword="null"/>.</returns>
    public Task<WarehouseBin?> BinAsync(Guid binId, CancellationToken cancellationToken) => bins.GetByIdAsync(binId, cancellationToken);

    private async Task<WarehouseBin?> NamedCoreAsync(Warehouse warehouse, Guid binId, CancellationToken cancellationToken)
    {
        var found = await locations.BelongingAsync(warehouse.Id, [binId], cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : await bins.GetByIdAsync(binId, cancellationToken).ConfigureAwait(false);
    }

    private async Task<WarehouseBin> ReceivingCoreAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        var all = await locations.ListAsync(warehouse.Id, MaxBins, cancellationToken).ConfigureAwait(false);
        var found = all.FirstOrDefault(l => string.Equals(l.ZoneType, ReceivingZone, StringComparison.Ordinal))
            ?? all.FirstOrDefault(l => !string.Equals(l.ZoneType, QuarantineZone, StringComparison.Ordinal) && !string.Equals(l.ZoneType, "transit", StringComparison.Ordinal));
        return found is null
            ? await CreateAsync(warehouse, ("RECEIVING", "Receiving", ReceivingZone, "RCV"), cancellationToken).ConfigureAwait(false)
            : (await bins.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false))!;
    }

    private async Task<WarehouseBin> QuarantineCoreAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        var all = await locations.ListAsync(warehouse.Id, MaxBins, cancellationToken).ConfigureAwait(false);
        var found = all.FirstOrDefault(l => string.Equals(l.ZoneType, QuarantineZone, StringComparison.Ordinal));
        return found is null
            ? await CreateAsync(warehouse, ("QUARANTINE", "Quarantine", QuarantineZone, "QA"), cancellationToken).ConfigureAwait(false)
            : (await bins.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false))!;
    }

    private async Task<WarehouseBin> CreateAsync(Warehouse warehouse, (string Zone, string Name, string Type, string Code) layout, CancellationToken cancellationToken)
    {
        var zone = new WarehouseZone(warehouse.Id, layout.Zone, layout.Name);
        zone.SetType(layout.Type);
        var aisle = new WarehouseAisle(zone.Id, layout.Code);
        var rack = new WarehouseRack(aisle.Id, layout.Code);
        var bin = new WarehouseBin(rack.Id, layout.Code, $"{warehouse.Code}-{layout.Code}-{warehouse.Id.ToString("N")[^8..]}");
        await zones.AddAsync(zone, cancellationToken).ConfigureAwait(false);
        await aisles.AddAsync(aisle, cancellationToken).ConfigureAwait(false);
        await racks.AddAsync(rack, cancellationToken).ConfigureAwait(false);
        await bins.AddAsync(bin, cancellationToken).ConfigureAwait(false);
        return bin;
    }
}
