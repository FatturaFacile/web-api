// <copyright file="GelatoRecipeCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Recipe families with their default laboratory optimal bands, matching Laravel's "RecipeCategory".
/// </summary>
public static class GelatoRecipeCategories
{
    /// <summary>Dairy cream gelato.</summary>
    public const string DairyCream = "DAIRY_CREAM";

    /// <summary>Fruit sorbet.</summary>
    public const string FruitSorbet = "FRUIT_SORBET";

    /// <summary>Chocolate or nut fat paste gelato.</summary>
    public const string ChocolateFatPaste = "CHOCOLATE_FAT_PASTE";

    /// <summary>Savory / gastronomic gelato.</summary>
    public const string SavoryGastronomic = "SAVORY_GASTRONOMIC";

    /// <summary>Semifreddo / cold pastry.</summary>
    public const string SemifreddoColdPastry = "SEMIFREDDO_COLD_PASTRY";

    /// <summary>Chocolate ganache.</summary>
    public const string GanacheChocolate = "GANACHE_CHOCOLATE";

    /// <summary>Gets all valid recipe category codes in canonical order.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        DairyCream,
        FruitSorbet,
        ChocolateFatPaste,
        SavoryGastronomic,
        SemifreddoColdPastry,
        GanacheChocolate,
    ];

    /// <summary>Determines whether the specified category code is valid.</summary>
    /// <param name="category">The category code.</param>
    /// <returns><see langword="true"/> if valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? category) =>
        category is not null && All.Contains(category, StringComparer.Ordinal);

    /// <summary>Returns the default optimal [min, max] bands for the specified category.</summary>
    /// <param name="category">The category code.</param>
    /// <returns>The bands keyed by metric name.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="category"/> is unknown.</exception>
    public static IReadOnlyDictionary<string, decimal[]> Bands(string category) => category switch
    {
        DairyCream => new Dictionary<string, decimal[]>(StringComparer.Ordinal)
        {
            ["pod"] = [160m, 220m],
            ["pac"] = [240m, 280m],
            ["milk_fat"] = [6m, 10m],
            ["total_fat"] = [6m, 12m],
            ["slng"] = [8m, 11m],
            ["total_solids"] = [36m, 42m],
            ["serving_temp"] = [-14m, -11m],
        },
        FruitSorbet => new Dictionary<string, decimal[]>(StringComparer.Ordinal)
        {
            ["pod"] = [250m, 320m],
            ["pac"] = [290m, 340m],
            ["milk_fat"] = [0m, 1m],
            ["total_fat"] = [0m, 1m],
            ["slng"] = [0m, 1m],
            ["total_solids"] = [29m, 36m],
            ["serving_temp"] = [-15m, -12m],
        },
        ChocolateFatPaste => new Dictionary<string, decimal[]>(StringComparer.Ordinal)
        {
            ["pod"] = [180m, 240m],
            ["pac"] = [240m, 290m],
            ["milk_fat"] = [2m, 6m],
            ["total_fat"] = [8m, 16m],
            ["slng"] = [6m, 10m],
            ["total_solids"] = [40m, 46m],
            ["serving_temp"] = [-14m, -11m],
        },
        SavoryGastronomic => new Dictionary<string, decimal[]>(StringComparer.Ordinal)
        {
            ["pod"] = [40m, 120m],
            ["pac"] = [150m, 250m],
            ["milk_fat"] = [4m, 9m],
            ["total_fat"] = [5m, 12m],
            ["slng"] = [6m, 11m],
            ["total_solids"] = [30m, 42m],
            ["serving_temp"] = [-13m, -10m],
        },
        SemifreddoColdPastry => new Dictionary<string, decimal[]>(StringComparer.Ordinal)
        {
            ["pod"] = [180m, 260m],
            ["pac"] = [220m, 290m],
            ["milk_fat"] = [8m, 14m],
            ["total_fat"] = [10m, 18m],
            ["slng"] = [6m, 10m],
            ["total_solids"] = [38m, 48m],
            ["serving_temp"] = [-14m, -10m],
        },
        GanacheChocolate => new Dictionary<string, decimal[]>(StringComparer.Ordinal)
        {
            ["pod"] = [200m, 450m],
            ["pac"] = [150m, 400m],
            ["milk_fat"] = [5m, 20m],
            ["total_fat"] = [15m, 35m],
            ["slng"] = [0m, 6m],
            ["total_solids"] = [60m, 80m],
            ["serving_temp"] = [16m, 22m],
        },
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, "Unknown recipe category."),
    };

    /// <summary>Gets the target ice fraction of freezable water at ideal serving temperature.</summary>
    /// <param name="category">The category code.</param>
    /// <returns>The target ice fraction (0..1).</returns>
    public static decimal TargetIceFraction(string category) => category switch
    {
        FruitSorbet => 0.78m,
        SemifreddoColdPastry => 0.82m,
        _ => 0.80m,
    };

    /// <summary>Determines whether the category is served frozen.</summary>
    /// <param name="category">The category code.</param>
    /// <returns><see langword="true"/> if frozen; otherwise <see langword="false"/>.</returns>
    public static bool IsFrozen(string category) =>
        !string.Equals(category, GanacheChocolate, StringComparison.Ordinal);
}
