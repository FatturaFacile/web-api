// <copyright file="EngineeringChangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.BomEngineering;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>An engineering change.</summary>
public sealed record EngineeringChangeDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string EcoNumber { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the reason.</summary>
    public string Reason { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the kind of change.</summary>
    public string ChangeType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the changed revision.</summary>
    public Guid BomId { get; init; }

    /// <summary>Gets the resulting revision.</summary>
    public Guid? ResultingBomId { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly EffectiveDate { get; init; }

    /// <summary>Gets the requester.</summary>
    public Guid? RequestedBy { get; init; }

    /// <summary>Gets the submission moment.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets the approver.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets the approval moment.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets who rejected.</summary>
    public Guid? RejectedBy { get; init; }

    /// <summary>Gets the rejection moment.</summary>
    public DateTime? RejectedAt { get; init; }

    /// <summary>Gets the rejection reason.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the implementation moment.</summary>
    public DateTime? ImplementedAt { get; init; }

    /// <summary>Gets the requested changes.</summary>
    public EngineeringChangePayload? ChangePayload { get; init; }

    /// <summary>Gets the structural diff.</summary>
    public BomRevisionDiffDto? DiffPayload { get; init; }

    /// <summary>Gets the creation moment.</summary>
    public DateTime? CreatedAt { get; init; }
}
