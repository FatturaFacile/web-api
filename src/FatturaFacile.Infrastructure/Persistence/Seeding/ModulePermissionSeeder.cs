// <copyright file="ModulePermissionSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the module access rules (two rows per module: read and write). The seed file is the source of truth: the
/// rows of every module it lists are created or aligned to it.
/// </summary>
/// <param name="context">The context.</param>
public sealed class ModulePermissionSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 20;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var file = SeedData.ReadModulePermissions();
        var existing = await context.ModulePermissions
            .IgnoreQueryFilters()
            .Where(p => p.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var byKey = existing.ToDictionary(p => (p.Module, p.Access));

        foreach (var module in file.Modules)
        {
            Upsert(byKey, module.Module, ModuleAccessLevel.Read, module.Read, module.ReadGrants);
            Upsert(byKey, module.Module, ModuleAccessLevel.Write, module.Write, module.WriteGrants);
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private void Upsert(
        Dictionary<(string Module, ModuleAccessLevel Access), ModulePermission> byKey,
        string module,
        ModuleAccessLevel access,
        IReadOnlyList<string> roles,
        IReadOnlyList<string> grants)
    {
        var key = module.Trim().ToLowerInvariant();
        if (byKey.TryGetValue((key, access), out var permission))
        {
            permission.Replace(roles, grants);
            return;
        }

        permission = new ModulePermission(key, access, roles, grants);
        byKey[(key, access)] = permission;
        _ = context.ModulePermissions.Add(permission);
    }
}
