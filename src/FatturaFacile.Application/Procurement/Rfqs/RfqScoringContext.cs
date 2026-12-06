// <copyright file="RfqScoringContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs.Scoring;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The bids of an RFQ with their lines, the supplier ratings and the resulting scores.
/// </summary>
/// <param name="Lines">The RFQ lines.</param>
/// <param name="Bids">The evaluatable bids.</param>
/// <param name="BidLines">The lines of each bid.</param>
/// <param name="Ratings">The rating score of each supplier.</param>
/// <param name="Matrix">The scores.</param>
public sealed record RfqScoringContext(
    IReadOnlyList<RfqLine> Lines,
    IReadOnlyList<RfqBid> Bids,
    IReadOnlyDictionary<Guid, IReadOnlyList<RfqBidLine>> BidLines,
    IReadOnlyDictionary<Guid, decimal> Ratings,
    ScoringMatrixResult Matrix);
