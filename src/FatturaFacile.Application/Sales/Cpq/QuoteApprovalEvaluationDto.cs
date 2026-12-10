// <copyright file="QuoteApprovalEvaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The levels a quote needs against the approval tiers, as the caller may see them.
/// </summary>
/// <param name="RequiredLevel">The highest level breached, 0 when the quote is within standard terms.</param>
/// <param name="Breaches">The levels breached with their thresholds.</param>
/// <param name="Figures">The cost and margin figures, or null for the roles that do not see costs.</param>
public sealed record QuoteApprovalEvaluationDto(int RequiredLevel, IReadOnlyList<QuoteApprovalBreach> Breaches, MarginTotals? Figures);
