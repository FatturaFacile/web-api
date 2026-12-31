// <copyright file="UpdateWorkflowNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Handles <see cref="UpdateWorkflowNodeCommand"/>.</summary>
/// <param name="reader">The definitions.</param>
/// <param name="writer">The node writer.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateWorkflowNodeCommandHandler(WorkflowDefinitionReader reader, WorkflowNodeWriter writer, IRepository<WorkflowNode> nodes, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateWorkflowNodeCommand, WorkflowNodeDto>
{
    /// <inheritdoc/>
    public Task<WorkflowNodeDto> Handle(UpdateWorkflowNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowNodeDto> HandleCoreAsync(UpdateWorkflowNodeCommand request, CancellationToken cancellationToken)
    {
        var definition = await reader.RequireDraftAsync(request.DefinitionId, cancellationToken).ConfigureAwait(false);
        var node = await nodes.GetByIdAsync(request.NodeId, cancellationToken).ConfigureAwait(false);
        if (node is null || node.WorkflowDefinitionId != definition.Id)
        {
            throw WorkflowErrors.NodeNotFound();
        }

        var (definitionId, nodeId, key) = (definition.Id, node.Id, request.NodeKey.Value);
        if (key is not null
            && await nodes.AnyAsync(n => n.WorkflowDefinitionId == definitionId && n.Id != nodeId && n.NodeKey == key, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("node_key", "The node key has already been taken.");
        }

        await writer.ApplyAsync(node, request, string.Empty, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowNodeDto>(node);
    }
}
