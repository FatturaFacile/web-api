// <copyright file="ListRfqsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Lists the requests for quotation, newest first (Laravel "ListRfqsHandler").
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, column filters).</param>
/// <param name="Status">The status to keep, if any.</param>
/// <param name="BuyerUserId">The buyer to keep, if any.</param>
/// <param name="DateFrom">The earliest response deadline day (yyyy-MM-dd), if any.</param>
/// <param name="DateTo">The latest response deadline day (yyyy-MM-dd), if any.</param>
/// <param name="Search">The text to look for in the title, number and description, if any.</param>
public sealed record ListRfqsQuery(GridRequest Grid, string? Status = null, string? BuyerUserId = null, string? DateFrom = null, string? DateTo = null, string? Search = null)
    : IQuery<GridResult<RfqDto>>;
