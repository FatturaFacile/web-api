// <copyright file="PickExecutionService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Runs the pick of a task on the floor: an operator takes the task, closes the stops (picked, short or put aside) and the
/// stock and the progress of the wave follow.
/// </summary>
/// <param name="tasks">The tasks.</param>
/// <param name="waves">The waves.</param>
/// <param name="lines">The stops.</param>
/// <param name="allocations">The shares of the batch stops.</param>
/// <param name="bins">The bins.</param>
/// <param name="items">The stock items.</param>
/// <param name="stock">The stock poster.</param>
/// <param name="progress">The progress of the wave.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one pick run.")]
[SuppressMessage("Reliability", "CA1062:Validate arguments of public methods", Justification = "Only the command handlers call it, with entities they just loaded.")]
public sealed class PickExecutionService(
    IRepository<PickingTask> tasks,
    IRepository<PickingWave> waves,
    IRepository<PickingTaskLine> lines,
    IRepository<PickingTaskLineAllocation> allocations,
    IRepository<WarehouseBin> bins,
    IRepository<StockItem> items,
    PickingStockPoster stock,
    PickingWaveProgress progress,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>Loads a task.</summary>
    /// <param name="taskId">The identifier of the task to load.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The loaded task.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the task does not exist.</exception>
    public async Task<PickingTask> TaskAsync(Guid taskId, CancellationToken cancellationToken) =>
        await tasks.GetByIdAsync(taskId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingTaskNotFound();

    /// <summary>Loads a stop.</summary>
    /// <param name="lineId">The identifier of the stop to load.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The loaded stop.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the stop does not exist.</exception>
    public async Task<PickingTaskLine> LineAsync(Guid lineId, CancellationToken cancellationToken) =>
        await lines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingTaskLineNotFound();

    /// <summary>Takes the task for the caller and starts it.</summary>
    /// <param name="task">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the task is started.</returns>
    public async Task StartAsync(PickingTask task, CancellationToken cancellationToken)
    {
        var wave = await BeginAsync(task, cancellationToken).ConfigureAwait(false);
        await progress.RefreshAsync(wave, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Confirms a stop at its requested quantity.</summary>
    /// <param name="line">The stop.</param>
    /// <param name="quantity">The quantity taken; the requested one when absent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the stop is closed.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">When the quantity differs from the requested one.</exception>
    public async Task ConfirmAsync(PickingTaskLine line, decimal? quantity, CancellationToken cancellationToken)
    {
        var wave = await OpenAsync(line, cancellationToken).ConfigureAwait(false);
        var requested = line.QuantityRequested;
        var picked = quantity is { } given ? InventoryMath.Quantity(given) : requested;
        if (picked > requested)
        {
            throw WmsErrors.PickingOverPicked(requested);
        }

        if (picked < requested)
        {
            throw WmsErrors.PickingUseShort(requested);
        }

        _ = await PostAsync(line, wave, (picked, 0m, null), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Confirms several stops of a task at their requested quantity.</summary>
    /// <param name="task">The task.</param>
    /// <param name="lineIds">The stops.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the stops are closed.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">When a stop is not part of the task.</exception>
    public async Task ConfirmBatchAsync(PickingTask task, IReadOnlyList<Guid> lineIds, CancellationToken cancellationToken)
    {
        var taskId = task.Id;
        var ids = lineIds.Distinct().ToList();
        var rows = (await lines.ListAsync(l => l.PickingTaskId == taskId && ids.Contains(l.Id), cancellationToken).ConfigureAwait(false)).OrderBy(l => l.RouteSequence).ToList();
        if (rows.Count != ids.Count)
        {
            throw WmsErrors.PickingLineNotInTask();
        }

        foreach (var row in rows)
        {
            await ConfirmAsync(row, quantity: null, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Puts a stop aside: it stays open until it is picked or closed short.</summary>
    /// <param name="line">The stop.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the stop is put aside.</returns>
    public async Task SkipAsync(PickingTaskLine line, CancellationToken cancellationToken)
    {
        var wave = await OpenAsync(line, cancellationToken).ConfigureAwait(false);
        line.Skip();
        lines.Update(line);
        await progress.RefreshAsync(wave, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows what a short pick would post.</summary>
    /// <param name="line">The stop.</param>
    /// <param name="quantity">The quantity found.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The book stock and the correction.</returns>
    public async Task<PickingShortPreviewDto> PreviewShortAsync(PickingTaskLine line, decimal quantity, CancellationToken cancellationToken)
    {
        var requested = line.QuantityRequested;
        var picked = InventoryMath.Quantity(quantity);
        AssertShort(picked, requested);
        var shortQuantity = InventoryMath.Quantity(requested - picked);
        var bin = await bins.GetByIdAsync(line.SourceBinId, cancellationToken).ConfigureAwait(false);
        var item = await items.GetByIdAsync(line.StockItemId, cancellationToken).ConfigureAwait(false);
        var preview = await stock.PreviewShortfallAsync(line.SourceBinId, line.StockItemId, line.LotId, shortQuantity, cancellationToken).ConfigureAwait(false);
        return new PickingShortPreviewDto(
            line.SourceBinId,
            bin?.Code,
            line.StockItemId,
            item?.Sku,
            requested,
            picked,
            shortQuantity,
            preview.OnHand,
            preview.Reserved,
            InventoryMath.Quantity(-preview.Adjustment),
            InventoryMath.Quantity(preview.OnHand - picked - preview.Adjustment));
    }

    /// <summary>Closes a stop with less than requested.</summary>
    /// <param name="line">The stop.</param>
    /// <param name="quantity">The quantity found.</param>
    /// <param name="reason">Why less was found.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What it did to the stock.</returns>
    public async Task<PickingReconciliationDto> ShortAsync(PickingTaskLine line, decimal quantity, string reason, CancellationToken cancellationToken)
    {
        var wave = await OpenAsync(line, cancellationToken).ConfigureAwait(false);
        var requested = line.QuantityRequested;
        var picked = InventoryMath.Quantity(quantity);
        AssertShort(picked, requested);
        return await PostAsync(line, wave, (picked, InventoryMath.Quantity(requested - picked), reason), cancellationToken).ConfigureAwait(false);
    }

    private static void AssertShort(decimal picked, decimal requested)
    {
        if (picked < 0m || picked >= requested)
        {
            throw WmsErrors.PickingShortBelowRequested(requested);
        }
    }

    private async Task<PickingWave> BeginAsync(PickingTask task, CancellationToken cancellationToken)
    {
        var wave = await waves.GetByIdAsync(task.PickingWaveId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingWaveNotFound();
        if (!PickingTaskRules.PickableWaves.Contains(wave.Status, StringComparer.Ordinal))
        {
            throw WmsErrors.PickingWaveNotPickable(wave.Status);
        }

        if (string.Equals(task.Status, WmsPickingItemStatuses.Cancelled, StringComparison.Ordinal) || string.Equals(task.Status, WmsPickingItemStatuses.Completed, StringComparison.Ordinal))
        {
            throw WmsErrors.PickingTaskClosed();
        }

        var user = currentUser.UserId;
        if (task.AssignedUserId is { } owner && owner != user)
        {
            throw WmsErrors.PickingTaskAssignedToOther();
        }

        if (task.AssignedUserId is null && user is not null)
        {
            task.AssignOperator(user);
        }

        if (string.Equals(task.Status, WmsPickingItemStatuses.Pending, StringComparison.Ordinal))
        {
            task.Start(clock.UtcNow);
        }

        tasks.Update(task);
        return wave;
    }

    private async Task<PickingWave> OpenAsync(PickingTaskLine line, CancellationToken cancellationToken)
    {
        if (!PickingTaskRules.OpenLines.Contains(line.Status, StringComparer.Ordinal))
        {
            throw WmsErrors.PickingLineClosed();
        }

        var task = await tasks.GetByIdAsync(line.PickingTaskId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingTaskNotFound();
        return await BeginAsync(task, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PickingReconciliationDto> PostAsync(PickingTaskLine line, PickingWave wave, (decimal Picked, decimal Short, string? Reason) outcome, CancellationToken cancellationToken)
    {
        var (picked, shortQuantity, reason) = outcome;
        var requested = line.QuantityRequested;
        Guid? movementId = null;
        if (line is { SalesOrderItemId: not null, SalesOrderId: { } orderId })
        {
            movementId = await stock.PickAsync(line, new PickShare(orderId, requested), picked, wave, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var lineId = line.Id;
            var left = picked;
            foreach (var share in (await allocations.ListAsync(a => a.PickingTaskLineId == lineId, cancellationToken).ConfigureAwait(false)).OrderBy(a => a.Id))
            {
                var taken = Math.Min(left, share.Quantity);
                left -= taken;
                var move = await stock.PickAsync(line, new PickShare(share.SalesOrderId, share.Quantity), taken, wave, cancellationToken).ConfigureAwait(false);
                movementId ??= move;
                share.Picked(taken);
                allocations.Update(share);
            }
        }

        var userId = currentUser.UserId;
        var reconciliation = new PickingReconciliationDto(Reference: null, Adjusted: 0m, Reallocatable: 0m);
        if (shortQuantity > 0m)
        {
            reconciliation = await stock.ReconcileShortfallAsync(line, wave, shortQuantity, reason ?? WmsShortReasons.Other, userId, cancellationToken).ConfigureAwait(false);
        }

        line.Close(picked, shortQuantity, reason, userId, clock.UtcNow, reconciliation.Reference, movementId);
        lines.Update(line);
        await progress.RefreshAsync(wave, cancellationToken).ConfigureAwait(false);
        return reconciliation;
    }
}
