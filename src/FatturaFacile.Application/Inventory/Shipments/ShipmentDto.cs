// <copyright file="ShipmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// A shipment with its tracking history. The label is never part of it: it is downloaded on its own.
/// </summary>
/// <param name="Id">The shipment.</param>
/// <param name="ShipmentNumber">The number of the shipment.</param>
/// <param name="ShippingCarrierId">The carrier.</param>
/// <param name="StockPackingListId">The packing list.</param>
/// <param name="DeliveryNoteId">The delivery note.</param>
/// <param name="Status">The status.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="TrackingUrl">The tracking page of the carrier, when its URL template is known.</param>
/// <param name="Recipient">The recipient.</param>
/// <param name="PackagesCount">The number of packages.</param>
/// <param name="GrossWeightKg">The gross weight in kilograms.</param>
/// <param name="LabelFormat">The format of the label.</param>
/// <param name="DeliveredAt">When the shipment was delivered.</param>
/// <param name="TrackingEvents">The tracking history, the oldest first.</param>
public sealed record ShipmentDto(
    Guid Id,
    string ShipmentNumber,
    Guid ShippingCarrierId,
    Guid? StockPackingListId,
    Guid? DeliveryNoteId,
    string Status,
    string? TrackingNumber,
    string? TrackingUrl,
    CarrierRecipient Recipient,
    int PackagesCount,
    [property: FixedScaleDecimal(3)] decimal? GrossWeightKg,
    string? LabelFormat,
    DateTime? DeliveredAt,
    IReadOnlyList<ShipmentTrackingEventDto> TrackingEvents);
