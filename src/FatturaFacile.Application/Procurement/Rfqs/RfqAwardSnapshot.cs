// <copyright file="RfqAwardSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The lines and evaluatable bids of an RFQ an award chooses from.
/// </summary>
/// <param name="Lines">The RFQ lines.</param>
/// <param name="Bids">The bids that can win (submitted, revised, received, awarded or rejected).</param>
/// <param name="BidLines">The lines of those bids, by bid.</param>
public sealed record RfqAwardSnapshot(
    IReadOnlyList<RfqLine> Lines,
    IReadOnlyList<RfqBid> Bids,
    IReadOnlyDictionary<Guid, IReadOnlyList<RfqBidLine>> BidLines);
