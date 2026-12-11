// <copyright file="ListWarrantiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Lists the warranties by end date ("GET /api/v1/returns/warranties").
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, column filters).</param>
/// <param name="Status">Only the warranties in this status.</param>
/// <param name="ProductId">Only the warranties of this product.</param>
/// <param name="ContactId">Only the warranties of this customer.</param>
/// <param name="Search">Part of the serial or lot number.</param>
/// <param name="Expiring">Only the active warranties ending within that many days from today (1 to 3650).</param>
/// <param name="Expired">"true" for the active warranties already past their end date.</param>
public sealed record ListWarrantiesQuery(
    GridRequest Grid,
    string? Status,
    string? ProductId,
    string? ContactId,
    string? Search,
    string? Expiring,
    string? Expired) : IQuery<GridResult<WarrantyDto>>;
