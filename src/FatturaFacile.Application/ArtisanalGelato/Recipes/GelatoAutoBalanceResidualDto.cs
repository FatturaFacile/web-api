// <copyright file="GelatoAutoBalanceResidualDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Residual report for a single auto-balance target.
/// </summary>
public sealed record GelatoAutoBalanceResidualDto
{
    /// <summary>Gets or initializes the requested target value.</summary>
    [JsonPropertyName("target")]
    public decimal Target { get; init; }

    /// <summary>Gets or initializes the achieved value.</summary>
    [JsonPropertyName("achieved")]
    public decimal Achieved { get; init; }

    /// <summary>Gets or initializes the signed residual (achieved - target).</summary>
    [JsonPropertyName("residual")]
    public decimal Residual { get; init; }

    /// <summary>Gets or initializes a value indicating whether the target was met within tolerance.</summary>
    [JsonPropertyName("met")]
    public bool Met { get; init; }
}
