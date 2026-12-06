// <copyright file="InvoiceMatchJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Writes the arrays and objects a matching run stores as JSON text (Laravel "array" casts).
/// </summary>
public static class InvoiceMatchJson
{
    /// <summary>
    /// Writes a list of texts as a JSON array.
    /// </summary>
    /// <param name="values">The texts.</param>
    /// <returns>The JSON array.</returns>
    public static string Array(IEnumerable<string> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return JsonSerializer.Serialize(values);
    }

    /// <summary>
    /// Writes the tolerances of a run as a JSON array of objects.
    /// </summary>
    /// <param name="tolerances">The tolerances.</param>
    /// <returns>The JSON array.</returns>
    public static string Snapshot(IEnumerable<MatchTolerance> tolerances)
    {
        ArgumentNullException.ThrowIfNull(tolerances);
        return JsonSerializer.Serialize(tolerances.Select(t => t.ToSnapshot()));
    }

    /// <summary>
    /// Writes a context as a JSON object; an empty context is the empty array, as the Laravel arrays encode.
    /// </summary>
    /// <param name="values">The context.</param>
    /// <returns>The JSON text.</returns>
    public static string Details(IReadOnlyDictionary<string, object?> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return values.Count == 0 ? "[]" : JsonSerializer.Serialize(values);
    }
}
