// <copyright file="PromotionTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Pricing;

/// <summary>
/// The kinds of promotion.
/// </summary>
public static class PromotionTypes
{
    /// <summary>For every "buy" units the customer pays "pay" units (3x2).</summary>
    public const string BuyXGetY = "BUY_X_GET_Y";

    /// <summary>A gift product when the cart reaches a quantity or an amount.</summary>
    public const string FreeGift = "FREE_GIFT";

    /// <summary>A percentage off the units of a complete bundle of products.</summary>
    public const string BundleDiscount = "BUNDLE_DISCOUNT";

    /// <summary>A percentage off the whole cart, by value tier.</summary>
    public const string CartValueTier = "CART_VALUE_TIER";

    /// <summary>Gets every promotion type.</summary>
    public static IReadOnlyList<string> All { get; } = [BuyXGetY, FreeGift, BundleDiscount, CartValueTier];

    /// <summary>
    /// Determines whether a promotion type is supported.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsValid(string? type) => type is not null && All.Contains(type, StringComparer.Ordinal);
}
