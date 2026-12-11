// <copyright file="ShelfLifeRuleListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The columns of the grid of the shelf-life rules.
/// </summary>
public static class ShelfLifeRuleListing
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and list the values of.
    /// </summary>
    public static GridColumnMap<CustomerShelfLifeRule> Columns { get; } = new GridColumnMap<CustomerShelfLifeRule>()
        .Add("id", r => r.Id)
        .Add("customer_id", r => r.CustomerId)
        .Add("sales_channel", r => r.SalesChannel)
        .Add("stock_item_id", r => r.StockItemId)
        .Add("stock_item_category_id", r => r.StockItemCategoryId)
        .Add("min_residual_days", r => r.MinResidualDays)
        .Add("min_residual_percent", r => r.MinResidualPercent)
        .Add("enforcement_mode", r => r.EnforcementMode)
        .Add("reference_date_type", r => r.ReferenceDateType)
        .Add("priority", r => r.Priority)
        .Add("is_active", r => r.IsActive)
        .Add("created_at", r => r.CreatedAt);
}
