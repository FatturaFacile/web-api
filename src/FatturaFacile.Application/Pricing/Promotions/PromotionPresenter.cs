// <copyright file="PromotionPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Pricing.SpecialPrices;
using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Builds the view of a promotion.
/// </summary>
public static class PromotionPresenter
{
    /// <summary>Builds the view.</summary>
    /// <param name="promotion">The promotion.</param>
    /// <returns>The view.</returns>
    public static PromotionDto Present(Promotion promotion)
    {
        ArgumentNullException.ThrowIfNull(promotion);
        using var rules = JsonDocument.Parse(promotion.Rules);
        return new PromotionDto(
            promotion.Id,
            promotion.TenantId,
            promotion.Code,
            promotion.Name,
            promotion.Type,
            rules.RootElement.Clone(),
            SpecialPricePresenter.Midnight(promotion.ValidFrom),
            SpecialPricePresenter.Midnight(promotion.ValidTo),
            promotion.IsStackable,
            promotion.IsActive,
            promotion.CreatedAt,
            promotion.UpdatedAt,
            promotion.CreatedBy,
            promotion.UpdatedBy,
            promotion.DeletedBy);
    }
}
