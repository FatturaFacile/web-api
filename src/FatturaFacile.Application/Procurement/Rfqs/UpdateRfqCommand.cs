// <copyright file="UpdateRfqCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Updates a draft request for quotation (Laravel "UpdateRfqRequest" and "UpdateRfqCommand"): only the fields that were sent
/// change, and the lines and suppliers are replaced as a whole when sent.
/// </summary>
/// <param name="Id">The RFQ.</param>
public sealed record UpdateRfqCommand(Guid Id) : ICommand<RfqDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the title (a sent null is invalid).
    /// </summary>
    public Optional<string?> Title { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the currency code (a sent null is invalid).
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the incoterms.
    /// </summary>
    public string? Incoterms { get; init; }

    /// <summary>
    /// Gets the submission deadline (a sent null is invalid).
    /// </summary>
    public Optional<DateTime?> SubmissionDeadline { get; init; }

    /// <summary>
    /// Gets the day the buyer expects delivery.
    /// </summary>
    public DateOnly? ExpectedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the evaluation weights.
    /// </summary>
    public RfqWeightsInput? EvaluationWeights { get; init; }

    /// <summary>
    /// Gets a value indicating whether bids stay sealed until the deadline, when sent.
    /// </summary>
    public bool? SealedBidding { get; init; }

    /// <summary>
    /// Gets the cost center.
    /// </summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Gets the invited suppliers that replace the current ones, when sent.
    /// </summary>
    public IReadOnlyList<Guid>? SupplierIds { get; init; }

    /// <summary>
    /// Gets the lines that replace the current ones, when sent.
    /// </summary>
    public IReadOnlyList<RfqLineInput>? Lines { get; init; }
}
