// <copyright file="SodDuties.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Domain.Governance;

/// <summary>
/// The duties a membership holds: the read and write access its role gives on every module plus the permissions granted
/// on the membership, minus what is denied. Owners and administrators hold wide access by design and are not checked.
/// </summary>
public static class SodDuties
{
    /// <summary>Tells whether a role is reviewed by the governance function instead of the rules.</summary>
    /// <param name="role">The role.</param>
    /// <returns>True for owners and administrators.</returns>
    public static bool IsExempt(string role) =>
        string.Equals(role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(role, TenantRoles.Admin, StringComparison.Ordinal);

    /// <summary>Computes the duties of a role with its permissions.</summary>
    /// <param name="role">The role.</param>
    /// <param name="permissions">The permissions of the membership.</param>
    /// <param name="modules">The module access rules.</param>
    /// <returns>The duties.</returns>
    public static SodDutySet Of(string role, IEnumerable<string> permissions, IEnumerable<ModulePermission> modules)
    {
        ArgumentNullException.ThrowIfNull(permissions);
        ArgumentNullException.ThrowIfNull(modules);
        HashSet<string> duties = [with(StringComparer.Ordinal)];
        foreach (var rule in modules)
        {
            if (rule.AllowedRoles.Contains(role, StringComparer.Ordinal) || rule.AllowedRoles.Contains(TenantRoles.Wildcard, StringComparer.Ordinal))
            {
                _ = duties.Add(rule.Module + (rule.Access == ModuleAccessLevel.Read ? ".read" : ".write"));
            }
        }

        List<string> patterns = [];
        List<string> denied = [];
        foreach (var permission in permissions)
        {
            if (permission.StartsWith(TenantRoles.DenyPrefix, StringComparison.Ordinal))
            {
                denied.Add(permission[TenantRoles.DenyPrefix.Length..]);
            }
            else if (string.Equals(permission, TenantRoles.Wildcard, StringComparison.Ordinal) || permission.EndsWith(".*", StringComparison.Ordinal))
            {
                patterns.Add(permission);
            }
            else
            {
                _ = duties.Add(permission);
            }
        }

        return new SodDutySet(duties, patterns, denied);
    }
}
