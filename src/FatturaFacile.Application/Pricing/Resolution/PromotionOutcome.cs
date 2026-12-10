// <copyright file="PromotionOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// What the active promotions did to a cart.
/// </summary>
/// <param name="Applied">The promotions that applied, in order.</param>
/// <param name="Gifts">The free gifts.</param>
/// <param name="DocumentDiscount">The discount on the whole cart.</param>
public sealed record PromotionOutcome(IReadOnlyList<AppliedPromotionDto> Applied, IReadOnlyList<ResolveGiftDto> Gifts, decimal DocumentDiscount);
