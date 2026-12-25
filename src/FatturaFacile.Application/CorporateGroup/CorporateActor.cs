// <copyright file="CorporateActor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>What the signed-in user may do on the companies of the active tenant.</summary>
/// <param name="UserId">The user.</param>
/// <param name="TenantId">The active tenant.</param>
/// <param name="IsAdministrator">Whether the user owns or administers the tenant.</param>
/// <param name="Grants">The company memberships of a user who is not an administrator.</param>
/// <param name="Scope">The companies the role assignments limit the user to; <see langword="null"/> when not limited.</param>
public sealed record CorporateActor(
    Guid UserId,
    Guid TenantId,
    bool IsAdministrator,
    IReadOnlyList<CompanyMember> Grants,
    IReadOnlyList<Guid>? Scope)
{
    /// <summary>The companies the user reaches.</summary>
    /// <returns>The companies; <see langword="null"/> when every company of the tenant.</returns>
    public IReadOnlyList<Guid>? ReachableCompanyIds() => IsAdministrator
        ? Scope
        : [.. Grants.Select(g => g.CompanyId).Where(InScope).Distinct()];

    /// <summary>Whether the user reaches a company.</summary>
    /// <param name="companyId">The company.</param>
    /// <returns><see langword="true"/> when the company is reachable.</returns>
    public bool CanReach(Guid companyId) => InScope(companyId) && (IsAdministrator || Grants.Any(g => g.CompanyId == companyId));

    /// <summary>Whether the user holds a permission on a company, or on any company when none is named.</summary>
    /// <param name="permission">The permission.</param>
    /// <param name="companyId">The company, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the permission is held.</returns>
    public bool Allows(string permission, Guid? companyId)
    {
        if (companyId is { } id && !CanReach(id))
        {
            return false;
        }

        return IsAdministrator || Grants.Any(g => IsTargeted(g, companyId) && Holds(g, permission));
    }

    /// <summary>Refuses a user who does not hold a permission.</summary>
    /// <param name="permission">The permission.</param>
    /// <param name="companyId">The company, or <see langword="null"/> for any company.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The permission is missing.</exception>
    public void Require(string permission, Guid? companyId)
    {
        if (!Allows(permission, companyId))
        {
            throw CorporateGroupErrors.PermissionDenied(permission);
        }
    }

    private static bool Holds(CompanyMember grant, string permission) =>
        CompanyPermissions.OfRole(grant.Role).Contains(permission, StringComparer.Ordinal)
        || grant.Permissions.Any(p => string.Equals(p, permission, StringComparison.Ordinal)
            || string.Equals(p, TenantRoles.Wildcard, StringComparison.Ordinal)
            || string.Equals(p, CompanyPermissions.CompaniesWildcard, StringComparison.Ordinal));

    private bool IsTargeted(CompanyMember grant, Guid? companyId) =>
        companyId is { } id ? grant.CompanyId == id : InScope(grant.CompanyId);

    private bool InScope(Guid companyId) => Scope?.Contains(companyId) != false;
}
