// <copyright file="InventoryTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the inventory HTTP tests (labels, barcodes, product variants).
/// </summary>
public static class InventoryTestSupport
{
    /// <summary>
    /// The root of the inventory routes.
    /// </summary>
    public const string Root = "/api/v1/inventory";

    /// <summary>
    /// Creates a tenant with an owner, a user without the inventory module, a read-only accountant and a foreign tenant.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="label">A label for the tenant names.</param>
    /// <returns>The world.</returns>
    public static Task<InventoryWorld> SeedInventoryWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:inventory");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            return new InventoryWorld(tenant.Id, foreign.Id, owner.Email!, denied.Email!, reader.Email!);
        });
    }

    /// <summary>
    /// Adds a catalogue product (a parent, unless it is later given variants).
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The owning tenant; <see langword="null"/> for a product of the global catalogue.</param>
    /// <param name="sku">The SKU.</param>
    /// <param name="name">The name.</param>
    /// <param name="salePrice">The sale price.</param>
    /// <param name="barcode">The barcode.</param>
    /// <param name="taxRate">The tax rate.</param>
    /// <returns>The product identifier.</returns>
    public static Task<Guid> AddProductAsync(this ApiFactory factory, Guid? tenantId, string sku, string name = "T-Shirt", decimal salePrice = 20m, string? barcode = null, decimal taxRate = 8.1m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var product = new CatalogProduct(sku, name);
            product.AssignTenant(tenantId);
            product.SetPricing(costPrice: 8m, salePrice, taxRate);
            product.SetBarcode(barcode);
            _ = ctx.CatalogProducts.Add(product);
            _ = await ctx.SaveChangesAsync();
            return product.Id;
        });
    }

    /// <summary>
    /// Records a stock movement of a product.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The owning tenant.</param>
    /// <param name="productId">The product.</param>
    /// <param name="type">The movement type.</param>
    /// <param name="quantity">The quantity.</param>
    /// <returns>A task that completes when the movement is stored.</returns>
    public static Task AddStockMovementAsync(this ApiFactory factory, Guid tenantId, Guid productId, string type, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var movement = new StockMovement(productId, type, quantity);
            movement.AssignTenant(tenantId);
            _ = ctx.StockMovements.Add(movement);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Stores the "labels" preferences of a tenant (default preset and custom presets).
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="labels">The preference values of the "labels" group, as JSON.</param>
    /// <returns>A task that completes when the preferences are stored.</returns>
    public static Task SetLabelPreferencesAsync(this ApiFactory factory, Guid tenantId, string labels)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.FirstAsync(t => t.Id == tenantId);
            var values = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(labels)!;
            _ = tenant.UpdatePreferences("labels", values);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Creates a variant through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="parentId">The parent product.</param>
    /// <param name="attributes">The option attributes.</param>
    /// <param name="extra">More body fields.</param>
    /// <returns>The created variant.</returns>
    public static Task<JsonElement> CreateVariantAsync(this HttpClient client, Guid parentId, object attributes, object? extra = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        var body = new Dictionary<string, object?> { ["attributes"] = attributes };
        if (extra is not null)
        {
            foreach (var property in extra.GetType().GetProperties())
            {
                body[property.Name] = property.GetValue(extra);
            }
        }

        return client.CreateAsync($"{Root}/products/{parentId}/variants", body);
    }
}
