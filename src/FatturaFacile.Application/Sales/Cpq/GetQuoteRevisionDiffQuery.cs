// <copyright file="GetQuoteRevisionDiffQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Compares two revisions of the same quote.
/// </summary>
/// <param name="QuoteId">The first revision.</param>
/// <param name="OtherId">The second revision.</param>
public sealed record GetQuoteRevisionDiffQuery(Guid QuoteId, Guid OtherId) : IQuery<QuoteDiffDto>;
