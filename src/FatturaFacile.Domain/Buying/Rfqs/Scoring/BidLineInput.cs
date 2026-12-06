// <copyright file="BidLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs.Scoring;

/// <summary>
/// A bid line as the scoring sees it (Laravel "BidLineInput").
/// </summary>
/// <param name="BidLineId">The bid line.</param>
/// <param name="RfqLineId">The RFQ line the bid line answers.</param>
/// <param name="IsNoBid">Whether the supplier declined to quote the line.</param>
/// <param name="QuotedQuantity">The quoted quantity.</param>
/// <param name="UnitPrice">The gross unit price.</param>
/// <param name="DiscountPercent">The discount percentage.</param>
/// <param name="LeadTimeDays">The lead time in days.</param>
public sealed record BidLineInput(Guid BidLineId, Guid RfqLineId, bool IsNoBid, decimal QuotedQuantity, decimal UnitPrice, decimal DiscountPercent, int LeadTimeDays);
