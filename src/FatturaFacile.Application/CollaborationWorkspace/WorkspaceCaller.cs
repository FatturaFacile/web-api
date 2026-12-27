// <copyright file="WorkspaceCaller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The member and company of the request.</summary>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="gate">The module access gate.</param>
public sealed class WorkspaceCaller(ICurrentUserService currentUser, ITenantProvider tenant, IModuleAccessGate gate)
{
    /// <summary>The module that administers the workspaces.</summary>
    public const string AdministrationModule = "collaboration_workspace";

    /// <summary>Gets the signed-in member.</summary>
    /// <returns>The user.</returns>
    /// <exception cref="ForbiddenAccessException">Nobody is signed in.</exception>
    public Guid GetUserId() => currentUser.UserId ?? throw new ForbiddenAccessException();

    /// <summary>Gets the active company.</summary>
    /// <returns>The company.</returns>
    /// <exception cref="ForbiddenAccessException">No company is active.</exception>
    public Guid GetTenantId() => tenant.TenantId ?? throw new ForbiddenAccessException();

    /// <summary>Requires the right to connect workspaces when the purpose asks for one.</summary>
    /// <param name="purpose">The purpose of the consent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The member does not administer the workspaces.</exception>
    public async Task RequireAllowedAsync(string purpose, CancellationToken cancellationToken)
    {
        if (string.Equals(purpose, OAuthPurposes.Workspace, StringComparison.Ordinal)
            && !await gate.AllowsAsync(GetUserId(), GetTenantId(), AdministrationModule, ModuleAccessLevel.Write, cancellationToken).ConfigureAwait(false))
        {
            throw CollaborationWorkspaceErrors.WorkspaceForbidden();
        }
    }
}
