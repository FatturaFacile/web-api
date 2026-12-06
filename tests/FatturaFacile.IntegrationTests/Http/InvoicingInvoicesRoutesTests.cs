// <copyright file="InvoicingInvoicesRoutesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingInvoicesRoutesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicingDocumentsTestSupport.InvoicesRoot;

    [Fact]
    public async Task StoreShowAndIndex_ReuseTheInvoiceHandlers()
    {
        var world = await factory.SeedCatalogWorldAsync("InvInvoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, InvoicesTestSupport.Body(contact));
        var body = (await created.ReadJsonAsync()).GetProperty("data");
        using var show = await client.GetAtAsync($"{Root}/{body.Id()}");
        using var list = await client.GetAtAsync(Root);
        using var unpaid = await client.GetAtAsync(Root + "?payment_status=unpaid");
        using var paid = await client.GetAtAsync(Root + "?payment_status=paid");
        using var swiss = await client.GetAtAsync(Root + "?jurisdiction=ch");
        using var search = await client.GetAtAsync(Root + "?search=Acme");
        using var values = await client.GetAtAsync(Root + "?grid_values=status");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"/api/v1/invoicing/invoices/{body.Id()}", created.Headers.Location!.AbsolutePath, StringComparison.Ordinal);
        Assert.Equal(("INV-2026-0001", "posted", "122.00"), (body.GetProperty("invoice_number").GetString(), body.GetProperty("status").GetString(), body.GetProperty("total_gross").GetString()));
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal("Acme", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("contact").GetProperty("name").GetString());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, (await unpaid.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await paid.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await swiss.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, (await search.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("status", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }

    [Fact]
    public async Task Store_WithInvalidFields_ReportsEveryError_AndShowOfAnUnknownInvoiceIsNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("InvInvoices");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("contact_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
