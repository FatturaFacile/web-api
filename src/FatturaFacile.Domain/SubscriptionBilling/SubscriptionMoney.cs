// <copyright file="SubscriptionMoney.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The rounding of the amounts of subscription billing (half away from zero, like the legacy helper).
/// </summary>
public static class SubscriptionMoney
{
    /// <summary>Rounds an amount.</summary>
    /// <param name="value">The amount.</param>
    /// <param name="decimals">The decimals to keep.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal value, int decimals) => decimal.Round(value, decimals, MidpointRounding.AwayFromZero);

    /// <summary>Rounds an amount to cents.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round2(decimal value) => Round(value, 2);

    /// <summary>Rounds a price or a quantity to four decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round4(decimal value) => Round(value, 4);
}
