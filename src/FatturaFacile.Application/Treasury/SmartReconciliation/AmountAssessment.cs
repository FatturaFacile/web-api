// <copyright file="AmountAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>How a movement settles a document, in the currency of the document.</summary>
/// <param name="Kind">One of <see cref="AssessmentKinds"/>.</param>
/// <param name="MatchedAmount">The amount that settles the document.</param>
/// <param name="FeeAmount">The bank commission.</param>
/// <param name="FxDifference">The exchange gain (positive) or loss.</param>
/// <param name="ResidualAmount">What stays open.</param>
/// <param name="Rate">The rate from the movement currency to the document currency.</param>
public sealed record AmountAssessment(string Kind, decimal MatchedAmount, decimal FeeAmount, decimal FxDifference, decimal ResidualAmount, decimal? Rate = null)
{
    /// <summary>Gets a value indicating whether the document is settled completely.</summary>
    public bool IsComplete => !string.Equals(Kind, AssessmentKinds.Partial, StringComparison.Ordinal);
}
