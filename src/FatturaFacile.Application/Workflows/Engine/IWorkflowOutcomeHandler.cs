// <copyright file="IWorkflowOutcomeHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>Applies the end of an instance to its document.</summary>
public interface IWorkflowOutcomeHandler
{
    /// <summary>Gets the subject type of the documents.</summary>
    public string SubjectType { get; }

    /// <summary>
    /// Applies the status of a closed instance to its document, in the unit of work that closes it. A handler only acts on
    /// the document that waits for this very instance.
    /// </summary>
    /// <param name="instance">The closed instance.</param>
    /// <param name="actorId">Who decided, when somebody did.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the document changed and <see cref="CompletedAsync"/> has work to do.</returns>
    public Task<bool> ApplyAsync(WorkflowInstance instance, Guid? actorId, CancellationToken cancellationToken);

    /// <summary>Runs what follows the save of the outcome.</summary>
    /// <param name="instance">The closed instance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task CompletedAsync(WorkflowInstance instance, CancellationToken cancellationToken) => Task.CompletedTask;
}
