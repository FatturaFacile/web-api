// <copyright file="QuoteDiscountListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Simulates a list without creating it.</summary>
/// <param name="Body">The list.</param>
public sealed record QuoteDiscountListQuery(DiscountListRequest Body) : IQuery<ListQuoteDto>;
