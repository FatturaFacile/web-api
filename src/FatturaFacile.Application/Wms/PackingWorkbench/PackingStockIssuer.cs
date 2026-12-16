// <copyright file="PackingStockIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Takes the goods of a packed order out of the stock when its delivery note is issued: from the staging bin of the wave they
/// were picked to, or, for an order packed without a wave, from the bins the allocation planner offers once the holds of the order
/// are released (Laravel "OutboundIssuePreference").
/// </summary>
/// <param name="stops">The pick stops.</param>
/// <param name="allocations">The shares of the batch stops.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="guard">The count and period guard.</param>
/// <param name="ledger">The stock ledger.</param>
/// <param name="planner">The allocation planner.</param>
/// <param name="releaser">The releaser of the holds of an order.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one goods issue.")]
public sealed class PackingStockIssuer(
    IRepository<PickingTaskLine> stops,
    IRepository<PickingTaskLineAllocation> allocations,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    IRepository<Warehouse> warehouses,
    StockMovementGuard guard,
    StockLedgerPoster ledger,
    StockAllocationPlanner planner,
    SalesOrderStockReleaser releaser,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    /// <summary>Issues the goods of the order.</summary>
    /// <param name="order">The order.</param>
    /// <param name="wave">The wave the order was picked in; null for an order packed without a wave.</param>
    /// <param name="warehouseId">The warehouse the goods leave.</param>
    /// <param name="note">The delivery note.</param>
    /// <param name="packed">The packed units by stock item and lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the goods are posted.</returns>
    public Task IssueAsync(SalesOrder order, PickingWave? wave, Guid warehouseId, DeliveryNote note, IReadOnlyList<PackedUnits> packed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(note);
        ArgumentNullException.ThrowIfNull(packed);
        return IssueCoreAsync(order, wave, warehouseId, note, packed, cancellationToken);
    }

    private async Task IssueCoreAsync(SalesOrder order, PickingWave? wave, Guid warehouseId, DeliveryNote note, IReadOnlyList<PackedUnits> packed, CancellationToken cancellationToken)
    {
        var reference = "Packing " + order.OrderNumber;
        if (wave is not null)
        {
            await IssueStagedAsync(order, wave, note, reference, cancellationToken).ConfigureAwait(false);
            return;
        }

        _ = await releaser.ReleaseAsync(order, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingStockShort(order.OrderNumber);
        foreach (var units in packed)
        {
            await IssueFromWarehouseAsync(warehouse, note, reference, units, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task PostAsync(StockItem item, WarehouseBin bin, Guid warehouseId, (decimal Quantity, Guid? LotId) taken, DeliveryNote note, string reference, CancellationToken cancellationToken)
    {
        await guard.EnsureAsync([bin], cancellationToken).ConfigureAwait(false);
        var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouseId, -InventoryMath.Quantity(taken.Quantity), 0m, taken.LotId, DocumentTypes.DeliveryNote, note.Id, reference, ShipPickListCommandHandler.ShipMovementType);
        _ = await ledger.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);

        // The next posting reads the stock records again, so each one is written first.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task IssueStagedAsync(SalesOrder order, PickingWave wave, DeliveryNote note, string reference, CancellationToken cancellationToken)
    {
        var waveId = wave.Id;
        var orderId = order.Id;
        var picked = await stops.ListAsync(l => l.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        var stopIds = picked.Select(l => l.Id).ToList();
        var taken = new Dictionary<(Guid Item, Guid? Lot), decimal>();
        foreach (var stop in picked.Where(l => l.SalesOrderId == orderId && l.QuantityPicked > 0m))
        {
            taken[(stop.StockItemId, stop.LotId)] = taken.GetValueOrDefault((stop.StockItemId, stop.LotId)) + stop.QuantityPicked;
        }

        var byStop = picked.ToDictionary(l => l.Id);
        foreach (var share in await allocations.ListAsync(a => a.SalesOrderId == orderId && stopIds.Contains(a.PickingTaskLineId) && a.QuantityPicked > 0m, cancellationToken).ConfigureAwait(false))
        {
            var stop = byStop[share.PickingTaskLineId];
            taken[(stop.StockItemId, stop.LotId)] = taken.GetValueOrDefault((stop.StockItemId, stop.LotId)) + share.QuantityPicked;
        }

        var staging = await bins.GetByIdAsync(wave.StagingBinId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingStockNotInBin();
        foreach (var ((itemId, lotId), quantity) in taken.OrderBy(t => t.Key.Item).ThenBy(t => t.Key.Lot))
        {
            var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.StockItemNotFound();
            await PostAsync(item, staging, wave.WarehouseId, (quantity, lotId), note, reference, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task IssueFromWarehouseAsync(Warehouse warehouse, DeliveryNote note, string reference, PackedUnits units, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(units.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.StockItemNotFound();
        var left = units.Quantity;
        var offered = await planner.AvailabilityAsync(item, warehouse, cancellationToken).ConfigureAwait(false);
        foreach (var quant in offered.Where(q => units.LotId is null || q.LotId == units.LotId))
        {
            if (left <= 0m)
            {
                break;
            }

            var take = Math.Min(left, decimal.Parse(quant.QuantityAvailable, CultureInfo.InvariantCulture));
            if (take <= 0m)
            {
                continue;
            }

            var bin = await bins.GetByIdAsync(quant.WarehouseBinId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingStockNotInBin();
            await PostAsync(item, bin, warehouse.Id, (take, quant.LotId), note, reference, cancellationToken).ConfigureAwait(false);
            left -= take;
        }

        if (left > 0m)
        {
            throw WmsErrors.PackingStockShort(item.Sku);
        }
    }
}
