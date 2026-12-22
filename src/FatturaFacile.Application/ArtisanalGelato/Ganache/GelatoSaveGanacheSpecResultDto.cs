// <copyright file="GelatoSaveGanacheSpecResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Response payload for "PUT /api/v1/gelato/recipes/{id}/ganache-spec".
/// </summary>
public sealed record GelatoSaveGanacheSpecResultDto
{
    /// <summary>Gets or initializes the persisted ganache specification.</summary>
    [JsonPropertyName("spec")]
    public GelatoGanacheSpecDto Spec { get; init; } = new();

    /// <summary>Gets or initializes the Norrish water activity calculation.</summary>
    [JsonPropertyName("calculation")]
    public GanacheCalculationDto Calculation { get; init; } =
        new(0m, 0m, 0, "low", new Dictionary<string, decimal>(StringComparer.Ordinal));

    /// <summary>Gets or initializes the tempering validation result, when measured temperatures were provided.</summary>
    [JsonPropertyName("tempering")]
    public GelatoTemperingValidationDto? Tempering { get; init; }
}
