// <copyright file="ModuleAccessGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Default <see cref="IModuleAccessGate"/>, ported from Laravel "Enterprise\MultiTenant\Services\ModuleAccessGate".
/// </summary>
/// <remarks>
/// A user the rule refuses may still be allowed through an active temporary access delegation (Laravel
/// "AccessDelegations::delegatorAllows"): the delegate then acts with the permissions of the delegator, within the
/// period and the modules of the delegation. Without the delegation services the gate only evaluates the membership.
/// </remarks>
/// <param name="permissions">The module permission catalog.</param>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="delegations">The access delegations; optional.</param>
/// <param name="clock">The clock used to test the period of a delegation; optional.</param>
public sealed class ModuleAccessGate(
    IRepository<ModulePermission> permissions,
    IRepository<TenantMembership> memberships,
    IRepository<AccessDelegation>? delegations = null,
    IDateTimeProvider? clock = null) : IModuleAccessGate
{
    /// <summary>
    /// Evaluates the rule for a membership: denied by "deny:&lt;module&gt;" or "deny:&lt;module&gt;.&lt;access&gt;" unless
    /// owner; otherwise allowed when the role is listed (or "*" is), or when the permissions hold
    /// "&lt;module&gt;.&lt;access&gt;", "*" or one of the extra grants of the module.
    /// </summary>
    /// <param name="role">The role of the membership.</param>
    /// <param name="grantedPermissions">The permissions of the membership.</param>
    /// <param name="rule">The rule of the module and access level.</param>
    /// <returns><see langword="true"/> when the access is allowed.</returns>
    public static bool Evaluate(string role, IReadOnlyCollection<string> grantedPermissions, ModulePermission rule)
    {
        ArgumentNullException.ThrowIfNull(role);
        ArgumentNullException.ThrowIfNull(grantedPermissions);
        ArgumentNullException.ThrowIfNull(rule);

        var access = rule.Access == ModuleAccessLevel.Read ? "read" : "write";
        var granted = new HashSet<string>(grantedPermissions, StringComparer.Ordinal);

        var isOwner = string.Equals(role, TenantRoles.Owner, StringComparison.Ordinal);
        if (!isOwner && (granted.Contains(TenantRoles.DenyPrefix + rule.Module) || granted.Contains($"{TenantRoles.DenyPrefix}{rule.Module}.{access}")))
        {
            return false;
        }

        var roleAllowed = rule.AllowedRoles.Contains(TenantRoles.Wildcard, StringComparer.Ordinal) || rule.AllowedRoles.Contains(role, StringComparer.Ordinal);
        return roleAllowed || granted.Contains($"{rule.Module}.{access}") || granted.Contains(TenantRoles.Wildcard) || rule.Grants.Any(granted.Contains);
    }

    /// <inheritdoc/>
    public async Task<bool> AllowsAsync(Guid? userId, Guid? tenantId, string module, ModuleAccessLevel access, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(module);
        var key = module.Trim().ToLowerInvariant();

        var rules = await permissions.ListAsync(p => p.Module == key && p.Access == access, cancellationToken).ConfigureAwait(false);
        var rule = rules.Count > 0 ? rules[0] : throw new InvalidOperationException($"Unknown module [{key}] in the access configuration.");

        if (userId is null || tenantId is null)
        {
            return false;
        }

        var found = await memberships
            .ListAsync(m => m.UserId == userId.Value && m.TenantId == tenantId.Value && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);
        return (found.Count > 0 && Evaluate(found[0].Role, found[0].Permissions, rule))
            || await DelegatedAsync(userId.Value, tenantId.Value, key, rule, cancellationToken).ConfigureAwait(false);
    }

    private async Task<bool> DelegatedAsync(Guid userId, Guid tenantId, string module, ModulePermission rule, CancellationToken cancellationToken)
    {
        if (delegations is null)
        {
            return false;
        }

        var now = clock?.UtcNow ?? DateTime.UtcNow;
        var lent = await delegations.ListAsync(d => d.TenantId == tenantId && d.DelegateId == userId, cancellationToken).ConfigureAwait(false);
        foreach (var delegation in lent.Where(d => d.IsActiveAt(now) && d.Covers(module)))
        {
            var owner = await memberships
                .ListAsync(m => m.UserId == delegation.DelegatorId && m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken)
                .ConfigureAwait(false);
            if (owner.Count > 0 && Evaluate(owner[0].Role, owner[0].Permissions, rule))
            {
                return true;
            }
        }

        return false;
    }
}
