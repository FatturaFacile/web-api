// <copyright file="ResolveGiftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// A free gift added by a promotion.
/// </summary>
/// <param name="ProductId">The gift product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price, always zero.</param>
/// <param name="IsGift">Always <see langword="true"/>.</param>
/// <param name="GiftValue">The value of the gift at the sale price.</param>
/// <param name="VatTreatment">How the VAT of the gift is treated.</param>
/// <param name="VatRecourseAmount">The VAT charged to the customer when the treatment has recourse.</param>
/// <param name="PromotionCode">The promotion that gives the gift.</param>
public sealed record ResolveGiftDto(
    Guid ProductId,
    string Quantity,
    string UnitPrice,
    bool IsGift,
    string GiftValue,
    string VatTreatment,
    string VatRecourseAmount,
    string PromotionCode);
