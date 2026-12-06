// <copyright file="ProcurementTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the procurement data of a tenant and reads the procurement endpoints; shared by the tests of every procurement slice.
/// </summary>
public static class ProcurementTestSupport
{
    public const string Root = "/api/v1/procurement";

    public const string SuppliersRoot = Root + "/suppliers";

    public static Task<ProcurementWorld> SeedProcurementWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var ledgerDenied = await TestData.AddUserAsync(ctx, $"{label}-ledger-{suffix}@api.test", activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, ledgerDenied.Id, TenantRoles.Accountant, "deny:ledger");
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:procurement");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            return new ProcurementWorld(tenant.Id, foreign.Id, owner.Email!, denied.Email!, reader.Email!, ledgerDenied.Email!);
        });
    }

    public static Task<Guid> AddSupplierAsync(this ApiFactory factory, Guid tenantId, string code, string name = "Seed supplier", Action<Supplier>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddSupplierCoreAsync(factory, tenantId, code, name, configure);
    }

    public static Task<JsonElement> ReadDataAsync(this HttpClient client, string path, HttpStatusCode expected = HttpStatusCode.OK)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ReadDataCoreAsync(client, path, expected);
    }

    public static Task<string> CreateSupplierAsync(this HttpClient client, string code, string name = "Api supplier")
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateSupplierCoreAsync(client, code, name);
    }

    public static Task<Guid> AddSupplierCategoryAsync(this ApiFactory factory, Guid tenantId, string code = "RAW", string name = "Raw materials")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var category = new SupplierCategory(code, name);
            category.AssignTenant(tenantId);
            ctx.Set<SupplierCategory>().Add(category);
            await ctx.SaveChangesAsync();
            return category.Id;
        });
    }

    public static Task AddSupplierDocumentAsync(this ApiFactory factory, Guid tenantId, Guid supplierId, string type, DateOnly? expiresAt, bool mandatory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var document = new SupplierDocument(supplierId, type);
            document.AssignTenant(tenantId);
            document.Describe(null, null, expiresAt, mandatory, null, null);
            ctx.Set<SupplierDocument>().Add(document);
            await ctx.SaveChangesAsync();
            return 0;
        });
    }

    public static Task<bool> SupplierExistsAsync(this ApiFactory factory, Guid tenantId, Guid supplierId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<Supplier>().IgnoreQueryFilters().AnyAsync(s => s.Id == supplierId && s.TenantId == tenantId));
    }

    private static async Task<Guid> AddSupplierCoreAsync(ApiFactory factory, Guid tenantId, string code, string name, Action<Supplier>? configure)
    {
        var contactId = await factory.AddContactAsync(tenantId, name, ContactTypes.Supplier);
        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var supplier = new Supplier(contactId, code, name);
            supplier.AssignTenant(tenantId);
            configure?.Invoke(supplier);
            ctx.Set<Supplier>().Add(supplier);
            await ctx.SaveChangesAsync();
            return supplier.Id;
        });
    }

    private static async Task<JsonElement> ReadDataCoreAsync(HttpClient client, string path, HttpStatusCode expected)
    {
        using var response = await client.GetAtAsync(path);
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<string> CreateSupplierCoreAsync(HttpClient client, string code, string name)
    {
        using var response = await client.PostAsJsonAsync(SuppliersRoot, new { supplier_code = code, company_name = name });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }
}
