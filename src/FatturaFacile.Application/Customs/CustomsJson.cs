// <copyright file="CustomsJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Customs;

/// <summary>Reads and writes the JSON columns of the declarations.</summary>
public static class CustomsJson
{
    /// <summary>Writes a list; an empty one is not stored.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The values.</param>
    /// <returns>The JSON text, or <see langword="null"/>.</returns>
    public static string? Write<T>(IReadOnlyList<T>? values) =>
        values is { Count: > 0 } ? JsonSerializer.Serialize(values) : null;

    /// <summary>Reads a list.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="json">The JSON text.</param>
    /// <returns>The values, empty when there is no text.</returns>
    public static IReadOnlyList<T> Read<T>(string? json) =>
        string.IsNullOrEmpty(json) ? [] : JsonSerializer.Deserialize<List<T>>(json) ?? [];
}
