// <copyright file="RfqHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// The editable header fields of an RFQ.
/// </summary>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Incoterms">The incoterms.</param>
/// <param name="Deadline">The submission deadline.</param>
/// <param name="ExpectedDelivery">The expected delivery date.</param>
/// <param name="Weights">The evaluation weights.</param>
/// <param name="SealedBidding">Whether bids are sealed until the deadline.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="Notes">The notes.</param>
public sealed record RfqHeader(
    string Title,
    string? Description,
    string Currency,
    string? Incoterms,
    DateTime Deadline,
    DateOnly? ExpectedDelivery,
    EvaluationWeights Weights,
    bool SealedBidding,
    Guid? CostCenterId,
    string? Notes);
