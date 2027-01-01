// <copyright file="WorkflowOutcomeDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>Hands closed instances to the handlers of their documents.</summary>
/// <param name="handlers">The handlers of the modules.</param>
public sealed class WorkflowOutcomeDispatcher(IEnumerable<IWorkflowOutcomeHandler> handlers)
{
    private readonly List<(IWorkflowOutcomeHandler Handler, WorkflowInstance Instance)> _applied = [];

    /// <summary>Applies the outcome to the document.</summary>
    /// <param name="instance">The closed instance.</param>
    /// <param name="actorId">Who decided, when somebody did.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task ApplyAsync(WorkflowInstance instance, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return ApplyCoreAsync(instance, actorId, cancellationToken);
    }

    /// <summary>Runs what follows the save of the outcomes applied so far.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public async Task CompleteAsync(CancellationToken cancellationToken)
    {
        List<(IWorkflowOutcomeHandler Handler, WorkflowInstance Instance)> pending = [.. _applied];
        _applied.Clear();
        foreach (var (handler, instance) in pending)
        {
            await handler.CompletedAsync(instance, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ApplyCoreAsync(WorkflowInstance instance, Guid? actorId, CancellationToken cancellationToken)
    {
        foreach (var handler in handlers.Where(h => string.Equals(h.SubjectType, instance.ApprovableType, StringComparison.Ordinal)))
        {
            if (await handler.ApplyAsync(instance, actorId, cancellationToken).ConfigureAwait(false))
            {
                _applied.Add((handler, instance));
            }
        }
    }
}
