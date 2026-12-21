// <copyright file="GelatoExplosionIngredientNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Technical ingredient node used during recipe explosion.
/// </summary>
/// <param name="Id">The ingredient identifier.</param>
/// <param name="Allergens">The allergen codes.</param>
/// <param name="IsVegan">Whether the ingredient is vegan.</param>
/// <param name="IsDefrosted">Whether the ingredient is defrosted.</param>
/// <param name="WaterPercent">The water percentage.</param>
/// <param name="SugarPercent">The sugar percentage.</param>
/// <param name="SoluteClass">The solute class.</param>
public sealed record GelatoExplosionIngredientNode(
    Guid Id,
    IReadOnlyList<string> Allergens,
    bool IsVegan,
    bool IsDefrosted,
    decimal WaterPercent,
    decimal SugarPercent,
    string SoluteClass)
{
    /// <summary>Gets or initializes the localized name map.</summary>
    public IReadOnlyDictionary<string, string> Name { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets or initializes the POD index.</summary>
    public decimal Pod { get; init; }

    /// <summary>Gets or initializes the PAC index.</summary>
    public decimal Pac { get; init; }

    /// <summary>Gets or initializes the milk fat percentage.</summary>
    public decimal MilkFatPercent { get; init; }

    /// <summary>Gets or initializes the non-milk fat percentage.</summary>
    public decimal OtherFatPercent { get; init; }

    /// <summary>Gets or initializes the SLNG percentage.</summary>
    public decimal SlngPercent { get; init; }

    /// <summary>Gets or initializes the total solids percentage.</summary>
    public decimal TotalSolidsPercent { get; init; }

    /// <summary>Gets or initializes the fiber percentage.</summary>
    public decimal FiberPercent { get; init; }

    /// <summary>Gets or initializes the cost per kilogram.</summary>
    public decimal CostPerKg { get; init; }
}
