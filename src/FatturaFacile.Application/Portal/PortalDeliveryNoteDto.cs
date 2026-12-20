// <copyright file="PortalDeliveryNoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer portal delivery note representation (Laravel "PortalDeliveryNoteResource").
/// </summary>
/// <param name="Id">The delivery note identifier.</param>
/// <param name="DdtNumber">The delivery note number.</param>
/// <param name="SalesOrderId">The linked sales order identifier, if any.</param>
/// <param name="Date">The document date.</param>
/// <param name="PackagesCount">The number of packages.</param>
/// <param name="ShippingStatus">The shipping status.</param>
/// <param name="ShippedAt">When the goods were shipped.</param>
/// <param name="DeliveredAt">When the goods were delivered.</param>
/// <param name="Shipment">The carrier tracking details.</param>
public sealed record PortalDeliveryNoteDto(
    Guid Id,
    string DdtNumber,
    Guid? SalesOrderId,
    DateOnly Date,
    int PackagesCount,
    string ShippingStatus,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    PortalDeliveryNoteShipmentDto Shipment);
