// <copyright file="DeleteWorkflowDefinitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Handles <see cref="DeleteWorkflowDefinitionCommand"/>.</summary>
/// <param name="reader">The definition loader.</param>
/// <param name="definitions">The definitions.</param>
/// <param name="history">The instances of the definition.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWorkflowDefinitionCommandHandler(
    WorkflowDefinitionReader reader,
    IRepository<WorkflowDefinition> definitions,
    IWorkflowDefinitionHistory history,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWorkflowDefinitionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        var definition = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (await history.HasPendingInstancesAsync(definition.Id, cancellationToken).ConfigureAwait(false))
        {
            throw WorkflowErrors.PendingInstances();
        }

        definition.IsActive = false;
        definition.Status = WorkflowDefinitionStatuses.Archived;
        definitions.Remove(definition);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
