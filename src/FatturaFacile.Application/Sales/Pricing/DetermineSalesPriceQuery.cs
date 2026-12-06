// <copyright file="DetermineSalesPriceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Determines the price a sales document line gets ("GET /api/v1/sales/pricing/price", Laravel "SalesPriceRequest"): the
/// list price from the price list given, else the list of the customer, else the default list; then the discount policy
/// given plus every active auto-apply promotion valid on the date.
/// </summary>
public sealed record DetermineSalesPriceQuery : IQuery<SalesPriceDto>
{
    /// <summary>
    /// Gets the product (required, must exist).
    /// </summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>
    /// Gets the customer (must exist).
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the line quantity (greater than 0); 1 when missing.
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the document date; today on the calendar of the company when missing.
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>
    /// Gets the price list to start from (must exist).
    /// </summary>
    public Optional<Guid?> PriceListId { get; init; }

    /// <summary>
    /// Gets the discount policy named on the document (must exist).
    /// </summary>
    public Optional<Guid?> DiscountPolicyId { get; init; }

    /// <summary>
    /// Gets the order amount, for the promotions with a minimum order amount (0 or more).
    /// </summary>
    public Optional<decimal?> OrderAmount { get; init; }
}
