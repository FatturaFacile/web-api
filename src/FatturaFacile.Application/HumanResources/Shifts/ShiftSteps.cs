// <copyright file="ShiftSteps.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Reads and writes the steps of a shift sequence, stored as a JSON array of shift type identifiers and nulls.</summary>
public static class ShiftSteps
{
    /// <summary>Reads the steps.</summary>
    /// <param name="json">The stored JSON; empty or malformed text reads as no steps.</param>
    /// <returns>The steps, null for a free day.</returns>
    public static IReadOnlyList<Guid?> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<Guid?>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Writes the steps.</summary>
    /// <param name="steps">The steps, null for a free day.</param>
    /// <returns>The JSON text to store.</returns>
    public static string Write(IEnumerable<Guid?> steps)
    {
        ArgumentNullException.ThrowIfNull(steps);
        return JsonSerializer.Serialize(steps);
    }
}
