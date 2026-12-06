// <copyright file="AwardedItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// One RFQ line that goes to a supplier, with the winning bid and bid line.
/// </summary>
/// <param name="RfqLine">The RFQ line.</param>
/// <param name="Bid">The winning bid.</param>
/// <param name="BidLine">The winning bid line.</param>
public sealed record AwardedItem(RfqLine RfqLine, RfqBid Bid, RfqBidLine BidLine);
