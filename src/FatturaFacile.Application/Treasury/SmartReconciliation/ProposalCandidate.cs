// <copyright file="ProposalCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>A match found by one rule.</summary>
/// <param name="Document">The document.</param>
/// <param name="Rule">One of <see cref="MatchRules"/>.</param>
/// <param name="Confidence">0 to 100.</param>
/// <param name="Assessment">How the amount settles it.</param>
/// <param name="Reasons">Why it matched.</param>
public sealed record ProposalCandidate(OpenDocument Document, string Rule, int Confidence, AmountAssessment Assessment, IReadOnlyList<string> Reasons);
