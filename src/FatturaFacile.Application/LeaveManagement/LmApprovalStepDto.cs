// <copyright file="LmApprovalStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>An approval step of a leave request.</summary>
public sealed record LmApprovalStepDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the leave request.</summary>
    public Guid LeaveRequestId { get; init; }

    /// <summary>Gets the position, from 1.</summary>
    public int StepOrder { get; init; }

    /// <summary>Gets the label.</summary>
    public string? Label { get; init; }

    /// <summary>Gets the kind of approver.</summary>
    public string ApproverKind { get; init; } = string.Empty;

    /// <summary>Gets the role of the approver.</summary>
    public string? ApproverRole { get; init; }

    /// <summary>Gets the approver user.</summary>
    public Guid? ApproverUserId { get; init; }

    /// <summary>Gets the decision.</summary>
    public string Decision { get; init; } = string.Empty;

    /// <summary>Gets the user who decided.</summary>
    public Guid? DecidedByUserId { get; init; }

    /// <summary>Gets the delegator on whose behalf the step was decided.</summary>
    public Guid? OnBehalfOfUserId { get; init; }

    /// <summary>Gets the comment.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets the decision time.</summary>
    public DateTime? DecidedAt { get; init; }
}
