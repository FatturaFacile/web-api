// <copyright file="FixedCommissionSpreader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// Spreads the fixed commission of a rule over the invoice lines the rule applies to: it is due once per invoice and rule, in
/// proportion to the base of each line, and the last line takes the rounding remainder.
/// </summary>
public static class FixedCommissionSpreader
{
    /// <summary>Gets the share of each line.</summary>
    /// <param name="amount">The fixed amount of the rule, rounded to cents.</param>
    /// <param name="bases">The base of each line of the rule, in the order of the lines.</param>
    /// <returns>The commission of each line, in the same order.</returns>
    /// <remarks>
    /// When the bases add up to zero (a sale and a return of the same value) the proportion is undefined: the PHP divided by zero
    /// and failed the whole synchronisation; here every line but the last gets nothing and the last gets the whole amount.
    /// </remarks>
    public static IReadOnlyList<decimal> Spread(decimal amount, IReadOnlyList<decimal> bases)
    {
        ArgumentNullException.ThrowIfNull(bases);
        var shares = new decimal[bases.Count];
        var total = bases.Sum();
        var allocated = 0m;
        var last = bases.Count - 1;
        for (var index = 0; index < bases.Count; index++)
        {
            var share = index == last ? amount - allocated : ProportionalShare(amount, bases[index], total);
            allocated += share;
            shares[index] = CommissionMath.Round(share);
        }

        return shares;
    }

    private static decimal ProportionalShare(decimal amount, decimal line, decimal total) =>
        total == 0m ? 0m : CommissionMath.Round(amount * line / total);
}
