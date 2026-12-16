// <copyright file="AnalyticalMoney.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>Exact money arithmetic on cents, as the Laravel "Support\Money" does: amounts become whole cents (half away from zero) and come back with 4 decimals.</summary>
public static class AnalyticalMoney
{
    private const decimal CentsPerUnit = 100m;
    private const decimal FourDecimals = 10_000m;

    /// <summary>Turns an amount into whole cents, rounding half away from zero.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The cents.</returns>
    public static long ToCents(decimal amount) =>
        (long)Math.Round(amount * CentsPerUnit, 0, MidpointRounding.AwayFromZero);

    /// <summary>Turns cents into an amount.</summary>
    /// <param name="cents">The cents.</param>
    /// <returns>The amount.</returns>
    public static decimal FromCents(long cents) => cents / CentsPerUnit;

    /// <summary>Cuts a ratio to 4 decimals without rounding, as the Laravel decimal strings do.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value with 4 decimals.</returns>
    public static decimal Truncate4(decimal value) => decimal.Truncate(value * FourDecimals) / FourDecimals;

    /// <summary>Rounds a value to the 4 decimals of the stored columns.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round4(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
}
