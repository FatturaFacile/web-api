// <copyright file="PayrollAnnualParameterJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Converts the figures of a country and year between the dictionary and the JSON text stored in the row.</summary>
public static class PayrollAnnualParameterJson
{
    /// <summary>Reads the stored text.</summary>
    /// <param name="json">The JSON object of numbers.</param>
    /// <returns>The figures by name; empty when the text is blank or damaged.</returns>
    public static IReadOnlyDictionary<string, decimal> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, decimal>(StringComparer.Ordinal);
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, decimal>>(json) ?? [with(StringComparer.Ordinal)];
        }
        catch (JsonException)
        {
            return new Dictionary<string, decimal>(StringComparer.Ordinal);
        }
    }

    /// <summary>Writes the figures as the text to store, ordered by name.</summary>
    /// <param name="parameters">The figures by name.</param>
    /// <returns>The JSON object of numbers.</returns>
    public static string Write(IReadOnlyDictionary<string, decimal> parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        var ordered = parameters.OrderBy(pair => pair.Key, StringComparer.Ordinal).ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        return JsonSerializer.Serialize(ordered);
    }
}
