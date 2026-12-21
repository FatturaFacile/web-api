// <copyright file="GelatoFreezingCurvePointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// A single temperature point on the recipe freezing curve.
/// </summary>
public sealed record GelatoFreezingCurvePointDto
{
    /// <summary>Gets or initializes the temperature in degrees Celsius.</summary>
    [JsonPropertyName("temperature_celsius")]
    public int TemperatureCelsius { get; init; }

    /// <summary>Gets or initializes the frozen fraction of freezable water (0..1).</summary>
    [JsonPropertyName("ice_fraction_of_freezable_water")]
    public decimal IceFractionOfFreezableWater { get; init; }

    /// <summary>Gets or initializes the frozen water percentage of total mix.</summary>
    [JsonPropertyName("frozen_water_percent")]
    public decimal FrozenWaterPercent { get; init; }

    /// <summary>Gets or initializes the unfrozen water percentage of total mix.</summary>
    [JsonPropertyName("unfrozen_water_percent")]
    public decimal UnfrozenWaterPercent { get; init; }
}
