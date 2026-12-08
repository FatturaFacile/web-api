// <copyright file="SwissEbillTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A company and a customer able to exchange eBills, invoices ready to be sent and signed webhook calls.
/// </summary>
public static class SwissEbillTestSupport
{
    public const string Root = "/api/v1/swiss-ebill";
    public const string BillerId = "41000000000000004";

    /// <summary>
    /// Seeds a Swiss company with an enabled sandbox issuer and a customer with UID and billing address.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">The label of the seeded world.</param>
    /// <returns>The world, its owner client, the customer and the webhook address and secret.</returns>
    public static Task<(CatalogWorld World, HttpClient Owner, Guid Customer, string WebhookPath, string Secret)> SeedEbillWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedEbillWorldCoreAsync(factory, label);
    }

    /// <summary>
    /// Creates an issued CHF invoice of the customer.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="client">The owner client.</param>
    /// <param name="customer">The customer.</param>
    /// <returns>The invoice identifier.</returns>
    public static Task<Guid> AddIssuedEbillInvoiceAsync(this ApiFactory factory, HttpClient client, Guid customer)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddIssuedEbillInvoiceCoreAsync(factory, client, customer);
    }

    /// <summary>
    /// Posts a notification signed with HMAC-SHA256.
    /// </summary>
    /// <param name="client">The anonymous client.</param>
    /// <param name="path">The webhook path.</param>
    /// <param name="secret">The signing secret.</param>
    /// <param name="body">The JSON body.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostEbillWebhookAsync(this HttpClient client, string path, string secret, string body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostEbillWebhookCoreAsync(client, path, secret, body);
    }

    private static async Task<(CatalogWorld World, HttpClient Owner, Guid Customer, string WebhookPath, string Secret)> SeedEbillWorldCoreAsync(ApiFactory factory, string label)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Debtor AG");
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            var tenant = await context.Tenants.IgnoreQueryFilters().SingleAsync(t => t.Id == world.Tenant);
            tenant.SetFiscalIdentifiers(tenant.FiscalCode, tenant.VatNumber, "CHE-109.322.551");
            tenant.ChangeIban("CH9300762011623852957");
            var company = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                """{"street":"Bahnhofstrasse","house_number":"1","postal_code":"8001","city":"Zurich","country":"CH"}""")!;
            _ = tenant.UpdatePreferences("company", company);
            var contact = await context.Contacts.IgnoreQueryFilters().SingleAsync(c => c.Id == customer);
            contact.SetFiscalIdentifiers(vatNumber: null, fiscalCode: null, "CHE-109.322.551", eoriNumber: null);
            var address = new ContactAddress(customer, "Seestrasse", "8002", "Zurich", "CH");
            address.AssignTenant(world.Tenant);
            _ = context.Add(address);
            return await context.SaveChangesAsync();
        });
        using var saved = await owner.PutAsJsonAsync(Root + "/settings", new { ebill_enabled = true, biller_id = BillerId });
        var path = new Uri((await saved.ReadJsonAsync()).GetProperty("data").GetProperty("webhook_url").GetString()!).AbsolutePath;
        using var rotated = await owner.PostAsync(new Uri(Root + "/settings/rotate-webhook-secret", UriKind.Relative), null);
        var secret = (await rotated.ReadJsonAsync()).GetProperty("data").GetProperty("webhook_secret").GetString()!;
        return (world, owner, customer, path, secret);
    }

    private static async Task<Guid> AddIssuedEbillInvoiceCoreAsync(ApiFactory factory, HttpClient client, Guid customer)
    {
        var invoice = await client.CreateInvoiceAsync(new
        {
            contact_id = customer,
            invoice_type = "standard",
            date = "2026-03-01",
            due_date = "2026-03-31",
            currency = "CHF",
            exchange_rate = 1m,
            jurisdiction = "CH",
            items = new[] { new { description = "Widget <&>", quantity = 2m, unit_price = 50m, tax_rate = 8.1m } },
        });
        var id = Guid.Parse(invoice.Id());
        _ = await factory.InGlobalScopeAsync(context =>
            context.Invoices.IgnoreQueryFilters().Where(i => i.Id == id).ExecuteUpdateAsync(s => s.SetProperty(i => i.Status, "posted")));
        return id;
    }

    private static async Task<HttpResponseMessage> PostEbillWebhookCoreAsync(HttpClient client, string path, string secret, string body)
    {
        var signature = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body)));
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(path, UriKind.Relative))
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        request.Headers.Add("X-Ebill-Signature", "sha256=" + signature);
        return await client.SendAsync(request);
    }
}
