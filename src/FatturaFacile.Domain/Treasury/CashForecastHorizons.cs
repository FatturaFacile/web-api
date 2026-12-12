// <copyright file="CashForecastHorizons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The horizons a stored cash forecast can be generated for.
/// </summary>
public static class CashForecastHorizons
{
    /// <summary>The horizon used when none is sent, in days.</summary>
    public const int Default = 90;

    /// <summary>Gets the horizons, in days.</summary>
    public static IReadOnlyList<int> All { get; } = [30, 60, 90, 180, 360];
}
