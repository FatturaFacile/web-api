// <copyright file="CpqQuotePageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// A page of quote revisions (the "items, total, per_page, current_page" of the Laravel list).
/// </summary>
/// <param name="Items">The revisions of the page, newest first.</param>
/// <param name="Total">The revisions that match.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="CurrentPage">The page number, starting at 1.</param>
public sealed record CpqQuotePageDto(IReadOnlyList<CpqQuoteDto> Items, int Total, int PerPage, int CurrentPage);
