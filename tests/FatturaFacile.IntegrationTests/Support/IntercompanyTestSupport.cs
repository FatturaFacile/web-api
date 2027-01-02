// <copyright file="IntercompanyTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the intercompany HTTP tests.
/// </summary>
internal static class IntercompanyTestSupport
{
    /// <summary>
    /// The route of the module.
    /// </summary>
    public const string Root = "/api/v1/intercompany";

    /// <summary>
    /// Seeds two entities in a group, both accounting in euro, the member with a posting ledger.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">The label of the world.</param>
    /// <returns>The world and the client of the owner.</returns>
    public static async Task<(IntercompanyWorld World, HttpClient Client)> SeedIntercompanyWorldAsync(this ApiFactory factory, string label)
    {
        var catalog = await factory.SeedInvoicingWorldAsync(label);
        var member = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, "Member " + label);
            _ = await TestData.AddMembershipAsync(ctx, tenant.Id, catalog.Owner, TenantRoles.Owner);
            return tenant.Id;
        });
        await factory.UseAccountingCurrencyAsync(member, "EUR");
        // Reversals, credit notes and their mirrors are dated today: the ledger is open up to the current year.
        _ = await factory.SeedPostingLedgerAsync(member, 2026, DateTime.UtcNow.Year);

        var client = await factory.CreateBearerClientAsync(catalog.OwnerEmail);
        var group = await client.CreateConsolidationGroupAsync("Group " + label);
        _ = await client.AddConsolidationMemberAsync(group, member);
        var customer = await factory.AddPartyContactAsync(catalog.Tenant, ContactTypes.Customer, "Member entity");
        var supplier = await factory.AddPartyContactAsync(member, ContactTypes.Supplier, "Parent entity");
        return (new IntercompanyWorld(catalog.Tenant, member, group, customer, supplier, catalog.OwnerEmail, catalog.ReaderEmail), client);
    }

    /// <summary>
    /// Adds a contact.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The entity.</param>
    /// <param name="type">The contact type.</param>
    /// <param name="name">The name.</param>
    /// <returns>The contact.</returns>
    public static Task<Guid> AddPartyContactAsync(this ApiFactory factory, Guid tenant, string type, string name) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(type, "IT");
            contact.SetLegalProfile(legalType: null, name, firstName: null, lastName: null);
            contact.AssignTenant(tenant);
            _ = ctx.Set<Contact>().Add(contact);
            _ = await ctx.SaveChangesAsync();
            return contact.Id;
        });

    /// <summary>
    /// Adds a posted sales invoice of the parent to the member: 100 net and 22 tax.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The world.</param>
    /// <param name="number">The number.</param>
    /// <returns>The invoice.</returns>
    public static Task<Guid> AddPostedInvoiceAsync(this ApiFactory factory, IntercompanyWorld world, string number) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new Invoice(world.Customer, number, InvoiceTypes.Standard, new DateOnly(2026, 3, 10), "EUR");
            invoice.AssignTenant(world.Parent);
            invoice.SetTotals(100m, 0m, 100m, 22m, 122m);
            invoice.Approve();
            invoice.Issue(DateTime.UtcNow, null);
            _ = ctx.Invoices.Add(invoice);
            _ = await ctx.SaveChangesAsync();
            return invoice.Id;
        });

    /// <summary>
    /// Adds the customer and the supplier party links of the world.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="world">The world.</param>
    /// <param name="withSupplier">Whether the supplier link is added too.</param>
    /// <returns>A task that completes when the links are there.</returns>
    public static async Task AddPartyLinksAsync(this HttpClient client, IntercompanyWorld world, bool withSupplier = true)
    {
        _ = await client.PostIcAsync($"{Root}/groups/{world.Group}/party-links", PartyLink(world.Parent, world.Member, world.Customer, "customer"), HttpStatusCode.Created);
        if (withSupplier)
        {
            _ = await client.PostIcAsync($"{Root}/groups/{world.Group}/party-links", PartyLink(world.Member, world.Parent, world.Supplier, "supplier"), HttpStatusCode.Created);
        }
    }

    /// <summary>
    /// Builds the body of a party link.
    /// </summary>
    /// <param name="entity">The entity holding the contact.</param>
    /// <param name="counterparty">The entity the contact stands for.</param>
    /// <param name="contact">The contact.</param>
    /// <param name="role">The role.</param>
    /// <returns>The body.</returns>
    public static object PartyLink(Guid entity, Guid counterparty, Guid contact, string role) =>
        new { entity_tenant_id = entity, counterparty_tenant_id = counterparty, contact_id = contact, role };

    /// <summary>
    /// Posts a body and returns the data of the answer.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The data.</returns>
    public static async Task<JsonElement> PostIcAsync(this HttpClient client, string path, object body, HttpStatusCode expected = HttpStatusCode.OK)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(expected, response.StatusCode);
        return json.GetProperty("data").Clone();
    }
}
