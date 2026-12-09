// <copyright file="SizeRecommender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Recommends the harness size from the height and the weight of a visitor: the first size of the table whose maxima cover both
/// measures, the largest size otherwise.
/// </summary>
public static class SizeRecommender
{
    /// <summary>Recommends a size.</summary>
    /// <param name="heightCm">The height in centimetres.</param>
    /// <param name="weightKg">The weight in kilograms.</param>
    /// <returns>One of <see cref="PpeSizes"/>.</returns>
    public static string Recommend(decimal heightCm, decimal weightKg)
    {
        foreach (var range in AdventureParksDefaults.SizeTable)
        {
            if (heightCm <= range.MaxHeightCm && weightKg <= range.MaxWeightKg)
            {
                return range.Size;
            }
        }

        return PpeSizes.Xl;
    }
}
