// <copyright file="PriceListItemApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Writes the fields a request names onto a price list item; the fields it leaves out keep their value.
/// </summary>
public static class PriceListItemApplier
{
    /// <summary>
    /// Applies the fields to the item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="fields">The fields.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The quantity range or the validity is inconsistent.</exception>
    public static void Apply(PriceListItem item, PriceListItemFields fields)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(fields);
        if (fields.ProductId.HasValue || fields.Price.HasValue)
        {
            item.Reprice(fields.ProductId.Or(item.ProductId) ?? item.ProductId, fields.Price.Or(item.Price) ?? item.Price);
        }

        if (fields.MinQuantity.HasValue || fields.MaxQuantity.HasValue)
        {
            item.SetQuantityRange(
                fields.MinQuantity.HasValue ? fields.MinQuantity.Value : item.MinQuantity,
                fields.MaxQuantity.HasValue ? fields.MaxQuantity.Value : item.MaxQuantity);
        }

        if (fields.DiscountCascade.HasValue || fields.DiscountMode.HasValue)
        {
            item.SetDiscount(
                fields.DiscountCascade.HasValue ? PricingRules.NormalizeCascade(fields.DiscountCascade) : item.DiscountCascade,
                fields.DiscountMode.HasValue ? fields.DiscountMode.Value : item.DiscountMode);
        }

        if (fields.ValidFrom.HasValue || fields.ValidTo.HasValue)
        {
            item.SetValidity(fields.ValidFrom.Or(item.ValidFrom), fields.ValidTo.Or(item.ValidTo));
        }
    }
}
