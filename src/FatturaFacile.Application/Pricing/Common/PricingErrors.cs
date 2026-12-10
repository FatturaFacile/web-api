// <copyright file="PricingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Pricing.Common;

/// <summary>
/// The errors of the advanced pricing endpoints.
/// </summary>
public static class PricingErrors
{
    /// <summary>The code of a price list item that does not exist in the price list.</summary>
    public const string ItemNotFound = "price_list_item_not_found";

    /// <summary>The code of a customer special price that does not exist.</summary>
    public const string SpecialPriceNotFound = "special_price_not_found";

    /// <summary>The code of a margin policy that does not exist.</summary>
    public const string MarginPolicyNotFound = "margin_policy_not_found";

    /// <summary>Gets the error of a price list item that does not exist in the price list.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Item() => new(ItemNotFound, "Price list item not found.", parameters: null);

    /// <summary>Gets the error of a special price that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException SpecialPrice() => new(SpecialPriceNotFound, "Special price not found.", parameters: null);

    /// <summary>Gets the error of a margin policy that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException MarginPolicy() => new(MarginPolicyNotFound, "Margin policy not found.", parameters: null);
}
