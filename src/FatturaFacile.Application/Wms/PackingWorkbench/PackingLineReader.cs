// <copyright file="PackingLineReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Reads the lines of the order a packing session packs, with what was picked, what sits in parcels and what is left (Laravel
/// "PackingWorkbenchService::lines").
/// </summary>
/// <param name="orderLines">The order lines.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="stops">The pick stops.</param>
/// <param name="allocations">The shares of the batch stops.</param>
/// <param name="parcels">The parcels.</param>
/// <param name="parcelItems">The content of the parcels.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one read model.")]
public sealed class PackingLineReader(
    SalesOrderLineStore orderLines,
    IRepository<StockItem> stockItems,
    IRepository<PickingTaskLine> stops,
    IRepository<PickingTaskLineAllocation> allocations,
    IRepository<ShipmentParcel> parcels,
    IRepository<ShipmentParcelItem> parcelItems)
{
    /// <summary>Reads the packable lines of an order.</summary>
    /// <param name="waveId">The wave the order was picked in; null for an order packed without a wave.</param>
    /// <param name="orderId">The sales order.</param>
    /// <param name="sessionId">The session whose parcels count as packed; null for none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines that have units to pack, in order of position.</returns>
    public Task<IReadOnlyList<PackingLineDto>> ReadAsync(Guid? waveId, Guid orderId, Guid? sessionId, CancellationToken cancellationToken) =>
        ReadCoreAsync(waveId, orderId, sessionId, cancellationToken);

    /// <summary>Counts the units picked for an order of a wave.</summary>
    /// <param name="waveId">The wave.</param>
    /// <param name="orderId">The sales order.</param>
    /// <param name="waveOrderId">The order in the wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The units picked directly for the order and through batch stops.</returns>
    public async Task<decimal> PickedUnitsAsync(Guid waveId, Guid orderId, Guid waveOrderId, CancellationToken cancellationToken)
    {
        var direct = (await stops.ListAsync(l => l.PickingWaveId == waveId && l.SalesOrderId == orderId, cancellationToken).ConfigureAwait(false)).Sum(l => l.QuantityPicked);
        var shared = (await allocations.ListAsync(a => a.PickingWaveOrderId == waveOrderId, cancellationToken).ConfigureAwait(false)).Sum(a => a.QuantityPicked);
        return InventoryMath.Quantity(direct + shared);
    }

    private async Task<Dictionary<Guid, decimal>> PickedAsync(Guid waveId, Guid orderId, CancellationToken cancellationToken)
    {
        var picked = new Dictionary<Guid, decimal>();
        var rows = await stops.ListAsync(l => l.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        foreach (var stop in rows.Where(l => l.SalesOrderId == orderId && l.SalesOrderItemId is not null))
        {
            var line = stop.SalesOrderItemId!.Value;
            picked[line] = picked.GetValueOrDefault(line) + stop.QuantityPicked;
        }

        var stopIds = rows.Select(l => l.Id).ToList();
        foreach (var share in await allocations.ListAsync(a => a.SalesOrderId == orderId && stopIds.Contains(a.PickingTaskLineId), cancellationToken).ConfigureAwait(false))
        {
            picked[share.SalesOrderItemId] = picked.GetValueOrDefault(share.SalesOrderItemId) + share.QuantityPicked;
        }

        return picked;
    }

    private async Task<Dictionary<Guid, decimal>> PackedAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var parcelIds = (await parcels.ListAsync(p => p.PackingSessionId == sessionId, cancellationToken).ConfigureAwait(false)).Select(p => p.Id).ToList();
        var packed = new Dictionary<Guid, decimal>();
        foreach (var item in await parcelItems.ListAsync(i => parcelIds.Contains(i.ShipmentParcelId), cancellationToken).ConfigureAwait(false))
        {
            if (item.SalesOrderItemId is { } line)
            {
                packed[line] = packed.GetValueOrDefault(line) + item.Quantity;
            }
        }

        return packed;
    }

    private async Task<IReadOnlyList<PackingLineDto>> ReadCoreAsync(Guid? waveId, Guid orderId, Guid? sessionId, CancellationToken cancellationToken)
    {
        var items = await orderLines.ListAsync(orderId, cancellationToken).ConfigureAwait(false);
        var productIds = items.Select(i => i.ProductId).OfType<Guid>().Distinct().ToList();
        var stock = (await stockItems.ListAsync(s => s.ProductId != null && productIds.Contains(s.ProductId.Value), cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.ProductId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderBy(s => s.Id).First());
        var picked = waveId is { } wave ? await PickedAsync(wave, orderId, cancellationToken).ConfigureAwait(false) : null;
        var packed = sessionId is { } session ? await PackedAsync(session, cancellationToken).ConfigureAwait(false) : [];
        var lines = new List<PackingLineDto>();
        foreach (var item in items.OrderBy(i => i.Position))
        {
            if (item.ProductId is not { } productId || !stock.TryGetValue(productId, out var stockItem))
            {
                continue;
            }

            var available = InventoryMath.Quantity(picked is null ? Math.Max(0m, item.OpenQuantity) : picked.GetValueOrDefault(item.Id));
            if (available <= 0m)
            {
                continue;
            }

            var done = InventoryMath.Quantity(packed.GetValueOrDefault(item.Id));
            lines.Add(new PackingLineDto(
                item.Id,
                productId,
                stockItem.Id,
                stockItem.Sku,
                item.Description,
                stockItem.BarcodeEan13 ?? stockItem.BarcodeCustom,
                InventoryMath.Quantity(item.Quantity),
                available,
                done,
                Math.Max(0m, available - done),
                Math.Round(stockItem.WeightKg ?? stockItem.NetWeightKg ?? 0m, 3, MidpointRounding.AwayFromZero)));
        }

        return lines;
    }
}
