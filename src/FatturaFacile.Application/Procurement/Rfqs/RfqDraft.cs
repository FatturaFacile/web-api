// <copyright file="RfqDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// What a new draft RFQ is made of, after the request defaults are resolved.
/// </summary>
public sealed record RfqDraft
{
    /// <summary>
    /// Gets the title.
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the currency code (empty for the default or the currency of the requisition).
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the incoterms.
    /// </summary>
    public string? Incoterms { get; init; }

    /// <summary>
    /// Gets the submission deadline (UTC).
    /// </summary>
    public required DateTime Deadline { get; init; }

    /// <summary>
    /// Gets the day the buyer expects delivery.
    /// </summary>
    public DateOnly? ExpectedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the evaluation weights.
    /// </summary>
    public EvaluationWeights Weights { get; init; } = EvaluationWeights.Default;

    /// <summary>
    /// Gets a value indicating whether bids stay sealed until the deadline.
    /// </summary>
    public bool SealedBidding { get; init; }

    /// <summary>
    /// Gets the requisition the RFQ comes from.
    /// </summary>
    public Guid? PurchaseRequisitionId { get; init; }

    /// <summary>
    /// Gets the cost center.
    /// </summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Gets the invited suppliers.
    /// </summary>
    public IReadOnlyList<Guid> SupplierIds { get; init; } = [];

    /// <summary>
    /// Gets the lines (empty to take the open lines of the requisition).
    /// </summary>
    public IReadOnlyList<RfqLineInput> Lines { get; init; } = [];
}
