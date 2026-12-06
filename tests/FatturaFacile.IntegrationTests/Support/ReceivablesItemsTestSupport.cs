// <copyright file="ReceivablesItemsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the receivables of a customer and reads the receivable item endpoints.
/// </summary>
public static class ReceivablesItemsTestSupport
{
    public const string Root = "/api/v1/invoicing/receivables";

    public const string LedgerRoot = "/api/v1/invoicing/customer-ledger";

    public static Task<(HttpClient Client, CatalogWorld World, Guid Customer)> SeedReceivablesAsync(this ApiFactory factory, string label, int invoices = 1)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedReceivablesCoreAsync(factory, label, invoices);
    }

    public static Task<JsonElement> ListItemsAsync(this HttpClient client, string query = "")
    {
        ArgumentNullException.ThrowIfNull(client);
        return ListItemsCoreAsync(client, query);
    }

    public static async Task<string> FirstItemIdAsync(this HttpClient client) =>
        (await client.ListItemsAsync()).EnumerateArray().First().Id();

    public static Task<HttpResponseMessage> AllocateAsync(this HttpClient client, string itemId, decimal amount, string type = "payment")
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync(Root + "/allocations", new
        {
            allocations = new[] { new { receivable_item_id = itemId, type, amount, value_date = "2026-06-01", reference = "BANK-1", notes = "Wire" } },
        });
    }

    private static async Task<(HttpClient Client, CatalogWorld World, Guid Customer)> SeedReceivablesCoreAsync(ApiFactory factory, string label, int invoices)
    {
        var world = await factory.SeedCatalogWorldAsync(label);
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        for (var index = 0; index < invoices; index++)
        {
            _ = await factory.SeedDraftInvoiceAsync(world.Tenant, customer, approved: true);
        }

        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world, customer);
    }

    private static async Task<JsonElement> ListItemsCoreAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Root + "/items" + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
