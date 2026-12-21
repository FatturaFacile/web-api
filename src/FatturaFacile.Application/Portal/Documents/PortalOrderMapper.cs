// <copyright file="PortalOrderMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Shared projection helpers for customer portal sales orders and delivery note shipments.
/// </summary>
internal static class PortalOrderMapper
{
    /// <summary>Maps a <see cref="DeliveryNote"/> to a <see cref="PortalDeliveryNoteDto"/>.</summary>
    /// <param name="note">The delivery note.</param>
    /// <returns>The portal delivery note DTO.</returns>
    public static PortalDeliveryNoteDto ToDeliveryNoteDto(DeliveryNote note) =>
        new(
            note.Id,
            note.DdtNumber,
            note.SalesOrderId,
            note.Date,
            note.PackagesCount,
            note.ShippingStatus,
            note.ShippedAt,
            note.DeliveredAt,
            new PortalDeliveryNoteShipmentDto(
                note.CarrierName,
                note.TrackingNumber,
                CarrierTrackingUrl.For(note.CarrierName, note.TrackingNumber)));

    /// <summary>Maps a <see cref="SalesOrder"/> and its lines/shipments to a <see cref="PortalOrderDto"/>.</summary>
    /// <param name="order">The sales order.</param>
    /// <param name="items">The order lines.</param>
    /// <param name="shipments">The linked non-cancelled delivery notes.</param>
    /// <returns>The portal order DTO.</returns>
    public static PortalOrderDto ToOrderDto(
        SalesOrder order,
        IEnumerable<SalesOrderItem> items,
        IEnumerable<DeliveryNote> shipments) =>
        new(
            order.Id,
            order.OrderNumber,
            order.Date,
            order.DueDate,
            order.Currency,
            order.TotalNet,
            order.TotalTax,
            order.TotalGross,
            order.Status,
            [.. items.OrderBy(x => x.Position).Select(x => new PortalOrderItemDto(x.Id, x.Description, x.Quantity, x.UnitPrice))],
            [.. shipments.OrderByDescending(n => n.Date).ThenByDescending(n => n.CreatedAt).Select(ToDeliveryNoteDto)]);
}
