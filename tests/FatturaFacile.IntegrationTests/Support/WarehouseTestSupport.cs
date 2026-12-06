// <copyright file="WarehouseTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the warehouses of the tenants under test.
/// </summary>
public static class WarehouseTestSupport
{
    /// <summary>
    /// The route of the warehouse list.
    /// </summary>
    public const string Root = "/api/v1/settings/branches";

    /// <summary>
    /// Adds a warehouse to a tenant.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="name">The name; the code is its upper case.</param>
    /// <param name="primary">Whether the warehouse is the primary one.</param>
    /// <param name="city">The city.</param>
    /// <param name="withAddress">Whether to store a JSON address.</param>
    /// <returns>The warehouse identifier.</returns>
    public static Task<Guid> AddWarehouseAsync(this ApiFactory factory, Guid tenantId, string name = "Main", bool primary = false, string? city = null, bool withAddress = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var warehouse = new Warehouse(name.ToUpperInvariant(), name, primary);
            warehouse.AssignTenant(tenantId);
            warehouse.SetLocation(city, null, "CH", withAddress ? JsonElement.Parse("{\"street\":\"Via Roma 1\"}") : null);
            warehouse.SetOperations(Warehouse.StandardType, Warehouse.CompanyOwner, "fifo", isVirtual: false, assignedUserId: null, ownerContactId: null);
            _ = ctx.Warehouses.Add(warehouse);
            _ = await ctx.SaveChangesAsync();
            return warehouse.Id;
        });
    }
}
