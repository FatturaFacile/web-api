// <copyright file="QmcPercent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Rounding of the indicators.</summary>
public static class QmcPercent
{
    /// <summary>The share of a part, with two decimals.</summary>
    /// <param name="part">The part.</param>
    /// <param name="whole">The whole.</param>
    /// <returns>The percentage, or nothing when there is nothing to measure.</returns>
    public static decimal? Of(int part, int whole) => whole == 0 ? null : Round(part * 100m / whole);

    /// <summary>Rounds to two decimals, half away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
