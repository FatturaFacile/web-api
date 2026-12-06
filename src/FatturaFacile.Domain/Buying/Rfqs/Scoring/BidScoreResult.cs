// <copyright file="BidScoreResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Domain.Buying.Rfqs.Scoring;

/// <summary>
/// The scores of one bid (Laravel "BidScoreResult").
/// </summary>
/// <param name="BidId">The bid.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="TotalNetAmount">The net total of the quoted lines.</param>
/// <param name="TotalLandedCost">The landed cost.</param>
/// <param name="NormalizedLandedCost">The landed cost in the RFQ currency.</param>
/// <param name="WeightedOverallScore">The weighted overall score.</param>
/// <param name="QuotedLineCount">The number of quoted lines.</param>
/// <param name="CoversAllLines">Whether every RFQ line is quoted.</param>
/// <param name="LinesByRfqLineId">The line scores by RFQ line.</param>
/// <param name="CostBreakdown">The cost breakdown.</param>
/// <param name="NormalizedTotalCostOfOwnership">The total cost of ownership in the RFQ currency.</param>
/// <param name="PaymentTermsScore">The payment terms score.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat scoring result.")]
public sealed record BidScoreResult(
    Guid BidId,
    Guid SupplierId,
    decimal TotalNetAmount,
    decimal TotalLandedCost,
    decimal NormalizedLandedCost,
    decimal WeightedOverallScore,
    int QuotedLineCount,
    bool CoversAllLines,
    IReadOnlyDictionary<Guid, LineScoreResult> LinesByRfqLineId,
    BidCostBreakdown CostBreakdown,
    decimal NormalizedTotalCostOfOwnership,
    decimal PaymentTermsScore);
