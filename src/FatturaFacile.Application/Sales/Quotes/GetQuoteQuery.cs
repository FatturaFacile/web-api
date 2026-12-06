// <copyright file="GetQuoteQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Gets a quote with its contact summary and its lines ("GET /api/v1/sales/quotes/{id}").
/// </summary>
/// <param name="Id">The quote identifier.</param>
public sealed record GetQuoteQuery(Guid Id) : IQuery<QuoteDto>;
