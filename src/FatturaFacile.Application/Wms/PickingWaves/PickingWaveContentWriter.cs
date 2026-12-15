// <copyright file="PickingWaveContentWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.PickingWaves.Planning;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Writes and removes the tasks, stops and shares of a wave.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="lines">The stops.</param>
/// <param name="allocations">The shares.</param>
public sealed class PickingWaveContentWriter(
    IRepository<PickingTask> tasks,
    IRepository<PickingTaskLine> lines,
    IRepository<PickingTaskLineAllocation> allocations)
{
    /// <summary>Writes the tasks of a plan.</summary>
    /// <param name="wave">The wave.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="orders">The orders of the wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task WriteAsync(PickingWave wave, PickPlan plan, IReadOnlyList<PickingWaveOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(wave);
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(orders);
        return WriteCoreAsync(wave, plan, orders, cancellationToken);
    }

    /// <summary>Removes the tasks of a wave.</summary>
    /// <param name="waveId">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemoveAsync(Guid waveId, CancellationToken cancellationToken)
    {
        var stops = await lines.ListAsync(l => l.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        var stopIds = stops.Select(l => l.Id).ToList();
        foreach (var share in await allocations.ListAsync(a => stopIds.Contains(a.PickingTaskLineId), cancellationToken).ConfigureAwait(false))
        {
            allocations.Remove(share);
        }

        foreach (var stop in stops)
        {
            lines.Remove(stop);
        }

        foreach (var task in await tasks.ListAsync(t => t.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false))
        {
            tasks.Remove(task);
        }
    }

    private async Task WriteCoreAsync(PickingWave wave, PickPlan plan, IReadOnlyList<PickingWaveOrder> orders, CancellationToken cancellationToken)
    {
        var waveOrders = orders.ToDictionary(o => o.SalesOrderId, o => o.Id);
        foreach (var planned in plan.Tasks)
        {
            var task = new PickingTask(wave.Id, wave.WarehouseId, planned.HandoffSequence);
            task.AssignCompany(wave.CompanyId);
            task.Routed(planned.ZoneId, planned.Lines.Count, planned.DistanceMeters);
            task.AssignOperator(wave.AssignedUserId);
            await tasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
            foreach (var stop in planned.Lines)
            {
                var line = new PickingTaskLine(task.Id, wave.Id, stop.StockItemId, stop.BinId, stop.Quantity);
                line.AssignCompany(wave.CompanyId);
                line.Serve(stop.ProductId, stop.LotId, stop.SalesOrderId, stop.SalesOrderItemId);
                line.Routed(stop.RouteSequence, stop.StepDistanceMeters);
                line.Target(stop.SlotId);
                await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
                foreach (var share in stop.Shares)
                {
                    var allocation = new PickingTaskLineAllocation(line.Id, share.SalesOrderId, share.SalesOrderItemId, share.Quantity);
                    allocation.AssignCompany(wave.CompanyId);
                    allocation.Sort(waveOrders.TryGetValue(share.SalesOrderId, out var waveOrderId) ? waveOrderId : null, share.SlotId);
                    await allocations.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
                }
            }
        }
    }
}
