// <copyright file="ApproveQuoteApprovalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Approves the lowest pending approval level the caller can decide; the last approval approves the quote.
/// </summary>
/// <param name="QuoteId">The quote.</param>
/// <param name="RejectionReason">An optional text that is validated but never used (the request is shared with the rejection).</param>
public sealed record ApproveQuoteApprovalCommand(Guid QuoteId, string? RejectionReason = null) : ICommand<QuoteApprovalRequestDto>, ITransactionalRequest;
