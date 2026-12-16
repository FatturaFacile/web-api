// <copyright file="PackingVentilationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The batch put-wall lookup: which orders of a wave a scanned product belongs to, with the units each still needs and its tote or
/// compartment (Laravel "PackingWorkbenchService::ventilation").
/// </summary>
/// <param name="stockItems">The stock items.</param>
/// <param name="waves">The waves.</param>
/// <param name="waveOrders">The orders of the waves.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="lines">The packing lines.</param>
public sealed class PackingVentilationService(
    IRepository<StockItem> stockItems,
    IRepository<PickingWave> waves,
    IRepository<PickingWaveOrder> waveOrders,
    IRepository<SalesOrder> orders,
    PackingLineReader lines)
{
    /// <summary>Finds the orders of a wave that still need an item.</summary>
    /// <param name="waveId">The wave.</param>
    /// <param name="barcode">The barcode, custom code or SKU of the item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item and the orders that need it, in wave sequence.</returns>
    public Task<VentilationDto> FindAsync(Guid waveId, string barcode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(barcode);
        return FindCoreAsync(waveId, barcode, cancellationToken);
    }

    private async Task<VentilationDto> FindCoreAsync(Guid waveId, string barcode, CancellationToken cancellationToken)
    {
        var code = barcode.Trim().ToLowerInvariant();
        var item = (await stockItems.ListAsync(i => string.Equals(i.Sku.ToLowerInvariant(), code) || string.Equals((i.BarcodeEan13 ?? string.Empty).ToLowerInvariant(), code) || string.Equals((i.BarcodeCustom ?? string.Empty).ToLowerInvariant(), code), cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.Id)
            .FirstOrDefault() ?? throw WmsErrors.PackingItemUnknown();
        var wave = await waves.GetByIdAsync(waveId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingWaveNotFound();
        var targets = new List<VentilationTargetDto>();
        foreach (var waveOrder in (await waveOrders.ListAsync(o => o.PickingWaveId == waveId && o.Status != WmsPickingWaveOrderStatuses.Packed, cancellationToken).ConfigureAwait(false)).OrderBy(o => o.SequenceNo))
        {
            var order = await orders.GetByIdAsync(waveOrder.SalesOrderId, cancellationToken).ConfigureAwait(false);
            if (order is null)
            {
                continue;
            }

            foreach (var line in await lines.ReadAsync(wave.Id, order.Id, sessionId: null, cancellationToken).ConfigureAwait(false))
            {
                if (line.StockItemId == item.Id && line.Remaining > 0m)
                {
                    targets.Add(new VentilationTargetDto(order.Id, order.OrderNumber, waveOrder.ToteBarcode, waveOrder.CartSlotCode, line.SalesOrderLineId, line.Remaining));
                }
            }
        }

        return new VentilationDto(item.Id, item.Sku, item.Name, targets);
    }
}
