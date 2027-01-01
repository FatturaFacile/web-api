// <copyright file="ContaminationPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>Whether a new load is compatible with the residue of the previous one.</summary>
public static class ContaminationPolicy
{
    /// <summary>The reason of the incompatibility; null when the load is compatible.</summary>
    /// <param name="residueHazard">The residue hazard.</param>
    /// <param name="residueAllergens">The residue allergens.</param>
    /// <param name="newHazard">The new hazard.</param>
    /// <param name="newAllergens">The new allergens.</param>
    /// <param name="newIsFoodContact">The new is food contact.</param>
    /// <returns>Why the next load is not allowed without sanitation, or null when it is allowed.</returns>
    public static string? Incompatibility(string? residueHazard, IReadOnlyList<string> residueAllergens, string? newHazard, IReadOnlyList<string> newAllergens, bool newIsFoodContact)
    {
        ArgumentNullException.ThrowIfNull(residueAllergens);
        ArgumentNullException.ThrowIfNull(newAllergens);
        var residue = Normalize(residueHazard);
        var next = Normalize(newHazard);
        if (residue is null && residueAllergens.Count == 0)
        {
            return null;
        }

        (bool Broken, string? Reason)[] checks =
        [
            (residue is not null && newIsFoodContact && !string.Equals(residue, "FOOD", StringComparison.Ordinal), "FOOD_AFTER_NON_FOOD"),
            (residue is not null && !string.Equals(next, residue, StringComparison.Ordinal), "HAZARD_CLASS_INCOMPATIBLE"),
            (residueAllergens.Any(a => !newAllergens.Contains(a, StringComparer.OrdinalIgnoreCase)), "ALLERGEN_RESIDUE"),
        ];
        return Array.Find(checks, c => c.Broken).Reason;
    }

    /// <summary>The upper case form of a code; null when blank.</summary>
    /// <param name="value">Value to check.</param>
    /// <returns>The value trimmed and upper-cased, or null when blank.</returns>
    public static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();
}
