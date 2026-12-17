// <copyright file="ChangeApprovalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>An approval step.</summary>
public sealed record ChangeApprovalDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the approver.</summary>
    public Guid ApproverId { get; init; }

    /// <summary>Gets the approver name.</summary>
    public string? ApproverName { get; init; }

    /// <summary>Gets the position.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public string? Department { get; init; }

    /// <summary>Gets the declared role.</summary>
    public string? ActorRole { get; init; }

    /// <summary>Gets the fingerprint.</summary>
    public string? SignOffHash { get; init; }

    /// <summary>Gets the decision time.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the comment.</summary>
    public string? Comment { get; init; }
}
