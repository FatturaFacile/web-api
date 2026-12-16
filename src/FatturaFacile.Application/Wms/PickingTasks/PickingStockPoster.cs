// <copyright file="PickingStockPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Posts the stock of a pick: frees the hold of the order, moves the goods to the staging bin of the wave and corrects the
/// book stock of a bin that held less than expected.
/// </summary>
/// <param name="quants">The stock records.</param>
/// <param name="reservations">The reservations.</param>
/// <param name="reservationLines">The stock a reservation holds.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="adjustments">The stock adjustments.</param>
/// <param name="adjustmentLines">The lines of the stock adjustments.</param>
/// <param name="adjustmentPoster">The poster of adjustments.</param>
/// <param name="sequence">The document numbers.</param>
/// <param name="executor">The stock transfer executor.</param>
/// <param name="planner">The allocation planner.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one stock posting.")]
public sealed class PickingStockPoster(
    IRepository<StockQuant> quants,
    IRepository<StockReservation> reservations,
    IRepository<StockReservationLine> reservationLines,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    IRepository<Warehouse> warehouses,
    IRepository<InventoryAdjustment> adjustments,
    IRepository<InventoryAdjustmentLine> adjustmentLines,
    InventoryAdjustmentPoster adjustmentPoster,
    IDocumentSequence sequence,
    StockTransferExecutor executor,
    StockAllocationPlanner planner,
    IDateTimeProvider clock)
{
    /// <summary>The origin type of the stock movements of a pick.</summary>
    public const string OriginType = "picking_task_line";

    /// <summary>
    /// Frees the hold of the units a stop serves and moves what was found to the staging bin.
    /// </summary>
    /// <param name="stop">The stop.</param>
    /// <param name="share">The order line the units serve, with the requested quantity.</param>
    /// <param name="picked">The units found.</param>
    /// <param name="wave">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock movement; null when nothing moved.</returns>
    public Task<Guid?> PickAsync(PickingTaskLine stop, PickShare share, decimal picked, PickingWave wave, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(stop);
        ArgumentNullException.ThrowIfNull(share);
        ArgumentNullException.ThrowIfNull(wave);
        return PickCoreAsync(stop, share, picked, wave, cancellationToken);
    }

    /// <summary>
    /// What a short pick would post: the book stock of the bin and the correction.
    /// </summary>
    /// <param name="binId">The bin.</param>
    /// <param name="stockItemId">The stock item.</param>
    /// <param name="lotId">The lot.</param>
    /// <param name="shortQuantity">The quantity not found.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The book stock and the correction.</returns>
    public Task<ShortfallPreview> PreviewShortfallAsync(Guid binId, Guid stockItemId, Guid? lotId, decimal shortQuantity, CancellationToken cancellationToken) =>
        PreviewCoreAsync(binId, stockItemId, lotId, shortQuantity, cancellationToken);

    /// <summary>
    /// Corrects the book stock of the bin with an approved adjustment and reports what other bins could cover.
    /// </summary>
    /// <param name="stop">The stop closed short.</param>
    /// <param name="wave">The wave.</param>
    /// <param name="shortQuantity">The quantity not found.</param>
    /// <param name="reason">The short reason.</param>
    /// <param name="userId">The operator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    public Task<PickingReconciliationDto> ReconcileShortfallAsync(PickingTaskLine stop, PickingWave wave, decimal shortQuantity, string reason, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(stop);
        ArgumentNullException.ThrowIfNull(wave);
        ArgumentNullException.ThrowIfNull(reason);
        return ReconcileCoreAsync(stop, wave, shortQuantity, reason, userId, cancellationToken);
    }

    private async Task<StockQuant?> QuantAsync(Guid binId, Guid itemId, Guid? lotId, CancellationToken cancellationToken)
    {
        var rows = await quants.ListAsync(q => q.WarehouseBinId == binId && q.StockItemId == itemId && q.LotId == lotId, cancellationToken).ConfigureAwait(false);
        var found = rows.OrderBy(q => q.Id).FirstOrDefault();
        return found is null ? null : await quants.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false) ?? found;
    }

    private async Task<Guid?> PickCoreAsync(PickingTaskLine stop, PickShare share, decimal picked, PickingWave wave, CancellationToken cancellationToken)
    {
        await FreeHoldAsync(stop, share, cancellationToken).ConfigureAwait(false);
        if (picked <= 0m)
        {
            return null;
        }

        var item = await items.GetByIdAsync(stop.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingStockNotInBin();
        var source = await bins.GetByIdAsync(stop.SourceBinId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingStockNotInBin();
        var staging = await bins.GetByIdAsync(wave.StagingBinId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingStockNotInBin();
        var transfer = new StockTransfer(item, source, staging, wave.WarehouseId, picked, stop.LotId, UnitCost: 0m, ConfirmPickLineCommandHandler.PickMovementType, OriginType, stop.Id, "Wave picking");
        try
        {
            return (await executor.ExecuteAsync(transfer, cancellationToken).ConfigureAwait(false)).Id;
        }
        catch (DomainException rejection)
        {
            throw WmsErrors.PickingStockRejected(rejection.Message);
        }
    }

    /// <summary>
    /// Takes the units off the reservation count of their stock record and off the reservation of their order.
    /// </summary>
    /// <param name="stop">The stop.</param>
    /// <param name="share">The share of the order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the hold is freed.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">When the stock record is not in the bin.</exception>
    private async Task FreeHoldAsync(PickingTaskLine stop, PickShare share, CancellationToken cancellationToken)
    {
        var quant = await QuantAsync(stop.SourceBinId, stop.StockItemId, stop.LotId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingStockNotInBin();
        quant.SetReserved(Math.Max(0m, InventoryMath.Quantity(quant.QuantityReserved - share.Requested)));
        quants.Update(quant);
        var quantId = quant.Id;
        var orderId = share.SalesOrderId;
        var held = await reservations.ListAsync(
            r => r.ReservedForType == SalesOrderStockReserver.ReservedForType && r.ReservedForId == orderId && r.Status == StockReservation.Active,
            cancellationToken).ConfigureAwait(false);
        var left = share.Requested;
        foreach (var reservation in held.OrderBy(r => r.Id))
        {
            var reservationId = reservation.Id;
            var rows = await reservationLines.ListAsync(l => l.StockReservationId == reservationId, cancellationToken).ConfigureAwait(false);
            foreach (var row in rows.Where(r => r.StockQuantId == quantId && r.Quantity > 0m).OrderBy(r => r.Id))
            {
                var take = Math.Min(row.Quantity, left);
                if (take <= 0m)
                {
                    break;
                }

                row.Consume(take);
                reservationLines.Update(row);
                left -= take;
            }

            if (rows.All(r => r.Quantity <= 0m))
            {
                reservation.Fulfil();
                reservations.Update(reservation);
            }
        }
    }

    private async Task<ShortfallPreview> PreviewCoreAsync(Guid binId, Guid stockItemId, Guid? lotId, decimal shortQuantity, CancellationToken cancellationToken)
    {
        var quant = await QuantAsync(binId, stockItemId, lotId, cancellationToken).ConfigureAwait(false);
        var onHand = quant?.QuantityOnHand ?? 0m;
        var reserved = quant?.QuantityReserved ?? 0m;
        var adjustment = Math.Min(shortQuantity, Math.Max(0m, onHand - reserved));
        return new ShortfallPreview(InventoryMath.Quantity(onHand), InventoryMath.Quantity(reserved), InventoryMath.Quantity(adjustment));
    }

    private async Task<PickingReconciliationDto> ReconcileCoreAsync(PickingTaskLine stop, PickingWave wave, decimal shortQuantity, string reason, Guid? userId, CancellationToken cancellationToken)
    {
        var preview = await PreviewCoreAsync(stop.SourceBinId, stop.StockItemId, stop.LotId, shortQuantity, cancellationToken).ConfigureAwait(false);
        var item = await items.GetByIdAsync(stop.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingStockNotInBin();
        string? reference = null;
        if (preview.Adjustment > 0m)
        {
            reference = await PostAdjustmentAsync(stop, wave, item, (preview.Adjustment, reason, userId), cancellationToken).ConfigureAwait(false);
        }

        var warehouse = await warehouses.GetByIdAsync(wave.WarehouseId, cancellationToken).ConfigureAwait(false);
        var elsewhere = 0m;
        if (warehouse is not null)
        {
            foreach (var available in await planner.AvailabilityAsync(item, warehouse, cancellationToken).ConfigureAwait(false))
            {
                if (available.WarehouseBinId != stop.SourceBinId)
                {
                    elsewhere += decimal.Parse(available.QuantityAvailable, CultureInfo.InvariantCulture);
                }
            }
        }

        return new PickingReconciliationDto(reference, preview.Adjustment, InventoryMath.Quantity(Math.Min(shortQuantity, elsewhere)));
    }

    private async Task<string> PostAdjustmentAsync(PickingTaskLine stop, PickingWave wave, StockItem item, (decimal Quantity, string Reason, Guid? UserId) correction, CancellationToken cancellationToken)
    {
        var (quantity, reason, userId) = correction;
        var now = clock.UtcNow;
        var number = (await sequence.NextAsync(DocumentTypes.InventoryAdjustment, now.Year, cancellationToken).ConfigureAwait(false)).Number;
        var adjustment = new InventoryAdjustment(wave.WarehouseId, number, string.Equals(reason, WmsShortReasons.Damaged, StringComparison.Ordinal) ? "damage_loss" : "cycle_count_variance", userId);
        adjustment.AssignCompany(item.CompanyId);
        var unitCost = StockLedgerPoster.UnitCostOf(0m, item);
        var rows = new List<InventoryAdjustmentLine> { new(adjustment.Id, item.Id, stop.SourceBinId, InventoryMath.Quantity(-quantity), unitCost, stop.LotId) };
        adjustment.SetValue(InventoryAdjustmentPoster.NetValue(rows), notes: null);
        adjustment.Approve(userId, now);
        await adjustments.AddAsync(adjustment, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            await adjustmentLines.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            await adjustmentPoster.PostAsync(adjustment, rows, userId, cancellationToken).ConfigureAwait(false);
        }
        catch (DomainException rejection)
        {
            throw WmsErrors.PickingStockRejected(rejection.Message);
        }

        return number;
    }
}
