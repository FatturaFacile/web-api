// <copyright file="PickingWaveReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.PickingWaves.Planning;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Presents picking waves.</summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="carts">The carts.</param>
/// <param name="waveOrders">The waveOrders.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="lines">The lines.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="salesOrders">The salesOrders.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="stockItems">The stockItems.</param>
/// <param name="lots">The lots.</param>
/// <param name="binReader">The binReader.</param>
/// <param name="mapper">The mapper.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One read model per part of a wave.")]
public sealed class PickingWaveReader(
    IRepository<Warehouse> warehouses,
    IRepository<PickingCart> carts,
    IRepository<PickingWaveOrder> waveOrders,
    IRepository<PickingTask> tasks,
    IRepository<PickingTaskLine> lines,
    IRepository<PickingTaskLineAllocation> allocations,
    IRepository<SalesOrder> salesOrders,
    IRepository<Contact> contacts,
    IRepository<StockItem> stockItems,
    IRepository<StockLot> lots,
    PickBinReader binReader,
    IMapper mapper)
{
    /// <summary>Presents the waves of a list.</summary>
    /// <param name="waves">The waves.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Their list view.</returns>
    public Task<IReadOnlyList<PickingWaveDto>> PresentAsync(IReadOnlyList<PickingWave> waves, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(waves);
        return PresentCoreAsync(waves, cancellationToken);
    }

    /// <summary>Presents a wave in full.</summary>
    /// <param name="wave">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The wave with orders, tasks and locations.</returns>
    public Task<PickingWaveDto> DetailAsync(PickingWave wave, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(wave);
        return DetailCoreAsync(wave, cancellationToken);
    }

    private static string CustomerName(Contact? contact)
    {
        var person = $"{contact?.FirstName} {contact?.LastName}".Trim();
        return string.IsNullOrEmpty(contact?.CompanyName) ? person : contact.CompanyName;
    }

    private async Task<IReadOnlyList<PickingWaveDto>> PresentCoreAsync(IReadOnlyList<PickingWave> waves, CancellationToken cancellationToken)
    {
        var waveIds = waves.Select(w => w.Id).ToList();
        var warehouseIds = waves.Select(w => w.WarehouseId).Distinct().ToList();
        var cartIds = waves.Select(w => w.CartId).OfType<Guid>().Distinct().ToList();
        var places = (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id);
        var cartCodes = (await carts.ListAsync(c => cartIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.Code);
        var picked = (await lines.ListAsync(l => waveIds.Contains(l.PickingWaveId), cancellationToken).ConfigureAwait(false))
            .GroupBy(l => l.PickingWaveId)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.QuantityPicked));
        return waves.Select(wave => mapper.Map<PickingWaveDto>(wave) with
        {
            Warehouse = places.TryGetValue(wave.WarehouseId, out var place) ? new WmsRefDto(place.Id, place.Code, place.Name) : null,
            CartCode = wave.CartId is { } cart ? cartCodes.GetValueOrDefault(cart) : null,
            UnitsPicked = picked.GetValueOrDefault(wave.Id),
        }).ToList();
    }

    private async Task<PickingWaveDto> DetailCoreAsync(PickingWave wave, CancellationToken cancellationToken)
    {
        var head = (await PresentCoreAsync([wave], cancellationToken).ConfigureAwait(false))[0];
        var waveId = wave.Id;
        var taskRows = await tasks.ListAsync(t => t.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        var stops = await lines.ListAsync(l => l.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        var stopIds = stops.Select(l => l.Id).ToList();
        var shares = (await allocations.ListAsync(a => stopIds.Contains(a.PickingTaskLineId), cancellationToken).ConfigureAwait(false))
            .ToLookup(a => a.PickingTaskLineId);
        var itemIds = stops.Select(l => l.StockItemId).Distinct().ToList();
        var items = (await stockItems.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var lotIds = stops.Select(l => l.LotId).OfType<Guid>().Distinct().ToList();
        var lotNumbers = (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id, l => l.LotNumber);
        var bins = await binReader.ReadAsync(stops.Select(l => l.SourceBinId).ToList(), cancellationToken).ConfigureAwait(false);
        var floor = PickPlanBuilder.Floor([.. bins.Values.OrderBy(b => b.Code, StringComparer.Ordinal)]);

        PickingWaveLineDto Line(PickingTaskLine stop) => mapper.Map<PickingWaveLineDto>(stop) with
        {
            Sku = items.GetValueOrDefault(stop.StockItemId)?.Sku,
            Name = items.GetValueOrDefault(stop.StockItemId)?.Name,
            LotNumber = stop.LotId is { } lot ? lotNumbers.GetValueOrDefault(lot) : null,
            BinCode = bins.GetValueOrDefault(stop.SourceBinId)?.Code,
            Allocations = [.. shares[stop.Id].OrderBy(a => a.Id).Select(a => new PickingWaveAllocationDto(a.SalesOrderId, a.SalesOrderItemId, a.Quantity, a.QuantityPicked, a.TargetCartSlotId))],
        };

        PickingWaveTaskDto Present(PickingTask row) => new(
            row.Id,
            row.ZoneId,
            row.HandoffSequence,
            row.AssignedUserId,
            row.Status,
            row.TotalLines,
            row.EstimatedWalkDistanceMeters,
            [.. stops.Where(l => l.PickingTaskId == row.Id).OrderBy(l => l.RouteSequence).Select(Line)]);

        var orderRows = await OrdersAsync(waveId, cancellationToken).ConfigureAwait(false);
        var ordered = bins.Values.OrderBy(b => b.Code, StringComparer.Ordinal).ToList();
        return head with
        {
            Orders = orderRows,
            Tasks = [.. taskRows.OrderBy(t => t.HandoffSequence).Select(Present)],
            Locations = [.. ordered.Select(b => new PickingWaveLocationDto(b.Id, b.Code, b.Barcode, b.ZoneCode, b.Aisle, floor[b.Id].X, floor[b.Id].Y, floor[b.Id].Z))],
        };
    }

    private async Task<IReadOnlyList<PickingWaveOrderDto>> OrdersAsync(Guid waveId, CancellationToken cancellationToken)
    {
        var rows = await waveOrders.ListAsync(o => o.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        var orderIds = rows.Select(o => o.SalesOrderId).ToList();
        var orders = (await salesOrders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var contactIds = orders.Values.Select(o => o.ContactId).Distinct().ToList();
        var customers = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        PickingWaveOrderDto Present(PickingWaveOrder row)
        {
            var order = orders.GetValueOrDefault(row.SalesOrderId);
            var customer = order is null ? null : customers.GetValueOrDefault(order.ContactId);
            return new PickingWaveOrderDto(row.Id, row.SalesOrderId, order?.OrderNumber ?? string.Empty, CustomerName(customer), row.SequenceNo, row.ToteBarcode, row.CartSlotCode, row.PickingCartSlotId, row.Status);
        }

        return [.. rows.OrderBy(o => o.SequenceNo).Select(Present)];
    }
}
