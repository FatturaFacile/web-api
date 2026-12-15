// <copyright file="RemittanceMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>The advance and the estimated interest of a remittance.</summary>
public static class RemittanceMath
{
    /// <summary>Gets the advance of an amount.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="percentage">The advance percentage.</param>
    /// <returns>The advance.</returns>
    public static decimal Advance(decimal amount, decimal percentage) => Money(amount * percentage / 100m);

    /// <summary>Gets the interest of an advance until the due date, on 360 days (365 for CHF).</summary>
    /// <param name="advance">The advance.</param>
    /// <param name="annualRate">The yearly rate, in percent.</param>
    /// <param name="from">The collection day.</param>
    /// <param name="due">The due day.</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The interest.</returns>
    public static decimal Interest(decimal advance, decimal annualRate, DateOnly from, DateOnly due, string currency)
    {
        var days = Math.Max(0, due.DayNumber - from.DayNumber);
        var basis = string.Equals(currency, "CHF", StringComparison.OrdinalIgnoreCase) ? 365m : 360m;
        return Money(advance * annualRate / 100m * days / basis);
    }

    /// <summary>Rounds an amount to cents, half away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The amount.</returns>
    public static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
