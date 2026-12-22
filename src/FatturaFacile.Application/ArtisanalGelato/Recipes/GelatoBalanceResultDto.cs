// <copyright file="GelatoBalanceResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Response payload for "POST /api/v1/gelato/recipes/balance" in either "preview" or "auto_balance" mode.
/// </summary>
public sealed record GelatoBalanceResultDto
{
    /// <summary>Gets or initializes the mode ("preview" or "auto_balance").</summary>
    [JsonPropertyName("mode")]
    public string Mode { get; init; } = "preview";

    /// <summary>Gets or initializes the metrics in preview mode.</summary>
    [JsonPropertyName("metrics")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GelatoBalancingMetricsDto? Metrics { get; init; }

    /// <summary>Gets or initializes the solver status ("EXACT" or "CLOSEST_FEASIBLE") in auto_balance mode.</summary>
    [JsonPropertyName("status")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Status { get; init; }

    /// <summary>Gets or initializes the solved ingredient weights in grams keyed by ingredient ID in auto_balance mode.</summary>
    [JsonPropertyName("weights")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<Guid, decimal>? Weights { get; init; }

    /// <summary>Gets or initializes the achieved balancing metrics in auto_balance mode.</summary>
    [JsonPropertyName("achieved")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GelatoBalancingMetricsDto? Achieved { get; init; }

    /// <summary>Gets or initializes the per-target residuals in auto_balance mode.</summary>
    [JsonPropertyName("residuals")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, GelatoAutoBalanceResidualDto>? Residuals { get; init; }

    /// <summary>Gets or initializes whether the lactose guardrail ceiling was applied in auto_balance mode.</summary>
    [JsonPropertyName("slng_guard_applied")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SlngGuardApplied { get; init; }
}
