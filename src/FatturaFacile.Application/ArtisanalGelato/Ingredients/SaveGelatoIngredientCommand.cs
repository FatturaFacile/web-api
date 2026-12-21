// <copyright file="SaveGelatoIngredientCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Ingredients;

/// <summary>
/// Creates or updates a tenant-scoped technical gelato ingredient.
/// </summary>
public sealed record SaveGelatoIngredientCommand : ICommand<GelatoIngredientDto>
{
    /// <summary>Gets or initializes the identifier when updating; <see langword="null"/> when creating.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets or initializes the unique ingredient code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets or initializes the localized name map ("it", "de", "fr", "en").</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Name { get; init; }

    /// <summary>Gets or initializes the ingredient category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets or initializes the POD.</summary>
    public Optional<decimal?> Pod { get; init; }

    /// <summary>Gets or initializes the PAC.</summary>
    public Optional<decimal?> Pac { get; init; }

    /// <summary>Gets or initializes the milk fat percentage.</summary>
    public Optional<decimal?> MilkFatPercent { get; init; }

    /// <summary>Gets or initializes the other fat percentage.</summary>
    public Optional<decimal?> OtherFatPercent { get; init; }

    /// <summary>Gets or initializes the SLNG percentage.</summary>
    public Optional<decimal?> SlngPercent { get; init; }

    /// <summary>Gets or initializes the total solids percentage.</summary>
    public Optional<decimal?> TotalSolidsPercent { get; init; }

    /// <summary>Gets or initializes the water percentage.</summary>
    public Optional<decimal?> WaterPercent { get; init; }

    /// <summary>Gets or initializes the sugar percentage.</summary>
    public Optional<decimal?> SugarPercent { get; init; }

    /// <summary>Gets or initializes the dissolved solute class.</summary>
    public Optional<string?> SoluteClass { get; init; }

    /// <summary>Gets or initializes the fiber percentage.</summary>
    public Optional<decimal?> FiberPercent { get; init; }

    /// <summary>Gets or initializes the protein percentage.</summary>
    public Optional<decimal?> ProteinPercent { get; init; }

    /// <summary>Gets or initializes the kcal per 100 g.</summary>
    public Optional<decimal?> KcalPer100g { get; init; }

    /// <summary>Gets or initializes the cost per kg.</summary>
    public Optional<decimal?> CostPerKg { get; init; }

    /// <summary>Gets or initializes the Brix degree.</summary>
    public Optional<decimal?> Brix { get; init; }

    /// <summary>Gets or initializes the cocoa butter percentage.</summary>
    public Optional<decimal?> CocoaButterPercent { get; init; }

    /// <summary>Gets or initializes the cocoa mass percentage.</summary>
    public Optional<decimal?> CocoaMassPercent { get; init; }

    /// <summary>Gets or initializes the allergen codes.</summary>
    public Optional<IReadOnlyList<string>?> Allergens { get; init; }

    /// <summary>Gets or initializes whether the ingredient is vegan.</summary>
    public Optional<bool?> IsVegan { get; init; }

    /// <summary>Gets or initializes whether the ingredient is defrosted.</summary>
    public Optional<bool?> IsDefrosted { get; init; }

    /// <summary>Gets or initializes whether the ingredient is active.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets or initializes the linked inventory stock item identifier.</summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>Gets or initializes the grams per inventory stock unit.</summary>
    public Optional<decimal?> StockUnitGrams { get; init; }
}
