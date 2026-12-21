// <copyright file="GelatoGanacheSpecDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Persisted chocolate ganache specification DTO.
/// </summary>
public sealed record GelatoGanacheSpecDto
{
    /// <summary>Gets or initializes the identifier.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the owning recipe identifier.</summary>
    [JsonPropertyName("recipe_id")]
    public Guid RecipeId { get; init; }

    /// <summary>Gets or initializes the chocolate type ("dark", "milk", "white").</summary>
    [JsonPropertyName("chocolate_type")]
    public string ChocolateType { get; init; } = string.Empty;

    /// <summary>Gets or initializes the cocoa butter percentage.</summary>
    [JsonPropertyName("cocoa_butter_percent")]
    public decimal CocoaButterPercent { get; init; }

    /// <summary>Gets or initializes the cocoa mass percentage.</summary>
    [JsonPropertyName("cocoa_mass_percent")]
    public decimal CocoaMassPercent { get; init; }

    /// <summary>Gets or initializes the water percentage.</summary>
    [JsonPropertyName("water_percent")]
    public decimal WaterPercent { get; init; }

    /// <summary>Gets or initializes the calculated Norrish water activity.</summary>
    [JsonPropertyName("water_activity")]
    public decimal WaterActivity { get; init; }

    /// <summary>Gets or initializes the estimated shelf life in days.</summary>
    [JsonPropertyName("shelf_life_days")]
    public int ShelfLifeDays { get; init; }

    /// <summary>Gets or initializes the microbial risk band.</summary>
    [JsonPropertyName("risk_band")]
    public string RiskBand { get; init; } = string.Empty;

    /// <summary>Gets or initializes the tempering curve JSON payload.</summary>
    [JsonPropertyName("tempering_curve")]
    public JsonElement? TemperingCurve { get; init; }
}
