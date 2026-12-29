// <copyright file="AssociationCapabilityGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// The capabilities narrower than the module access (Laravel "AssociationCapability"): health records exclude the
/// accountant, data protection records are for owners and administrators.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The active company.</param>
public sealed class AssociationCapabilityGate(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] HealthRoles = [TenantRoles.Owner, TenantRoles.Admin, "secretary"];

    private static readonly string[] FinanceRoles = [TenantRoles.Owner, TenantRoles.Admin, "secretary", TenantRoles.Accountant];

    private static readonly string[] PrivacyRoles = [TenantRoles.Owner, TenantRoles.Admin];

    /// <summary>Tells whether the user can change the records of the module.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True with the capability.</returns>
    public Task<bool> CanManageAsync(CancellationToken cancellationToken) => AllowsAsync(HealthRoles, cancellationToken, "associations.write");

    /// <summary>Tells whether the user can see health data.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True with the capability.</returns>
    public Task<bool> CanSeeHealthAsync(CancellationToken cancellationToken) => AllowsAsync(HealthRoles, cancellationToken, "associations.health");

    /// <summary>Requires the right to manage the association, which a read-only role and the accountant do not have.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireManageAsync(CancellationToken cancellationToken) => RequireAsync(HealthRoles, cancellationToken, "associations.write");

    /// <summary>Requires the right to read the accounts of the association.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireReadAsync(CancellationToken cancellationToken) => RequireAsync(FinanceRoles, cancellationToken, "associations.read", "associations.write");

    /// <summary>Requires the right to manage what participants owe and pay.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireFinanceAsync(CancellationToken cancellationToken) => RequireAsync(FinanceRoles, cancellationToken, "associations.write");

    /// <summary>Requires access to health records.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireHealthAsync(CancellationToken cancellationToken) => RequireAsync(HealthRoles, cancellationToken, "associations.health");

    /// <summary>Requires access to data protection records.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequirePrivacyAsync(CancellationToken cancellationToken) => RequireAsync(PrivacyRoles, cancellationToken, "associations.privacy");

    /// <summary>Requires the right to manage affiliations, which only owners and administrators have.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireNetworkAsync(CancellationToken cancellationToken) => RequireAsync(PrivacyRoles, cancellationToken);

    private async Task RequireAsync(string[] roles, CancellationToken cancellationToken, params string[] permissions)
    {
        if (!await AllowsAsync(roles, cancellationToken, permissions).ConfigureAwait(false))
        {
            throw AssociationErrors.CapabilityForbidden();
        }
    }

    private async Task<bool> AllowsAsync(string[] roles, CancellationToken cancellationToken, params string[] permissions)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var found = await memberships
            .ListAsync(m => m.UserId == userId && m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);
        return found.Count > 0
            && (roles.Contains(found[0].Role, StringComparer.Ordinal)
                || permissions.Any(p => found[0].Permissions.Contains(p, StringComparer.Ordinal))
                || found[0].Permissions.Contains(TenantRoles.Wildcard, StringComparer.Ordinal));
    }
}
