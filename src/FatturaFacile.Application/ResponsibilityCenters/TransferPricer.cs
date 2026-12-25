// <copyright file="TransferPricer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ResponsibilityCenters;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Prices an internal transfer.</summary>
public static class TransferPricer
{
    /// <summary>Gets the quantity at standard cost and the amount charged.</summary>
    /// <param name="rule">The pricing rule.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="unitCost">The standard cost per unit.</param>
    /// <param name="markupPct">The mark-up of the cost plus rule.</param>
    /// <param name="transferPrice">The price per unit of the transfer price rule.</param>
    /// <returns>Both amounts, to the cent.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">When the transfer price rule has no positive price.</exception>
    public static (decimal StandardCost, decimal Amount) Price(string rule, decimal quantity, decimal unitCost, decimal markupPct, decimal? transferPrice)
    {
        var standard = Cents(quantity * unitCost);
        return rule switch
        {
            ResponsibilityCenterVocabulary.CostPlus => (standard, Cents(standard * (1m + (markupPct / 100m)))),
            ResponsibilityCenterVocabulary.TransferPrice => transferPrice is > 0m
                ? (standard, Cents(quantity * transferPrice.Value))
                : throw ResponsibilityCenterErrors.TransferPriceRequired(),
            _ => (standard, standard),
        };
    }

    private static decimal Cents(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
