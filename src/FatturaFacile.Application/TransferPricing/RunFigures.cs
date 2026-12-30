// <copyright file="RunFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The figures of a set of run lines.</summary>
/// <param name="Excluded">The excluded shareholder costs.</param>
/// <param name="PassThrough">The costs recharged without mark-up.</param>
/// <param name="Eligible">The base of the mark-up.</param>
/// <param name="Markup">The mark-up.</param>
public sealed record RunFigures(decimal Excluded, decimal PassThrough, decimal Eligible, decimal Markup)
{
    /// <summary>Gets the amount to invoice.</summary>
    public decimal Recharge => Eligible + PassThrough + Markup;

    /// <summary>Adds up lines.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The figures.</returns>
    public static RunFigures Of(IEnumerable<TransferPricingRunLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var excluded = 0m;
        var passThrough = 0m;
        var eligible = 0m;
        var markup = 0m;
        foreach (var line in lines)
        {
            if (string.Equals(line.CostClassification, TransferPricingRunVocabulary.ShareholderExcluded, StringComparison.Ordinal))
            {
                excluded += line.AllocatedBaseAmount;
                continue;
            }

            if (string.Equals(line.CostClassification, TransferPricingRunVocabulary.PassThrough, StringComparison.Ordinal))
            {
                passThrough += line.AllocatedBaseAmount;
            }
            else
            {
                eligible += line.AllocatedBaseAmount;
            }

            markup += line.MarkupAmount;
        }

        return new RunFigures(excluded, passThrough, eligible, markup);
    }
}
