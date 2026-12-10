// <copyright file="SpecialPriceGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// The columns of the customer special price grid.
/// </summary>
public static class SpecialPriceGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<CustomerSpecialPrice> Map { get; } = new GridColumnMap<CustomerSpecialPrice>()
        .Add("id", p => p.Id)
        .Add("customer_id", p => p.CustomerId)
        .Add("product_id", p => p.ProductId)
        .Add("fixed_price", p => p.FixedPrice)
        .Add("discount_mode", p => p.DiscountMode)
        .Add("currency", p => p.Currency)
        .Add("valid_from", p => p.ValidFrom)
        .Add("valid_to", p => p.ValidTo)
        .Add("created_at", p => p.CreatedAt);
}
