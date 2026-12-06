// <copyright file="CrmTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

public static class CrmTestSupport
{
    public const string Root = "/api/v1/crm";

    public static Task<CatalogWorld> SeedCrmWorldAsync(this ApiFactory factory, string label)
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
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:crm");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            return new CatalogWorld(tenant.Id, foreign.Id, owner.Id, owner.Email!, denied.Email!, reader.Email!);
        });
    }

    public static Task<Guid> AddContactAsync(
        this ApiFactory factory,
        Guid tenantId,
        string companyName,
        string type = ContactTypes.Customer,
        string country = "CH",
        Action<Contact>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(type, country);
            contact.SetLegalProfile(LegalTypes.Company, companyName, null, null);
            contact.AssignTenant(tenantId);
            configure?.Invoke(contact);
            ctx.Contacts.Add(contact);
            await ctx.SaveChangesAsync();
            return contact.Id;
        });
    }
}
