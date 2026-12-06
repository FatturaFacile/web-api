// <copyright file="CreateRfqCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Creates a draft request for quotation (Laravel "StoreRfqRequest" and "CreateRfqCommand").
/// </summary>
public sealed record CreateRfqCommand : ICommand<RfqDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the title.
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the currency code ("currency_code" or "currency").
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
    /// Gets the legacy response deadline (a day, taken as the end of that day).
    /// </summary>
    public DateOnly? ResponseDeadline { get; init; }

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
    /// Gets the lines.
    /// </summary>
    public IReadOnlyList<RfqLineInput> Lines { get; init; } = [];
}
