// <copyright file="CarrierPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Builds the carrier commands from request bodies.
/// </summary>
public static class CarrierPayload
{
    /// <summary>
    /// Reads the body of a new carrier.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static CreateShippingCarrierCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateShippingCarrierCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Driver = reader.ReadString(body, "driver"),
            ContractNumber = reader.ReadString(body, "contract_number"),
            TrackingUrlTemplate = reader.ReadString(body, "tracking_url_template"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Credentials = reader.ReadStructure(body, "credentials"),
        };
    }

    /// <summary>
    /// Reads the body of a carrier update.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The carrier.</param>
    /// <returns>The command.</returns>
    public static UpdateShippingCarrierCommand Update(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateShippingCarrierCommand(id)
        {
            Name = reader.ReadString(body, "name"),
            ContractNumber = reader.ReadString(body, "contract_number"),
            TrackingUrlTemplate = reader.ReadString(body, "tracking_url_template"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Credentials = reader.ReadStructure(body, "credentials"),
        };
    }

    /// <summary>
    /// Reads the body of a rate request.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The carrier.</param>
    /// <returns>The command.</returns>
    public static QuoteCarrierRatesCommand Rates(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new QuoteCarrierRatesCommand(id)
        {
            StockPackingListId = reader.ReadGuid(body, "stock_packing_list_id"),
            PackagesCount = reader.ReadInt(body, "packages_count"),
            GrossWeightKg = reader.ReadDecimal(body, "gross_weight_kg"),
            Recipient = Recipient(body, reader),
        };
    }

    /// <summary>
    /// Reads the "recipient" object of a body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The recipient, or an unset value when the body has none.</returns>
    public static Optional<CarrierRecipient?> Recipient(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var structure = reader.ReadStructure(body, "recipient");
        return structure.Value is { ValueKind: JsonValueKind.Object } recipient ? new Optional<CarrierRecipient?>(ReadRecipient(recipient, reader)) : default;
    }

    private static CarrierRecipient ReadRecipient(JsonElement recipient, JsonFieldReader reader) =>
        new(
            reader.ReadString(recipient, "name", "recipient.name").Value,
            reader.ReadString(recipient, "address", "recipient.address").Value,
            reader.ReadString(recipient, "city", "recipient.city").Value,
            reader.ReadString(recipient, "postal_code", "recipient.postal_code").Value,
            reader.ReadString(recipient, "country", "recipient.country").Value,
            reader.ReadString(recipient, "phone", "recipient.phone").Value,
            reader.ReadString(recipient, "email", "recipient.email").Value);
}
