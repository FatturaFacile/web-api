// <copyright file="ListQuoteRevisionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Lists every revision of a quote, oldest first.
/// </summary>
/// <param name="QuoteId">Any revision of the quote.</param>
public sealed record ListQuoteRevisionsQuery(Guid QuoteId) : IQuery<IReadOnlyList<QuoteRevisionDto>>;
