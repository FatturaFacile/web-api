// <copyright file="PlmJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Plm.Common;

/// <summary>Reads and writes the JSON columns.</summary>
public static class PlmJson
{
    /// <summary>Gets the options of the stored documents: the same names the API uses.</summary>
    public static JsonSerializerOptions Options { get; } = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Reads a stored document.</summary>
    /// <param name="json">The column value.</param>
    /// <returns>The document, or null.</returns>
    public static JsonElement? Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    /// <summary>Reads a stored list, empty when the column is empty.</summary>
    /// <param name="json">The column value.</param>
    /// <returns>The list.</returns>
    public static JsonElement ReadList(string? json) => Read(json) ?? Read("[]")!.Value;

    /// <summary>Writes a document of a request.</summary>
    /// <param name="value">The document.</param>
    /// <returns>The column value.</returns>
    public static string? Write(JsonElement? value) => value?.GetRawText();

    /// <summary>Says whether a stored list or object has content.</summary>
    /// <param name="json">The column value.</param>
    /// <returns>True when it has entries.</returns>
    public static bool HasEntries(string? json) => Read(json) switch
    {
        { ValueKind: JsonValueKind.Array } list => list.GetArrayLength() > 0,
        { ValueKind: JsonValueKind.Object } map => map.GetPropertyCount() > 0,
        _ => false,
    };
}
