// <copyright file="BookShareReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>Reads the share of a ledger that a disposal stored in its metadata.</summary>
public static class BookShareReader
{
    /// <summary>Reads the cost and depreciation a ledger released.</summary>
    /// <param name="json">The metadata of the disposal.</param>
    /// <param name="ledgerType">The ledger.</param>
    /// <returns>The share, or <see langword="null"/> when the metadata has none for the ledger.</returns>
    public static (decimal Cost, decimal Accumulated)? Read(string? json, string ledgerType)
    {
        ArgumentNullException.ThrowIfNull(ledgerType);
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonNode.Parse(json) is JsonObject root && root["book_shares"] is JsonObject shares && shares[ledgerType] is JsonObject share
                ? (Amount(share["cost"]), Amount(share["accumulated_depreciation"]))
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static decimal Amount(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) && decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount)
            ? amount
            : 0m;
}
