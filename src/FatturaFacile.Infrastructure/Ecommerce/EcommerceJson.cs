// <copyright file="EcommerceJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// Reads the loosely typed JSON of the shop APIs, which send numbers as strings and empty arrays for missing objects.
/// </summary>
internal static class EcommerceJson
{
    /// <summary>Gets a property of an object.</summary>
    /// <param name="node">The object, or null.</param>
    /// <param name="name">The property.</param>
    /// <returns>The value, or null when the node is not an object or has no such property.</returns>
    public static JsonNode? Get(JsonNode? node, string name) => node is JsonObject obj ? obj[name] : null;

    /// <summary>Gets an object; anything else is an empty object.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The object.</returns>
    public static JsonObject Obj(JsonNode? node) => node as JsonObject ?? [];

    /// <summary>Gets the items of an array; anything else is an empty list.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The items.</returns>
    public static IReadOnlyList<JsonNode?> Items(JsonNode? node) => node is JsonArray array ? [.. array] : [];

    /// <summary>Gets a value as text: a string as is, a number or boolean in invariant form, anything else empty.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The text.</returns>
    public static string Str(JsonNode? node) => node is JsonValue value ? ValueText(value) : string.Empty;

    /// <summary>Gets a value as text, or a fallback when it is missing or empty.</summary>
    /// <param name="node">The node.</param>
    /// <param name="fallback">The fallback.</param>
    /// <returns>The text.</returns>
    public static string StrOr(JsonNode? node, string fallback)
    {
        var text = Str(node);
        return text.Length > 0 ? text : fallback;
    }

    /// <summary>Gets a value as a number: a number as is, a numeric string parsed, anything else zero.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The number.</returns>
    public static decimal Dec(JsonNode? node) =>
        decimal.TryParse(Str(node), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : 0m;

    /// <summary>Tells whether a value is present the way PHP's empty() sees it: not null, not blank, not zero, not false.</summary>
    /// <param name="node">The node.</param>
    /// <returns><see langword="true"/> when the value is not empty.</returns>
    public static bool Filled(JsonNode? node)
    {
        var text = Str(node);
        return text.Length > 0 && !string.Equals(text, "0", StringComparison.Ordinal) && !string.Equals(text, "false", StringComparison.OrdinalIgnoreCase);
    }

    private static string ValueText(JsonValue value) =>
        value.TryGetValue<string>(out var text)
            ? text
            : Convert.ToString(value.GetValue<object>(), CultureInfo.InvariantCulture) ?? string.Empty;
}
