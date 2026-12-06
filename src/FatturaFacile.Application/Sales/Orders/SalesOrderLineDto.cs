// <copyright file="SalesOrderLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// An order line of the cross-order list (Laravel "SalesOrderLineController::index"): numbers are plain JSON numbers.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="SalesOrderId">The owning order.</param>
/// <param name="OrderNumber">The number of the order.</param>
/// <param name="OrderDate">The date of the order.</param>
/// <param name="Contact">The company name of the customer, else the full name of the person.</param>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The ordered quantity.</param>
/// <param name="QuantityDelivered">The delivered quantity.</param>
/// <param name="OpenQuantity">The quantity still to deliver, rounded to four decimals.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The VAT rate percentage.</param>
/// <param name="DiscountPercentage">The discount percentage.</param>
/// <param name="LineTotal">The taxable total of the line.</param>
public sealed record SalesOrderLineDto(
    Guid Id,
    Guid SalesOrderId,
    string OrderNumber,
    DateOnly OrderDate,
    string Contact,
    Guid? ProductId,
    string Description,
    decimal Quantity,
    decimal QuantityDelivered,
    decimal OpenQuantity,
    decimal UnitPrice,
    decimal TaxRate,
    decimal DiscountPercentage,
    decimal LineTotal);
