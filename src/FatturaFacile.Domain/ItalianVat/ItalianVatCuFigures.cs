// <copyright file="ItalianVatCuFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The amounts of a certification: the payments of one recipient and reason.
/// </summary>
/// <param name="Gross">The amount paid.</param>
/// <param name="NonTaxable">The part not subject to withholding.</param>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Withheld">The income tax withheld.</param>
/// <param name="Contributions">The social security contributions withheld.</param>
/// <param name="PaymentsCount">The number of payments.</param>
public sealed record ItalianVatCuFigures(decimal Gross, decimal NonTaxable, decimal Taxable, decimal Withheld, decimal Contributions, int PaymentsCount)
{
    private static readonly string[] TaxTypes = ["RT01", "RT02"];

    /// <summary>
    /// Sums the register lines. A payment can carry several lines (income tax and contributions): its gross and taxable
    /// amounts are counted once.
    /// </summary>
    /// <param name="lines">The lines of one recipient and reason.</param>
    /// <returns>The figures.</returns>
    public static ItalianVatCuFigures From(IEnumerable<WithholdingSettlementLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var gross = 0m;
        var taxable = 0m;
        var withheld = 0m;
        var contributions = 0m;
        var count = 0;
        foreach (var payment in lines.GroupBy(l => l.SupplierPaymentId))
        {
            count++;
            gross += payment.First().GrossPaid;
            foreach (var line in payment)
            {
                if (TaxTypes.Contains(line.WithholdingType, StringComparer.Ordinal))
                {
                    taxable += line.TaxableAmount;
                    withheld += line.WithheldAmount;
                }
                else
                {
                    contributions += line.WithheldAmount;
                }
            }
        }

        return new ItalianVatCuFigures(Round(gross), Round(Math.Max(0m, gross - taxable)), Round(taxable), Round(withheld), Round(contributions), count);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
