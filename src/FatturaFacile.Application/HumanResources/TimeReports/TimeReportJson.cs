// <copyright file="TimeReportJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Reads back the JSON documents stored with the working time history.</summary>
public static class TimeReportJson
{
    /// <summary>Parses a stored document.</summary>
    /// <param name="json">The JSON, or null.</param>
    /// <returns>The document, or null when there is none.</returns>
    public static JsonElement? Parse(string? json) =>
        string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<JsonElement>(json);

    /// <summary>Reads the values of a stored object, with the types the history writes: text, whole numbers, booleans and nulls.</summary>
    /// <param name="json">The JSON, or null.</param>
    /// <returns>The values, or null when there are none.</returns>
    public static IReadOnlyDictionary<string, object?>? ToValues(string? json)
    {
        if (Parse(json) is not { ValueKind: JsonValueKind.Object } document)
        {
            return null;
        }

        var values = new Dictionary<string, object?>(StringComparer.Ordinal);
        using var properties = document.EnumerateObject();
        foreach (var property in properties)
        {
            values[property.Name] = property.Value.ValueKind switch
            {
                JsonValueKind.String => property.Value.GetString(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Number => property.Value.TryGetInt64(out var whole) ? (object)whole : property.Value.GetDecimal(),
                JsonValueKind.Null => null,
                JsonValueKind.Undefined or JsonValueKind.Object or JsonValueKind.Array => property.Value.GetRawText(),
                _ => property.Value.GetRawText(),
            };
        }

        return values;
    }
}
