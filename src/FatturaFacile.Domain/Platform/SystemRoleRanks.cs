// <copyright file="SystemRoleRanks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// Privilege rank of the built-in roles, used to stop an administrator from granting more than they hold.
/// </summary>
public static class SystemRoleRanks
{
    private static readonly Dictionary<string, int> Ranks = new(StringComparer.Ordinal)
    {
        [TenantRoles.Owner] = 100,
        [TenantRoles.Admin] = 90,
        [TenantRoles.Accountant] = 60,
        [TenantRoles.ExternalFiduciary] = 60,
        ["hr"] = 60,
        ["sales_manager"] = 60,
        ["project_manager"] = 50,
        ["sales"] = 40,
        ["technician"] = 40,
        ["warehouse"] = 40,
        [TenantRoles.Member] = 20,
        ["viewer"] = 10,
        ["external_auditor"] = 10,
        [TenantRoles.AccountantReadonly] = 10,
    };

    /// <summary>
    /// Gets the rank of a role key.
    /// </summary>
    /// <param name="key">The role key.</param>
    /// <returns>The rank; zero for a role that is not ranked.</returns>
    public static int Of(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Ranks.GetValueOrDefault(key);
    }
}
