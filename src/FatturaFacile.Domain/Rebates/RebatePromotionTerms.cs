// <copyright file="RebatePromotionTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The discount, the scope and the dates of a trade promotion.
/// </summary>
/// <param name="DiscountType">The discount type, see <see cref="RebateDiscountTypes"/>.</param>
/// <param name="DiscountValue">The percentage or the amount.</param>
/// <param name="ProductId">The product the promotion is limited to, or <see langword="null"/>.</param>
/// <param name="ContactId">The customer the promotion is limited to, or <see langword="null"/>.</param>
/// <param name="MinQuantity">The minimum quantity, or <see langword="null"/>.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="Notes">The notes, if any.</param>
public sealed record RebatePromotionTerms(string DiscountType, decimal DiscountValue, Guid? ProductId, Guid? ContactId, decimal? MinQuantity, DateOnly StartsOn, DateOnly EndsOn, string? Notes);
