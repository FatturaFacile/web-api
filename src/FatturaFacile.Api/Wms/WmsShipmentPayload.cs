// <copyright file="WmsShipmentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Wms.Manifests;
using FatturaFacile.Application.Wms.Shipments;
using FluentValidation;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// Reads shipment bodies.
/// </summary>
public static class WmsShipmentPayload
{
    /// <summary>Reads the closing of a manifest.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CloseManifestCommand> CloseManifestAsync(JsonElement body, IValidator<CloseManifestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CloseManifestCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            ShippingCarrierId = reader.ReadGuid(body, "shipping_carrier_id"),
            ManifestDate = reader.ReadDateOnly(body, "manifest_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new shipment.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateShipmentCommand> CreateAsync(JsonElement body, IValidator<CreateShipmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var recipient = reader.ReadStructure(body, "recipient").Value ?? default;
        var command = new CreateShipmentCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            CarrierServiceId = reader.ReadGuid(body, "carrier_service_id"),
            DockDoorId = reader.ReadGuid(body, "dock_door_id"),
            LoadUnitIds = reader.ReadStringList(body, "load_unit_ids"),
            RecipientName = reader.ReadString(recipient, "name", "recipient.name"),
            RecipientAddress = reader.ReadString(recipient, "address", "recipient.address"),
            RecipientPostalCode = reader.ReadString(recipient, "postal_code", "recipient.postal_code"),
            RecipientCity = reader.ReadString(recipient, "city", "recipient.city"),
            RecipientPhone = reader.ReadString(recipient, "phone", "recipient.phone"),
            DestinationCountry = reader.ReadString(body, "destination_country"),
            RateZone = reader.ReadString(body, "rate_zone"),
            PlannedAt = reader.ReadDate(body, "planned_at"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
