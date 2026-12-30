// <copyright file="ReturnsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the tenants, users, products, customers and invoice of the returns tests.
/// </summary>
public static class ReturnsTestSupport
{
    /// <summary>The route of the returns module.</summary>
    public const string Root = "/api/v1/returns";

    /// <summary>Gets today, in UTC.</summary>
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    /// <summary>
    /// Seeds the world: an owner, a read-only member, a denied member, two tenants with products and customers.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">A label for the names.</param>
    /// <returns>The seeded records.</returns>
    public static Task<ReturnsWorld> SeedReturnsWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedReturnsWorldCoreAsync(factory, label);
    }

    /// <summary>
    /// Reads the fields of a refusal as one text: inside a tuple, arrays would be compared by reference.
    /// </summary>
    /// <param name="response">The response.</param>
    /// <returns>The field names, sorted and separated by commas.</returns>
    public static async Task<string> ErrorKeyListAsync(this HttpResponseMessage response) =>
        string.Join(',', await response.ErrorKeysAsync());

    /// <summary>
    /// Seeds a customer with a person name and no company name.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="firstName">The first name.</param>
    /// <param name="lastName">The last name.</param>
    /// <returns>The customer.</returns>
    public static Task<Guid> AddPersonAsync(this ApiFactory factory, Guid tenantId, string firstName, string lastName)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.AddContactAsync(tenantId, "Person", configure: c => c.SetLegalProfile(LegalTypes.Person, null, firstName, lastName));
    }

    /// <summary>
    /// Registers a warranty through the API and gets its identifier.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="world">The world.</param>
    /// <param name="serial">The serial number.</param>
    /// <param name="startsOn">The first day.</param>
    /// <param name="endsOn">The last day.</param>
    /// <returns>The warranty.</returns>
    public static Task<string> RegisterWarrantyAsync(this HttpClient client, ReturnsWorld world, string serial, DateOnly startsOn, DateOnly endsOn)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(world);
        return RegisterCoreAsync(client, world, serial, startsOn, endsOn);
    }

    /// <summary>
    /// Writes a date as the API reads it.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>The date as "yyyy-MM-dd".</returns>
    public static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    private static async Task<ReturnsWorld> SeedReturnsWorldCoreAsync(ApiFactory factory, string label)
    {
        var world = await factory.InGlobalScopeAsync(async ctx =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            _ = await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            _ = await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            _ = await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:returns");

            var product = NewProduct(tenant.Id, $"RET-{suffix}", "Returned router");
            var foreignProduct = NewProduct(foreign.Id, $"FRT-{suffix}", "Foreign router");
            ctx.CatalogProducts.AddRange(product, foreignProduct);

            var customer = NewCustomer(tenant.Id, "Acme Returns");
            var other = NewCustomer(tenant.Id, "Other Returns");
            var foreignCustomer = NewCustomer(foreign.Id, "Foreign Returns");
            ctx.Contacts.AddRange(customer, other, foreignCustomer);

            var invoice = new Invoice(customer.Id, $"INV-RET-{suffix}", InvoiceTypes.Standard, DateOnly.FromDateTime(DateTime.UtcNow), "CHF");
            invoice.AssignTenant(tenant.Id);
            invoice.SetTotals(100m, 0m, 100m, 0m, 100m);
            _ = ctx.Set<Invoice>().Add(invoice);
            _ = await ctx.SaveChangesAsync();
            return new ReturnsWorld(tenant.Id, foreign.Id, owner.Email!, reader.Email!, denied.Email!, product.Id, foreignProduct.Id, customer.Id, other.Id, foreignCustomer.Id, invoice.Id);
        });
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2020, DateTime.UtcNow.Year + 2);
        return world;
    }

    private static async Task<string> RegisterCoreAsync(HttpClient client, ReturnsWorld world, string serial, DateOnly startsOn, DateOnly endsOn)
    {
        using var response = await client.PostAsJsonAsync(Root + "/warranties", new { product_id = world.Product, contact_id = world.Customer, serial_number = serial, starts_on = Day(startsOn), ends_on = Day(endsOn) });
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static CatalogProduct NewProduct(Guid tenantId, string sku, string name)
    {
        var product = new CatalogProduct(sku, name);
        product.AssignTenant(tenantId);
        return product;
    }

    private static Contact NewCustomer(Guid tenantId, string company)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(LegalTypes.Company, company, null, null);
        contact.AssignTenant(tenantId);
        return contact;
    }
}
