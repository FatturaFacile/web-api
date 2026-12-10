// <copyright file="UserTenantAccessReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Reads the companies a user can access, with the role and the module levels of every membership.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="modules">The module permission catalogue.</param>
public sealed class UserTenantAccessReader(
    IRepository<TenantMembership> memberships,
    IRepository<Tenant> tenants,
    IRepository<ModulePermission> modules)
{
    /// <summary>
    /// Lists the memberships of a user, ordered by company name.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access of the user to each company.</returns>
    public async Task<IReadOnlyList<UserTenantAccessDto>> TenantsOfAsync(Guid userId, CancellationToken cancellationToken)
    {
        var rows = await memberships.ListAsync(m => m.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            return [];
        }

        var tenantIds = rows.Select(m => m.TenantId).Distinct().ToList();
        var companies = (await tenants.ListAsync(t => tenantIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        var moduleKeys = (await modules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Select(m => m.Module)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

        return
        [
            .. rows
                .Where(m => companies.ContainsKey(m.TenantId))
                .OrderBy(m => companies[m.TenantId].Name, StringComparer.CurrentCultureIgnoreCase)
                .Select(m => new UserTenantAccessDto
                {
                    TenantId = m.TenantId,
                    TenantName = companies[m.TenantId].Name,
                    Role = m.Role,
                    Suspended = m.IsSuspended,
                    Permissions = m.Permissions,
                    Modules = MemberAccessLevels.LevelsOf(m.Permissions, moduleKeys),
                }),
        ];
    }
}
