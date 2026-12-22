// <copyright file="GelatoTemperingValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Validation outcome of a measured tempering curve against the reference chocolate curve.
/// </summary>
public sealed record GelatoTemperingValidationDto
{
    /// <summary>Gets or initializes a value indicating whether all stages are within range.</summary>
    [JsonPropertyName("valid")]
    public bool Valid { get; init; }

    /// <summary>Gets or initializes the per-stage validation results.</summary>
    [JsonPropertyName("stages")]
    public IReadOnlyDictionary<string, GelatoTemperingStageValidationDto> Stages { get; init; } =
        new Dictionary<string, GelatoTemperingStageValidationDto>(StringComparer.Ordinal);
}
