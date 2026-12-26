// <copyright file="WorkflowMatrixTierInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>A tier as sent.</summary>
public sealed record WorkflowMatrixTierInput
{
    /// <summary>Gets the level.</summary>
    public Optional<int?> TierLevel { get; init; }

    /// <summary>Gets the kind of approver.</summary>
    public Optional<string?> ApproverType { get; init; }

    /// <summary>Gets the approver.</summary>
    public Optional<string?> ApproverValue { get; init; }

    /// <summary>Gets the voting rule.</summary>
    public Optional<string?> ApprovalType { get; init; }

    /// <summary>Gets the lower bound.</summary>
    public Optional<decimal?> ThresholdMin { get; init; }

    /// <summary>Gets the upper bound.</summary>
    public Optional<decimal?> ThresholdMax { get; init; }

    /// <summary>Gets whether the lower bound is included.</summary>
    public Optional<bool?> ThresholdMinInclusive { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }
}
