// <copyright file="WeighbridgePayloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Weighbridge;
using FluentValidation;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies of the weighbridge routes.
/// </summary>
public static class WeighbridgePayloads
{
    /// <summary>Reads a new vehicle card.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWeighbridgeVehicleCommand> VehicleAsync(JsonElement body, IValidator<CreateWeighbridgeVehicleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWeighbridgeVehicleCommand
        {
            LicensePlate = reader.ReadString(body, "license_plate"),
            CardNumber = reader.ReadString(body, "card_number"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            StoredTareKg = reader.ReadDecimal(body, "stored_tare_kg"),
            TareRecordedOn = reader.ReadDateOnly(body, "tare_recorded_on"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a device reading.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<StoreWeighbridgeReadingCommand> ReadingAsync(JsonElement body, IValidator<StoreWeighbridgeReadingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StoreWeighbridgeReadingCommand
        {
            DeviceCode = reader.ReadString(body, "device_code"),
            WeightKg = reader.ReadDecimal(body, "weight_kg"),
            IsStable = reader.ReadBoolean(body, "is_stable"),
            ReadAt = reader.ReadDate(body, "read_at"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the first weighing of a ticket.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<OpenWeighbridgeTicketCommand> OpenAsync(JsonElement body, IValidator<OpenWeighbridgeTicketCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new OpenWeighbridgeTicketCommand
        {
            WeighbridgeVehicleId = reader.ReadGuid(body, "weighbridge_vehicle_id"),
            Direction = reader.ReadString(body, "direction"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            WeightKg = reader.ReadDecimal(body, "weight_kg"),
            ReadingId = reader.ReadGuid(body, "reading_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the second weighing of a ticket.</summary>
    /// <param name="id">The ticket.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SecondWeighingCommand> SecondAsync(Guid id, JsonElement body, IValidator<SecondWeighingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SecondWeighingCommand
        {
            Id = id,
            WeightKg = reader.ReadDecimal(body, "weight_kg"),
            ReadingId = reader.ReadGuid(body, "reading_id"),
            UseStoredTare = reader.ReadBoolean(body, "use_stored_tare"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the billing of a ticket.</summary>
    /// <param name="id">The ticket.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BillWeighbridgeTicketCommand> BillAsync(Guid id, JsonElement body, IValidator<BillWeighbridgeTicketCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new BillWeighbridgeTicketCommand
        {
            Id = id,
            DeliveryNoteItemId = reader.ReadGuid(body, "delivery_note_item_id"),
            BillingUom = reader.ReadString(body, "billing_uom"),
            DensityKgM3 = reader.ReadDecimal(body, "density_kg_m3"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
