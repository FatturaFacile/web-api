// <copyright file="JsonShapes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Reads the loose JSON of the definitions (an empty list and an empty object are the same, as in PHP).</summary>
public static class JsonShapes
{
    /// <summary>A property of an object.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The property.</param>
    /// <returns>The value; <see langword="null"/> when absent or null.</returns>
    public static JsonElement? Property(JsonElement? source, string name) =>
        source is { ValueKind: JsonValueKind.Object } element
        && element.TryGetProperty(name, out var value)
        && value.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined)
            ? value
            : null;

    /// <summary>A text value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text; <see langword="null"/> when it is not a text.</returns>
    public static string? Text(JsonElement? value) => value is { ValueKind: JsonValueKind.String } element ? element.GetString() : null;

    /// <summary>The items of a list.</summary>
    /// <param name="value">The value.</param>
    /// <returns>No item when absent; <see langword="null"/> when it is not a list.</returns>
    public static IReadOnlyList<JsonElement>? Items(JsonElement? value) => value switch
    {
        null => [],
        { ValueKind: JsonValueKind.Array } list => ArrayItems(list),
        { ValueKind: JsonValueKind.Object } map when !HasMembers(map) => [],
        _ => null,
    };

    /// <summary>Whether the value holds anything.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="false"/> when absent, null or an empty list or object.</returns>
    public static bool IsEmpty(JsonElement? value) => value switch
    {
        null => true,
        { ValueKind: JsonValueKind.Null or JsonValueKind.Undefined } => true,
        { ValueKind: JsonValueKind.Array } list => list.GetArrayLength() == 0,
        { ValueKind: JsonValueKind.Object } map => !HasMembers(map),
        { ValueKind: JsonValueKind.String } text => text.GetString()?.Length == 0,
        _ => false,
    };

    private static JsonElement[] ArrayItems(JsonElement list)
    {
        using var items = list.EnumerateArray();
        return [.. items];
    }

    private static bool HasMembers(JsonElement map)
    {
        using var members = map.EnumerateObject();
        return members.MoveNext();
    }
}
