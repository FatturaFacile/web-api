// <copyright file="ShipmentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Shipments;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the bodies of the shipment routes.
/// </summary>
public static class ShipmentPayload
{
    /// <summary>
    /// Reads the body of a booking.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static BookShipmentCommand Book(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new BookShipmentCommand
        {
            ShippingCarrierId = reader.ReadGuid(body, "shipping_carrier_id"),
            StockPackingListId = reader.ReadGuid(body, "stock_packing_list_id"),
            DeliveryNoteId = reader.ReadGuid(body, "delivery_note_id"),
            LabelFormat = reader.ReadString(body, "label_format"),
            ServiceCode = reader.ReadString(body, "service_code"),
            PackagesCount = reader.ReadInt(body, "packages_count"),
            GrossWeightKg = reader.ReadDecimal(body, "gross_weight_kg"),
            Recipient = CarrierPayload.Recipient(body, reader),
        };
    }

    /// <summary>
    /// Reads the body of a manual tracking event.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The shipment.</param>
    /// <returns>The command.</returns>
    public static AddShipmentTrackingEventCommand Tracking(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new AddShipmentTrackingEventCommand(id)
        {
            Status = reader.ReadString(body, "status"),
            OccurredAt = reader.ReadDate(body, "occurred_at"),
            Description = reader.ReadString(body, "description"),
            Location = reader.ReadString(body, "location"),
        };
    }
}
