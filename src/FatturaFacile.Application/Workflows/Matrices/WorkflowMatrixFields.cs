// <copyright file="WorkflowMatrixFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>A whole matrix as sent: it replaces the header, the conditions and the tiers.</summary>
public sealed record WorkflowMatrixFields
{
    /// <summary>Gets the code; generated on creation when missing and kept on update.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the subject type.</summary>
    public Optional<string?> SubjectType { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>Gets whether the matrix is active.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets whether the matrix is the default.</summary>
    public Optional<bool?> IsDefault { get; init; }

    /// <summary>Gets the automatic approval limit.</summary>
    public Optional<decimal?> AutoApproveBelow { get; init; }

    /// <summary>Gets a value indicating whether a fallback approver was sent.</summary>
    public bool HasFallback { get; init; }

    /// <summary>Gets the kind of the fallback approver.</summary>
    public Optional<string?> FallbackType { get; init; }

    /// <summary>Gets the fallback approver.</summary>
    public Optional<string?> FallbackValue { get; init; }

    /// <summary>Gets the conditions.</summary>
    public IReadOnlyList<WorkflowMatrixConditionInput> Conditions { get; init; } = [];

    /// <summary>Gets the tiers.</summary>
    public IReadOnlyList<WorkflowMatrixTierInput> Tiers { get; init; } = [];
}
