// <copyright file="BulkJsonValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Turns loosely typed request values into text.</summary>
public static class BulkJsonValues
{
    /// <summary>Reads a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text, or null when empty.</returns>
    public static string? Text(JsonElement? value)
    {
        var text = value switch
        {
            { ValueKind: JsonValueKind.String } element => element.GetString(),
            { ValueKind: JsonValueKind.True } => "true",
            { ValueKind: JsonValueKind.False } => "false",
            { ValueKind: JsonValueKind.Number or JsonValueKind.Object or JsonValueKind.Array } element => element.GetRawText(),
            _ => null,
        };
        return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }
}
