// <copyright file="SignQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Stores the signature of the customer and accepts the quote ("POST /api/v1/sales/quotes/{id}/signature"); a quote can
/// be signed only once.
/// </summary>
/// <param name="Id">The quote to sign.</param>
/// <param name="SignedBy">The name of the signer.</param>
/// <param name="SignatureBase64">The signature image: a base64 PNG, optionally prefixed as a data URI.</param>
public sealed record SignQuoteCommand(Guid Id, string? SignedBy, string? SignatureBase64) : ICommand<QuoteDto>, ITransactionalRequest;
