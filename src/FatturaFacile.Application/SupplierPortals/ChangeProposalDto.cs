// <copyright file="ChangeProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A change proposal of a supplier.</summary>
public sealed record ChangeProposalDto
{
    /// <summary>Gets the proposal.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the status.</summary>
    public required string Status { get; init; }

    /// <summary>Gets the order.</summary>
    public ProposalOrderDto? PurchaseOrder { get; init; }

    /// <summary>Gets the order identifier.</summary>
    public required Guid PurchaseOrderId { get; init; }

    /// <summary>Gets the supplier.</summary>
    public required Guid SupplierId { get; init; }

    /// <summary>Gets the name of the supplier.</summary>
    public string? SupplierName { get; init; }

    /// <summary>Gets the note on the whole proposal.</summary>
    public string? HeaderNote { get; init; }

    /// <summary>Gets when it was sent.</summary>
    public required DateTime SubmittedAt { get; init; }

    /// <summary>Gets the net total of the order when sent.</summary>
    public required string OriginalTotalNet { get; init; }

    /// <summary>Gets the proposed net total.</summary>
    public required string ProposedTotalNet { get; init; }

    /// <summary>Gets the change of the total in percent.</summary>
    public string? TotalVariancePercent { get; init; }

    /// <summary>Gets the buyer who decided.</summary>
    public Guid? DecidedBy { get; init; }

    /// <summary>Gets when it was decided.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the reason of the buyer.</summary>
    public string? DecisionReason { get; init; }

    /// <summary>Gets when it was withdrawn.</summary>
    public DateTime? WithdrawnAt { get; init; }

    /// <summary>Gets the confirmation written by the approval.</summary>
    public Guid? ConfirmationId { get; init; }

    /// <summary>Gets a value indicating whether the supplier can still take it back.</summary>
    public required bool CanWithdraw { get; init; }

    /// <summary>Gets the lines.</summary>
    public required IReadOnlyList<ChangeProposalLineDto> Lines { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
