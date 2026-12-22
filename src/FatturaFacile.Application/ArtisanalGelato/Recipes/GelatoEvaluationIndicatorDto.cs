// <copyright file="GelatoEvaluationIndicatorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Traffic-light evaluation of a single balancing metric.
/// </summary>
public sealed record GelatoEvaluationIndicatorDto
{
    /// <summary>Gets or initializes the metric value.</summary>
    [JsonPropertyName("value")]
    public decimal Value { get; init; }

    /// <summary>Gets or initializes the optimal band minimum.</summary>
    [JsonPropertyName("min")]
    public decimal Min { get; init; }

    /// <summary>Gets or initializes the optimal band maximum.</summary>
    [JsonPropertyName("max")]
    public decimal Max { get; init; }

    /// <summary>Gets or initializes the indicator status ("OPTIMAL", "WARNING", "OUT_OF_RANGE").</summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = "OPTIMAL";

    /// <summary>Gets or initializes the diagnostic code (e.g. "POD_OK", "SLNG_LACTOSE").</summary>
    [JsonPropertyName("diagnostic")]
    public string Diagnostic { get; init; } = string.Empty;
}
