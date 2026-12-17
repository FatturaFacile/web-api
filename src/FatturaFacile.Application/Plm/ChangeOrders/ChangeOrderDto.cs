// <copyright file="ChangeOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>A change order with its approval flow and links.</summary>
public sealed record ChangeOrderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the reason.</summary>
    public string Reason { get; init; } = string.Empty;

    /// <summary>Gets the change type.</summary>
    public string ChangeType { get; init; } = string.Empty;

    /// <summary>Gets the priority.</summary>
    public string Priority { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the workflow stage.</summary>
    public string WorkflowStage { get; init; } = string.Empty;

    /// <summary>Gets the change reason.</summary>
    public string ChangeReason { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the cutover is immediate for safety.</summary>
    public bool IsSafetyImmediateCutover { get; init; }

    /// <summary>Gets the stock disposition.</summary>
    public string ExistingStockDispositionRule { get; init; } = string.Empty;

    /// <summary>Gets the cutover text.</summary>
    public string? EffectiveDateOrLotCutover { get; init; }

    /// <summary>Gets the cutover lot.</summary>
    public string? LotSerialCutoverCode { get; init; }

    /// <summary>Gets the departmental sign-offs, one per department.</summary>
    public JsonElement ApprovalsMatrixJson { get; init; }

    /// <summary>Gets the notice number.</summary>
    public string? EcnNumber { get; init; }

    /// <summary>Gets the notice time.</summary>
    public DateTime? EcnReleasedAt { get; init; }

    /// <summary>Gets the cutover result.</summary>
    public JsonElement? CutoverSummaryJson { get; init; }

    /// <summary>Gets the requester.</summary>
    public Guid? RequestedBy { get; init; }

    /// <summary>Gets the effective date.</summary>
    public DateOnly? EffectiveDate { get; init; }

    /// <summary>Gets the submission time.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets the decision time.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the implementation time.</summary>
    public DateTime? ImplementedAt { get; init; }

    /// <summary>Gets the rejection reason.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the approval steps.</summary>
    public IReadOnlyList<ChangeApprovalDto> Approvals { get; init; } = [];

    /// <summary>Gets the affected items.</summary>
    public IReadOnlyList<AffectedItemDto> AffectedItems { get; init; } = [];

    /// <summary>Gets the affected bills.</summary>
    public IReadOnlyList<AffectedBomDto> AffectedBoms { get; init; } = [];

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
