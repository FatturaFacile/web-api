// <copyright file="GanacheCalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Result of the Norrish water activity and shelf life calculation for a ganache or filling.
/// </summary>
/// <param name="WaterPercent">The total water percentage of the mix.</param>
/// <param name="WaterActivity">The calculated water activity ("a_w", 0 to 1).</param>
/// <param name="ShelfLifeDays">The estimated shelf life in days.</param>
/// <param name="RiskBand">The microbial risk band ("stable", "low", "moderate", "elevated", "high", "critical").</param>
/// <param name="SoluteGrams">The dissolved solute weights in grams by solute class.</param>
public sealed record GanacheCalculationDto(
    [property: JsonPropertyName("water_percent")] decimal WaterPercent,
    [property: JsonPropertyName("water_activity")] decimal WaterActivity,
    [property: JsonPropertyName("shelf_life_days")] int ShelfLifeDays,
    [property: JsonPropertyName("risk_band")] string RiskBand,
    [property: JsonPropertyName("solute_grams")] IReadOnlyDictionary<string, decimal> SoluteGrams);
