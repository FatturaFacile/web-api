// <copyright file="ConstructionMinimumWages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Converts the minimum wages of a construction agreement between the nested dictionary and the JSON text stored in the row.</summary>
public static class ConstructionMinimumWages
{
    /// <summary>The name of the monthly figure.</summary>
    public const string Monthly = "monthly";

    /// <summary>The name of the hourly figure.</summary>
    public const string Hourly = "hourly";

    /// <summary>Reads the stored text.</summary>
    /// <param name="json">The stored JSON object.</param>
    /// <returns>The figures by level, category and kind; empty when the text is blank or damaged.</returns>
    public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, decimal>>> Read(string? json)
    {
        var empty = new Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, decimal>>>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(json))
        {
            return empty;
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, Dictionary<string, decimal>>>>(json);
            return parsed is null
                ? empty
                : parsed.ToDictionary(
                    level => level.Key,
                    level => (IReadOnlyDictionary<string, IReadOnlyDictionary<string, decimal>>)level.Value.ToDictionary(
                        category => category.Key,
                        category => (IReadOnlyDictionary<string, decimal>)category.Value,
                        StringComparer.Ordinal),
                    StringComparer.Ordinal);
        }
        catch (JsonException)
        {
            return empty;
        }
    }

    /// <summary>Writes the figures as the text to store, ordered by name.</summary>
    /// <param name="wages">The figures sent by the client.</param>
    /// <returns>The JSON object.</returns>
    public static string Write(IReadOnlyDictionary<string, IReadOnlyDictionary<string, WageMinimumInput>> wages)
    {
        ArgumentNullException.ThrowIfNull(wages);
        var ordered = wages.OrderBy(level => level.Key, StringComparer.Ordinal).ToDictionary(
            level => level.Key,
            level => level.Value.OrderBy(category => category.Key, StringComparer.Ordinal).ToDictionary(
                category => category.Key,
                category => new Dictionary<string, decimal>(StringComparer.Ordinal)
                {
                    [Monthly] = category.Value.Monthly.Value!.Value,
                    [Hourly] = category.Value.Hourly.Value!.Value,
                },
                StringComparer.Ordinal),
            StringComparer.Ordinal);
        return JsonSerializer.Serialize(ordered);
    }
}
