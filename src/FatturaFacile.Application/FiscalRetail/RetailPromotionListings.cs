// <copyright file="RetailPromotionListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalRetail;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The grid columns of the promotions.</summary>
public static class RetailPromotionListings
{
    /// <summary>Gets the columns of the promotion list.</summary>
    public static GridColumnMap<RetailPromotion> Promotions { get; } = new GridColumnMap<RetailPromotion>()
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("type", x => x.Type)
        .Add("priority", x => x.Priority)
        .Add("is_active", x => x.IsActive)
        .Add("starts_at", x => x.StartsAt)
        .Add("ends_at", x => x.EndsAt)
        .Add("created_at", x => x.CreatedAt);
}
