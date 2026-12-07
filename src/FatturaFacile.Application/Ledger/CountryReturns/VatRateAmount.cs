// <copyright file="VatRateAmount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// The taxable base and the VAT of the ledger lines of one VAT rate.
/// </summary>
/// <param name="Rate">The VAT rate in percent (zero for the exempt operations and for an aggregate of several rates).</param>
/// <param name="Base">The taxable base, negative for credit notes.</param>
/// <param name="Tax">The VAT, negative for credit notes.</param>
public sealed record VatRateAmount(decimal Rate, decimal Base, decimal Tax)
{
    /// <summary>
    /// Adds up some amounts.
    /// </summary>
    /// <param name="amounts">The amounts.</param>
    /// <returns>The amount with the rate zero, the sum of the bases and the sum of the VAT.</returns>
    public static VatRateAmount Sum(IEnumerable<VatRateAmount> amounts)
    {
        ArgumentNullException.ThrowIfNull(amounts);
        var list = amounts.ToList();
        return new VatRateAmount(0m, list.Sum(a => a.Base), list.Sum(a => a.Tax));
    }
}
