// <copyright file="GelatoReferenceRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seed definition for a global technical ingredient in <see cref="GelatoReferenceSeeder"/>.
/// </summary>
internal sealed record GelatoReferenceRow
{
    /// <summary>Gets or initializes the unique ingredient code.</summary>
    public required string Code { get; init; }

    /// <summary>Gets or initializes the Italian name.</summary>
    public required string It { get; init; }

    /// <summary>Gets or initializes the English name.</summary>
    public required string En { get; init; }

    /// <summary>Gets or initializes the German name.</summary>
    public required string De { get; init; }

    /// <summary>Gets or initializes the French name.</summary>
    public required string Fr { get; init; }

    /// <summary>Gets or initializes the ingredient category.</summary>
    public required string Category { get; init; }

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

    /// <summary>Gets or initializes the sugar percentage.</summary>
    public decimal SugarPercent { get; init; }

    /// <summary>Gets or initializes the solute class.</summary>
    public required string SoluteClass { get; init; }

    /// <summary>Gets or initializes the fiber percentage.</summary>
    public decimal FiberPercent { get; init; }

    /// <summary>Gets or initializes the protein percentage.</summary>
    public decimal ProteinPercent { get; init; }

    /// <summary>Gets or initializes the kcal per 100 g.</summary>
    public decimal KcalPer100g { get; init; }

    /// <summary>Gets or initializes the cost per kg.</summary>
    public decimal CostPerKg { get; init; }

    /// <summary>Gets or initializes the allergen codes.</summary>
    public IReadOnlyList<string> Allergens { get; init; } = [];

    /// <summary>Gets or initializes a value indicating whether the ingredient is vegan.</summary>
    public bool IsVegan { get; init; } = true;

    /// <summary>Gets or initializes a value indicating whether the ingredient is defrosted.</summary>
    public bool IsDefrosted { get; init; }

    /// <summary>Gets or initializes the Brix degree.</summary>
    public decimal? Brix { get; init; }

    /// <summary>Gets or initializes the cocoa butter percentage.</summary>
    public decimal? CocoaButterPercent { get; init; }

    /// <summary>Gets or initializes the cocoa mass percentage.</summary>
    public decimal? CocoaMassPercent { get; init; }
}
