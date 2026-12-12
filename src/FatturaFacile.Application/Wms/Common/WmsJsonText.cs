// <copyright file="WmsJsonText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Wms.Common;

/// <summary>
/// Moves the structured WMS settings between their JSON text in the database and the objects of the API.
/// </summary>
public static class WmsJsonText
{
    /// <summary>Writes a validated object as the text to store.</summary>
    /// <param name="value">The object (an empty array is the empty object), or null.</param>
    /// <returns>The JSON text, or null.</returns>
    public static string? FromObject(JsonElement? value) => value is null ? null : ObjectText(value.Value);

    /// <summary>Writes a list of texts as the JSON text to store.</summary>
    /// <param name="values">The texts, or null.</param>
    /// <returns>The JSON text, or null.</returns>
    public static string? FromList(IReadOnlyList<string>? values) => values is null ? null : JsonSerializer.Serialize(values);

    /// <summary>Reads a stored text as an object.</summary>
    /// <param name="text">The JSON text.</param>
    /// <returns>The object; the empty object when nothing is stored or the text is not an object.</returns>
    public static JsonObject ToObject(string? text) =>
        Parse(text) as JsonObject ?? [];

    /// <summary>Reads a stored text as a list of texts.</summary>
    /// <param name="text">The JSON text.</param>
    /// <returns>The texts; empty when nothing is stored.</returns>
    public static IReadOnlyList<string> ToList(string? text) =>
        Parse(text) is JsonArray array ? [.. array.Select(item => item?.ToString() ?? string.Empty)] : [];

    /// <summary>Reads a stored text as a list of texts, telling nothing stored from an empty list.</summary>
    /// <param name="text">The JSON text.</param>
    /// <returns>The texts, or null when nothing is stored.</returns>
    public static IReadOnlyList<string>? ToOptionalList(string? text) =>
        string.IsNullOrEmpty(text) ? null : ToList(text);

    private static string ObjectText(JsonElement element) => element.ValueKind == JsonValueKind.Object ? element.GetRawText() : "{}";

    private static JsonNode? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        try
        {
            return JsonNode.Parse(text);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
