// <copyright file="PickingWaveProgress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Moves the tasks, the orders and the status of a wave along the stops that were closed.
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="waveOrders">The orders of the waves.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="lines">The stops.</param>
/// <param name="allocations">The shares of the batch stops.</param>
/// <param name="clock">The clock.</param>
public sealed class PickingWaveProgress(
    IRepository<PickingWave> waves,
    IRepository<PickingWaveOrder> waveOrders,
    IRepository<PickingTask> tasks,
    IRepository<PickingTaskLine> lines,
    IRepository<PickingTaskLineAllocation> allocations,
    IDateTimeProvider clock)
{
    /// <summary>Brings the tasks, the orders and the wave up to date.</summary>
    /// <param name="wave">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the records are changed.</returns>
    public Task RefreshAsync(PickingWave wave, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(wave);
        return RefreshCoreAsync(wave, cancellationToken);
    }

    private static bool IsOpen(PickingTaskLine line) => PickingTaskRules.OpenLines.Contains(line.Status, StringComparer.Ordinal);

    private static string OrderStatus(int closed, int total, bool anyShort, bool consolidated)
        => (closed == total, closed > 0, anyShort, consolidated) switch
        {
            (false, true, _, _) => WmsPickingWaveOrderStatuses.Picking,
            (false, false, _, _) => WmsPickingWaveOrderStatuses.Pending,
            (true, _, true, _) => WmsPickingWaveOrderStatuses.ShortPicked,
            (true, _, false, true) => WmsPickingWaveOrderStatuses.Staged,
            _ => WmsPickingWaveOrderStatuses.Picked,
        };

    private static void Add(Dictionary<Guid, List<(bool Closed, bool Short)>> stats, Guid orderId, (bool Closed, bool Short) entry)
    {
        if (!stats.TryGetValue(orderId, out var list))
        {
            list = [];
            stats[orderId] = list;
        }

        list.Add(entry);
    }

    private async Task RefreshCoreAsync(PickingWave wave, CancellationToken cancellationToken)
    {
        var waveId = wave.Id;
        var now = clock.UtcNow;
        var stops = await lines.ListAsync(l => l.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        var taskRows = await tasks.ListAsync(t => t.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        foreach (var task in taskRows)
        {
            var own = stops.Where(l => l.PickingTaskId == task.Id).ToList();
            var finished = string.Equals(task.Status, WmsPickingItemStatuses.Completed, StringComparison.Ordinal) || string.Equals(task.Status, WmsPickingItemStatuses.Cancelled, StringComparison.Ordinal);
            if (own.Count > 0 && !own.Exists(IsOpen) && !finished)
            {
                task.Complete(now);
                tasks.Update(task);
            }
            else if (string.Equals(task.Status, WmsPickingItemStatuses.Pending, StringComparison.Ordinal) && own.Exists(l => !string.Equals(l.Status, WmsPickingItemStatuses.Pending, StringComparison.Ordinal)))
            {
                task.Start(now);
                tasks.Update(task);
            }
        }

        await RefreshOrdersAsync(wave, stops, cancellationToken).ConfigureAwait(false);
        if (!PickingTaskRules.PickableWaves.Contains(wave.Status, StringComparer.Ordinal))
        {
            return;
        }

        var anyClosed = stops.Any(l => !string.Equals(l.Status, WmsPickingItemStatuses.Pending, StringComparison.Ordinal));
        var doneTasks = taskRows.Count(t => string.Equals(t.Status, WmsPickingItemStatuses.Completed, StringComparison.Ordinal));
        var running = taskRows.Any(t => string.Equals(t.Status, WmsPickingItemStatuses.InProgress, StringComparison.Ordinal));
        var status = (stops.Count > 0 && !stops.Any(IsOpen), doneTasks > 0, anyClosed || running) switch
        {
            (true, _, _) => WmsPickingWaveStatuses.Picked,
            (_, true, _) => WmsPickingWaveStatuses.PartiallyPicked,
            (_, _, true) => WmsPickingWaveStatuses.InProgress,
            _ => wave.Status,
        };
        wave.Advance(status, now);
        waves.Update(wave);
    }

    private async Task RefreshOrdersAsync(PickingWave wave, IReadOnlyList<PickingTaskLine> stops, CancellationToken cancellationToken)
    {
        var stopIds = stops.Select(l => l.Id).ToList();
        var shares = (await allocations.ListAsync(a => stopIds.Contains(a.PickingTaskLineId), cancellationToken).ConfigureAwait(false)).ToLookup(a => a.PickingTaskLineId);
        var stats = new Dictionary<Guid, List<(bool Closed, bool Short)>>();
        foreach (var stop in stops)
        {
            var closed = !IsOpen(stop);
            if (stop.SalesOrderId is { } orderId)
            {
                Add(stats, orderId, (closed, string.Equals(stop.Status, WmsPickingItemStatuses.ShortPicked, StringComparison.Ordinal)));
                continue;
            }

            foreach (var share in shares[stop.Id])
            {
                Add(stats, share.SalesOrderId, (closed, closed && share.QuantityPicked < share.Quantity));
            }
        }

        var consolidated = string.Equals(wave.Strategy, WmsPickingStrategies.Batch, StringComparison.Ordinal) || string.Equals(wave.Strategy, WmsPickingStrategies.Zone, StringComparison.Ordinal);
        var waveId = wave.Id;
        foreach (var order in await waveOrders.ListAsync(o => o.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false))
        {
            if (!stats.TryGetValue(order.SalesOrderId, out var entries) || !WmsPickingWaveOrderStatuses.Changeable.Contains(order.Status, StringComparer.Ordinal))
            {
                continue;
            }

            var status = OrderStatus(entries.Count(e => e.Closed), entries.Count, entries.Exists(e => e.Short), consolidated);
            if (!string.Equals(order.Status, status, StringComparison.Ordinal))
            {
                order.Advance(status);
                waveOrders.Update(order);
            }
        }
    }
}
