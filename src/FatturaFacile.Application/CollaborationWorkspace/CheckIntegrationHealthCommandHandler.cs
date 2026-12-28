// <copyright file="CheckIntegrationHealthCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="CheckIntegrationHealthCommand"/>.</summary>
/// <param name="workspaces">The connected workspaces.</param>
/// <param name="integrations">The integrations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CheckIntegrationHealthCommandHandler(
    WorkspaceIntegrations workspaces,
    IRepository<WorkspaceIntegration> integrations,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CheckIntegrationHealthCommand, WorkspaceIntegrationDto>
{
    /// <inheritdoc/>
    public Task<WorkspaceIntegrationDto> Handle(CheckIntegrationHealthCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<WorkspaceIntegrationDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var integration = await workspaces.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        await workspaces.CheckHealthAsync(integration, cancellationToken).ConfigureAwait(false);
        integrations.Update(integration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkspaceIntegrationDto>(integration);
    }
}
