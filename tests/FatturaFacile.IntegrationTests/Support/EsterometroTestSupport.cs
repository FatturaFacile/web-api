// <copyright file="EsterometroTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and helpers of the esterometro HTTP tests.</summary>
public static class EsterometroTestSupport
{
    /// <summary>The root of the routes.</summary>
    public const string Root = "/api/v1/esterometro";

    /// <summary>Adds a member of the company who is denied the esterometro module.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddEsterometroDeniedMemberAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddDeniedCoreAsync(factory, tenant);
    }

    /// <summary>Stores a supplier of a country.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="country">The ISO country code.</param>
    /// <param name="name">The name.</param>
    /// <returns>The identifier of the supplier.</returns>
    public static Task<Guid> AddForeignSupplierAsync(this ApiFactory factory, Guid tenant, string country, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Supplier, country);
            contact.SetLegalProfile(LegalTypes.Company, name, null, null);
            contact.SetFiscalIdentifiers(country + "123456789", null, null, null);
            contact.AssignTenant(tenant);
            ctx.Contacts.Add(contact);

            // The file of a self-invoice needs the seat of the supplier
            var seat = new ContactAddress(contact.Id, "Alexanderplatz 1", "10178", "Berlin", country);
            seat.AssignTenant(tenant);
            _ = ctx.Set<ContactAddress>().Add(seat);
            _ = await ctx.SaveChangesAsync();
            return contact.Id;
        });
    }

    /// <summary>Stores a supplier invoice with a service line.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="vatNature">The VAT nature of the line.</param>
    /// <returns>The identifier of the invoice.</returns>
    public static Task<Guid> AddPassiveInvoiceAsync(this ApiFactory factory, Guid tenant, Guid supplier, string number, string? vatNature = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new PassiveInvoice(supplier, number, new DateOnly(2026, 3, 10));
            invoice.AssignTenant(tenant);
            invoice.SetKind("TD01", "EUR");
            invoice.SetAmounts(1000m, 1000m, 0m, 0m, 0m, 0m);
            ctx.PassiveInvoices.Add(invoice);
            var line = new PassiveInvoiceLine(invoice.Id, 1, "Consulting", 1000m, 1000m, 0m);
            line.SetDetails(1m, null, vatNature);
            line.AssignTenant(tenant);
            ctx.PassiveInvoiceLines.Add(line);
            _ = await ctx.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>Reads the stored self-invoices of a tenant.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The rows.</returns>
    public static Task<IReadOnlyList<SelfInvoice>> ReadSelfInvoicesAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<SelfInvoice>>(async ctx =>
            await ctx.Set<SelfInvoice>().IgnoreQueryFilters().AsNoTracking().Where(i => i.TenantId == tenant).ToListAsync());
    }

    private static async Task<string> AddDeniedCoreAsync(ApiFactory factory, Guid tenant)
    {
        var (_, email) = await factory.AddMemberAsync(tenant, "EsterometroDenied", TenantRoles.Member, "deny:esterometro");
        return email;
    }
}
