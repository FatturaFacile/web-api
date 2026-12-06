// <copyright file="ListSalesReturnsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Lists the sales returns, newest document date first ("GET /api/v1/sales/returns").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Status">The exact status filter.</param>
/// <param name="ContactId">Restricts the returns to a customer.</param>
public sealed record ListSalesReturnsQuery(GridRequest Grid, string? Status = null, Guid? ContactId = null)
    : IQuery<GridResult<SalesReturnDto>>;
