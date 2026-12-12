// <copyright file="RebatePromotionGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// The columns of the promotions a grid may filter, sort and list.
/// </summary>
public static class RebatePromotionGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<RebatePromotion> Map { get; } = new GridColumnMap<RebatePromotion>()
        .Add("id", p => p.Id)
        .Add("code", p => p.Code)
        .Add("name", p => p.Name)
        .Add("discount_type", p => p.DiscountType)
        .Add("discount_value", p => p.DiscountValue)
        .Add("product_id", p => p.ProductId)
        .Add("contact_id", p => p.ContactId)
        .Add("starts_on", p => p.StartsOn)
        .Add("ends_on", p => p.EndsOn)
        .Add("is_active", p => p.IsActive)
        .Add("created_at", p => p.CreatedAt);
}
