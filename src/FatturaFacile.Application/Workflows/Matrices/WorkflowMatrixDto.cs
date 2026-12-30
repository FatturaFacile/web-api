// <copyright file="WorkflowMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>An approval matrix.</summary>
public sealed record WorkflowMatrixDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the subject type.</summary>
    public string SubjectType { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the priority.</summary>
    public int Priority { get; init; }

    /// <summary>Gets a value indicating whether the matrix is evaluated.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether it is the default of its subject type.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets the automatic approval limit.</summary>
    public decimal? AutoApproveBelow { get; init; }

    /// <summary>Gets the fallback approver.</summary>
    public WorkflowMatrixFallback? FallbackApprover { get; init; }

    /// <summary>Gets the conditions.</summary>
    public IReadOnlyList<WorkflowMatrixCondition> Conditions { get; init; } = [];

    /// <summary>Gets the tiers.</summary>
    public IReadOnlyList<WorkflowMatrixTier> Tiers { get; init; } = [];

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
