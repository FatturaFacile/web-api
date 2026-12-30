// <copyright file="ListChainsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Lists the down-payment chains, filtered by customer, status, source and country (Laravel "DownPaymentChainController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="CustomerId">The customer, as sent.</param>
/// <param name="Status">The status.</param>
/// <param name="SourceType">The kind of source.</param>
/// <param name="SourceId">The source document, as sent.</param>
/// <param name="Country">The jurisdiction, IT or CH.</param>
/// <param name="Search">Part of the chain number, source number or customer name.</param>
/// <param name="PerPage">The page size, as sent.</param>
public sealed record ListChainsQuery(GridRequest Grid, string? CustomerId, string? Status, string? SourceType, string? SourceId, string? Country, string? Search, string? PerPage = null)
    : IQuery<GridResult<ChainDto>>;
