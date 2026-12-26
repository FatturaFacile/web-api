// <copyright file="CreateWorkflowDefinitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Handles <see cref="CreateWorkflowDefinitionCommand"/>.</summary>
/// <param name="definitions">The definitions.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="transitions">The transitions.</param>
/// <param name="history">The version history.</param>
/// <param name="nodeWriter">The node writer.</param>
/// <param name="publisher">The publisher.</param>
/// <param name="reader">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWorkflowDefinitionCommandHandler(
    IRepository<WorkflowDefinition> definitions,
    IRepository<WorkflowNode> nodes,
    IRepository<WorkflowTransition> transitions,
    IWorkflowDefinitionHistory history,
    WorkflowNodeWriter nodeWriter,
    WorkflowPublisher publisher,
    WorkflowDefinitionReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWorkflowDefinitionCommand, WorkflowDefinitionDto>
{
    /// <inheritdoc/>
    public Task<WorkflowDefinitionDto> Handle(CreateWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowDefinitionDto> HandleCoreAsync(CreateWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code.Value!;
        var definition = new WorkflowDefinition
        {
            Code = code,
            Name = request.Name.Value!,
            Description = request.Description.Value,
            TargetEntityType = request.TargetEntityType.Value!,
            ConfigurationJson = request.ConfigurationJson.Value ?? "{}",
            Version = await history.LatestVersionAsync(code, cancellationToken).ConfigureAwait(false) + 1,
        };

        var graphNodes = new List<WorkflowNode>();
        for (var index = 0; index < request.Nodes.Count; index++)
        {
            var node = new WorkflowNode { WorkflowDefinitionId = definition.Id };
            var prefix = string.Create(CultureInfo.InvariantCulture, $"nodes.{index}.");
            await nodeWriter.ApplyAsync(node, request.Nodes[index], prefix, cancellationToken).ConfigureAwait(false);
            graphNodes.Add(node);
        }

        var byKey = graphNodes.ToDictionary(n => n.NodeKey, n => n.Id, StringComparer.Ordinal);
        var graphTransitions = new List<WorkflowTransition>();
        foreach (var inline in request.Transitions)
        {
            var transition = new WorkflowTransition { WorkflowDefinitionId = definition.Id };
            var ends = inline with { FromNodeId = new Optional<Guid?>(byKey[inline.From!]), ToNodeId = new Optional<Guid?>(byKey[inline.To!]) };
            WorkflowTransitionWriter.Apply(transition, ends, graphNodes);
            graphTransitions.Add(transition);
        }

        if (request.Publish)
        {
            await publisher.PublishAsync(definition, graphNodes, graphTransitions, cancellationToken).ConfigureAwait(false);
        }

        await definitions.AddAsync(definition, cancellationToken).ConfigureAwait(false);
        foreach (var node in graphNodes)
        {
            await nodes.AddAsync(node, cancellationToken).ConfigureAwait(false);
        }

        foreach (var transition in graphTransitions)
        {
            await transitions.AddAsync(transition, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return reader.Present(definition, graphNodes, [.. graphTransitions.OrderBy(t => t.Priority).ThenBy(t => t.Id)]);
    }
}
