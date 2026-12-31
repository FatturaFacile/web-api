// <copyright file="DeleteWorkflowNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Handles <see cref="DeleteWorkflowNodeCommand"/>.</summary>
/// <param name="reader">The definitions.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="transitions">The transitions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWorkflowNodeCommandHandler(WorkflowDefinitionReader reader, IRepository<WorkflowNode> nodes, IRepository<WorkflowTransition> transitions, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWorkflowNodeCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteWorkflowNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteWorkflowNodeCommand request, CancellationToken cancellationToken)
    {
        var definition = await reader.RequireDraftAsync(request.DefinitionId, cancellationToken).ConfigureAwait(false);
        var node = await nodes.GetByIdAsync(request.NodeId, cancellationToken).ConfigureAwait(false);
        if (node is null || node.WorkflowDefinitionId != definition.Id)
        {
            throw WorkflowErrors.NodeNotFound();
        }

        var nodeId = node.Id;
        var touching = await transitions.ListAsync(t => t.FromNodeId == nodeId || t.ToNodeId == nodeId, cancellationToken).ConfigureAwait(false);
        foreach (var transition in touching)
        {
            transitions.Remove(transition);
        }

        nodes.Remove(node);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
