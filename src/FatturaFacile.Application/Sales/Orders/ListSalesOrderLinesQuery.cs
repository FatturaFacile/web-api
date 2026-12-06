// <copyright file="ListSalesOrderLinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Lists the lines of the orders that are not cancelled ("GET /api/v1/sales/order-lines"), newest first.
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="ContactId">Restricts the lines to the orders of a customer.</param>
/// <param name="ProductId">Restricts the lines to a product.</param>
/// <param name="OpenOnly">Keeps only the lines that are not fully delivered.</param>
public sealed record ListSalesOrderLinesQuery(GridRequest Grid, Guid? ContactId = null, Guid? ProductId = null, bool OpenOnly = false)
    : IQuery<GridResult<SalesOrderLineDto>>;
