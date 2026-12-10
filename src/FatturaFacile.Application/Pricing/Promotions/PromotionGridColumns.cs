// <copyright file="PromotionGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// The columns of the promotion grid.
/// </summary>
public static class PromotionGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<Promotion> Map { get; } = new GridColumnMap<Promotion>()
        .Add("id", p => p.Id)
        .Add("code", p => p.Code)
        .Add("name", p => p.Name)
        .Add("type", p => p.Type)
        .Add("valid_from", p => p.ValidFrom)
        .Add("valid_to", p => p.ValidTo)
        .Add("is_stackable", p => p.IsStackable)
        .Add("is_active", p => p.IsActive)
        .Add("created_at", p => p.CreatedAt);
}
