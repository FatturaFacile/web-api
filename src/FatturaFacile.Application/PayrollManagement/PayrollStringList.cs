// <copyright file="PayrollStringList.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Reads and writes the lists of strings the payroll rows keep as JSON arrays.</summary>
public static class PayrollStringList
{
    /// <summary>Reads a JSON array of strings; anything else is an empty list.</summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The strings.</returns>
    public static IReadOnlyList<string> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Writes a list of strings as a JSON array.</summary>
    /// <param name="values">The strings.</param>
    /// <returns>The JSON text.</returns>
    public static string Write(IEnumerable<string> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return JsonSerializer.Serialize(values.ToList());
    }
}
