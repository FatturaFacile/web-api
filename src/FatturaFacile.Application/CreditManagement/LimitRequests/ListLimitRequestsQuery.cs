// <copyright file="ListLimitRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Lists the credit limit requests, the latest first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="CustomerId">The customer to keep, as sent.</param>
/// <param name="Status">The status to keep, as sent.</param>
public sealed record ListLimitRequestsQuery(GridRequest Grid, string? CustomerId, string? Status) : IQuery<GridResult<LimitRequestDto>>;
