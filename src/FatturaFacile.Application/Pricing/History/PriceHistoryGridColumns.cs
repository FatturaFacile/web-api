// <copyright file="PriceHistoryGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.Application.Pricing.History;

/// <summary>
/// The columns of the price history grid.
/// </summary>
public static class PriceHistoryGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<PriceListHistory> Map { get; } = new GridColumnMap<PriceListHistory>()
        .Add("id", h => h.Id)
        .Add("price_list_id", h => h.PriceListId)
        .Add("price_list_item_id", h => h.PriceListItemId)
        .Add("product_id", h => h.ProductId)
        .Add("old_price", h => h.OldPrice)
        .Add("new_price", h => h.NewPrice)
        .Add("effective_at", h => h.EffectiveAt)
        .Add("reason", h => h.Reason);
}
