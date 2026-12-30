// <copyright file="IWorkflowDefinitionHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows;

/// <summary>The version history of the workflow codes of the current company.</summary>
public interface IWorkflowDefinitionHistory
{
    /// <summary>Gets the highest version a code has had, deleted definitions included.</summary>
    /// <param name="code">The workflow code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The version, or 0 for a new code.</returns>
    public Task<int> LatestVersionAsync(string code, CancellationToken cancellationToken);

    /// <summary>Definitions of the tenant by id, including deleted ones: closed instances still name them.</summary>
    /// <param name="ids">The ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The definitions.</returns>
    public Task<IReadOnlyList<WorkflowDefinition>> ListIncludingDeletedAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    /// <summary>Tells whether any company of the tenant still waits for a decision on the definition.</summary>
    /// <param name="definitionId">The definition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when a pending instance exists.</returns>
    public Task<bool> HasPendingInstancesAsync(Guid definitionId, CancellationToken cancellationToken);
}
