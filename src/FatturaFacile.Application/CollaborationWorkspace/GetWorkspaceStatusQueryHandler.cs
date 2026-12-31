// <copyright file="GetWorkspaceStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="GetWorkspaceStatusQuery"/>.</summary>
/// <param name="integrations">The integrations.</param>
/// <param name="identities">The linked accounts.</param>
/// <param name="bindings">The calendar bindings.</param>
/// <param name="urls">The applications of the installation.</param>
/// <param name="caller">The member and company of the request.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetWorkspaceStatusQueryHandler(
    IRepository<WorkspaceIntegration> integrations,
    IRepository<WorkspaceUserIdentity> identities,
    IRepository<CalendarSyncBinding> bindings,
    WorkspaceAuthorizeUrls urls,
    WorkspaceCaller caller,
    IMapper mapper)
    : IRequestHandler<GetWorkspaceStatusQuery, WorkspaceStatusDto>
{
    /// <inheritdoc/>
    public async Task<WorkspaceStatusDto> Handle(GetWorkspaceStatusQuery request, CancellationToken cancellationToken)
    {
        var userId = caller.GetUserId();
        var workspaces = await integrations.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var accounts = await identities.ListAsync(i => i.UserId == userId, cancellationToken).ConfigureAwait(false);
        var calendars = await bindings.ListAsync(b => b.UserId == userId, cancellationToken).ConfigureAwait(false);
        return new WorkspaceStatusDto
        {
            Integrations = [.. workspaces.OrderBy(i => i.PlatformType, StringComparer.Ordinal).Select(mapper.Map<WorkspaceIntegrationDto>)],
            Identities = [.. accounts.OrderBy(i => i.PlatformType, StringComparer.Ordinal).Select(mapper.Map<WorkspaceIdentityDto>)],
            CalendarBindings = [.. calendars.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id).Select(mapper.Map<CalendarBindingDto>)],
            Platforms = WorkspacePlatforms.All.ToDictionary(
                p => p,
                p => new WorkspacePlatformStatusDto { Configured = urls.IsConfigured(p) },
                StringComparer.Ordinal),
        };
    }
}
