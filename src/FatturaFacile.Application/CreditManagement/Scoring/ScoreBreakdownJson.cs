// <copyright file="ScoreBreakdownJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Stores the breakdown of a score as the JSON array of the Laravel column "credit_scores.breakdown".</summary>
public static class ScoreBreakdownJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes a breakdown.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The JSON array.</returns>
    public static string Write(IReadOnlyList<ScoreBreakdownLineDto> lines) => JsonSerializer.Serialize(lines, Options);

    /// <summary>Reads a stored breakdown.</summary>
    /// <param name="json">The JSON array.</param>
    /// <returns>The lines; none when the column is empty.</returns>
    public static IReadOnlyList<ScoreBreakdownLineDto> Read(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<ScoreBreakdownLineDto>>(json, Options) ?? [];
}
