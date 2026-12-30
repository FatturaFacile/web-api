// <copyright file="CustomFieldJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Reads and writes the JSON columns of the module.</summary>
public static class CustomFieldJson
{
    /// <summary>Parses a stored document.</summary>
    /// <param name="json">The JSON, or <see langword="null"/>.</param>
    /// <returns>A detached element, or <see langword="null"/>.</returns>
    public static JsonElement? Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    /// <summary>Parses a stored object.</summary>
    /// <param name="json">The JSON, or <see langword="null"/>.</param>
    /// <returns>The object, or an empty one.</returns>
    public static JsonElement ParseObject(string? json) => Parse(json) is { ValueKind: JsonValueKind.Object } value ? value : Parse("{}")!.Value;

    /// <summary>Writes a value to store.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The JSON, or <see langword="null"/> for no value.</returns>
    public static string? Write(JsonElement? value) =>
        value is { ValueKind: not (JsonValueKind.Null or JsonValueKind.Undefined) } element ? element.GetRawText() : null;

    /// <summary>Writes an object to store; an empty array reads as an empty object.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The JSON, or <see langword="null"/> for no object.</returns>
    public static string? WriteObject(JsonElement? value) => value is { ValueKind: JsonValueKind.Object } element ? element.GetRawText() : null;

    /// <summary>Tells whether a value can be stored as an object: null, an object or an empty array.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it can.</returns>
    public static bool IsObjectOrEmpty(JsonElement? value) =>
        value is null or { ValueKind: JsonValueKind.Undefined or JsonValueKind.Null or JsonValueKind.Object }
        || (value is { ValueKind: JsonValueKind.Array } array && array.GetArrayLength() == 0);
}
