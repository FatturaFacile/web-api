// <copyright file="TaskReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Presents WMS tasks with their warehouse, stock item and bins.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
public sealed class TaskReader(IRepository<Warehouse> warehouses, IRepository<StockItem> items, IRepository<WarehouseBin> bins)
{
    /// <summary>Presents tasks.</summary>
    /// <param name="tasks">The tasks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented tasks, in the same order.</returns>
    public Task<IReadOnlyList<TaskDto>> PresentAsync(IReadOnlyList<WmsTask> tasks, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        return PresentCoreAsync(tasks, cancellationToken);
    }

    /// <summary>Presents one task.</summary>
    /// <param name="task">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented task.</returns>
    public async Task<TaskDto> PresentOneAsync(WmsTask task, CancellationToken cancellationToken) =>
        (await PresentAsync([task], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<TaskDto>> PresentCoreAsync(IReadOnlyList<WmsTask> tasks, CancellationToken cancellationToken)
    {
        var warehouseIds = tasks.Select(t => t.WarehouseId).Distinct().ToList();
        var itemIds = tasks.Select(t => t.StockItemId).OfType<Guid>().Distinct().ToList();
        var binIds = tasks.SelectMany(t => new[] { t.SourceBinId, t.DestinationBinId }).OfType<Guid>().Distinct().ToList();
        var warehouseRows = warehouseIds.Count == 0 ? [] : await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var itemRows = itemIds.Count == 0 ? [] : await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var binRows = binIds.Count == 0 ? [] : await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        var warehouseById = warehouseRows.ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        var itemById = itemRows.ToDictionary(i => i.Id, i => new TaskItemDto(i.Id, i.Sku, i.Name));
        var binById = binRows.ToDictionary(b => b.Id, b => new TaskBinDto(b.Id, b.Code));
        return tasks.Select(t => new TaskDto(
            t.Id,
            t.WarehouseId,
            t.TaskType,
            t.Status,
            t.Priority,
            t.StockItemId,
            t.SourceBinId,
            t.DestinationBinId,
            t.PlannedQuantity,
            t.ConfirmedQuantity,
            t.RemainingQuantity,
            t.AssignedTo,
            t.WaveId,
            t.Reference,
            t.DueAt,
            t.StartedAt,
            t.CompletedAt,
            t.ShortReason,
            t.SkipReason,
            t.SkipCount,
            t.Notes,
            t.StockMovementId,
            t.StockPostedAt,
            warehouseById.GetValueOrDefault(t.WarehouseId),
            t.StockItemId is { } item ? itemById.GetValueOrDefault(item) : null,
            t.SourceBinId is { } source ? binById.GetValueOrDefault(source) : null,
            t.DestinationBinId is { } destination ? binById.GetValueOrDefault(destination) : null,
            t.CreatedAt,
            t.UpdatedAt)).ToList();
    }
}
