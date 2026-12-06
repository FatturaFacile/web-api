// <copyright file="CreateRfqFromRequisitionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Creates a draft RFQ from the open lines of approved purchase requisitions (Laravel "CreateRfqFromRequisitionsCommand").
/// </summary>
public sealed record CreateRfqFromRequisitionsCommand : ICommand<RfqDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the requisitions to source.
    /// </summary>
    public IReadOnlyList<Guid> PurchaseRequisitionIds { get; init; } = [];

    /// <summary>
    /// Gets the requisition lines to take, or <see langword="null"/> for every open line.
    /// </summary>
    public IReadOnlyList<Guid>? LineIds { get; init; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the currency code (the currency of the first requisition when omitted).
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Gets the incoterms.
    /// </summary>
    public string? Incoterms { get; init; }

    /// <summary>
    /// Gets the submission deadline.
    /// </summary>
    public DateTime? SubmissionDeadline { get; init; }

    /// <summary>
    /// Gets the day the buyer expects delivery.
    /// </summary>
    public DateOnly? ExpectedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the evaluation weights.
    /// </summary>
    public RfqWeightsInput? EvaluationWeights { get; init; }

    /// <summary>
    /// Gets a value indicating whether bids stay sealed until the deadline.
    /// </summary>
    public bool SealedBidding { get; init; }

    /// <summary>
    /// Gets a value indicating whether lines for the same item merge into one.
    /// </summary>
    public bool ConsolidateMatchingItems { get; init; }

    /// <summary>
    /// Gets the invited suppliers.
    /// </summary>
    public IReadOnlyList<Guid> SupplierIds { get; init; } = [];

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; init; }
}
