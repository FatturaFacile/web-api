// <copyright file="PrintLayoutJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>Reads the loosely typed JSON of a layout schema the way PHP reads its arrays: a missing or null value is absent, a numeric string is a number.</summary>
public static class PrintLayoutJson
{
    /// <summary>Gets a property of a JSON object.</summary>
    /// <param name="source">The JSON value.</param>
    /// <param name="name">The property.</param>
    /// <returns>The value, or <see langword="null"/> when the source is not an object or the property is missing or null.</returns>
    public static JsonElement? Get(JsonElement source, string name) =>
        source.ValueKind == JsonValueKind.Object && source.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null ? value : null;

    /// <summary>Gets a property that is a string.</summary>
    /// <param name="source">The JSON object.</param>
    /// <param name="name">The property.</param>
    /// <returns>The string, or <see langword="null"/>.</returns>
    public static string? GetString(JsonElement source, string name) =>
        Get(source, name) is { ValueKind: JsonValueKind.String } value ? value.GetString() : null;

    /// <summary>Gets a property as text, the way a PHP string cast reads a scalar.</summary>
    /// <param name="source">The JSON object.</param>
    /// <param name="name">The property.</param>
    /// <returns>The text, empty for a missing or structured value.</returns>
    public static string GetText(JsonElement source, string name) => Get(source, name) is { } value ? Text(value) : string.Empty;

    /// <summary>Gets a property as a number.</summary>
    /// <param name="source">The JSON object.</param>
    /// <param name="name">The property.</param>
    /// <returns>The number, or <see langword="null"/> when the property is missing or not numeric.</returns>
    public static double? GetNumber(JsonElement source, string name) => Get(source, name) is { } value ? Number(value) : null;

    /// <summary>Reads a value as a number.</summary>
    /// <param name="value">The JSON value.</param>
    /// <returns>The number, or <see langword="null"/> when it is not numeric.</returns>
    public static double? Number(JsonElement value) => value.ValueKind == JsonValueKind.Number ? value.GetDouble() : ParseNumber(value);

    /// <summary>Reads a scalar as text.</summary>
    /// <param name="value">The JSON value.</param>
    /// <returns>The text, empty for a structured value.</returns>
    public static string Text(JsonElement value) => value.ValueKind == JsonValueKind.String ? value.GetString() ?? string.Empty : NumberOrFlagText(value);

    /// <summary>Gets the items of a JSON array.</summary>
    /// <param name="source">The JSON value.</param>
    /// <returns>The items; empty when the source is not an array.</returns>
    public static IReadOnlyList<JsonElement> Items(JsonElement source)
    {
        var items = new List<JsonElement>();
        if (source.ValueKind == JsonValueKind.Array)
        {
            using var enumerator = source.EnumerateArray();
            while (enumerator.MoveNext())
            {
                items.Add(enumerator.Current);
            }
        }

        return items;
    }

    /// <summary>Gets the objects of a JSON array.</summary>
    /// <param name="source">The JSON value.</param>
    /// <returns>The items that are objects; empty when the source is not an array.</returns>
    public static IReadOnlyList<JsonElement> Objects(JsonElement? source) =>
        source is { } array ? [.. Items(array).Where(item => item.ValueKind == JsonValueKind.Object)] : [];

    private static double? ParseNumber(JsonElement value) =>
        value.ValueKind == JsonValueKind.String && double.TryParse(value.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;

    private static string NumberOrFlagText(JsonElement value) => value.ValueKind == JsonValueKind.Number ? value.GetRawText() : FlagText(value);

    private static string FlagText(JsonElement value) => value.ValueKind == JsonValueKind.True ? "1" : string.Empty;
}
