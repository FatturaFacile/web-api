// <copyright file="SubmitQuoteApprovalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Evaluates a quote against the approval tiers and opens the approval requests it needs (Laravel
/// "QuoteApprovalEvaluator::submit"): a quote within standard terms is left as it is.
/// </summary>
/// <param name="QuoteId">The quote.</param>
public sealed record SubmitQuoteApprovalCommand(Guid QuoteId) : ICommand<IReadOnlyList<QuoteApprovalRequestDto>>, ITransactionalRequest;
