// <copyright file="WorkflowPublisher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows;

/// <summary>Publishes and activates definitions.</summary>
/// <param name="definitions">The definitions.</param>
/// <param name="clock">The clock.</param>
public sealed class WorkflowPublisher(IRepository<WorkflowDefinition> definitions, IDateTimeProvider clock)
{
    /// <summary>Validates the graph and makes the definition the active version of its code.</summary>
    /// <param name="definition">The definition.</param>
    /// <param name="nodes">The nodes.</param>
    /// <param name="transitions">The transitions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The graph cannot run.</exception>
    public Task PublishAsync(
        WorkflowDefinition definition,
        IReadOnlyList<WorkflowNode> nodes,
        IReadOnlyList<WorkflowTransition> transitions,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return PublishCoreAsync(definition, nodes, transitions, cancellationToken);
    }

    /// <summary>Deactivates the other active versions of the code.</summary>
    /// <param name="definition">The version that stays active.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task DeactivateOtherVersionsAsync(WorkflowDefinition definition, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return DeactivateCoreAsync(definition, cancellationToken);
    }

    private async Task PublishCoreAsync(
        WorkflowDefinition definition,
        IReadOnlyList<WorkflowNode> nodes,
        IReadOnlyList<WorkflowTransition> transitions,
        CancellationToken cancellationToken)
    {
        var problems = WorkflowGraphValidator.Problems(nodes, transitions);
        if (problems.Count > 0)
        {
            throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["graph"] = problems });
        }

        await DeactivateOtherVersionsAsync(definition, cancellationToken).ConfigureAwait(false);
        definition.Status = WorkflowDefinitionStatuses.Published;
        definition.IsActive = true;
        definition.PublishedAt = clock.UtcNow;
    }

    private async Task DeactivateCoreAsync(WorkflowDefinition definition, CancellationToken cancellationToken)
    {
        var (id, code) = (definition.Id, definition.Code);
        var others = await definitions.ListAsync(d => d.Code == code && d.Id != id && d.IsActive, cancellationToken).ConfigureAwait(false);
        foreach (var other in others)
        {
            other.IsActive = false;
            definitions.Update(other);
        }
    }
}
