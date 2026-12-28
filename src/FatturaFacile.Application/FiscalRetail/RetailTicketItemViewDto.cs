// <copyright file="RetailTicketItemViewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A line of a ticket.</summary>
/// <param name="Id">The line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The net unit price before discounts.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="PromotionDiscount">The promotion discount, net.</param>
/// <param name="LineTotal">The gross total.</param>
/// <param name="ReturnedQuantity">What was returned.</param>
/// <param name="ReturnableQuantity">What can still be returned.</param>
public sealed record RetailTicketItemViewDto(
    Guid Id,
    Guid ProductId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    decimal PromotionDiscount,
    decimal LineTotal,
    decimal ReturnedQuantity,
    decimal ReturnableQuantity);
