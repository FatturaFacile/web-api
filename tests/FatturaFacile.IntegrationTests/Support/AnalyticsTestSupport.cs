// <copyright file="AnalyticsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

internal static class AnalyticsTestSupport
{
    /// <summary>A posted sale of 1000 plus 220 VAT and a posted purchase of 400, both due on 2026-03-31.</summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="label">The label of the world.</param>
    /// <returns>The world.</returns>
    public static async Task<CatalogWorld> SeedAnalyticsWorldAsync(this ApiFactory factory, string label)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var customer = new Contact("customer", "IT");
            customer.SetLegalProfile(null, "=Acme " + label, null, null);
            customer.SetFiscalIdentifiers("IT12345678901", null, null, null);
            customer.AssignTenant(world.Tenant);
            var supplier = new Contact("supplier", "IT");
            supplier.SetLegalProfile(null, "Supplier " + label, null, null);
            supplier.AssignTenant(world.Tenant);
            ctx.Set<Contact>().AddRange(customer, supplier);

            var sale = new Invoice(customer.Id, "AN-" + label, InvoiceTypes.Standard, new DateOnly(2026, 3, 10), "EUR");
            sale.SetTotals(1000m, 0m, 1000m, 220m, 1220m);
            sale.SetDueDate(new DateOnly(2026, 3, 31));
            sale.Approve();
            sale.Issue(DateTime.UtcNow, null);
            sale.AssignTenant(world.Tenant);
            _ = ctx.Set<Invoice>().Add(sale);
            var line = new InvoiceItem(sale.Id, "Consulting", 1m, 1000m, 22m);
            line.AssignTenant(world.Tenant);
            _ = ctx.Set<InvoiceItem>().Add(line);

            var purchase = new PassiveInvoice(supplier.Id, "PA-" + label, new DateOnly(2026, 3, 5));
            purchase.SetTerms(new DateOnly(2026, 3, 31), 1m);
            purchase.SetAmounts(488m, 400m, 88m, 0m, 0m, 0m);
            purchase.LinkJournalEntry(Guid.NewGuid());
            purchase.AssignTenant(world.Tenant);
            _ = ctx.Set<PassiveInvoice>().Add(purchase);
            return await ctx.SaveChangesAsync();
        });
        return world;
    }

    /// <summary>Adds an accountant who reads analytics but not invoicing.</summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="world">The world.</param>
    /// <returns>The e-mail of the user.</returns>
    public static Task<string> AddAccountantWithoutInvoicingAsync(this ApiFactory factory, CatalogWorld world) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, $"restricted-{Guid.NewGuid():N}@api.test", activeTenantId: world.Tenant);
            await TestData.AddMembershipAsync(ctx, world.Tenant, user.Id, TenantRoles.Accountant, "deny:invoicing");
            return user.Email!;
        });
}
