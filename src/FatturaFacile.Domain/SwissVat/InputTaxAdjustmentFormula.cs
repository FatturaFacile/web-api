// <copyright file="InputTaxAdjustmentFormula.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// Works out the amount of an input tax adjustment from the purchase it corrects: the input tax that was deducted (cost times VAT
/// rate) is reduced for the years already used (a fifth a year for movable assets, services and general items, a twentieth a year
/// for real estate) when the adjustment is the private use (Art. 31) or the subsequent deduction (Art. 32), and is multiplied by
/// the private or exempt share (all of it when none is given).
/// </summary>
public static class InputTaxAdjustmentFormula
{
    private const int MovableYears = 5;
    private const int RealEstateYears = 20;

    /// <summary>
    /// Calculates the adjustment.
    /// </summary>
    /// <param name="values">The fields of the adjustment.</param>
    /// <returns>The amount (CHF, two decimals), or <see langword="null"/> when the original cost or VAT rate is missing.</returns>
    public static decimal? Compute(InputTaxAdjustmentValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (values.OriginalCostChf is not { } cost || values.OriginalVatRate is not { } rate)
        {
            return null;
        }

        var deducted = cost * rate / 100m;
        var ratio = (values.PrivateOrExemptRatio ?? 100m) / 100m;
        var ageing = string.Equals(values.AdjustmentType, SwissVatVocabulary.AdjustmentAutoconsumo, StringComparison.Ordinal) || string.Equals(values.AdjustmentType, SwissVatVocabulary.AdjustmentDegrassazione, StringComparison.Ordinal)
            ? Remaining(values.AssetCategory, values.YearsElapsed ?? 0)
            : 1m;
        return Math.Round(deducted * ageing * ratio, 2, MidpointRounding.AwayFromZero);
    }

    private static decimal Remaining(string? assetCategory, int yearsElapsed)
    {
        var life = string.Equals(assetCategory, SwissVatVocabulary.AssetRealEstate, StringComparison.Ordinal) ? RealEstateYears : MovableYears;
        return Math.Max(0m, 1m - ((decimal)yearsElapsed / life));
    }
}
