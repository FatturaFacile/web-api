// <copyright file="BlanketPricingLockModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// How a call-off order is priced ("blanket_agreements.pricing_lock_mode").
/// </summary>
public static class BlanketPricingLockModes
{
    /// <summary>
    /// The call-off takes the unit price and the discount of the contract.
    /// </summary>
    public const string FixedContractPrice = "fixed_contract_price";

    /// <summary>
    /// The call-off keeps the discount of the contract but is priced at the spot price.
    /// </summary>
    public const string SpotPriceWithDiscount = "spot_price_with_discount";

    /// <summary>
    /// Gets every mode.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [FixedContractPrice, SpotPriceWithDiscount];
}
