// <copyright file="GeoPriceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.MultiBranch;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>
/// Unit price and transport zone surcharge of a line. An item price of the list wins over the base price; otherwise the base price
/// is adjusted by the signed markup. The surcharge is a fixed amount per line, a percentage of the line or an amount per weight tier.
/// </summary>
public static class GeoPriceCalculator
{
    /// <summary>Computes the price of a line; all amounts are in the output currency.</summary>
    /// <param name="itemPrice">The item price of the list, when it has one.</param>
    /// <param name="basePrice">The base price, used without an item price.</param>
    /// <param name="markupPct">The markup or discount of the list.</param>
    /// <param name="terms">The transport surcharge of the list.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="weightKg">The weight of the line.</param>
    /// <returns>The price, without the list and currency.</returns>
    /// <exception cref="EntityNotFoundException">Neither price is known.</exception>
    public static GeoResolvedPriceDto Compute(
        decimal? itemPrice,
        decimal? basePrice,
        decimal markupPct,
        GeoSurchargeTerms terms,
        decimal quantity,
        decimal weightKg)
    {
        var markup = itemPrice is null ? markupPct : 0m;
        var baseUnit = itemPrice ?? basePrice ?? throw MultiBranchErrors.PriceNotFound();
        var unit = itemPrice ?? Round(baseUnit * (1m + (markup / 100m)), 4);
        var subtotal = Round(unit * quantity, 2);
        var surcharge = Surcharge(terms, subtotal, weightKg);
        return new GeoResolvedPriceDto
        {
            Source = itemPrice is null ? GeoPriceSources.BasePriceListMarkup : GeoPriceSources.ItemOverride,
            BaseUnitPrice = Round(baseUnit, 4),
            MarkupPct = markup,
            UnitPrice = Math.Max(0m, unit),
            Quantity = quantity,
            TransportSurcharge = surcharge,
            LineSubtotal = subtotal,
            LineTotal = Round(subtotal + surcharge, 2),
        };
    }

    /// <summary>Computes the transport surcharge of a line.</summary>
    /// <param name="terms">The transport surcharge of the list.</param>
    /// <param name="subtotal">The line amount.</param>
    /// <param name="weightKg">The weight of the line.</param>
    /// <returns>The surcharge.</returns>
    public static decimal Surcharge(GeoSurchargeTerms terms, decimal subtotal, decimal weightKg)
    {
        ArgumentNullException.ThrowIfNull(terms);
        var (type, value, tiers) = terms;
        if (string.Equals(type, GeoSurchargeTypes.Percentage, StringComparison.Ordinal))
        {
            return Round(subtotal * value / 100m, 2);
        }

        if (!string.Equals(type, GeoSurchargeTypes.PerWeightTier, StringComparison.Ordinal))
        {
            return Round(value, 2);
        }

        var ordered = tiers.OrderBy(static t => t.UpToKg ?? decimal.MaxValue).ToList();
        if (ordered.Count == 0)
        {
            return 0m;
        }

        // A line heavier than the last closed tier takes the last tier.
        var tier = ordered.Find(t => t.UpToKg is null || weightKg <= t.UpToKg) ?? ordered[^1];
        return Round(tier.Amount, 2);
    }

    private static decimal Round(decimal amount, int decimals) => Math.Round(amount, decimals, MidpointRounding.AwayFromZero);
}
