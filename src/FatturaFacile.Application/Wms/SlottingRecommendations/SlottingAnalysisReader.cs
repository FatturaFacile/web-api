// <copyright file="SlottingAnalysisReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Reads what the slotting analysis of a warehouse needs: its bins, its stock, the picks of its items and its active slotting rules.
/// </summary>
/// <param name="directory">The bin directory.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="rules">The slotting rules.</param>
/// <param name="executor">The query executor.</param>
public sealed class SlottingAnalysisReader(
    WmsBinDirectory directory,
    IRepository<StockQuant> quants,
    IRepository<StockMovement> movements,
    IRepository<SlottingRule> rules,
    IQueryExecutor executor)
{
    /// <summary>The kinds of stock movement that take goods out of a bin without being a pick (Laravel "SlottingService::NonPickTypes").</summary>
    private static readonly string[] NonPickTypes = ["adjustment", "adjustment_out", "ADJUSTMENT_OUT", "scrap_loss", "SCRAP", "scrap"];

    /// <summary>Reads the bins of a warehouse.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bins.</returns>
    public Task<IReadOnlyList<WmsBinPlacement>> ReadBinsAsync(Guid warehouseId, CancellationToken cancellationToken) =>
        directory.OfWarehouseAsync(warehouseId, cancellationToken);

    /// <summary>Reads the stock of the bins of a warehouse.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock of every item in every bin that holds some.</returns>
    public Task<IReadOnlyList<SlottingStockRow>> ReadStockAsync(Guid warehouseId, CancellationToken cancellationToken)
    {
        var binIds = directory.BinIdsOf(warehouseId);
        return executor.ToListAsync(
            quants.Query()
                .Where(q => q.QuantityOnHand > 0m && binIds.Contains(q.WarehouseBinId))
                .Select(q => new SlottingStockRow(q.StockItemId, q.WarehouseBinId, q.QuantityOnHand)),
            cancellationToken);
    }

    /// <summary>Counts the picks of each item of a warehouse: the movements that took the item out of one of its bins.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="since">The start of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The picks per item.</returns>
    public async Task<IReadOnlyDictionary<Guid, int>> ReadPicksAsync(Guid warehouseId, DateTime since, CancellationToken cancellationToken)
    {
        var binIds = directory.BinIdsOf(warehouseId);
        var rows = await executor.ToListAsync(
            movements.Query()
                .Where(m => m.StockItemId != null && m.SourceLocationId != null && m.DestinationLocationId == null)
                .Where(m => m.MovementType != null && !NonPickTypes.Contains(m.MovementType))
                .Where(m => m.ExecutedAt >= since && binIds.Contains(m.SourceLocationId!.Value))
                .GroupBy(m => m.StockItemId!.Value)
                .Select(g => new SlottingPickCount(g.Key, g.Count())),
            cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(r => r.StockItemId, r => r.Picks);
    }

    /// <summary>Reads the active slotting rules of a warehouse, by priority.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    public async Task<IReadOnlyList<SlottingRule>> ReadRulesAsync(Guid warehouseId, CancellationToken cancellationToken)
    {
        var rows = await rules.ListAsync(r => r.WarehouseId == warehouseId && r.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(r => r.Priority).ThenBy(r => r.CreatedAt)];
    }
}
