// <copyright file="ScoreOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>The result of scoring a customer.</summary>
/// <param name="Score">The weighted score, from 0 to 100.</param>
/// <param name="Lines">The breakdown by factor.</param>
public sealed record ScoreOutcome(decimal Score, IReadOnlyList<ScoreBreakdownLineDto> Lines);
