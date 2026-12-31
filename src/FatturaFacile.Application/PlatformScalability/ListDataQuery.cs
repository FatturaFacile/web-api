// <copyright file="ListDataQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Reads a page of a dataset.</summary>
/// <param name="Resource">The dataset.</param>
/// <param name="Filter">The filters.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Pagination">"offset" or "cursor".</param>
/// <param name="Cursor">The cursor.</param>
/// <param name="Total">Whether to count.</param>
/// <param name="Sort">The sort column.</param>
/// <param name="Direction">"asc" or "desc".</param>
public sealed record ListDataQuery(string Resource, DataFilter Filter, int? Page, int? PerPage, string? Pagination, string? Cursor, bool? Total, string? Sort, string? Direction) : IRequest<DataPageDto>;
