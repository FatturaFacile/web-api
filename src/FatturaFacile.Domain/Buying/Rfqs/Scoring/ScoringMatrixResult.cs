// <copyright file="ScoringMatrixResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs.Scoring;

/// <summary>
/// The scores of every bid of an RFQ (Laravel "ScoringMatrixResult").
/// </summary>
/// <param name="BidsById">The bid scores by bid.</param>
/// <param name="LowestTotalCostBidId">The bid with the lowest total cost of ownership.</param>
/// <param name="HighestScoreBidId">The bid with the highest weighted score.</param>
public sealed record ScoringMatrixResult(IReadOnlyDictionary<Guid, BidScoreResult> BidsById, Guid? LowestTotalCostBidId, Guid? HighestScoreBidId)
{
    /// <summary>
    /// Gets the empty matrix (no bid to score).
    /// </summary>
    public static ScoringMatrixResult Empty { get; } = new(new Dictionary<Guid, BidScoreResult>(), LowestTotalCostBidId: null, HighestScoreBidId: null);
}
