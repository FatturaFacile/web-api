// <copyright file="AppliedPromotionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// A promotion that applied to the resolved cart.
/// </summary>
/// <param name="PromotionId">The promotion.</param>
/// <param name="Code">The code.</param>
/// <param name="Type">The type.</param>
/// <param name="DiscountAmount">The discount it gave, four decimals.</param>
/// <param name="Stackable">Whether it combines with the others.</param>
public sealed record AppliedPromotionDto(Guid PromotionId, string Code, string Type, string DiscountAmount, bool Stackable);
