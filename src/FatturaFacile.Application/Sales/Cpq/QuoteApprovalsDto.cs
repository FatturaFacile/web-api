// <copyright file="QuoteApprovalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The approval status of a quote: what it needs, whether it is cleared and the decision of each level.
/// </summary>
/// <param name="Evaluation">The levels the quote needs.</param>
/// <param name="Cleared">Whether the quote may go to the customer.</param>
/// <param name="Requests">The approval requests, by level.</param>
public sealed record QuoteApprovalsDto(QuoteApprovalEvaluationDto Evaluation, bool Cleared, IReadOnlyList<QuoteApprovalRequestDto> Requests);
