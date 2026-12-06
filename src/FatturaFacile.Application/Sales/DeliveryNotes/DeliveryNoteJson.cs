// <copyright file="DeliveryNoteJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Serializes a delivery note the way the API of the delivery notes exposes it (snake_case names), for the callers that
/// hand the note over as a JSON document (the quote conversion gateway).
/// </summary>
public static class DeliveryNoteJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DictionaryKeyPolicy = null,
    };

    /// <summary>
    /// Serializes a delivery note to a JSON document.
    /// </summary>
    /// <param name="note">The delivery note.</param>
    /// <returns>The JSON document.</returns>
    public static JsonElement ToElement(DeliveryNoteDto note)
    {
        ArgumentNullException.ThrowIfNull(note);
        return JsonSerializer.SerializeToElement(note, Options);
    }
}
