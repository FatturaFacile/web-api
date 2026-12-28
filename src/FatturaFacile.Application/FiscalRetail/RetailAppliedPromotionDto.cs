// <copyright file="RetailAppliedPromotionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A promotion applied to a ticket.</summary>
/// <param name="PromotionId">The promotion.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="DiscountNet">The discount without VAT.</param>
/// <param name="ByRate">The discount by VAT rate.</param>
public sealed record RetailAppliedPromotionDto(Guid PromotionId, string Code, string Name, decimal DiscountNet, IReadOnlyList<RetailRateDiscountDto> ByRate);
