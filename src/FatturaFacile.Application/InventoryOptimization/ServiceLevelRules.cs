// <copyright file="ServiceLevelRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The service level rules.</summary>
public static class ServiceLevelRules
{
    /// <summary>Runs the valid operation.</summary>
    /// <param name="levels">The levels.</param>
    /// <returns>The result.</returns>
    public static bool Valid(IReadOnlyDictionary<string, double>? levels) =>
        levels is null || levels.All(l => OptimizationVocabulary.Quadrants.Contains(l.Key, StringComparer.Ordinal) && l.Value is >= 50 and <= 99.99);
}
