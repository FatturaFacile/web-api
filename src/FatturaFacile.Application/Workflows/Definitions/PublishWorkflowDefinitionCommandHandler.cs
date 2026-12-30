// <copyright file="PublishWorkflowDefinitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Handles <see cref="PublishWorkflowDefinitionCommand"/>.</summary>
/// <param name="reader">The definition loader.</param>
/// <param name="publisher">The publisher.</param>
/// <param name="definitions">The definitions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PublishWorkflowDefinitionCommandHandler(WorkflowDefinitionReader reader, WorkflowPublisher publisher, IRepository<WorkflowDefinition> definitions, IUnitOfWork unitOfWork)
    : IRequestHandler<PublishWorkflowDefinitionCommand, WorkflowDefinitionDto>
{
    /// <inheritdoc/>
    public Task<WorkflowDefinitionDto> Handle(PublishWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowDefinitionDto> HandleCoreAsync(PublishWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        var definition = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var graphNodes = await reader.NodesAsync(definition.Id, cancellationToken).ConfigureAwait(false);
        var graphTransitions = await reader.TransitionsAsync(definition.Id, cancellationToken).ConfigureAwait(false);
        await publisher.PublishAsync(definition, graphNodes, graphTransitions, cancellationToken).ConfigureAwait(false);
        definitions.Update(definition);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return reader.Present(definition, graphNodes, graphTransitions);
    }
}
