// <copyright file="BackorderLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// An order line still to be delivered (Laravel "SalesOrderFulfillmentController::backorders").
/// </summary>
/// <param name="SalesOrderItemId">The line identifier.</param>
/// <param name="SalesOrderId">The owning order.</param>
/// <param name="OrderNumber">The number of the order.</param>
/// <param name="OrderDate">The date of the order.</param>
/// <param name="OrderStatus">The status of the order.</param>
/// <param name="ContactId">The customer of the order.</param>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="QuantityOrdered">The ordered quantity.</param>
/// <param name="QuantityDelivered">The delivered quantity.</param>
/// <param name="QuantityOpen">The quantity still to deliver.</param>
/// <param name="QuantityReserved">The reserved quantity.</param>
/// <param name="OpenNetValue">The net value of the open quantity at the net price of the line (two decimals).</param>
public sealed record BackorderLineDto(
    Guid SalesOrderItemId,
    Guid SalesOrderId,
    string OrderNumber,
    DateOnly OrderDate,
    string OrderStatus,
    Guid ContactId,
    Guid? ProductId,
    string Description,
    decimal QuantityOrdered,
    decimal QuantityDelivered,
    decimal QuantityOpen,
    decimal QuantityReserved,
    decimal OpenNetValue);
