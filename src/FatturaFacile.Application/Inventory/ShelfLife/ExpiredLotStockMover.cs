// <copyright file="ExpiredLotStockMover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Moves the stock of an expired lot to the scrap area of its warehouse with an "expired_auto_quarantine" movement.
/// </summary>
/// <param name="quants">The stock records.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="locations">The resolver of the scrap bins.</param>
/// <param name="executor">The executor of the transfers.</param>
/// <param name="guard">The count freeze and closed period guard.</param>
public sealed class ExpiredLotStockMover(
    IRepository<StockQuant> quants,
    IRepository<WarehouseBin> bins,
    BinLocator locator,
    QuarantineLocationResolver locations,
    StockTransferExecutor executor,
    StockMovementGuard guard)
{
    /// <summary>
    /// The movement type recorded for the stock of an expired lot.
    /// </summary>
    public const string MovementType = "expired_auto_quarantine";

    /// <summary>
    /// The reason recorded on the lot and on the movements.
    /// </summary>
    public const string Reason = "Lot expired: moved automatically to the scrap area";

    private static readonly string[] SegregatedZones = ["quarantine", "scrap_expired", "transit"];

    /// <summary>
    /// Finds the stock records of a lot that are still in pickable zones.
    /// </summary>
    /// <param name="stock">The stock records of the lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock records to move, with the warehouse of each.</returns>
    public Task<IReadOnlyList<(StockQuant Quant, Guid WarehouseId)>> MovableAsync(IReadOnlyList<StockQuant> stock, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(stock);
        return MovableCoreAsync(stock, cancellationToken);
    }

    /// <summary>
    /// Moves stock records to the scrap area.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="item">The item of the lot.</param>
    /// <param name="movable">The stock records to move.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity moved and the scrap bin the stock went to (the last one when it went to several).</returns>
    public Task<(decimal Moved, Guid? Destination)> MoveAsync(StockLot lot, StockItem item, IReadOnlyList<(StockQuant Quant, Guid WarehouseId)> movable, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lot);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(movable);
        return MoveCoreAsync(lot, item, movable, cancellationToken);
    }

    /// <summary>Tells whether a count or a closed period blocks moving any of the stock today.</summary>
    /// <param name="movable">The stock to move.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when at least one record cannot move.</returns>
    public Task<bool> IsBlockedAsync(IReadOnlyList<(StockQuant Quant, Guid WarehouseId)> movable, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(movable);
        return IsBlockedCoreAsync(movable, cancellationToken);
    }

    private async Task<bool> IsBlockedCoreAsync(IReadOnlyList<(StockQuant Quant, Guid WarehouseId)> movable, CancellationToken cancellationToken)
    {
        foreach (var (quant, _) in movable)
        {
            var source = await bins.GetByIdAsync(quant.WarehouseBinId, cancellationToken).ConfigureAwait(false);
            if (source is not null && await guard.ViolationAsync([source], cancellationToken).ConfigureAwait(false) is not null)
            {
                return true;
            }
        }

        return false;
    }

    private async Task<IReadOnlyList<(StockQuant Quant, Guid WarehouseId)>> MovableCoreAsync(IReadOnlyList<StockQuant> stock, CancellationToken cancellationToken)
    {
        var located = await locator.LocateAsync([.. stock.Select(q => q.WarehouseBinId).Distinct()], cancellationToken).ConfigureAwait(false);
        var result = new List<(StockQuant Quant, Guid WarehouseId)>();
        foreach (var quant in stock.Where(q => q.QuantityOnHand > 0m).OrderBy(q => q.Id))
        {
            if (located.TryGetValue(quant.WarehouseBinId, out var place) && !SegregatedZones.Contains(place.ZoneType, StringComparer.Ordinal))
            {
                result.Add((quant, place.WarehouseId));
            }
        }

        return result;
    }

    private async Task<(decimal Moved, Guid? Destination)> MoveCoreAsync(StockLot lot, StockItem item, IReadOnlyList<(StockQuant Quant, Guid WarehouseId)> movable, CancellationToken cancellationToken)
    {
        var moved = 0m;
        Guid? destinationId = null;
        foreach (var (quant, warehouseId) in movable)
        {
            var destination = await locations.BinForAsync(warehouseId, QuarantineLocationResolver.ScrapExpired, cancellationToken).ConfigureAwait(false);
            var source = await bins.GetByIdAsync(quant.WarehouseBinId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), quant.WarehouseBinId);
            destinationId = destination.Id;
            var quantity = Math.Round(quant.QuantityOnHand, 4, MidpointRounding.AwayFromZero);
            quant.SetReserved(0m);
            quants.Update(quant);
            _ = await executor.ExecuteAsync(new StockTransfer(item, source, destination, warehouseId, quantity, lot.Id, UnitCost: 0m, MovementType, "stock_lot", lot.Id, Reason), cancellationToken).ConfigureAwait(false);
            moved += quantity;
        }

        return (moved, destinationId);
    }
}
