// <copyright file="ListSalesOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Lists the sales orders ("GET /api/v1/sales/orders"): newest document date first unless the grid sorts differently.
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Status">The exact status filter, when any.</param>
public sealed record ListSalesOrdersQuery(GridRequest Grid, string? Status = null) : IQuery<GridResult<SalesOrderDto>>;
