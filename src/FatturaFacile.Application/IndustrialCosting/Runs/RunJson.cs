// <copyright file="RunJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Stores the audit trail of a run as snake case JSON.</summary>
public static class RunJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes a value.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The JSON.</returns>
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);

    /// <summary>Reads a stored value.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="json">The JSON.</param>
    /// <returns>The value, or the default when nothing is stored.</returns>
    public static T? Read<T>(string? json) => string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize<T>(json, Options);

    /// <summary>Reads a stored list.</summary>
    /// <typeparam name="T">The type of the rows.</typeparam>
    /// <param name="json">The JSON.</param>
    /// <returns>The rows.</returns>
    public static IReadOnlyList<T> ReadList<T>(string? json) => Read<IReadOnlyList<T>>(json) ?? [];
}
