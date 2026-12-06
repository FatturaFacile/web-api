// <copyright file="PurchasePricingPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// The price of one order line as the pricing preview computes it. Every figure is a decimal string.
/// </summary>
/// <param name="DiscountCascade">The discount steps that apply, in percent (four decimals each).</param>
/// <param name="EffectiveDiscountPercent">The single percentage equal to the cascade (four decimals).</param>
/// <param name="NetUnitPrice">The unit price after the discounts (four decimals).</param>
/// <param name="LineNetAmount">The net amount (two decimals).</param>
/// <param name="LineTaxAmount">The tax amount (two decimals).</param>
/// <param name="LineTotalAmount">The total amount (two decimals).</param>
/// <param name="QuantityBase">The quantity in base units (four decimals).</param>
/// <param name="NetPricePerBaseUnit">The net price of one base unit (six decimals).</param>
/// <param name="LineNetAmountCompanyCurrency">The net amount in the company currency (two decimals).</param>
public sealed record PurchasePricingPreviewDto(
    IReadOnlyList<string> DiscountCascade,
    string EffectiveDiscountPercent,
    string NetUnitPrice,
    string LineNetAmount,
    string LineTaxAmount,
    string LineTotalAmount,
    string QuantityBase,
    string NetPricePerBaseUnit,
    string LineNetAmountCompanyCurrency);
