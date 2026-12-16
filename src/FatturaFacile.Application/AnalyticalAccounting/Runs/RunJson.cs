// <copyright file="RunJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Reads and writes the JSON warnings stored on the runs and on their steps.</summary>
public static class RunJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes the warnings.</summary>
    /// <param name="warnings">The warnings.</param>
    /// <returns>The JSON array.</returns>
    public static string WriteWarnings(IReadOnlyList<RunWarning> warnings) =>
        JsonSerializer.Serialize(warnings, Options);

    /// <summary>Reads the warnings.</summary>
    /// <param name="json">The stored JSON array, or null.</param>
    /// <returns>The warnings; empty when none were stored.</returns>
    public static IReadOnlyList<RunWarning> ReadWarnings(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<RunWarning>>(json, Options) ?? [];
}
