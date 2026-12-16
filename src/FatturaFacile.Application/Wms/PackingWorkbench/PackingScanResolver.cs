// <copyright file="PackingScanResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Resolves what a workbench scan stands for: a cart compartment, a tote, a wave number or a sales order number (Laravel
/// "PackingWorkbenchService::resolve").
/// </summary>
/// <param name="slots">The cart compartments.</param>
/// <param name="waveOrders">The orders of the waves.</param>
/// <param name="waves">The waves.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="lines">The packing lines.</param>
public sealed class PackingScanResolver(
    IRepository<PickingCartSlot> slots,
    IRepository<PickingWaveOrder> waveOrders,
    IRepository<PickingWave> waves,
    IRepository<SalesOrder> orders,
    PackingLineReader lines)
{
    /// <summary>Finds the order a barcode stands for.</summary>
    /// <param name="barcode">The scanned text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order and what the scan matched.</returns>
    public Task<PackingTarget> ResolveAsync(string barcode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(barcode);
        return ResolveCoreAsync(barcode.Trim().ToLowerInvariant(), cancellationToken);
    }

    /// <summary>Checks that the order of a wave can be packed now.</summary>
    /// <param name="waveOrder">The order in its wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the order is known to be packable.</returns>
    public Task EnsurePackableAsync(PickingWaveOrder waveOrder, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(waveOrder);
        return EnsurePackableCoreAsync(waveOrder, cancellationToken);
    }

    /// <summary>Finds the next order of a wave that is waiting to be packed.</summary>
    /// <param name="waveId">The wave.</param>
    /// <param name="exceptOrderId">An order to leave out, the one being packed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order in the wave, or null when none is waiting.</returns>
    public async Task<PickingWaveOrder?> NextOfWaveAsync(Guid waveId, Guid? exceptOrderId, CancellationToken cancellationToken)
    {
        var packable = PackingWorkbenchRules.PackableOrders.ToList();
        var rows = await waveOrders.ListAsync(o => o.PickingWaveId == waveId && packable.Contains(o.Status) && o.SalesOrderId != exceptOrderId, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows.OrderBy(o => o.SequenceNo))
        {
            if (await lines.PickedUnitsAsync(waveId, row.SalesOrderId, row.Id, cancellationToken).ConfigureAwait(false) > 0m)
            {
                return row;
            }
        }

        return null;
    }

    private async Task EnsurePackableCoreAsync(PickingWaveOrder waveOrder, CancellationToken cancellationToken)
    {
        if (string.Equals(waveOrder.Status, WmsPickingWaveOrderStatuses.Packed, StringComparison.Ordinal))
        {
            throw WmsErrors.PackingOrderAlreadyPacked();
        }

        if (!PackingWorkbenchRules.PackableOrders.Contains(waveOrder.Status, StringComparer.Ordinal))
        {
            throw WmsErrors.PackingOrderNotPicked();
        }

        if (await lines.PickedUnitsAsync(waveOrder.PickingWaveId, waveOrder.SalesOrderId, waveOrder.Id, cancellationToken).ConfigureAwait(false) <= 0m)
        {
            throw WmsErrors.PackingNothingPicked();
        }
    }

    private async Task<PackingTarget> FromWaveOrderAsync(string via, PickingWaveOrder waveOrder, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(waveOrder.SalesOrderId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingBarcodeUnknown();
        var wave = await waves.GetByIdAsync(waveOrder.PickingWaveId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingBarcodeUnknown();
        return new PackingTarget(via, waveOrder, order, wave);
    }

    private async Task<PackingTarget> ResolveCoreAsync(string code, CancellationToken cancellationToken)
    {
        if (code.Length == 0)
        {
            throw WmsErrors.PackingBarcodeUnknown();
        }

        var slot = (await slots.ListAsync(s => (s.Barcode.ToLowerInvariant() == code || s.SlotCode.ToLowerInvariant() == code) && s.CurrentWaveOrderId != null, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Id).FirstOrDefault();
        if (slot?.CurrentWaveOrderId is { } slotOrder && await waveOrders.GetByIdAsync(slotOrder, cancellationToken).ConfigureAwait(false) is { } carried)
        {
            return await FromWaveOrderAsync("slot", carried, cancellationToken).ConfigureAwait(false);
        }

        var active = WmsPickingWaveStatuses.Active.ToList();
        var activeWaves = (await waves.ListAsync(w => active.Contains(w.Status), cancellationToken).ConfigureAwait(false)).Select(w => w.Id).ToList();
        var tote = (await waveOrders.ListAsync(o => o.ToteBarcode.ToLowerInvariant() == code && activeWaves.Contains(o.PickingWaveId), cancellationToken).ConfigureAwait(false)).OrderBy(o => o.Id).FirstOrDefault();
        if (tote is not null)
        {
            return await FromWaveOrderAsync("tote", tote, cancellationToken).ConfigureAwait(false);
        }

        var wave = (await waves.ListAsync(w => w.WaveNumber.ToLowerInvariant() == code, cancellationToken).ConfigureAwait(false)).OrderBy(w => w.Id).FirstOrDefault();
        if (wave is not null)
        {
            var next = await NextOfWaveAsync(wave.Id, exceptOrderId: null, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingWaveNothingToPack();
            return await FromWaveOrderAsync("wave", next, cancellationToken).ConfigureAwait(false);
        }

        var order = (await orders.ListAsync(o => o.OrderNumber.ToLowerInvariant() == code, cancellationToken).ConfigureAwait(false)).OrderBy(o => o.Id).FirstOrDefault()
            ?? throw WmsErrors.PackingBarcodeUnknown();
        var orderId = order.Id;
        var inWave = (await waveOrders.ListAsync(o => o.SalesOrderId == orderId && activeWaves.Contains(o.PickingWaveId), cancellationToken).ConfigureAwait(false))
            .OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id).FirstOrDefault();
        return inWave is not null
            ? await FromWaveOrderAsync("order", inWave, cancellationToken).ConfigureAwait(false)
            : new PackingTarget("order", WaveOrder: null, order, Wave: null);
    }
}
