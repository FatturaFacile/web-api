// <copyright file="RevokeQuoteSignatureLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Revokes a signature link that is still pending.
/// </summary>
/// <param name="QuoteId">The quote.</param>
/// <param name="RequestId">The signature link.</param>
public sealed record RevokeQuoteSignatureLinkCommand(Guid QuoteId, Guid RequestId) : ICommand<QuoteSignatureRequestDto>, ITransactionalRequest;
