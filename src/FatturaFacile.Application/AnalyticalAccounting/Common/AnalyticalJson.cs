// <copyright file="AnalyticalJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>Reads and writes the JSON columns of the analytical accounting tables and the flags of the query string.</summary>
public static class AnalyticalJson
{
    private static readonly string[] OnValues = ["1", "true", "on", "yes"];

    /// <summary>Writes the names by locale of a center.</summary>
    /// <param name="names">The names, or null.</param>
    /// <returns>The JSON object, or null.</returns>
    public static string? WriteNames(IReadOnlyDictionary<string, string?>? names) =>
        names is null ? null : JsonSerializer.Serialize(names);

    /// <summary>Reads the names by locale of a center.</summary>
    /// <param name="json">The stored JSON object.</param>
    /// <returns>The names, or null when none were stored.</returns>
    public static IReadOnlyDictionary<string, string>? ReadNames(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        var values = JsonSerializer.Deserialize<Dictionary<string, string?>>(json);
        return values?.Where(pair => pair.Value is not null).ToDictionary(pair => pair.Key, pair => pair.Value!, StringComparer.Ordinal);
    }

    /// <summary>Writes the free metadata of a center.</summary>
    /// <param name="metadata">The metadata, or null.</param>
    /// <returns>The JSON text, or null.</returns>
    public static string? WriteMetadata(JsonElement? metadata) =>
        metadata is { } value ? value.GetRawText() : null;

    /// <summary>Reads the free metadata of a center.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The metadata, or null when none were stored.</returns>
    public static JsonElement? ReadMetadata(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.ValueKind == JsonValueKind.Null ? null : document.RootElement.Clone();
    }

    /// <summary>Reads a boolean flag the way Laravel "boolean()" does.</summary>
    /// <param name="text">The text ("1", "true", "on" or "yes" are true).</param>
    /// <returns>Whether the flag is on.</returns>
    public static bool IsOn(string? text) =>
        text is not null && OnValues.Contains(text, StringComparer.OrdinalIgnoreCase);
}
