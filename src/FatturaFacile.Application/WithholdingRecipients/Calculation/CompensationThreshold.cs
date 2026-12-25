// <copyright file="CompensationThreshold.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>Progress against a statutory limit.</summary>
/// <param name="Key">The code of the limit.</param>
/// <param name="Current">The amount reached, capped at the limit.</param>
/// <param name="Limit">The limit.</param>
/// <param name="Percent">The share of the limit reached, at most 100.</param>
public sealed record CompensationThreshold(string Key, decimal Current, decimal Limit, decimal Percent)
{
    /// <summary>Creates the progress towards a limit.</summary>
    /// <param name="key">The code of the limit.</param>
    /// <param name="current">The amount reached.</param>
    /// <param name="limit">The limit.</param>
    /// <returns>The progress.</returns>
    public static CompensationThreshold Of(string key, decimal current, decimal limit) =>
        new(key, current, limit, limit == 0m ? 0m : Math.Min(100m, CompensationMath.Round(current * 100m / limit)));
}
