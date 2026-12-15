// <copyright file="PickingWaveLifecycle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.PickingWaves.Planning;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Release, cancellation, deletion and re-routing of a wave (Laravel "PickingWaveService").</summary>
/// <param name="waves">The waves.</param>
/// <param name="waveOrders">The waveOrders.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="lines">The lines.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="salesOrders">The salesOrders.</param>
/// <param name="releaser">The releaser.</param>
/// <param name="seater">The seater.</param>
/// <param name="writer">The writer.</param>
/// <param name="binReader">The binReader.</param>
/// <param name="guard">The guard.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one life cycle.")]
public sealed class PickingWaveLifecycle(
    IRepository<PickingWave> waves,
    IRepository<PickingWaveOrder> waveOrders,
    IRepository<PickingTask> tasks,
    IRepository<PickingTaskLine> lines,
    IRepository<PickingTaskLineAllocation> allocations,
    IRepository<SalesOrder> salesOrders,
    SalesOrderStockReleaser releaser,
    PickingCartSeater seater,
    PickingWaveContentWriter writer,
    PickBinReader binReader,
    PickingWaveGuard guard,
    IDateTimeProvider clock)
{
    /// <summary>Offers a draft wave to the operators.</summary>
    /// <param name="wave">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The wave has no tasks or is not a draft.</exception>
    public async Task ReleaseAsync(PickingWave wave, CancellationToken cancellationToken)
    {
        PickingWaveGuard.Require(wave, WmsPickingWaveStatuses.Draft);
        var waveId = wave.Id;
        if (!await tasks.AnyAsync(t => t.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.PickingWaveWithoutTasks();
        }

        Offer(wave);
    }

    /// <summary>Offers a wave that was just generated, whose tasks are not saved yet.</summary>
    /// <param name="wave">The wave.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A cluster wave has no cart.</exception>
    public void Offer(PickingWave wave)
    {
        ArgumentNullException.ThrowIfNull(wave);
        if (string.Equals(wave.Strategy, WmsPickingStrategies.Cluster, StringComparison.Ordinal) && wave.CartId is null)
        {
            throw WmsErrors.PickingWaveCartRequired();
        }

        wave.Release(clock.UtcNow);
    }

    /// <summary>Cancels a wave nothing was picked in.</summary>
    /// <param name="wave">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task CancelAsync(PickingWave wave, CancellationToken cancellationToken)
    {
        PickingWaveGuard.Require(wave, WmsPickingWaveStatuses.Open);
        await guard.EnsureNothingPickedAsync(wave.Id, cancellationToken).ConfigureAwait(false);
        await GiveBackAsync(wave, cancellationToken).ConfigureAwait(false);
        var waveId = wave.Id;
        foreach (var task in await tasks.ListAsync(t => t.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false))
        {
            task.Cancel();
            tasks.Update(task);
        }

        wave.Cancel(clock.UtcNow);
        waves.Update(wave);
    }

    /// <summary>Deletes a draft or cancelled wave.</summary>
    /// <param name="wave">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task DeleteAsync(PickingWave wave, CancellationToken cancellationToken)
    {
        PickingWaveGuard.Require(wave, WmsPickingWaveStatuses.Draft, WmsPickingWaveStatuses.Cancelled);
        if (string.Equals(wave.Status, WmsPickingWaveStatuses.Draft, StringComparison.Ordinal))
        {
            await GiveBackAsync(wave, cancellationToken).ConfigureAwait(false);
        }

        var waveId = wave.Id;
        await writer.RemoveAsync(waveId, cancellationToken).ConfigureAwait(false);
        foreach (var order in await waveOrders.ListAsync(o => o.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false))
        {
            waveOrders.Remove(order);
        }

        waves.Remove(wave);
    }

    /// <summary>Routes the stops of a wave again, while nothing was picked.</summary>
    /// <param name="wave">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RecalculateAsync(PickingWave wave, CancellationToken cancellationToken)
    {
        PickingWaveGuard.Require(wave, WmsPickingWaveStatuses.Draft, WmsPickingWaveStatuses.Released);
        var waveId = wave.Id;
        await guard.EnsureNothingPickedAsync(waveId, cancellationToken).ConfigureAwait(false);
        var stops = await lines.ListAsync(l => l.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        var stopIds = stops.Select(l => l.Id).ToList();
        var shares = (await allocations.ListAsync(a => stopIds.Contains(a.PickingTaskLineId), cancellationToken).ConfigureAwait(false))
            .ToLookup(a => a.PickingTaskLineId);
        var orders = (await waveOrders.ListAsync(o => o.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false)).OrderBy(o => o.SequenceNo).ToList();
        var supply = stops.OrderBy(l => l.Id).SelectMany(stop => Supply(stop, shares[stop.Id])).ToLookup(r => r.OrderId, r => r.Row);
        var planned = orders.Where(o => supply.Contains(o.SalesOrderId)).Select(o => new PickPlanOrder(o.SalesOrderId, [.. supply[o.SalesOrderId]])).ToList();
        var slots = orders.Where(o => o.PickingCartSlotId is not null).ToDictionary(o => o.SalesOrderId, o => o.PickingCartSlotId!.Value);
        var bins = await binReader.ReadAsync(stops.Select(l => l.SourceBinId).ToList(), cancellationToken).ConfigureAwait(false);
        var plan = PickPlanBuilder.Build(wave.Strategy, planned, bins, slots);
        await writer.RemoveAsync(waveId, cancellationToken).ConfigureAwait(false);
        await writer.WriteAsync(wave, plan, orders, cancellationToken).ConfigureAwait(false);
        wave.Routed(plan.TotalLines, plan.DistanceMeters, plan.BaselineMeters, plan.SavedPercent);
        waves.Update(wave);
    }

    private static IEnumerable<(Guid OrderId, PickSupplyRow Row)> Supply(PickingTaskLine stop, IEnumerable<PickingTaskLineAllocation> shares) =>
        stop.SalesOrderId is { } orderId
            ? [(orderId, new PickSupplyRow(stop.SalesOrderItemId!.Value, stop.ProductId, stop.StockItemId, stop.SourceBinId, stop.LotId, stop.QuantityRequested))]
            : shares.OrderBy(a => a.Id).Select(a => (a.SalesOrderId, new PickSupplyRow(a.SalesOrderItemId, stop.ProductId, stop.StockItemId, stop.SourceBinId, stop.LotId, a.Quantity)));

    private async Task GiveBackAsync(PickingWave wave, CancellationToken cancellationToken)
    {
        var waveId = wave.Id;
        var orderIds = (await waveOrders.ListAsync(o => o.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false)).Select(o => o.SalesOrderId).ToList();
        foreach (var order in await salesOrders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false))
        {
            _ = await releaser.ReleaseAsync(order, cancellationToken).ConfigureAwait(false);
        }

        await seater.VacateAsync(wave.CartId, cancellationToken).ConfigureAwait(false);
    }
}
