// <copyright file="CreateWorkflowTransitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Handles <see cref="CreateWorkflowTransitionCommand"/>.</summary>
/// <param name="reader">The definitions.</param>
/// <param name="transitions">The transitions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateWorkflowTransitionCommandHandler(WorkflowDefinitionReader reader, IRepository<WorkflowTransition> transitions, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateWorkflowTransitionCommand, WorkflowTransitionDto>
{
    /// <inheritdoc/>
    public Task<WorkflowTransitionDto> Handle(CreateWorkflowTransitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowTransitionDto> HandleCoreAsync(CreateWorkflowTransitionCommand request, CancellationToken cancellationToken)
    {
        var definition = await reader.RequireDraftAsync(request.DefinitionId, cancellationToken).ConfigureAwait(false);
        var graphNodes = await reader.NodesAsync(definition.Id, cancellationToken).ConfigureAwait(false);
        var transition = new WorkflowTransition { WorkflowDefinitionId = definition.Id };
        WorkflowTransitionWriter.Apply(transition, request, graphNodes);
        await transitions.AddAsync(transition, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowTransitionDto>(transition);
    }
}
