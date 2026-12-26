// <copyright file="UpdateWorkflowTransitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Handles <see cref="UpdateWorkflowTransitionCommand"/>.</summary>
/// <param name="reader">The definitions.</param>
/// <param name="transitions">The transitions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateWorkflowTransitionCommandHandler(WorkflowDefinitionReader reader, IRepository<WorkflowTransition> transitions, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateWorkflowTransitionCommand, WorkflowTransitionDto>
{
    /// <inheritdoc/>
    public Task<WorkflowTransitionDto> Handle(UpdateWorkflowTransitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowTransitionDto> HandleCoreAsync(UpdateWorkflowTransitionCommand request, CancellationToken cancellationToken)
    {
        var definition = await reader.RequireDraftAsync(request.DefinitionId, cancellationToken).ConfigureAwait(false);
        var transition = await transitions.GetByIdAsync(request.TransitionId, cancellationToken).ConfigureAwait(false);
        if (transition is null || transition.WorkflowDefinitionId != definition.Id)
        {
            throw WorkflowErrors.TransitionNotFound();
        }

        var graphNodes = await reader.NodesAsync(definition.Id, cancellationToken).ConfigureAwait(false);
        WorkflowTransitionWriter.Apply(transition, request, graphNodes);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowTransitionDto>(transition);
    }
}
