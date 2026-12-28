// <copyright file="RetailPromotionTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>The kinds of POS promotion.</summary>
public static class RetailPromotionTypes
{
    /// <summary>A percentage off.</summary>
    public const string Percentage = "percentage";

    /// <summary>A fixed amount off.</summary>
    public const string Fixed = "fixed";

    /// <summary>Buy X units of a product, get Y free.</summary>
    public const string BuyXGetY = "buy_x_get_y";

    /// <summary>Gets all the kinds.</summary>
    public static IReadOnlyList<string> All { get; } = [Percentage, Fixed, BuyXGetY];
}
