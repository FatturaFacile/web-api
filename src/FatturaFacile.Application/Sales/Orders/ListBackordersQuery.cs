// <copyright file="ListBackordersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Lists the order lines still to be delivered of the open orders ("GET /api/v1/sales/backorders"), oldest order first.
/// </summary>
/// <param name="Grid">The grid parameters ("per_page" from 5 to 100).</param>
/// <param name="ContactId">Restricts the lines to the orders of a customer (must exist).</param>
/// <param name="ProductId">Restricts the lines to a product (must exist).</param>
public sealed record ListBackordersQuery(GridRequest Grid, Guid? ContactId = null, Guid? ProductId = null)
    : IQuery<GridResult<BackorderLineDto>>;
