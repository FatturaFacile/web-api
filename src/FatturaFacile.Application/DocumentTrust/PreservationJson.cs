// <copyright file="PreservationJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Reads and writes the JSON columns of the preservation archive, with snake_case names.</summary>
public static class PreservationJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes a value as JSON.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The JSON text.</returns>
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);

    /// <summary>Reads the list of files of a disposal.</summary>
    /// <param name="json">The JSON array.</param>
    /// <returns>The files; none when the text is not a list of files.</returns>
    public static IReadOnlyList<DisposalFileDto> ReadFiles(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<DisposalFileDto>>(json, Options) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Reads a JSON object kept in a column.</summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The value; an empty object when the text is not JSON.</returns>
    public static JsonElement ReadObject(string? json)
    {
        try
        {
            using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            using var empty = JsonDocument.Parse("{}");
            return empty.RootElement.Clone();
        }
    }
}
