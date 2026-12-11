// <copyright file="ListRmasQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Lists the return authorisations, the latest request first ("GET /api/v1/returns/rmas").
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, column filters).</param>
/// <param name="Status">Only the returns in this status.</param>
/// <param name="ContactId">Only the returns of this customer.</param>
/// <param name="ReasonCode">Only the returns with this reason.</param>
/// <param name="Search">Part of the return number.</param>
/// <param name="From">Only the returns requested from this day, "yyyy-MM-dd".</param>
/// <param name="To">Only the returns requested up to this day, "yyyy-MM-dd".</param>
public sealed record ListRmasQuery(
    GridRequest Grid,
    string? Status,
    string? ContactId,
    string? ReasonCode,
    string? Search,
    string? From,
    string? To) : IQuery<GridResult<RmaDto>>;
