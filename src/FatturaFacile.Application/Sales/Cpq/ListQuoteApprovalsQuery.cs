// <copyright file="ListQuoteApprovalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Gets the approval levels a quote needs and the decision of each level.
/// </summary>
/// <param name="QuoteId">The quote.</param>
public sealed record ListQuoteApprovalsQuery(Guid QuoteId) : IQuery<QuoteApprovalsDto>;
