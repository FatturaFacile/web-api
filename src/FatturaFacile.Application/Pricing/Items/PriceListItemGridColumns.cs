// <copyright file="PriceListItemGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// The columns of the price list item grid.
/// </summary>
public static class PriceListItemGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<PriceListItem> Map { get; } = new GridColumnMap<PriceListItem>()
        .Add("id", i => i.Id)
        .Add("product_id", i => i.ProductId)
        .Add("price", i => i.Price)
        .Add("min_quantity", i => i.MinQuantity)
        .Add("max_quantity", i => i.MaxQuantity)
        .Add("discount_mode", i => i.DiscountMode)
        .Add("valid_from", i => i.ValidFrom)
        .Add("valid_to", i => i.ValidTo)
        .Add("created_at", i => i.CreatedAt);
}
