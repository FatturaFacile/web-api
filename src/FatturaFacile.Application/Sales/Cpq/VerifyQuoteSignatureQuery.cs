// <copyright file="VerifyQuoteSignatureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Recomputes the hash of the quote payload and compares it with the hash stored at signature.
/// </summary>
/// <param name="QuoteId">The quote.</param>
/// <param name="RequestId">The signature link.</param>
public sealed record VerifyQuoteSignatureQuery(Guid QuoteId, Guid RequestId) : IQuery<QuoteSignatureVerificationDto>;
