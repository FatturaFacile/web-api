// <copyright file="DeleteWorkflowTransitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Handles <see cref="DeleteWorkflowTransitionCommand"/>.</summary>
/// <param name="reader">The definitions.</param>
/// <param name="transitions">The transitions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWorkflowTransitionCommandHandler(WorkflowDefinitionReader reader, IRepository<WorkflowTransition> transitions, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWorkflowTransitionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteWorkflowTransitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteWorkflowTransitionCommand request, CancellationToken cancellationToken)
    {
        var definition = await reader.RequireDraftAsync(request.DefinitionId, cancellationToken).ConfigureAwait(false);
        var transition = await transitions.GetByIdAsync(request.TransitionId, cancellationToken).ConfigureAwait(false);
        if (transition is null || transition.WorkflowDefinitionId != definition.Id)
        {
            throw WorkflowErrors.TransitionNotFound();
        }

        transitions.Remove(transition);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
