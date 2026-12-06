// <copyright file="SbcJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Sales.BoundedContext;

/// <summary>
/// Reads and writes the free-form JSON structures of the sales bounded context (tier rules, bill of materials, journeys, line
/// lists) the way the Laravel handlers do: PHP casts loosely, so a missing or unreadable number counts as the fallback.
/// </summary>
public static class SbcJson
{
    /// <summary>
    /// Gets the raw JSON text of a structure, or <see langword="null"/> when the structure is absent.
    /// </summary>
    /// <param name="value">The structure.</param>
    /// <returns>The JSON text.</returns>
    public static string? Raw(JsonElement? value) =>
        value is { ValueKind: not JsonValueKind.Null and not JsonValueKind.Undefined } element ? element.GetRawText() : null;

    /// <summary>
    /// Tells whether a structure is an array or an object that holds something (PHP "is_array" and not empty).
    /// </summary>
    /// <param name="value">The structure.</param>
    /// <returns><see langword="true"/> when the structure has items.</returns>
    public static bool HasItems(JsonElement? value) =>
        value is { ValueKind: JsonValueKind.Array or JsonValueKind.Object } element && Items(element).Any();

    /// <summary>
    /// Enumerates the items of an array or the values of an object (PHP iterates both the same way).
    /// </summary>
    /// <param name="value">The structure.</param>
    /// <returns>The items.</returns>
    public static IEnumerable<JsonElement> Items(JsonElement value)
    {
        var items = new List<JsonElement>();
#pragma warning disable IDISP004 // The enumerators of a JsonElement are structs that the framework disposes while it enumerates.
        if (value.ValueKind == JsonValueKind.Array)
        {
            items.AddRange(value.EnumerateArray());
        }
        else if (value.ValueKind == JsonValueKind.Object)
        {
            items.AddRange(value.EnumerateObject().Select(property => property.Value));
        }
#pragma warning restore IDISP004

        return items;
    }

    /// <summary>
    /// Reads a number of an item as PHP would cast it; the fallback replaces a missing, null or unreadable value.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="property">The property name.</param>
    /// <param name="fallback">The value to use when the property holds no number.</param>
    /// <returns>The number.</returns>
    public static decimal Number(JsonElement item, string property, decimal fallback) => TryNumber(item, property) ?? fallback;

    /// <summary>
    /// Reads a number of an item, or <see langword="null"/> when the property is missing, null or not a number.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="property">The property name.</param>
    /// <returns>The number, if any.</returns>
    public static decimal? TryNumber(JsonElement item, string property) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty(property, out var value) ? ReadNumber(value) : null;

    /// <summary>
    /// Reads a text property of an object, or <see langword="null"/> when it is missing or not a string.
    /// </summary>
    /// <param name="item">The object.</param>
    /// <param name="property">The property name.</param>
    /// <returns>The text, if any.</returns>
    public static string? Text(JsonElement? item, string property) =>
        item is { ValueKind: JsonValueKind.Object } element && element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    /// <summary>
    /// Builds a JSON array from nodes.
    /// </summary>
    /// <param name="items">The nodes.</param>
    /// <returns>The array.</returns>
    public static JsonArray ArrayOf(IEnumerable<JsonNode?> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var array = new JsonArray();
        foreach (var item in items)
        {
            array.Add(item);
        }

        return array;
    }

    /// <summary>
    /// Formats a time for the audit logs, as an ISO 8601 UTC time.
    /// </summary>
    /// <param name="time">The time.</param>
    /// <returns>The text.</returns>
    public static string Stamp(DateTime time) => time.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    /// <summary>
    /// Serializes a JSON node; a null node gives <see langword="null"/>.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <returns>The JSON text.</returns>
    public static string? Write(JsonNode? node) => node?.ToJsonString();

    private static decimal? ReadNumber(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.Number => value.TryGetDecimal(out var number) ? number : null,
        JsonValueKind.String => decimal.TryParse(value.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) ? parsed : null,
        JsonValueKind.True => 1m,
        JsonValueKind.Undefined => null,
        JsonValueKind.Object => null,
        JsonValueKind.Array => null,
        JsonValueKind.False => null,
        JsonValueKind.Null => null,
        _ => null,
    };
}
