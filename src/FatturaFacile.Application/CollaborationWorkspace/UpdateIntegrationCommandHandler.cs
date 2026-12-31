// <copyright file="UpdateIntegrationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="UpdateIntegrationCommand"/>.</summary>
/// <param name="workspaces">The connected workspaces.</param>
/// <param name="integrations">The integrations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateIntegrationCommandHandler(
    WorkspaceIntegrations workspaces,
    IRepository<WorkspaceIntegration> integrations,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<UpdateIntegrationCommand, WorkspaceIntegrationDto>
{
    /// <inheritdoc/>
    public Task<WorkspaceIntegrationDto> Handle(UpdateIntegrationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkspaceIntegrationDto> HandleCoreAsync(UpdateIntegrationCommand request, CancellationToken cancellationToken)
    {
        var integration = await workspaces.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var channel = request.Input.DefaultAlertsChannelId?.Trim();
        integration.DefaultAlertsChannelId = string.IsNullOrEmpty(channel) ? null : channel;
        integrations.Update(integration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkspaceIntegrationDto>(integration);
    }
}
