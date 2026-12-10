// <copyright file="GetQuoteMarginQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Gets the industrial cost, the net price and the gross margin of a quote per line and in total; reserved to the roles that see costs.
/// </summary>
/// <param name="QuoteId">The quote.</param>
public sealed record GetQuoteMarginQuery(Guid QuoteId) : IQuery<MarginResult>;
