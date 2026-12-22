// <copyright file="GelatoEvaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Traffic-light evaluation of balancing metrics against category optimal bands.
/// </summary>
public sealed record GelatoEvaluationDto
{
    /// <summary>Gets or initializes the overall status ("OPTIMAL", "WARNING", "OUT_OF_RANGE").</summary>
    [JsonPropertyName("overall")]
    public string Overall { get; init; } = "OPTIMAL";

    /// <summary>Gets or initializes the per-metric evaluation indicators.</summary>
    [JsonPropertyName("indicators")]
    public IReadOnlyDictionary<string, GelatoEvaluationIndicatorDto> Indicators { get; init; } =
        new Dictionary<string, GelatoEvaluationIndicatorDto>(StringComparer.Ordinal);
}
