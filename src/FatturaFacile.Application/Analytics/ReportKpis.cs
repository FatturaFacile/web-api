// <copyright file="ReportKpis.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Analytics;

/// <summary>The stored list of indicators of a saved report.</summary>
public static class ReportKpis
{
    /// <summary>Writes the keys.</summary>
    /// <param name="keys">The keys.</param>
    /// <returns>The JSON array.</returns>
    public static string Write(IReadOnlyList<string> keys) => JsonSerializer.Serialize(keys);

    /// <summary>Reads the keys.</summary>
    /// <param name="json">The JSON array.</param>
    /// <returns>The keys.</returns>
    public static IReadOnlyList<string> Read(string json) => JsonSerializer.Deserialize<string[]>(json) ?? [];
}
