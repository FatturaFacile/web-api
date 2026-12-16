// <copyright file="PackingWaveCloser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.PickingWaves;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Moves the order and the wave of a packing session along the packing (Laravel "PackingWorkbenchService": the wave status of a
/// scan and "finishWaveIfDone").
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="waveOrders">The orders of the waves.</param>
/// <param name="lines">The packing lines.</param>
/// <param name="seater">The cart seater, which gives the cart back.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class PackingWaveCloser(
    IRepository<PickingWave> waves,
    IRepository<PickingWaveOrder> waveOrders,
    PackingLineReader lines,
    PickingCartSeater seater,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>Puts a picked wave in packing; the wave is tracked and not saved.</summary>
    /// <param name="wave">The wave.</param>
    /// <returns>A task.</returns>
    public Task StartPackingAsync(PickingWave wave)
    {
        ArgumentNullException.ThrowIfNull(wave);
        if (string.Equals(wave.Status, WmsPickingWaveStatuses.Picked, StringComparison.Ordinal) || string.Equals(wave.Status, WmsPickingWaveStatuses.PartiallyPicked, StringComparison.Ordinal))
        {
            wave.Advance(WmsPickingWaveStatuses.Packing, clock.UtcNow);
            waves.Update(wave);
        }

        return Task.CompletedTask;
    }

    /// <summary>Marks the order of a closed session as packed and finishes the wave when it was the last one. Saves.</summary>
    /// <param name="session">The closed session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the order and the wave are saved.</returns>
    public Task FinishOrderAsync(PackingSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return FinishOrderCoreAsync(session, cancellationToken);
    }

    private async Task FinishOrderCoreAsync(PackingSession session, CancellationToken cancellationToken)
    {
        if (session.PickingWaveId is not { } waveId || session.SalesOrderId is not { } orderId)
        {
            return;
        }

        foreach (var waveOrder in await waveOrders.ListAsync(o => o.PickingWaveId == waveId && o.SalesOrderId == orderId, cancellationToken).ConfigureAwait(false))
        {
            waveOrder.Advance(WmsPickingWaveOrderStatuses.Packed);
            waveOrders.Update(waveOrder);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await FinishWaveIfDoneAsync(waveId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task FinishWaveIfDoneAsync(Guid waveId, CancellationToken cancellationToken)
    {
        var wave = await waves.GetByIdAsync(waveId, cancellationToken).ConfigureAwait(false);
        if (wave is null)
        {
            return;
        }

        var pending = 0;
        foreach (var order in await waveOrders.ListAsync(o => o.PickingWaveId == waveId && o.Status != WmsPickingWaveOrderStatuses.Packed, cancellationToken).ConfigureAwait(false))
        {
            if (!string.Equals(order.Status, WmsPickingWaveOrderStatuses.ShortPicked, StringComparison.Ordinal)
                || await lines.PickedUnitsAsync(waveId, order.SalesOrderId, order.Id, cancellationToken).ConfigureAwait(false) > 0m)
            {
                pending++;
            }
        }

        if (pending == 0)
        {
            wave.Complete(clock.UtcNow);
            waves.Update(wave);
            await seater.VacateAsync(wave.CartId, cancellationToken).ConfigureAwait(false);
            return;
        }

        await StartPackingAsync(wave).ConfigureAwait(false);
    }
}
