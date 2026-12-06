// <copyright file="PayableMoney.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// Money arithmetic of the supplier ledger: two decimals, halves away from zero.
/// </summary>
public static class PayableMoney
{
    /// <summary>
    /// Rounds an amount to the cent.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
