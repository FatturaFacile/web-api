// <copyright file="PriceListHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Pricing.History;

/// <summary>
/// One row of the price history as the API exposes it: the stored attributes plus the name of the user who changed the price.
/// </summary>
/// <param name="Id">The row identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="PriceListId">The price list.</param>
/// <param name="PriceListItemId">The price list item.</param>
/// <param name="CustomerSpecialPriceId">The customer special price.</param>
/// <param name="ProductId">The product.</param>
/// <param name="OldPrice">The price before the change, four decimals.</param>
/// <param name="NewPrice">The price after the change, four decimals.</param>
/// <param name="OldDiscountCascade">The discount cascade before the change.</param>
/// <param name="NewDiscountCascade">The discount cascade after the change.</param>
/// <param name="EffectiveAt">When the change took effect.</param>
/// <param name="ChangedByUserId">The user who made the change.</param>
/// <param name="Reason">The reason of the change.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="ChangedByName">The name of the user who made the change.</param>
public sealed record PriceListHistoryDto(
    Guid Id,
    Guid? TenantId,
    Guid? PriceListId,
    Guid? PriceListItemId,
    Guid? CustomerSpecialPriceId,
    Guid? ProductId,
    [property: FixedScaleDecimal(4)] decimal? OldPrice,
    [property: FixedScaleDecimal(4)] decimal? NewPrice,
    string? OldDiscountCascade,
    string? NewDiscountCascade,
    DateTime EffectiveAt,
    Guid? ChangedByUserId,
    string? Reason,
    DateTime? CreatedAt,
    string? ChangedByName);
