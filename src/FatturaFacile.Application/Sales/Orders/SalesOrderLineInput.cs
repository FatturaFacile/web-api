// <copyright file="SalesOrderLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// An order line of a request body, before validation: a missing mandatory value is reported by the validator. The
/// cost, the unit of measure and the notes only come from a converted quote.
/// </summary>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity (greater than zero).</param>
/// <param name="UnitPrice">The unit price (not negative).</param>
/// <param name="TaxRate">The VAT rate percentage (0 to 100).</param>
/// <param name="DiscountPercentage">The discount percentage (0 to 100); a missing value is zero.</param>
/// <param name="CostPrice">The cost price of the unit; zero when not given.</param>
/// <param name="Uom">The unit of measure; the default unit when not given.</param>
/// <param name="Notes">The notes of the line.</param>
/// <param name="BlanketAgreementLineId">The blanket agreement line a call-off line consumes.</param>
public sealed record SalesOrderLineInput(
    Guid? ProductId,
    string? Description,
    decimal? Quantity,
    decimal? UnitPrice,
    decimal? TaxRate,
    decimal? DiscountPercentage,
    decimal? CostPrice = null,
    string? Uom = null,
    string? Notes = null,
    Guid? BlanketAgreementLineId = null);
