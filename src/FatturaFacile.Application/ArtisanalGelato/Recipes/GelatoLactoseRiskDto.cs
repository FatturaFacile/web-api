// <copyright file="GelatoLactoseRiskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Lactose sandiness guardrail assessment.
/// </summary>
public sealed record GelatoLactoseRiskDto
{
    /// <summary>Gets or initializes the risk status ("OK", "APPROACHING", "EXCEEDED").</summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = "OK";

    /// <summary>Gets or initializes the SLNG percentage.</summary>
    [JsonPropertyName("slng_percent")]
    public decimal SlngPercent { get; init; }

    /// <summary>Gets or initializes the maximum safe SLNG threshold.</summary>
    [JsonPropertyName("slng_max")]
    public decimal SlngMax { get; init; }

    /// <summary>Gets or initializes the safety margin (slng_max - slng_percent).</summary>
    [JsonPropertyName("margin")]
    public decimal Margin { get; init; }
}
