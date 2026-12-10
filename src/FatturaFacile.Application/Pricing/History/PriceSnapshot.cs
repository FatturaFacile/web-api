// <copyright file="PriceSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.Application.Pricing.History;

/// <summary>
/// The price and discount of a price list item or a special price at one moment: what the price history compares and keeps.
/// </summary>
/// <param name="Price">The price.</param>
/// <param name="DiscountCascade">The discount cascade.</param>
/// <param name="DiscountMode">The discount mode.</param>
public sealed record PriceSnapshot(decimal? Price, string? DiscountCascade, string DiscountMode)
{
    /// <summary>Takes the snapshot of a price list item.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The snapshot.</returns>
    public static PriceSnapshot Of(PriceListItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new PriceSnapshot(item.Price, item.DiscountCascade, item.DiscountMode);
    }

    /// <summary>Takes the snapshot of a customer special price.</summary>
    /// <param name="special">The special price.</param>
    /// <returns>The snapshot.</returns>
    public static PriceSnapshot Of(CustomerSpecialPrice special)
    {
        ArgumentNullException.ThrowIfNull(special);
        return new PriceSnapshot(special.FixedPrice, special.DiscountCascade, special.DiscountMode);
    }
}
