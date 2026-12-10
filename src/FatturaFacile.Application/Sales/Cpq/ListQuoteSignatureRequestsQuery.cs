// <copyright file="ListQuoteSignatureRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Lists the signature links of a quote with their status and audit metadata, newest first.
/// </summary>
/// <param name="QuoteId">The quote.</param>
public sealed record ListQuoteSignatureRequestsQuery(Guid QuoteId) : IQuery<IReadOnlyList<QuoteSignatureRequestDto>>;
