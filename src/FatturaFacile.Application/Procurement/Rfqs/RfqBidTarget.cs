// <copyright file="RfqBidTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// What a bid is checked and stored against.
/// </summary>
/// <param name="Lines">The lines of the RFQ.</param>
/// <param name="Existing">The bid the supplier already has, if any.</param>
public sealed record RfqBidTarget(IReadOnlyList<RfqLine> Lines, RfqBid? Existing);
