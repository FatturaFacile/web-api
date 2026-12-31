// <copyright file="WorkflowQuorum.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>How many approvals a node needs.</summary>
public static class WorkflowQuorum
{
    /// <summary>Tells whether one approval is enough.</summary>
    /// <param name="approvalType">The approval type.</param>
    /// <returns>The result.</returns>
    public static bool AnyoneApproves(string? approvalType) =>
        approvalType is null
        || string.Equals(approvalType, WorkflowApprovalTypes.OneApprover, StringComparison.Ordinal)
        || string.Equals(approvalType, WorkflowApprovalTypes.OrParallel, StringComparison.Ordinal);

    /// <summary>The approvals needed out of a number of approvers.</summary>
    /// <param name="approvalType">The approval type.</param>
    /// <param name="approvers">The approvers.</param>
    /// <returns>The result.</returns>
    public static int Required(string? approvalType, int approvers) => approvalType switch
    {
        WorkflowApprovalTypes.AndParallel or WorkflowApprovalTypes.Unanimous => approvers,
        WorkflowApprovalTypes.Majority => (approvers / 2) + 1,
        WorkflowApprovalTypes.Supermajority => ((2 * approvers) + 2) / 3,
        _ => 1,
    };
}
