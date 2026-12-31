// <copyright file="EffectiveAccessReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>
/// The union of the permissions, rules and field policies a member holds: owners and administrators hold everything, the
/// permissions of the membership and the defaults of its built-in role are added to those of the assigned roles.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="roles">The roles.</param>
/// <param name="assignments">The role assignments.</param>
/// <param name="store">The parts of the roles.</param>
public sealed class EffectiveAccessReader(
    IRepository<TenantMembership> memberships,
    IRepository<Role> roles,
    IRepository<RoleAssignment> assignments,
    RoleStore store)
{
    /// <summary>
    /// Reads what a member holds.
    /// </summary>
    /// <param name="userId">The member.</param>
    /// <param name="tenantId">The company of the membership.</param>
    /// <param name="companyId">The active company, whose assignments are added to the general ones.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access.</returns>
    public async Task<EffectiveAccess> ReadAsync(Guid userId, Guid tenantId, Guid? companyId, CancellationToken cancellationToken)
    {
        var permissions = new HashSet<string>(StringComparer.Ordinal);
        var found = await memberships.ListAsync(m => m.UserId == userId && m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        if (found.Count > 0)
        {
            if (string.Equals(found[0].Role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(found[0].Role, TenantRoles.Admin, StringComparison.Ordinal))
            {
                _ = permissions.Add(PermissionCatalog.Wildcard);
            }

            permissions.UnionWith(found[0].Permissions);
            permissions.UnionWith(PermissionCatalog.DefaultsFor(found[0].Role));
        }

        var assigned = await assignments
            .ListAsync(a => a.UserId == userId && a.TenantId == tenantId && (a.CompanyId == null || a.CompanyId == companyId), cancellationToken)
            .ConfigureAwait(false);
        var ids = assigned.Select(a => a.RoleId).Distinct().ToList();
        if (ids.Count == 0)
        {
            return new EffectiveAccess([.. permissions.Order(StringComparer.Ordinal)], [], []);
        }

        var held = await roles.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        foreach (var role in held.Where(r => r.IsSystem))
        {
            permissions.UnionWith(PermissionCatalog.DefaultsFor(role.Key));
        }

        var granted = await store.PermissionsAsync(ids, cancellationToken).ConfigureAwait(false);
        permissions.UnionWith(granted.Select(p => p.Permission));
        var rules = await store.RulesAsync(ids, cancellationToken).ConfigureAwait(false);
        var policies = await store.PoliciesAsync(ids, cancellationToken).ConfigureAwait(false);
        return new EffectiveAccess([.. permissions.Order(StringComparer.Ordinal)], rules, policies);
    }
}
