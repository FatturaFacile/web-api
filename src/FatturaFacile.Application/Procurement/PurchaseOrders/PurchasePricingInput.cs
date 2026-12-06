// <copyright file="PurchasePricingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// The fields of a pricing preview request: one line priced without saving anything.
/// </summary>
public sealed record PurchasePricingInput
{
    /// <summary>
    /// Gets the quantity (required, greater than zero).
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the unit price before the discounts (required, not negative).
    /// </summary>
    public Optional<decimal?> UnitPrice { get; init; }

    /// <summary>
    /// Gets the cascading discounts in percent.
    /// </summary>
    public Optional<IReadOnlyList<decimal>?> DiscountCascade { get; init; }

    /// <summary>
    /// Gets the factor that turns one order unit into base units.
    /// </summary>
    public Optional<decimal?> UomConversionFactor { get; init; }

    /// <summary>
    /// Gets the exchange rate to the company currency.
    /// </summary>
    public Optional<decimal?> ExchangeRate { get; init; }

    /// <summary>
    /// Gets the tax rate in percent.
    /// </summary>
    public Optional<decimal?> TaxRate { get; init; }
}
