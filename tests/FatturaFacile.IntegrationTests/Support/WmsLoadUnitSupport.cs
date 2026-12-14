// <copyright file="WmsLoadUnitSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the content, the nesting and the status of the load units the tests create over HTTP.
/// </summary>
public static class WmsLoadUnitSupport
{
    /// <summary>Packs a quantity of an item in a load unit.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="unitId">The load unit.</param>
    /// <param name="itemId">The stock item.</param>
    /// <param name="quantity">The quantity.</param>
    /// <returns>A task that completes when the line is saved.</returns>
    public static Task PackAsync(this ApiFactory factory, Guid tenantId, Guid unitId, Guid itemId, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var line = new LoadUnitItem(unitId, itemId, null, quantity);
            line.AssignTenant(tenantId);
            _ = ctx.Set<LoadUnitItem>().Add(line);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>Nests a load unit in another one.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="childId">The nested unit.</param>
    /// <param name="parentId">The container unit.</param>
    /// <returns>A task that completes when the nesting is saved.</returns>
    public static Task NestAsync(this ApiFactory factory, Guid childId, Guid parentId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var child = await ctx.Set<LoadUnit>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(u => u.Id == childId);
            ctx.Entry(child).Property(nameof(LoadUnit.ParentLoadUnitId)).CurrentValue = parentId;
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>Changes the status of a load unit.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="unitId">The load unit.</param>
    /// <param name="status">The new status.</param>
    /// <returns>A task that completes when the status is saved.</returns>
    public static Task SetLoadUnitStatusAsync(this ApiFactory factory, Guid unitId, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var unit = await ctx.Set<LoadUnit>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(u => u.Id == unitId);
            ctx.Entry(unit).Property(nameof(LoadUnit.Status)).CurrentValue = status;
            return await ctx.SaveChangesAsync();
        });
    }
}
