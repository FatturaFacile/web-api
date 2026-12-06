// <copyright file="SubmitQuoteForApprovalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Puts a draft quote up for internal approval ("POST /api/v1/invoicing/quotes/{id}/submit-for-approval", Laravel
/// "SalesQuoteService::submitForApproval").
/// </summary>
/// <param name="Id">The quote to submit.</param>
public sealed record SubmitQuoteForApprovalCommand(Guid Id) : ICommand<QuoteApprovalSubmission>, ITransactionalRequest;
