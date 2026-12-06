// <copyright file="RejectQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Rejects a quote waiting for approval ("POST /api/v1/invoicing/quotes/{id}/reject"); reserved to the owner, admin and
/// sales manager roles.
/// </summary>
/// <param name="Id">The quote to reject.</param>
/// <param name="Reason">The optional reason, appended to the notes of the quote (at most 1000 characters).</param>
public sealed record RejectQuoteCommand(Guid Id, string? Reason) : ICommand<QuoteDto>, ITransactionalRequest;
