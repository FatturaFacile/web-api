// <copyright file="QuoteApprovalEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The outcome of the evaluation of a quote against the approval ladder of the company.
/// </summary>
/// <param name="RequiredLevel">The highest level breached, 0 when the quote is within standard terms.</param>
/// <param name="Breaches">The tiers breached.</param>
/// <param name="Figures">The figures of the quote.</param>
public sealed record QuoteApprovalEvaluation(int RequiredLevel, IReadOnlyList<QuoteApprovalBreach> Breaches, MarginTotals Figures);
