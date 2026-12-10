// <copyright file="InventoryAdjustmentPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Checks and posts the lines of a stock adjustment (the legacy "InventoryAdjustmentPoster"): every line becomes a stock-in or a
/// stock-out movement of its bin. The caller saves the changes.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="ledger">The stock ledger poster.</param>
public sealed class InventoryAdjustmentPoster(IRepository<StockItem> items, IRepository<WarehouseBin> bins, BinLocator locator, StockLedgerPoster ledger)
{
    /// <summary>
    /// The origin type recorded on the movements of an adjustment.
    /// </summary>
    public const string OriginType = "inventory_adjustments";

    /// <summary>
    /// Gets the net valuation of lines: the sum of quantity delta times unit cost, with two decimals.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The net value.</returns>
    public static decimal NetValue(IEnumerable<InventoryAdjustmentLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return InventoryMath.Amount(lines.Sum(l => l.QuantityDelta * l.UnitCost));
    }

    /// <summary>
    /// Fails unless every bin is a bin of the warehouse.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="binIds">The bins named by the lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the bins are checked.</returns>
    /// <exception cref="FieldRuleViolationException">A bin belongs to another warehouse.</exception>
    public Task AssertBinsOfWarehouseAsync(Guid warehouseId, IEnumerable<Guid> binIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(binIds);
        return AssertBinsCoreAsync(warehouseId, binIds, cancellationToken);
    }

    /// <summary>
    /// Posts the lines of an adjustment to the stock ledger.
    /// </summary>
    /// <param name="adjustment">The adjustment.</param>
    /// <param name="lines">The lines to post.</param>
    /// <param name="userId">The user that executes the movements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are posted.</returns>
    /// <exception cref="EntityNotFoundException">A stock item or a bin of a line no longer exists.</exception>
    public Task PostAsync(InventoryAdjustment adjustment, IReadOnlyList<InventoryAdjustmentLine> lines, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(adjustment);
        ArgumentNullException.ThrowIfNull(lines);
        return PostCoreAsync(adjustment, lines, userId, cancellationToken);
    }

    private async Task AssertBinsCoreAsync(Guid warehouseId, IEnumerable<Guid> binIds, CancellationToken cancellationToken)
    {
        var distinct = binIds.Distinct().ToArray();
        var located = await locator.LocateAsync(distinct, cancellationToken).ConfigureAwait(false);
        if (distinct.Any(id => !located.TryGetValue(id, out var location) || location.WarehouseId != warehouseId))
        {
            throw InventoryErrors.BinOutsideWarehouse();
        }
    }

    private async Task PostCoreAsync(InventoryAdjustment adjustment, IReadOnlyList<InventoryAdjustmentLine> lines, Guid? userId, CancellationToken cancellationToken)
    {
        var itemIds = lines.Select(l => l.StockItemId).Distinct().ToArray();
        var binIds = lines.Select(l => l.WarehouseBinId).Distinct().ToArray();
        var stockItems = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var binRows = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        var notes = "Inventory adjustment " + adjustment.AdjustmentNumber;
        foreach (var line in lines.Where(l => l.QuantityDelta != 0m))
        {
            var item = stockItems.GetValueOrDefault(line.StockItemId) ?? throw EntityNotFoundException.For(nameof(StockItem), line.StockItemId);
            var bin = binRows.GetValueOrDefault(line.WarehouseBinId) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), line.WarehouseBinId);
            _ = await ledger.PostAsync(
                new StockPosting(item, bin.Id, bin.Barcode, adjustment.WarehouseId, line.QuantityDelta, line.UnitCost, line.LotId, OriginType, adjustment.Id, notes),
                userId,
                cancellationToken).ConfigureAwait(false);
        }
    }
}
