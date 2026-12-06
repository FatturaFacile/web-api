// <copyright file="GetSalesOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Gets a sales order with its contact summary and its lines ("GET /api/v1/sales/orders/{id}").
/// </summary>
/// <param name="Id">The order identifier.</param>
public sealed record GetSalesOrderQuery(Guid Id) : IQuery<SalesOrderDto>;
