// <copyright file="DunningJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Encodings.Web;
using System.Text.Json;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>Reads and writes the JSON columns of the dossiers, the exclusions and the payment plans (snake_case, like the Laravel arrays).</summary>
public static class DunningJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>Writes a value as JSON.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The JSON.</returns>
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);

    /// <summary>Reads a value from JSON.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="json">The JSON; <see langword="null"/>, blank or malformed gives <see langword="null"/>.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    public static T? Read<T>(string? json)
        where T : class
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(json, Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Reads a JSON list of identifiers.</summary>
    /// <param name="json">The JSON list.</param>
    /// <returns>The identifiers; empty when there is none.</returns>
    public static IReadOnlyList<Guid> Ids(string? json) => Read<List<Guid>>(json) ?? [];
}
