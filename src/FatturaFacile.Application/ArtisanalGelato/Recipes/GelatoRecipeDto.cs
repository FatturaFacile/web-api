// <copyright file="GelatoRecipeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Balanced gelato recipe DTO matching Laravel's "GelatoRecipeResource".
/// </summary>
public sealed record GelatoRecipeDto
{
    /// <summary>Gets or initializes the identifier.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the recipe code.</summary>
    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets or initializes the localized name map ("it", "de", "fr", "en").</summary>
    [JsonPropertyName("name")]
    public IReadOnlyDictionary<string, string> Name { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets or initializes the recipe category.</summary>
    [JsonPropertyName("category")]
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets or initializes the recipe kind.</summary>
    [JsonPropertyName("kind")]
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets or initializes the batch weight in grams.</summary>
    [JsonPropertyName("batch_weight_grams")]
    public decimal BatchWeightGrams { get; init; }

    /// <summary>Gets or initializes the serving portion weight in grams.</summary>
    [JsonPropertyName("serving_portion_grams")]
    public decimal ServingPortionGrams { get; init; }

    /// <summary>Gets or initializes the tub weight in grams.</summary>
    [JsonPropertyName("tub_weight_grams")]
    public decimal TubWeightGrams { get; init; }

    /// <summary>Gets or initializes a value indicating whether the recipe uses defrosted ingredients.</summary>
    [JsonPropertyName("is_defrosted")]
    public bool IsDefrosted { get; init; }

    /// <summary>Gets or initializes the calculated POD percentage.</summary>
    [JsonPropertyName("calculated_pod_percent")]
    public decimal CalculatedPodPercent { get; init; }

    /// <summary>Gets or initializes the calculated PAC index.</summary>
    [JsonPropertyName("calculated_pac_index")]
    public decimal CalculatedPacIndex { get; init; }

    /// <summary>Gets or initializes the milk fat percentage.</summary>
    [JsonPropertyName("milk_fat_percent")]
    public decimal MilkFatPercent { get; init; }

    /// <summary>Gets or initializes the non-milk fat percentage.</summary>
    [JsonPropertyName("other_fat_percent")]
    public decimal OtherFatPercent { get; init; }

    /// <summary>Gets or initializes the SLNG percentage.</summary>
    [JsonPropertyName("slng_percent")]
    public decimal SlngPercent { get; init; }

    /// <summary>Gets or initializes the maximum safe SLNG threshold.</summary>
    [JsonPropertyName("slng_max_safe_threshold")]
    public decimal SlngMaxSafeThreshold { get; init; }

    /// <summary>Gets or initializes the total solids percentage.</summary>
    [JsonPropertyName("total_solids_percent")]
    public decimal TotalSolidsPercent { get; init; }

    /// <summary>Gets or initializes the ideal serving temperature in degrees Celsius.</summary>
    [JsonPropertyName("ideal_serving_temp_celsius")]
    public decimal IdealServingTempCelsius { get; init; }

    /// <summary>Gets or initializes the overrun percentage.</summary>
    [JsonPropertyName("overrun_percent")]
    public decimal OverrunPercent { get; init; }

    /// <summary>Gets or initializes the food cost per kilogram.</summary>
    [JsonPropertyName("food_cost_per_kg")]
    public decimal FoodCostPerKg { get; init; }

    /// <summary>Gets or initializes the balancing metrics payload.</summary>
    [JsonPropertyName("metrics")]
    public JsonElement? Metrics { get; init; }

    /// <summary>Gets or initializes the allergen codes.</summary>
    [JsonPropertyName("allergens")]
    public IReadOnlyList<string>? Allergens { get; init; }

    /// <summary>Gets or initializes the dietary flags payload.</summary>
    [JsonPropertyName("dietary")]
    public JsonElement? Dietary { get; init; }

    /// <summary>Gets or initializes the recipe lines when loaded.</summary>
    [JsonPropertyName("lines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<GelatoRecipeLineDto>? Lines { get; init; }
}
