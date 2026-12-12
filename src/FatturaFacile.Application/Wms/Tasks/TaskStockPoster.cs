// <copyright file="TaskStockPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Posts the stock movement of a confirmed task into the inventory, once (Laravel "TaskService::postStock"): a task that holds its
/// movement is left alone, a putaway without a source bin moves the goods out of the default bin of the warehouse, a pick without
/// destination issues nothing and a count never moves stock. A refused movement, including the one of a restricted lot, fails the
/// confirmation; the changed stock records carry a version, so a concurrent change of the same stock is refused with a conflict.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="resolver">The default bin of a warehouse.</param>
/// <param name="executor">The stock transfer.</param>
/// <param name="clock">The clock.</param>
/// <param name="lotGuard">The lot restrictions.</param>
public sealed class TaskStockPoster(
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    IRepository<Warehouse> warehouses,
    WarehouseBinResolver resolver,
    StockTransferExecutor executor,
    IDateTimeProvider clock,
    WmsLotGuard lotGuard)
{
    /// <summary>The reference type of the movements of tasks.</summary>
    public const string ReferenceType = "wms_task";

    /// <summary>Posts the movement of a task.</summary>
    /// <param name="task">The task.</param>
    /// <param name="quantity">The handled quantity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task PostAsync(WmsTask task, decimal quantity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(task);
        return PostCoreAsync(task, quantity, cancellationToken);
    }

    private async Task PostCoreAsync(WmsTask task, decimal quantity, CancellationToken cancellationToken)
    {
        if (task.StockMovementId is not null || quantity <= 0m || task.StockItemId is not { } itemId || string.Equals(task.TaskType, WmsTaskTypes.Count, StringComparison.Ordinal))
        {
            return;
        }

        if (task.DestinationBinId is not { } destinationId)
        {
            return;
        }

        var source = await SourceAsync(task, cancellationToken).ConfigureAwait(false);
        if (source is null || source.Id == destinationId)
        {
            return;
        }

        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.TaskStockRejected("The stock item does not exist.");
        var destination = await bins.GetByIdAsync(destinationId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.TaskStockRejected("The destination bin does not exist.");
        if (destination.IsLocked)
        {
            throw WmsErrors.TaskBinLocked(destination.Code);
        }

        var transfer = new StockTransfer(item, source, destination, task.WarehouseId, quantity, LotId: null, UnitCost: 0m, StockMovement.InternalTransfer, ReferenceType, task.Id, "WMS task");
        try
        {
            var movement = await executor.ExecuteAsync(transfer, cancellationToken).ConfigureAwait(false);
            await lotGuard.EnsureMovableAsync(movement.LotId, destination, cancellationToken).ConfigureAwait(false);
            task.RecordStockPosting($"{ReferenceType}:{task.Id}", movement.Id, clock.UtcNow);
        }
        catch (DomainException rejection)
        {
            throw WmsErrors.TaskStockRejected(rejection.Message);
        }
    }

    private async Task<WarehouseBin?> SourceAsync(WmsTask task, CancellationToken cancellationToken)
    {
        if (task.SourceBinId is { } sourceId)
        {
            return await bins.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(task.TaskType, WmsTaskTypes.Putaway, StringComparison.Ordinal))
        {
            return null;
        }

        var warehouse = await warehouses.GetByIdAsync(task.WarehouseId, cancellationToken).ConfigureAwait(false);
        return warehouse is null ? null : await resolver.DefaultAsync(warehouse, cancellationToken).ConfigureAwait(false);
    }
}
