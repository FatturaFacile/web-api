// <copyright file="ShipmentRecipients.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Inventory.Carriers;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Stores the recipient of a shipment as JSON text with the keys of the legacy API ("name", "address", "city", "postal_code", "country",
/// "phone", "email") and reads it back.
/// </summary>
public static class ShipmentRecipients
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>
    /// Turns a recipient into JSON text.
    /// </summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>The JSON text.</returns>
    public static string Write(CarrierRecipient recipient)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        return JsonSerializer.Serialize(recipient, Options);
    }

    /// <summary>
    /// Reads a recipient from JSON text.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The recipient, with every field empty when the text holds none.</returns>
    public static CarrierRecipient Read(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        return JsonSerializer.Deserialize<CarrierRecipient>(json, Options) ?? new CarrierRecipient(Name: null, Address: null, City: null, PostalCode: null, Country: null, Phone: null, Email: null);
    }
}
