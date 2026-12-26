// <copyright file="WorkflowMatrixTier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>One tier of a matrix: who approves the amounts of a range.</summary>
public sealed record WorkflowMatrixTier
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the level.</summary>
    public int TierLevel { get; init; }

    /// <summary>Gets the kind of approver.</summary>
    public string ApproverType { get; init; } = string.Empty;

    /// <summary>Gets the approver: a user id or a role.</summary>
    public string ApproverValue { get; init; } = string.Empty;

    /// <summary>Gets the voting rule.</summary>
    public string ApprovalType { get; init; } = string.Empty;

    /// <summary>Gets the lower bound.</summary>
    public decimal? ThresholdMin { get; init; }

    /// <summary>Gets the upper bound, included.</summary>
    public decimal? ThresholdMax { get; init; }

    /// <summary>Gets a value indicating whether the lower bound is included.</summary>
    public bool ThresholdMinInclusive { get; init; } = true;

    /// <summary>Gets the currency of the bounds; null compares the functional amount.</summary>
    public string? Currency { get; init; }
}
