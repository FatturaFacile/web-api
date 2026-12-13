// <copyright file="ScanValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Shorthand for the named values of feedback texts and step data.
/// </summary>
public static class ScanValues
{
    /// <summary>Builds a map of named values.</summary>
    /// <param name="values">The pairs.</param>
    /// <returns>The map.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Callers add members to the response body.")]
    public static Dictionary<string, object?> Of(params (string Key, object? Value)[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);
    }
}
