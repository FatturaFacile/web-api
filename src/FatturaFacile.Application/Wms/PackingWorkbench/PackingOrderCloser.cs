// <copyright file="PackingOrderCloser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The one-click closure of a packed order (Laravel "PackingWorkbenchService::closeOrder"): the open parcels are closed, the
/// delivery note is issued through the sales flow for the packed quantities, the goods leave the stock, the packing list is
/// built and kept, and the order and, when it was the last one, the wave move to their final state.
/// </summary>
/// <param name="sessions">The packing sessions.</param>
/// <param name="parcels">The parcels.</param>
/// <param name="parcelItems">The content of the parcels.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="waves">The waves.</param>
/// <param name="stations">The packing stations.</param>
/// <param name="shipper">The service that ships a sales order.</param>
/// <param name="parcelService">The parcel operations.</param>
/// <param name="lines">The packing lines.</param>
/// <param name="issuer">The stock issue.</param>
/// <param name="listBuilder">The packing list.</param>
/// <param name="labels">The labels.</param>
/// <param name="waveCloser">The wave progress.</param>
/// <param name="snapshots">The presenter of sessions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one order closure.")]
public sealed class PackingOrderCloser(
    IRepository<PackingSession> sessions,
    IRepository<ShipmentParcel> parcels,
    IRepository<ShipmentParcelItem> parcelItems,
    IRepository<SalesOrder> orders,
    IRepository<PickingWave> waves,
    IRepository<PackingStation> stations,
    SalesOrderShipper shipper,
    PackingParcelService parcelService,
    PackingLineReader lines,
    PackingStockIssuer issuer,
    PackingSessionListBuilder listBuilder,
    PackingLabelService labels,
    PackingWaveCloser waveCloser,
    PackingSnapshotBuilder snapshots,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>Closes the order of an open session.</summary>
    /// <param name="session">The open session.</param>
    /// <param name="labelFormat">The format of the labels of the parcels closed now.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed session, the delivery note, the packing list and the next order of the wave.</returns>
    public Task<PackingCloseResultDto> CloseAsync(PackingSession session, string? labelFormat, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return CloseCoreAsync(session, labelFormat, cancellationToken);
    }

    private static List<PackedUnits> PackedUnits(IReadOnlyList<ShipmentParcelItem> content, Dictionary<Guid, PackingLineDto> sessionLines) =>
    [
        .. content
            .Where(i => i.SalesOrderItemId is { } line && sessionLines.ContainsKey(line))
            .GroupBy(i => (sessionLines[i.SalesOrderItemId!.Value].StockItemId, i.LotId))
            .Select(g => new PackedUnits(g.Key.StockItemId, g.Key.LotId, g.Sum(i => i.Quantity))),
    ];

    private async Task<PackingCloseResultDto> CloseCoreAsync(PackingSession session, string? labelFormat, CancellationToken cancellationToken)
    {
        var orderId = session.SalesOrderId ?? throw WmsErrors.PackingSessionWithoutOrder();
        await CloseOpenParcelsAsync(session, labelFormat, cancellationToken).ConfigureAwait(false);
        var sessionId = session.Id;
        var rows = (await parcels.ListAsync(p => p.PackingSessionId == sessionId, cancellationToken).ConfigureAwait(false)).OrderBy(p => p.ParcelNumber).ToList();
        if (rows.Count == 0)
        {
            throw WmsErrors.PackingNoParcels();
        }

        var sessionLines = (await lines.ReadAsync(session.PickingWaveId, orderId, sessionId, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.SalesOrderLineId);
        List<PackingLineDto> unpacked = [.. sessionLines.Values.Where(l => l.Remaining > 0m)];
        if (unpacked.Count > 0)
        {
            throw WmsErrors.PackingItemsUnpacked(string.Join(", ", unpacked.Select(l => l.Sku + " x" + PackingWorkbenchRules.Number(l.Remaining))));
        }

        List<Guid> parcelIds = [.. rows.Select(p => p.Id)];
        var content = await parcelItems.ListAsync(i => parcelIds.Contains(i.ShipmentParcelId), cancellationToken).ConfigureAwait(false);
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingSessionWithoutOrder();
        var wave = session.PickingWaveId is { } waveId ? await waves.GetByIdAsync(waveId, cancellationToken).ConfigureAwait(false) : null;
        var warehouseId = wave?.WarehouseId ?? (await stations.GetByIdAsync(session.PackingStationId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingStationNotFound()).WarehouseId;
        var note = await IssueNoteAsync(order, warehouseId, rows, content, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await issuer.IssueAsync(order, wave, warehouseId, note, PackedUnits(content, sessionLines), cancellationToken).ConfigureAwait(false);
        foreach (var parcel in rows)
        {
            parcel.Ship(note.Id, note.TrackingNumber);
            await labels.StoreAsync(parcel, cancellationToken).ConfigureAwait(false);
        }

        session.Finish(note.Id, note.DdtNumber, clock.UtcNow);
        sessions.Update(session);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var packingList = await listBuilder.BuildAsync(session, cancellationToken).ConfigureAwait(false);
        session.KeepPackingList(JsonSerializer.Serialize(packingList));
        sessions.Update(session);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await waveCloser.FinishOrderAsync(session, cancellationToken).ConfigureAwait(false);
        return new PackingCloseResultDto(
            await snapshots.DetailAsync(session, resolvedVia: null, cancellationToken).ConfigureAwait(false),
            new PackingDeliveryNoteDto(note.Id, note.DdtNumber),
            packingList,
            await snapshots.NextOrderAsync(session, cancellationToken).ConfigureAwait(false));
    }

    private async Task CloseOpenParcelsAsync(PackingSession session, string? labelFormat, CancellationToken cancellationToken)
    {
        var sessionId = session.Id;
        foreach (var open in (await parcels.ListAsync(p => p.PackingSessionId == sessionId && p.Status == WmsPackingSessionStatuses.Open, cancellationToken).ConfigureAwait(false)).OrderBy(p => p.ParcelNumber))
        {
            var parcelId = open.Id;
            if (await parcelItems.AnyAsync(i => i.ShipmentParcelId == parcelId, cancellationToken).ConfigureAwait(false))
            {
                await parcelService.CloseAsync(open, session, labelFormat, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                await parcelService.DeleteAsync(open, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task<DeliveryNote> IssueNoteAsync(SalesOrder order, Guid warehouseId, List<ShipmentParcel> rows, IReadOnlyList<ShipmentParcelItem> content, CancellationToken cancellationToken)
    {
        var perLine = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var item in content.Where(i => i.SalesOrderItemId is not null))
        {
            var key = item.SalesOrderItemId!.Value.ToString();
            perLine[key] = perLine.GetValueOrDefault(key) + item.Quantity;
        }

        var weight = Math.Round(rows.Sum(p => p.ActualWeightKg ?? p.TheoreticalWeightKg), 2, MidpointRounding.AwayFromZero);
        var transport = new DeliveryNoteTransport(WarehouseId: warehouseId, PackagesCount: rows.Count, GrossWeightKg: weight, Courier: order.ShippingMethod);
        try
        {
            return await shipper.ShipAsync(order, perLine, transport, cancellationToken).ConfigureAwait(false);
        }
        catch (RequestValidationException rejection)
        {
            throw WmsErrors.PackingDeliveryNoteRejected(rejection.Message);
        }
    }
}
