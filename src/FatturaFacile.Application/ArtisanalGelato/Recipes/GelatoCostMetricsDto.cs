// <copyright file="GelatoCostMetricsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Cost and yield breakdown of a balanced gelato mix.
/// </summary>
public sealed record GelatoCostMetricsDto
{
    /// <summary>Gets or initializes the cost per kilogram.</summary>
    [JsonPropertyName("cost_per_kg")]
    public decimal CostPerKg { get; init; }

    /// <summary>Gets or initializes the cost per gram.</summary>
    [JsonPropertyName("cost_per_gram")]
    public decimal CostPerGram { get; init; }

    /// <summary>Gets or initializes the total batch cost.</summary>
    [JsonPropertyName("batch_cost")]
    public decimal BatchCost { get; init; }

    /// <summary>Gets or initializes the liquid mix volume in liters.</summary>
    [JsonPropertyName("mix_litres")]
    public decimal MixLitres { get; init; }

    /// <summary>Gets or initializes the cost per liter of liquid mix.</summary>
    [JsonPropertyName("cost_per_litre_mix")]
    public decimal CostPerLitreMix { get; init; }

    /// <summary>Gets or initializes the finished gelato volume in liters.</summary>
    [JsonPropertyName("gelato_litres")]
    public decimal GelatoLitres { get; init; }

    /// <summary>Gets or initializes the cost per liter of finished gelato.</summary>
    [JsonPropertyName("cost_per_litre_gelato")]
    public decimal CostPerLitreGelato { get; init; }

    /// <summary>Gets or initializes the cost per tub.</summary>
    [JsonPropertyName("cost_per_tub")]
    public decimal CostPerTub { get; init; }

    /// <summary>Gets or initializes the cost per serving portion.</summary>
    [JsonPropertyName("cost_per_portion")]
    public decimal CostPerPortion { get; init; }

    /// <summary>Gets or initializes the number of portions per liter of finished gelato.</summary>
    [JsonPropertyName("portions_per_litre_gelato")]
    public decimal? PortionsPerLitreGelato { get; init; }
}
