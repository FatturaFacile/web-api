// <copyright file="AcceptQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Accepts a quote on behalf of the customer, without a signature image ("POST /api/v1/invoicing/quotes/{id}/accept").
/// </summary>
/// <param name="Id">The quote to accept.</param>
public sealed record AcceptQuoteCommand(Guid Id) : ICommand<QuoteDto>, ITransactionalRequest;
