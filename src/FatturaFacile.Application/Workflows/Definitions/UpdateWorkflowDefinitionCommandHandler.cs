// <copyright file="UpdateWorkflowDefinitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Handles <see cref="UpdateWorkflowDefinitionCommand"/>.</summary>
/// <param name="reader">The definition loader.</param>
/// <param name="publisher">The publisher.</param>
/// <param name="definitions">The definitions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateWorkflowDefinitionCommandHandler(WorkflowDefinitionReader reader, WorkflowPublisher publisher, IRepository<WorkflowDefinition> definitions, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWorkflowDefinitionCommand, WorkflowDefinitionDto>
{
    /// <inheritdoc/>
    public Task<WorkflowDefinitionDto> Handle(UpdateWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowDefinitionDto> HandleCoreAsync(UpdateWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        var definition = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.ExpectedLockVersion is { } expected && expected != definition.LockVersion)
        {
            throw WorkflowErrors.StaleDefinition();
        }

        if (request.Code.Value is { } code && !string.Equals(code, definition.Code, StringComparison.Ordinal))
        {
            throw WorkflowErrors.CodeImmutable();
        }

        if (request.IsActive.Value is { } active)
        {
            if (active && !string.Equals(definition.Status, WorkflowDefinitionStatuses.Published, StringComparison.Ordinal))
            {
                throw WorkflowErrors.PublishToActivate();
            }

            if (active)
            {
                await publisher.DeactivateOtherVersionsAsync(definition, cancellationToken).ConfigureAwait(false);
            }

            definition.IsActive = active;
        }

        definition.Name = request.Name.Value ?? definition.Name;
        definition.Description = request.Description.Or(definition.Description);
        definition.TargetEntityType = request.TargetEntityType.Value ?? definition.TargetEntityType;
        if (request.ConfigurationJson.HasValue)
        {
            definition.ConfigurationJson = request.ConfigurationJson.Value ?? "{}";
        }

        definitions.Update(definition);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(definition, cancellationToken).ConfigureAwait(false);
    }
}
