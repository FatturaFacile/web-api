// <copyright file="ApproveQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Approves a quote waiting for approval ("POST /api/v1/invoicing/quotes/{id}/approve"); reserved to the owner, admin and
/// sales manager roles.
/// </summary>
/// <param name="Id">The quote to approve.</param>
public sealed record ApproveQuoteCommand(Guid Id) : ICommand<QuoteDto>, ITransactionalRequest;
