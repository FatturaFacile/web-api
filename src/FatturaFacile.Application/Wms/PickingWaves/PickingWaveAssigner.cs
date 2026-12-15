// <copyright file="PickingWaveAssigner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Assigns the operator and the cart of a wave.</summary>
/// <param name="waveOrders">The orders of the waves.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="lines">The stops.</param>
/// <param name="allocations">The shares.</param>
/// <param name="seater">The cart seater.</param>
/// <param name="guard">The guard.</param>
public sealed class PickingWaveAssigner(
    IRepository<PickingWaveOrder> waveOrders,
    IRepository<PickingTask> tasks,
    IRepository<PickingTaskLine> lines,
    IRepository<PickingTaskLineAllocation> allocations,
    PickingCartSeater seater,
    PickingWaveGuard guard)
{
    /// <summary>Assigns the operator of the wave and of the tasks nobody started.</summary>
    /// <param name="wave">The wave.</param>
    /// <param name="userId">The operator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AssignOperatorAsync(PickingWave wave, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(wave);
        return AssignOperatorCoreAsync(wave, userId, cancellationToken);
    }

    /// <summary>Gives a cluster wave another cart and re-maps the compartments to the orders.</summary>
    /// <param name="wave">The wave.</param>
    /// <param name="cartId">The cart.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AssignCartAsync(PickingWave wave, Guid cartId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(wave);
        return AssignCartCoreAsync(wave, cartId, cancellationToken);
    }

    private async Task AssignOperatorCoreAsync(PickingWave wave, Guid? userId, CancellationToken cancellationToken)
    {
        wave.AssignOperator(userId);
        var waveId = wave.Id;
        foreach (var task in await tasks.ListAsync(t => t.PickingWaveId == waveId && t.Status == WmsPickingItemStatuses.Pending, cancellationToken).ConfigureAwait(false))
        {
            task.AssignOperator(userId);
            tasks.Update(task);
        }
    }

    private async Task AssignCartCoreAsync(PickingWave wave, Guid cartId, CancellationToken cancellationToken)
    {
        if (!string.Equals(wave.Strategy, WmsPickingStrategies.Cluster, StringComparison.Ordinal))
        {
            throw WmsErrors.PickingWaveCartNotApplicable();
        }

        var waveId = wave.Id;
        await guard.EnsureNothingPickedAsync(waveId, cancellationToken).ConfigureAwait(false);
        if (wave.CartId == cartId)
        {
            return;
        }

        var cart = await seater.LoadFreeAsync(cartId, wave.WarehouseId, cancellationToken).ConfigureAwait(false);
        var orders = await waveOrders.ListAsync(o => o.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        await seater.VacateAsync(wave.CartId, cancellationToken).ConfigureAwait(false);
        var slots = await seater.SeatAsync(cart, orders, cancellationToken).ConfigureAwait(false);
        foreach (var order in orders)
        {
            waveOrders.Update(order);
        }

        var stops = await lines.ListAsync(l => l.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        foreach (var stop in stops.Where(l => l.SalesOrderId is not null))
        {
            stop.Target(slots.TryGetValue(stop.SalesOrderId!.Value, out var slot) ? slot : null);
            lines.Update(stop);
        }

        var stopIds = stops.Select(l => l.Id).ToList();
        foreach (var share in await allocations.ListAsync(a => stopIds.Contains(a.PickingTaskLineId), cancellationToken).ConfigureAwait(false))
        {
            share.Sort(share.PickingWaveOrderId, slots.TryGetValue(share.SalesOrderId, out var slot) ? slot : null);
            allocations.Update(share);
        }

        wave.UseCart(cart.Id);
    }
}
