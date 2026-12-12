// <copyright file="RebatePromotionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A trade promotion (Laravel "PromotionResource").
/// </summary>
/// <param name="Id">The promotion.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="DiscountType">The discount type: percentage or fixed amount.</param>
/// <param name="DiscountValue">The percentage or the amount.</param>
/// <param name="ProductId">The product the promotion is limited to.</param>
/// <param name="ContactId">The customer the promotion is limited to.</param>
/// <param name="MinQuantity">The minimum quantity.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="IsActive">Whether the promotion is switched on.</param>
/// <param name="State">The state today: active, scheduled, expired or inactive.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">When the promotion was created.</param>
/// <param name="UpdatedAt">When the promotion was last changed.</param>
public sealed record RebatePromotionDto(
    Guid Id,
    string Code,
    string Name,
    string DiscountType,
    decimal DiscountValue,
    Guid? ProductId,
    Guid? ContactId,
    decimal? MinQuantity,
    DateOnly StartsOn,
    DateOnly EndsOn,
    bool IsActive,
    string State,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
