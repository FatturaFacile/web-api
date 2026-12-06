// <copyright file="SystemRoleSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the global system roles: every role named by the module access rules, plus the well-known tenant roles.
/// </summary>
/// <param name="context">The context.</param>
public sealed class SystemRoleSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 10;

    /// <summary>
    /// Gets the role keys to seed, sorted.
    /// </summary>
    /// <param name="file">The module access rules.</param>
    /// <returns>The role keys.</returns>
    public static IReadOnlyList<string> RoleKeys(ModulePermissionSeedFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        var keys = new SortedSet<string>(StringComparer.Ordinal)
        {
            TenantRoles.Owner,
            TenantRoles.Admin,
            TenantRoles.Accountant,
            TenantRoles.AccountantReadonly,
            TenantRoles.ExternalFiduciary,
            TenantRoles.Member,
        };
        foreach (var module in file.Modules)
        {
            keys.UnionWith(module.Read.Concat(module.Write));
        }

        keys.UnionWith(file.ReadOnlyRoles);
        _ = keys.Remove(TenantRoles.Wildcard);
        return [.. keys];
    }

    /// <summary>
    /// Builds the display name of a role key: "accountant_readonly" becomes "Accountant Readonly".
    /// </summary>
    /// <param name="key">The role key.</param>
    /// <returns>The display name.</returns>
    public static string DisplayName(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        var words = key.Split('_', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', words.Select(CultureInfo.InvariantCulture.TextInfo.ToTitleCase));
    }

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var keys = RoleKeys(SeedData.ReadModulePermissions());
        var existing = await context.TenantRoles
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null)
            .Select(r => r.Key)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var known = new HashSet<string>(existing, StringComparer.Ordinal);

        foreach (var key in keys.Where(k => !known.Contains(k)))
        {
            _ = context.TenantRoles.Add(new Role(key, DisplayName(key), isSystem: true));
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
