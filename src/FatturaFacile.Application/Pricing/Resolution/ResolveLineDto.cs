// <copyright file="ResolveLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// A resolved sales line. Amounts are decimal strings (four decimals, margins two) like the Laravel engine writes them.
/// </summary>
/// <param name="Index">The position of the line in the request.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="BasePrice">The base price before any discount.</param>
/// <param name="PriceSource">The tier the base price came from.</param>
/// <param name="PriceListId">The price list of the base price, if any.</param>
/// <param name="DiscountCascade">The cascade of the price list item or special price.</param>
/// <param name="DiscountMode">The mode of that cascade.</param>
/// <param name="ManualDiscountCascade">The manual cascade of the line.</param>
/// <param name="DiscountPercentage">The overall discount of the base price in percent, two decimals.</param>
/// <param name="RoundingMode">The rounding mode applied.</param>
/// <param name="RoundingDelta">The change the rounding made.</param>
/// <param name="NetUnitPrice">The net unit price after the cascades and the rounding.</param>
/// <param name="LineTotal">The net unit price times the quantity.</param>
/// <param name="Trace">The rules that produced the price, in order.</param>
/// <param name="PromotionDiscount">The share of the promotions charged to the line.</param>
/// <param name="LineNetTotal">The line total less the promotion discount.</param>
/// <param name="EffectiveUnitPrice">The line net total per unit.</param>
/// <param name="Cost">The unit cost the margin was computed against.</param>
/// <param name="MarginPercent">The gross margin in percent, or <see langword="null"/>.</param>
/// <param name="MarginStatus">The margin verdict (OK, WARNING or BLOCKED).</param>
/// <param name="MarginThresholdPercent">The minimum margin of the applicable policy.</param>
/// <param name="RequiresApprovalRole">The role the policy asks for to approve an override.</param>
public sealed record ResolveLineDto(
    int Index,
    Guid ProductId,
    string Quantity,
    string BasePrice,
    string PriceSource,
    Guid? PriceListId,
    string DiscountCascade,
    string DiscountMode,
    string ManualDiscountCascade,
    string DiscountPercentage,
    string RoundingMode,
    string RoundingDelta,
    string NetUnitPrice,
    string LineTotal,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Trace,
    string PromotionDiscount,
    string LineNetTotal,
    string EffectiveUnitPrice,
    string Cost,
    string? MarginPercent,
    string MarginStatus,
    string? MarginThresholdPercent,
    string? RequiresApprovalRole);
