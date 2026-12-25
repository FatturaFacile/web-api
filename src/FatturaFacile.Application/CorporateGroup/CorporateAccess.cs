// <copyright file="CorporateAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>
/// The access rules of the corporate group (Laravel "CorporatePermissions" and "ResolveCompanyContext"): the owner and the
/// administrators of the tenant reach every company; everyone else only the companies they are a member of, with the
/// permissions of the membership. The company limits of the role assignments apply on top.
/// </summary>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="members">The company memberships.</param>
/// <param name="companies">The companies.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="scope">The active company and the company limits.</param>
public sealed class CorporateAccess(
    IRepository<TenantMembership> memberships,
    IRepository<CompanyMember> members,
    IRepository<Company> companies,
    ICurrentUserService currentUser,
    ITenantProvider tenants,
    ICompanyBranchProvider scope)
{
    /// <summary>Reads what the signed-in user may do; a company named by the request must exist and be reachable.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The actor.</returns>
    /// <exception cref="ForbiddenAccessException">No user or tenant, or the active company is not reachable.</exception>
    /// <exception cref="EntityNotFoundException">The active company does not exist.</exception>
    public async Task<CorporateActor> ResolveAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            throw new ForbiddenAccessException();
        }

        var rows = await memberships
            .ListAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);
        var administrator = rows.Any(m => string.Equals(m.Role, TenantRoles.Owner, StringComparison.Ordinal)
            || string.Equals(m.Role, TenantRoles.Admin, StringComparison.Ordinal));
        IReadOnlyList<CompanyMember> grants = [];
        if (!administrator)
        {
            grants = await members.ListAsync(m => m.UserId == userId, cancellationToken).ConfigureAwait(false);
        }

        var actor = new CorporateActor(userId, tenantId, administrator, grants, scope.AllowedCompanyIds);

        if (scope.ActiveCompanyId is { } active)
        {
            if (!await companies.AnyAsync(c => c.Id == active, cancellationToken).ConfigureAwait(false))
            {
                throw CorporateGroupErrors.CompanyNotFound();
            }

            if (!actor.CanReach(active))
            {
                throw new ForbiddenAccessException(AccessCodes.CompanyAccessRevoked, "You no longer have access to this company.");
            }
        }

        return actor;
    }

    /// <summary>Requires a permission on a company and reads it, in this order so a stranger learns nothing.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="permission">The permission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company read.</returns>
    /// <exception cref="ForbiddenAccessException">The permission is missing.</exception>
    /// <exception cref="EntityNotFoundException">The company does not exist.</exception>
    public async Task<Company> RequireCompanyAsync(Guid companyId, string permission, CancellationToken cancellationToken)
    {
        var actor = await ResolveAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(permission, companyId);
        return await companies.GetByIdAsync(companyId, cancellationToken).ConfigureAwait(false)
            ?? throw CorporateGroupErrors.CompanyNotFound();
    }

    /// <summary>Requires the owner or an administrator of the tenant.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The actor.</returns>
    /// <exception cref="ForbiddenAccessException">The user is neither.</exception>
    public async Task<CorporateActor> RequireAdministratorAsync(CancellationToken cancellationToken)
    {
        var actor = await ResolveAsync(cancellationToken).ConfigureAwait(false);
        return actor.IsAdministrator ? actor : throw CorporateGroupErrors.AdministratorRequired();
    }

    /// <summary>Requires the owner or an administrator who also reaches the company, and reads the company.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company read.</returns>
    /// <exception cref="ForbiddenAccessException">The user is not an administrator or is limited to other companies.</exception>
    /// <exception cref="EntityNotFoundException">The company does not exist.</exception>
    public async Task<Company> RequireAdministeredCompanyAsync(Guid companyId, CancellationToken cancellationToken)
    {
        var actor = await RequireAdministratorAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(CompanyPermissions.CompaniesManage, companyId);
        return await companies.GetByIdAsync(companyId, cancellationToken).ConfigureAwait(false)
            ?? throw CorporateGroupErrors.CompanyNotFound();
    }
}
