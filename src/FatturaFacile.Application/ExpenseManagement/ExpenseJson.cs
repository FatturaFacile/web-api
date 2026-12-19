// <copyright file="ExpenseJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Reads the JSON columns of the expense tables.</summary>
public static class ExpenseJson
{
    /// <summary>Reads the addresses of a JSON array.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The addresses; none when the JSON is empty or malformed.</returns>
    public static IReadOnlyList<string> Addresses(string? json)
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

    /// <summary>Reads the warnings of a per-diem allowance.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The warnings.</returns>
    public static IReadOnlyList<ExpensePerDiemWarning> Warnings(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<ExpensePerDiemWarning>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Reads the details of a history entry.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The details.</returns>
    public static IReadOnlyDictionary<string, JsonElement> Payload(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return NoPayload();
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json) ?? NoPayload();
        }
        catch (JsonException)
        {
            return NoPayload();
        }
    }

    private static Dictionary<string, JsonElement> NoPayload() => [with(StringComparer.Ordinal)];
}
