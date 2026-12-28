// <copyright file="BeekeepingJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The JSON columns of the beekeeping entities.
/// </summary>
public static class BeekeepingJson
{
    /// <summary>Reads a JSON array of strings.</summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The values; empty when there is no text.</returns>
    public static IReadOnlyList<string> ReadStrings(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<string>>(json) ?? [];

    /// <summary>Writes a JSON array of strings.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The JSON text.</returns>
    public static string WriteStrings(IReadOnlyList<string> values) => JsonSerializer.Serialize(values);
}
