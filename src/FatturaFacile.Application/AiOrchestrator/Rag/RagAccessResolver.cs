// <copyright file="RagAccessResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// The permissions a user holds in the active company, for the filter of the RAG search (Laravel "RagAccessResolver"). Owners and
/// administrators read everything of the company; everybody else reads the chunks without a required permission and those whose
/// permission the membership grants (exactly, or "module.*"). A caller who is not a member reads only the chunks open to everybody.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RagAccessResolver(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] UnrestrictedRoles = [TenantRoles.Owner, TenantRoles.Admin];

    /// <summary>Resolves what the caller may read.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access.</returns>
    public async Task<RagAccess> ForCallerAsync(CancellationToken cancellationToken)
    {
        var membership = await FindMembershipAsync(cancellationToken).ConfigureAwait(false);
        return membership switch
        {
            null => RagAccess.Granted([]),
            _ when Array.Exists(UnrestrictedRoles, role => string.Equals(role, membership.Role, StringComparison.Ordinal)) => RagAccess.Everything(),
            _ => RagAccess.Granted(membership.Permissions),
        };
    }

    private async Task<TenantMembership?> FindMembershipAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return null;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.FirstOrDefault(m => !m.IsSuspended);
    }
}
