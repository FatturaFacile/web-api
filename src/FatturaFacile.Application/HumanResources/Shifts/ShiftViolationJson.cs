// <copyright file="ShiftViolationJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Reads and writes the findings of the working time rules kept on a publication, as a JSON array.</summary>
public static class ShiftViolationJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes the findings.</summary>
    /// <param name="violations">The findings.</param>
    /// <returns>The JSON text to store.</returns>
    public static string Write(IReadOnlyList<ShiftViolationDto> violations)
    {
        ArgumentNullException.ThrowIfNull(violations);
        return JsonSerializer.Serialize(violations, Options);
    }

    /// <summary>Reads the findings.</summary>
    /// <param name="json">The stored JSON; empty or malformed text reads as no findings.</param>
    /// <returns>The findings.</returns>
    public static IReadOnlyList<ShiftViolationDto> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<ShiftViolationDto>>(json, Options) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
