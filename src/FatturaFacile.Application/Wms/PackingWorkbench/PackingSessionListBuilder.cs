// <copyright file="PackingSessionListBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Builds the packing list of an order from the parcels of its session (Laravel "PackingWorkbenchService::packingListData").
/// </summary>
/// <param name="orders">The sales orders.</param>
/// <param name="orderLines">The order lines.</param>
/// <param name="parcels">The parcels.</param>
/// <param name="parcelItems">The content of the parcels.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="lots">The lots.</param>
/// <param name="snapshots">The presenter of orders.</param>
public sealed class PackingSessionListBuilder(
    IRepository<SalesOrder> orders,
    SalesOrderLineStore orderLines,
    IRepository<ShipmentParcel> parcels,
    IRepository<ShipmentParcelItem> parcelItems,
    IRepository<StockItem> stockItems,
    IRepository<StockLot> lots,
    PackingSnapshotBuilder snapshots)
{
    /// <summary>Builds the packing list.</summary>
    /// <param name="session">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The packing list.</returns>
    public Task<PackingSessionListDto> BuildAsync(PackingSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return BuildCoreAsync(session, cancellationToken);
    }

    private async Task<PackingSessionListDto> BuildCoreAsync(PackingSession session, CancellationToken cancellationToken)
    {
        var orderId = session.SalesOrderId ?? throw WmsErrors.PackingSessionWithoutOrder();
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingSessionWithoutOrder();
        var sessionId = session.Id;
        var rows = (await parcels.ListAsync(p => p.PackingSessionId == sessionId, cancellationToken).ConfigureAwait(false)).OrderBy(p => p.ParcelNumber).ToList();
        var parcelIds = rows.ConvertAll(p => p.Id);
        var content = await parcelItems.ListAsync(i => parcelIds.Contains(i.ShipmentParcelId), cancellationToken).ConfigureAwait(false);
        var productIds = content.Select(i => i.ProductId).OfType<Guid>().Distinct().ToList();
        var stock = (await stockItems.ListAsync(s => s.ProductId != null && productIds.Contains(s.ProductId.Value), cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.ProductId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderBy(s => s.Id).First());
        var lotIds = content.Select(i => i.LotId).OfType<Guid>().Distinct().ToList();
        var lotNumbers = (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id, l => l.LotNumber);
        var descriptions = (await orderLines.ListAsync(orderId, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id, l => l.Description);
        var total = 0m;
        var payload = new List<PackingListParcelDto>(rows.Count);
        foreach (var parcel in rows)
        {
            var weight = parcel.ActualWeightKg ?? parcel.TheoreticalWeightKg;
            total += weight;
            payload.Add(new PackingListParcelDto(
                parcel.Id,
                parcel.ParcelNumber,
                parcel.SsccCode,
                parcel.TrackingNumber,
                parcel.PackagingTypeCode,
                weight,
                [
                    .. content.Where(i => i.ShipmentParcelId == parcel.Id).OrderBy(i => i.Id).Select(i =>
                    {
                        var item = i.ProductId is { } product ? stock.GetValueOrDefault(product) : null;
                        return new PackingListItemDto(
                            i.SalesOrderItemId,
                            item?.Sku,
                            i.SalesOrderItemId is { } line && descriptions.TryGetValue(line, out var text) ? text : item?.Name,
                            i.LotId is { } lot ? lotNumbers.GetValueOrDefault(lot) : null,
                            i.Quantity);
                    }),
                ]));
        }

        return new PackingSessionListDto(
            order.OrderNumber,
            await snapshots.CustomerAsync(order, cancellationToken).ConfigureAwait(false),
            PackingWorkbenchRules.AddressLines(order.ShippingAddress),
            session.DeliveryNoteNumber,
            rows.Count,
            Math.Round(total, 3, MidpointRounding.AwayFromZero),
            payload);
    }
}
