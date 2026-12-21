// <copyright file="ArtisanalGelatoJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ArtisanalGelato;

/// <summary>
/// JSON serialization and deserialization helpers for artisanal gelato entity columns.
/// </summary>
public static class ArtisanalGelatoJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>Serializes a value to JSON.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value to serialize.</param>
    /// <returns>The JSON string.</returns>
    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options);

    /// <summary>Parses a JSON object into a string dictionary.</summary>
    /// <param name="json">The raw JSON string.</param>
    /// <returns>The dictionary, or an empty dictionary when null/empty.</returns>
    public static IReadOnlyDictionary<string, string> ReadStringMap(string? json) =>
        string.IsNullOrWhiteSpace(json)
            ? [with(StringComparer.Ordinal)]
            : JsonSerializer.Deserialize<Dictionary<string, string>>(json, Options)
                ?? [with(StringComparer.Ordinal)];

    /// <summary>Parses a JSON array into a list of strings.</summary>
    /// <param name="json">The raw JSON string.</param>
    /// <returns>The list of strings.</returns>
    public static IReadOnlyList<string> ReadStringList(string? json) =>
        string.IsNullOrWhiteSpace(json)
            ? []
            : JsonSerializer.Deserialize<List<string>>(json, Options) ?? [];

    /// <summary>Parses a JSON array into a list of typed items.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="json">The raw JSON string.</param>
    /// <returns>The list of items.</returns>
    public static IReadOnlyList<T> ReadList<T>(string? json) =>
        string.IsNullOrWhiteSpace(json)
            ? []
            : JsonSerializer.Deserialize<List<T>>(json, Options) ?? [];

    /// <summary>Parses an optional JSON string into a nullable <see cref="JsonElement"/>.</summary>
    /// <param name="json">The raw JSON string.</param>
    /// <returns>The cloned <see cref="JsonElement"/>, or <see langword="null"/>.</returns>
    public static JsonElement? ReadElement(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.Clone();
    }
}
