// <copyright file="DossierViewerResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Resolves what the current user may see of a dossier.</summary>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The current tenant.</param>
public sealed class DossierViewerResolver(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenant)
{
    private static readonly string[] SensitiveRoles = [TenantRoles.Owner, TenantRoles.Admin];

    private static readonly string[] SensitiveGrants = ["*", "hcm.*", "hcm.dossier.view_sensitive", "hcm.dossier.manage"];

    /// <summary>Resolves the viewer.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The viewer.</returns>
    public async Task<DossierViewer> ResolveAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenant.TenantId is not { } tenantId)
        {
            return new DossierViewer(UserId: null, Sensitive: false, Team: false);
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        var active = rows.Where(m => !m.IsSuspended).ToList();
        var sensitive = active.Exists(m => SensitiveRoles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(p => SensitiveGrants.Contains(p, StringComparer.Ordinal)));
        var team = active.Exists(m => m.Permissions.Contains("hcm.dossier.view_team", StringComparer.Ordinal));
        return new DossierViewer(userId, sensitive, team);
    }
}
