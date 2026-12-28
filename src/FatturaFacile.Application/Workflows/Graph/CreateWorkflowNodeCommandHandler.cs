// <copyright file="CreateWorkflowNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Handles <see cref="CreateWorkflowNodeCommand"/>.</summary>
/// <param name="reader">The definitions.</param>
/// <param name="writer">The node writer.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateWorkflowNodeCommandHandler(WorkflowDefinitionReader reader, WorkflowNodeWriter writer, IRepository<WorkflowNode> nodes, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateWorkflowNodeCommand, WorkflowNodeDto>
{
    /// <inheritdoc/>
    public Task<WorkflowNodeDto> Handle(CreateWorkflowNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowNodeDto> HandleCoreAsync(CreateWorkflowNodeCommand request, CancellationToken cancellationToken)
    {
        var definition = await reader.RequireDraftAsync(request.DefinitionId, cancellationToken).ConfigureAwait(false);
        var (definitionId, key) = (definition.Id, request.NodeKey.Value);
        if (await nodes.AnyAsync(n => n.WorkflowDefinitionId == definitionId && n.NodeKey == key, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("node_key", "The node key has already been taken.");
        }

        var node = new WorkflowNode { WorkflowDefinitionId = definitionId };
        await writer.ApplyAsync(node, request, string.Empty, cancellationToken).ConfigureAwait(false);
        await nodes.AddAsync(node, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowNodeDto>(node);
    }
}
