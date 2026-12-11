// <copyright file="ListCustomerReturnsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Lists the customer returns, the latest request first ("GET /api/v1/returns/customer-returns").
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, column filters).</param>
/// <param name="Status">Only the returns in this status.</param>
/// <param name="Channel">Only the returns of this channel.</param>
/// <param name="Search">Part of the return number.</param>
public sealed record ListCustomerReturnsQuery(GridRequest Grid, string? Status, string? Channel, string? Search) : IQuery<GridResult<CustomerReturnDto>>;
