// <copyright file="WorkflowRunLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>Loads the state the engine works on.</summary>
/// <param name="reader">The definition reader.</param>
/// <param name="steps">The steps.</param>
public sealed class WorkflowRunLoader(WorkflowDefinitionReader reader, IRepository<WorkflowInstanceStep> steps)
{
    /// <summary>The run of an existing instance.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<WorkflowRun> LoadAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return LoadCoreAsync(instance, cancellationToken);
    }

    private async Task<WorkflowRun> LoadCoreAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        var id = instance.Id;
        var nodes = await reader.NodesAsync(instance.WorkflowDefinitionId, cancellationToken).ConfigureAwait(false);
        var transitions = await reader.TransitionsAsync(instance.WorkflowDefinitionId, cancellationToken).ConfigureAwait(false);
        var existing = await steps.ListAsync(s => s.WorkflowInstanceId == id, cancellationToken).ConfigureAwait(false);
        return new WorkflowRun(instance, nodes, transitions, existing);
    }
}
