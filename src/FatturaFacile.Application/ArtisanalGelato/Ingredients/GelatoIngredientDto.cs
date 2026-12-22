// <copyright file="GelatoIngredientDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Ingredients;

/// <summary>
/// Technical ingredient DTO matching Laravel's "GelatoIngredientResource".
/// </summary>
public sealed record GelatoIngredientDto
{
    /// <summary>Gets or initializes the identifier.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the owning tenant identifier, or <see langword="null"/> for global catalog items.</summary>
    [JsonPropertyName("tenant_id")]
    public Guid? TenantId { get; init; }

    /// <summary>Gets or initializes the ingredient code.</summary>
    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets or initializes the localized name map ("it", "de", "fr", "en").</summary>
    [JsonPropertyName("name")]
    public IReadOnlyDictionary<string, string> Name { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets or initializes the ingredient category.</summary>
    [JsonPropertyName("category")]
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets or initializes the POD.</summary>
    [JsonPropertyName("pod")]
    public decimal Pod { get; init; }

    /// <summary>Gets or initializes the PAC.</summary>
    [JsonPropertyName("pac")]
    public decimal Pac { get; init; }

    /// <summary>Gets or initializes the milk fat percentage.</summary>
    [JsonPropertyName("milk_fat_percent")]
    public decimal MilkFatPercent { get; init; }

    /// <summary>Gets or initializes the other fat percentage.</summary>
    [JsonPropertyName("other_fat_percent")]
    public decimal OtherFatPercent { get; init; }

    /// <summary>Gets or initializes the SLNG percentage.</summary>
    [JsonPropertyName("slng_percent")]
    public decimal SlngPercent { get; init; }

    /// <summary>Gets or initializes the total solids percentage.</summary>
    [JsonPropertyName("total_solids_percent")]
    public decimal TotalSolidsPercent { get; init; }

    /// <summary>Gets or initializes the water percentage.</summary>
    [JsonPropertyName("water_percent")]
    public decimal WaterPercent { get; init; }

    /// <summary>Gets or initializes the sugar percentage.</summary>
    [JsonPropertyName("sugar_percent")]
    public decimal SugarPercent { get; init; }

    /// <summary>Gets or initializes the dissolved solute class.</summary>
    [JsonPropertyName("solute_class")]
    public string SoluteClass { get; init; } = string.Empty;

    /// <summary>Gets or initializes the fiber percentage.</summary>
    [JsonPropertyName("fiber_percent")]
    public decimal FiberPercent { get; init; }

    /// <summary>Gets or initializes the protein percentage.</summary>
    [JsonPropertyName("protein_percent")]
    public decimal ProteinPercent { get; init; }

    /// <summary>Gets or initializes the kcal per 100 g.</summary>
    [JsonPropertyName("kcal_per_100g")]
    public decimal KcalPer100g { get; init; }

    /// <summary>Gets or initializes the cost per kg.</summary>
    [JsonPropertyName("cost_per_kg")]
    public decimal CostPerKg { get; init; }

    /// <summary>Gets or initializes the Brix degree.</summary>
    [JsonPropertyName("brix")]
    public decimal? Brix { get; init; }

    /// <summary>Gets or initializes the cocoa butter percentage.</summary>
    [JsonPropertyName("cocoa_butter_percent")]
    public decimal? CocoaButterPercent { get; init; }

    /// <summary>Gets or initializes the cocoa mass percentage.</summary>
    [JsonPropertyName("cocoa_mass_percent")]
    public decimal? CocoaMassPercent { get; init; }

    /// <summary>Gets or initializes the allergen codes.</summary>
    [JsonPropertyName("allergens")]
    public IReadOnlyList<string> Allergens { get; init; } = [];

    /// <summary>Gets or initializes a value indicating whether the ingredient is vegan.</summary>
    [JsonPropertyName("is_vegan")]
    public bool IsVegan { get; init; }

    /// <summary>Gets or initializes a value indicating whether the ingredient is defrosted.</summary>
    [JsonPropertyName("is_defrosted")]
    public bool IsDefrosted { get; init; }

    /// <summary>Gets or initializes a value indicating whether the ingredient is active.</summary>
    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    /// <summary>Gets or initializes the linked inventory stock item identifier.</summary>
    [JsonPropertyName("stock_item_id")]
    public Guid? StockItemId { get; init; }

    /// <summary>Gets or initializes the grams per inventory stock unit.</summary>
    [JsonPropertyName("stock_unit_grams")]
    public decimal StockUnitGrams { get; init; }
}
