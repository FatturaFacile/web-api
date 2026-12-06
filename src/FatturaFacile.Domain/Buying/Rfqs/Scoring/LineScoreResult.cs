// <copyright file="LineScoreResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Domain.Buying.Rfqs.Scoring;

/// <summary>
/// The scores of one bid line (Laravel "LineScoreResult").
/// </summary>
/// <param name="BidId">The bid.</param>
/// <param name="BidLineId">The bid line.</param>
/// <param name="RfqLineId">The RFQ line.</param>
/// <param name="IsNoBid">Whether the line was not quoted.</param>
/// <param name="NetUnitPrice">The net unit price (after the discount).</param>
/// <param name="LineTotalNet">The net line total.</param>
/// <param name="NormalizedNetUnitPrice">The net unit price in the RFQ currency.</param>
/// <param name="NormalizedLineTotalNet">The net line total in the RFQ currency.</param>
/// <param name="LeadTimeDays">The lead time in days.</param>
/// <param name="PriceScore">The price score (0 to 100).</param>
/// <param name="LeadTimeScore">The lead time score (0 to 100).</param>
/// <param name="SupplierRatingScore">The supplier rating score (0 to 100).</param>
/// <param name="LineWeightedScore">The weighted score of the line.</param>
/// <param name="IsLowestPrice">Whether it is the lowest price of the RFQ line.</param>
/// <param name="IsFastestDelivery">Whether it is the fastest delivery of the RFQ line.</param>
/// <param name="IsHighestScore">Whether it is the highest score of the RFQ line.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat scoring result.")]
public sealed record LineScoreResult(
    Guid BidId,
    Guid BidLineId,
    Guid RfqLineId,
    bool IsNoBid,
    decimal NetUnitPrice,
    decimal LineTotalNet,
    decimal NormalizedNetUnitPrice,
    decimal NormalizedLineTotalNet,
    int LeadTimeDays,
    decimal PriceScore,
    decimal LeadTimeScore,
    decimal SupplierRatingScore,
    decimal LineWeightedScore,
    bool IsLowestPrice,
    bool IsFastestDelivery,
    bool IsHighestScore);
