// <copyright file="GelatoBalancedRecipe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// A balanced artisanal gelato, sorbet, semifreddo or ganache recipe ("gelato_balanced_recipes").
/// </summary>
public sealed class GelatoBalancedRecipe : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the recipe code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the localized recipe name map ("it", "de", "fr", "en") as JSON.</summary>
    public string NameJson { get; set; } = "{}";

    /// <summary>Gets or sets the recipe category.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets the recipe kind ("base_mix", "flavor", "sorbet", etc.).</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the standard batch weight in grams.</summary>
    public decimal BatchWeightGrams { get; set; } = 1000m;

    /// <summary>Gets or sets the serving portion weight in grams.</summary>
    public decimal ServingPortionGrams { get; set; } = 80m;

    /// <summary>Gets or sets the tub weight in grams.</summary>
    public decimal TubWeightGrams { get; set; } = 2500m;

    /// <summary>Gets or sets a value indicating whether the recipe contains defrosted ingredients.</summary>
    public bool IsDefrosted { get; set; }

    /// <summary>Gets or sets the calculated POD percentage.</summary>
    public decimal CalculatedPodPercent { get; set; }

    /// <summary>Gets or sets the calculated PAC index.</summary>
    public decimal CalculatedPacIndex { get; set; }

    /// <summary>Gets or sets the milk fat percentage.</summary>
    public decimal MilkFatPercent { get; set; }

    /// <summary>Gets or sets the non-milk fat percentage.</summary>
    public decimal OtherFatPercent { get; set; }

    /// <summary>Gets or sets the SLNG percentage.</summary>
    public decimal SlngPercent { get; set; }

    /// <summary>Gets or sets the maximum safe SLNG threshold before lactose crystallization.</summary>
    public decimal SlngMaxSafeThreshold { get; set; }

    /// <summary>Gets or sets the total solids percentage.</summary>
    public decimal TotalSolidsPercent { get; set; }

    /// <summary>Gets or sets the ideal serving temperature in degrees Celsius.</summary>
    public decimal IdealServingTempCelsius { get; set; }

    /// <summary>Gets or sets the overrun percentage.</summary>
    public decimal OverrunPercent { get; set; }

    /// <summary>Gets or sets the food cost per kilogram.</summary>
    public decimal FoodCostPerKg { get; set; }

    /// <summary>Gets or sets the full balancing metrics JSON payload.</summary>
    public string? MetricsJson { get; set; }

    /// <summary>Gets or sets the aggregated allergen codes JSON array.</summary>
    public string? AllergensJson { get; set; }

    /// <summary>Gets or sets the dietary flags JSON object.</summary>
    public string? DietaryJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
