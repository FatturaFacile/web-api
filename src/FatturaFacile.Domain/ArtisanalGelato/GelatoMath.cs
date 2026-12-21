// <copyright file="GelatoMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Deterministic rounding and micro-unit helpers matching the artisanal gelato balancing engine.
/// </summary>
public static class GelatoMath
{
    /// <summary>
    /// Rounds a floating-point value half away from zero to the specified number of decimal places.
    /// </summary>
    /// <param name="value">The value to round.</param>
    /// <param name="decimals">The number of decimal places.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value, int decimals) =>
        Math.Round(value, decimals, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Rounds a double-precision floating-point value half away from zero to the specified number of decimal places.
    /// </summary>
    /// <param name="value">The value to round.</param>
    /// <param name="decimals">The number of decimal places.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(double value, int decimals) =>
        Math.Round((decimal)value, decimals, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Computes the overrun percentage from the measured gelato and liquid mix volumes:
    /// "(gelatoLiters - mixLiters) / mixLiters * 100".
    /// </summary>
    /// <param name="gelatoLiters">The finished gelato volume in liters.</param>
    /// <param name="mixLiters">The liquid mix volume in liters.</param>
    /// <returns>The overrun percentage rounded to 2 decimal places.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="mixLiters"/> is not positive.</exception>
    public static decimal OverrunPercent(decimal gelatoLiters, decimal mixLiters) =>
        mixLiters <= 0m
            ? throw new ArgumentOutOfRangeException(nameof(mixLiters), "The liquid mix volume must be positive.")
            : Round((gelatoLiters - mixLiters) / mixLiters * 100m, 2);
}
