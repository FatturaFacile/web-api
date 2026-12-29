// <copyright file="CertifiedMailJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The JSON stored in the text columns of the messages and receipts.
/// </summary>
public static class CertifiedMailJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Serializes a value with snake case names.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The JSON.</returns>
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);

    /// <summary>The daticert with the field names of the PEC rules.</summary>
    /// <param name="daticert">The daticert.</param>
    /// <returns>The JSON.</returns>
    public static string Write(ParsedDaticert daticert)
    {
        ArgumentNullException.ThrowIfNull(daticert);
        return JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["identificativo"] = daticert.Identifier,
            ["tipo"] = daticert.Type,
            ["errore"] = daticert.Error,
            ["gestore_emittente"] = daticert.Issuer,
            ["data_ora"] = daticert.IssuedAt,
            ["oggetto"] = daticert.Subject,
            ["mittente"] = daticert.Sender,
            ["destinatari"] = daticert.Recipients,
            ["msgid"] = daticert.MessageId,
            ["ricevuta"] = daticert.ReceiptMode,
            ["consegna"] = daticert.Delivery,
        });
    }

    /// <summary>Reads stored JSON.</summary>
    /// <param name="json">The JSON or null.</param>
    /// <returns>The element, or null.</returns>
    public static JsonElement? Read(string? json) => string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<JsonElement>(json, Options);

    /// <summary>Reads a stored list of strings.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The list.</returns>
    public static IReadOnlyList<string> ReadList(string? json) =>
        string.IsNullOrEmpty(json) ? [] : JsonSerializer.Deserialize<List<string>>(json, Options) ?? [];
}
