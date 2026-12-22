// <copyright file="GelatoBalancingMetricsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Full physico-chemical balancing metrics for an artisanal gelato recipe.
/// </summary>
public sealed record GelatoBalancingMetricsDto
{
    /// <summary>Gets or initializes the total batch weight in grams.</summary>
    [JsonPropertyName("total_grams")]
    public decimal TotalGrams { get; init; }

    /// <summary>Gets or initializes the calculated POD index per 1,000 g.</summary>
    [JsonPropertyName("pod")]
    public decimal Pod { get; init; }

    /// <summary>Gets or initializes the calculated PAC index per 1,000 g (including milk salts).</summary>
    [JsonPropertyName("pac")]
    public decimal Pac { get; init; }

    /// <summary>Gets or initializes the PAC contribution from SLNG milk salts.</summary>
    [JsonPropertyName("pac_milk_salts")]
    public decimal PacMilkSalts { get; init; }

    /// <summary>Gets or initializes the milk fat percentage.</summary>
    [JsonPropertyName("milk_fat_percent")]
    public decimal MilkFatPercent { get; init; }

    /// <summary>Gets or initializes the non-milk fat percentage.</summary>
    [JsonPropertyName("other_fat_percent")]
    public decimal OtherFatPercent { get; init; }

    /// <summary>Gets or initializes the total fat percentage.</summary>
    [JsonPropertyName("total_fat_percent")]
    public decimal TotalFatPercent { get; init; }

    /// <summary>Gets or initializes the SLNG percentage.</summary>
    [JsonPropertyName("slng_percent")]
    public decimal SlngPercent { get; init; }

    /// <summary>Gets or initializes the maximum safe SLNG threshold before lactose crystallization.</summary>
    [JsonPropertyName("slng_max_safe_threshold")]
    public decimal SlngMaxSafeThreshold { get; init; }

    /// <summary>Gets or initializes the non-fat, non-SLNG solids percentage.</summary>
    [JsonPropertyName("other_solids_percent")]
    public decimal OtherSolidsPercent { get; init; }

    /// <summary>Gets or initializes the total solids percentage.</summary>
    [JsonPropertyName("total_solids_percent")]
    public decimal TotalSolidsPercent { get; init; }

    /// <summary>Gets or initializes the water percentage.</summary>
    [JsonPropertyName("water_percent")]
    public decimal WaterPercent { get; init; }

    /// <summary>Gets or initializes the bound (unfreezable) water percentage.</summary>
    [JsonPropertyName("bound_water_percent")]
    public decimal BoundWaterPercent { get; init; }

    /// <summary>Gets or initializes the freezable water percentage.</summary>
    [JsonPropertyName("freezable_water_percent")]
    public decimal FreezableWaterPercent { get; init; }

    /// <summary>Gets or initializes the initial freezing point in degrees Celsius.</summary>
    [JsonPropertyName("freezing_point_celsius")]
    public decimal FreezingPointCelsius { get; init; }

    /// <summary>Gets or initializes the ideal serving temperature in degrees Celsius.</summary>
    [JsonPropertyName("ideal_serving_temp_celsius")]
    public decimal IdealServingTempCelsius { get; init; }

    /// <summary>Gets or initializes the freezing curve points from -10 °C to -18 °C.</summary>
    [JsonPropertyName("freezing_curve")]
    public IReadOnlyList<GelatoFreezingCurvePointDto> FreezingCurve { get; init; } = [];

    /// <summary>Gets or initializes the lactose crystallization risk assessment.</summary>
    [JsonPropertyName("lactose_risk")]
    public GelatoLactoseRiskDto LactoseRisk { get; init; } = new();

    /// <summary>Gets or initializes the overrun percentage.</summary>
    [JsonPropertyName("overrun_percent")]
    public decimal OverrunPercent { get; init; }

    /// <summary>Gets or initializes the cost breakdown.</summary>
    [JsonPropertyName("cost")]
    public GelatoCostMetricsDto Cost { get; init; } = new();

    /// <summary>Gets or initializes the traffic-light band evaluation.</summary>
    [JsonPropertyName("evaluation")]
    public GelatoEvaluationDto Evaluation { get; init; } = new();
}
