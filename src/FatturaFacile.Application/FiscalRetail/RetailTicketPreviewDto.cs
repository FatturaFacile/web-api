// <copyright file="RetailTicketPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>What a ticket would be, without registering it.</summary>
/// <param name="Items">The lines, discount lines included.</param>
/// <param name="Promotions">The promotions applied.</param>
/// <param name="DiscountTotal">The discount without VAT.</param>
/// <param name="TotalNet">The total without VAT.</param>
/// <param name="TotalTax">The VAT.</param>
/// <param name="TotalGross">The total with VAT.</param>
public sealed record RetailTicketPreviewDto(
    IReadOnlyList<RetailTicketItemDto> Items,
    IReadOnlyList<RetailAppliedPromotionDto> Promotions,
    decimal DiscountTotal,
    decimal TotalNet,
    decimal TotalTax,
    decimal TotalGross);
