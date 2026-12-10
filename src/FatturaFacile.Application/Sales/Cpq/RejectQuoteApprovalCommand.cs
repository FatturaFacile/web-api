// <copyright file="RejectQuoteApprovalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Rejects the quote at the lowest pending approval level the caller can decide; the other pending levels are closed.
/// </summary>
/// <param name="QuoteId">The quote.</param>
/// <param name="RejectionReason">The reason of the rejection.</param>
public sealed record RejectQuoteApprovalCommand(Guid QuoteId, string? RejectionReason) : ICommand<QuoteApprovalRequestDto>, ITransactionalRequest;
