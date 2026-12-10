// <copyright file="ListCpqQuotesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Lists the quote revisions, newest first ("GET /api/v1/cpq/quotes"); a filter that is not a valid value matches nothing.
/// </summary>
/// <param name="Status">The status to keep.</param>
/// <param name="ContactId">The customer record to keep.</param>
/// <param name="SalesRepId">The sales representative to keep.</param>
/// <param name="ExpiringBefore">The day the validity must not exceed.</param>
/// <param name="PerPage">The page size, from 1 to 100.</param>
/// <param name="RootQuoteId">The quote whose revisions to keep.</param>
/// <param name="Page">The page number, starting at 1.</param>
public sealed record ListCpqQuotesQuery(string? Status, string? ContactId, string? SalesRepId, string? ExpiringBefore, int PerPage, string? RootQuoteId, int Page = 1) : IQuery<CpqQuotePageDto>;
