// <copyright file="PriceRoundingModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// The rounding modes of a price list.
/// </summary>
public static class PriceRoundingModes
{
    /// <summary>
    /// No rounding.
    /// </summary>
    public const string None = "NONE";

    /// <summary>
    /// Nearest 0.05 (Swiss rounding).
    /// </summary>
    public const string Swiss005 = "SWISS_005";

    /// <summary>
    /// Two decimals, half away from zero.
    /// </summary>
    public const string HalfUp001 = "HALF_UP_001";

    /// <summary>
    /// Gets every supported mode.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [None, Swiss005, HalfUp001];

    /// <summary>
    /// Determines whether a mode is supported.
    /// </summary>
    /// <param name="mode">The mode.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsValid(string? mode) => mode is not null && All.Contains(mode, StringComparer.Ordinal);

    /// <summary>
    /// Rounds a price.
    /// </summary>
    /// <param name="price">The price.</param>
    /// <param name="mode">The rounding mode; an unknown mode leaves the price unchanged.</param>
    /// <returns>The rounded price.</returns>
    public static decimal Apply(decimal price, string mode) => mode switch
    {
        Swiss005 => Math.Round(price * 20m, 0, MidpointRounding.AwayFromZero) / 20m,
        HalfUp001 => Math.Round(price, 2, MidpointRounding.AwayFromZero),
        _ => price,
    };
}
