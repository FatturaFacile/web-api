// <copyright file="IWorkflowTierSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Matrices;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>
/// Gives the approvers of a matrix node from the matrices of a module, in place of the workflow approval matrices. The
/// later levels travel with the steps like those of any matrix node.
/// </summary>
public interface IWorkflowTierSource
{
    /// <summary>Tells whether the source feeds a node.</summary>
    /// <param name="subjectType">The subject type of the instance.</param>
    /// <param name="node">The matrix node.</param>
    /// <returns><see langword="true"/> when the source gives the tiers of the node.</returns>
    public bool Handles(string subjectType, WorkflowNode node);

    /// <summary>The tiers of the document of an instance.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tiers; auto approved when nothing has to be approved.</returns>
    public Task<WorkflowMatrixResult> PlanAsync(WorkflowInstance instance, CancellationToken cancellationToken);
}
