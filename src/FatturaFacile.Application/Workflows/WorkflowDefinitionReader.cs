// <copyright file="WorkflowDefinitionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows;

/// <summary>Loads definitions and their graphs.</summary>
/// <param name="definitions">The definitions.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="transitions">The transitions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class WorkflowDefinitionReader(
    IRepository<WorkflowDefinition> definitions,
    IRepository<WorkflowNode> nodes,
    IRepository<WorkflowTransition> transitions,
    IMapper mapper)
{
    /// <summary>Gets a definition of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The definition.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The definition does not exist.</exception>
    public async Task<WorkflowDefinition> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await definitions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.DefinitionNotFound();

    /// <summary>Gets a definition whose graph may change.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The definition is not a draft.</exception>
    public async Task<WorkflowDefinition> RequireDraftAsync(Guid id, CancellationToken cancellationToken)
    {
        var definition = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return string.Equals(definition.Status, WorkflowDefinitionStatuses.Draft, StringComparison.Ordinal)
            ? definition
            : throw WorkflowErrors.GraphLocked();
    }

    /// <summary>Gets the nodes of a definition, in creation order.</summary>
    /// <param name="definitionId">The definition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nodes.</returns>
    public async Task<IReadOnlyList<WorkflowNode>> NodesAsync(Guid definitionId, CancellationToken cancellationToken)
    {
        var rows = await nodes.ListAsync(n => n.WorkflowDefinitionId == definitionId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(n => n.Id)];
    }

    /// <summary>Gets the transitions of a definition, by priority.</summary>
    /// <param name="definitionId">The definition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transitions.</returns>
    public async Task<IReadOnlyList<WorkflowTransition>> TransitionsAsync(Guid definitionId, CancellationToken cancellationToken)
    {
        var rows = await transitions.ListAsync(t => t.WorkflowDefinitionId == definitionId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(t => t.Priority).ThenBy(t => t.Id)];
    }

    /// <summary>Maps a definition with a graph already in memory.</summary>
    /// <param name="definition">The definition.</param>
    /// <param name="graphNodes">The nodes.</param>
    /// <param name="graphTransitions">The transitions.</param>
    /// <returns>The resource.</returns>
    public WorkflowDefinitionDto Present(
        WorkflowDefinition definition,
        IReadOnlyList<WorkflowNode> graphNodes,
        IReadOnlyList<WorkflowTransition> graphTransitions) =>
        mapper.Map<WorkflowDefinitionDto>(definition) with
        {
            Nodes = mapper.Map<IReadOnlyList<WorkflowNodeDto>>(graphNodes),
            Transitions = mapper.Map<IReadOnlyList<WorkflowTransitionDto>>(graphTransitions),
        };

    /// <summary>Loads the graph of a definition and maps both.</summary>
    /// <param name="definition">The definition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<WorkflowDefinitionDto> ReadAsync(WorkflowDefinition definition, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return ReadCoreAsync(definition, cancellationToken);
    }

    private async Task<WorkflowDefinitionDto> ReadCoreAsync(WorkflowDefinition definition, CancellationToken cancellationToken)
    {
        var graphNodes = await NodesAsync(definition.Id, cancellationToken).ConfigureAwait(false);
        var graphTransitions = await TransitionsAsync(definition.Id, cancellationToken).ConfigureAwait(false);
        return Present(definition, graphNodes, graphTransitions);
    }
}
