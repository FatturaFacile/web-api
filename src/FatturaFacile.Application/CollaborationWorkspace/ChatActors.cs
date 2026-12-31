// <copyright file="ChatActors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>
/// Maps the workspace and the person of a verified callback to a company and a member. A callback names no company, so the
/// company is found across all of them before anything else is read.
/// </summary>
/// <param name="integrations">The connected workspaces of the active company.</param>
/// <param name="identities">The linked accounts of the active company.</param>
/// <param name="workspacesOfAllTenants">The connected workspaces of every company.</param>
/// <param name="identitiesOfAllTenants">The linked accounts of every company.</param>
/// <param name="people">The members.</param>
/// <param name="tenant">The active company.</param>
public sealed class ChatActors(
    IRepository<WorkspaceIntegration> integrations,
    IRepository<WorkspaceUserIdentity> identities,
    ICrossTenantReader<WorkspaceIntegration> workspacesOfAllTenants,
    ICrossTenantReader<WorkspaceUserIdentity> identitiesOfAllTenants,
    IWorkflowPeopleDirectory people,
    ITenantProvider tenant)
{
    /// <summary>Activates the company of a workspace, preferring the one the person is linked to.</summary>
    /// <param name="platform">The platform.</param>
    /// <param name="workspaceId">The workspace of the callback.</param>
    /// <param name="externalUserId">The person on the platform.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The integration of the activated company; null when no company connected the workspace.</returns>
    public async Task<WorkspaceIntegration?> EnterAsync(string platform, string workspaceId, string externalUserId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(workspaceId))
        {
            return null;
        }

        var connected = (await workspacesOfAllTenants.ListAsync(i => i.PlatformType == platform && i.ExternalWorkspaceId == workspaceId && i.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.CreatedAt)
            .ToList();
        var linked = await identitiesOfAllTenants.ListAsync(i => i.PlatformType == platform && i.ExternalUserId == externalUserId && i.VerifiedAt != null, cancellationToken).ConfigureAwait(false);
        var chosen = connected.FirstOrDefault(i => linked.Any(l => l.TenantId == i.TenantId)) ?? connected.FirstOrDefault();

        if (chosen is not null)
        {
            tenant.SetTenant(chosen.TenantId);
        }

        return chosen;
    }

    /// <summary>Tells whether the active company has that workspace connected.</summary>
    /// <param name="platform">The platform.</param>
    /// <param name="workspaceId">The workspace.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether it is connected.</returns>
    public Task<bool> IsConnectedAsync(string platform, string workspaceId, CancellationToken cancellationToken) =>
        integrations.AnyAsync(i => i.PlatformType == platform && i.ExternalWorkspaceId == workspaceId && i.IsActive, cancellationToken);

    /// <summary>Gets the member of the active company behind a chat account.</summary>
    /// <param name="platform">The platform.</param>
    /// <param name="externalUserId">The person on the platform.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member; null when the account is not linked or the member left.</returns>
    public async Task<Guid?> MemberAsync(string platform, string externalUserId, CancellationToken cancellationToken)
    {
        var rows = await identities.ListAsync(i => i.PlatformType == platform && i.ExternalUserId == externalUserId && i.VerifiedAt != null, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 && await people.RoleOfAsync(rows[0].UserId, cancellationToken).ConfigureAwait(false) is not null ? rows[0].UserId : null;
    }
}
