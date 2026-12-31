// <copyright file="WorkflowMatrixResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>What the matrices say about a document.</summary>
/// <param name="Matrix">The winning matrix, when there is one.</param>
/// <param name="Tiers">The approvers by tier.</param>
/// <param name="UsedDefault">Whether the default matrix won.</param>
/// <param name="UsedFallback">Whether the fallback approver was used.</param>
/// <param name="AutoApproved">Whether the amount is below the automatic approval limit.</param>
public sealed record WorkflowMatrixResult(
    WorkflowApprovalMatrix? Matrix,
    IReadOnlyList<WorkflowMatrixTier> Tiers,
    bool UsedDefault,
    bool UsedFallback,
    bool AutoApproved)
{
    /// <summary>Gets a value indicating whether nobody could approve.</summary>
    public bool Blocked => Tiers.Count == 0 && !AutoApproved;
}
