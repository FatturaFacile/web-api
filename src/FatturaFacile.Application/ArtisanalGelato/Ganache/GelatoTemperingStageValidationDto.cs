// <copyright file="GelatoTemperingStageValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Validation outcome for a single chocolate tempering stage ("melt", "cool", or "work").
/// </summary>
public sealed record GelatoTemperingStageValidationDto
{
    /// <summary>Gets or initializes the measured temperature in °C.</summary>
    [JsonPropertyName("value")]
    public decimal Value { get; init; }

    /// <summary>Gets or initializes the minimum reference temperature in °C.</summary>
    [JsonPropertyName("min")]
    public decimal Min { get; init; }

    /// <summary>Gets or initializes the maximum reference temperature in °C.</summary>
    [JsonPropertyName("max")]
    public decimal Max { get; init; }

    /// <summary>Gets or initializes a value indicating whether the measured temperature is within range.</summary>
    [JsonPropertyName("ok")]
    public bool Ok { get; init; }
}
