// <copyright file="QuotesConversionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class QuotesConversionTests(QuotesTestSupport.ConvertingFactory factory) : IClassFixture<QuotesTestSupport.ConvertingFactory>
{
    private const string Root = QuotesTestSupport.Root;

    [Fact]
    public async Task Conversions_ReturnTheDocumentCreatedByTheGateway()
    {
        var world = await factory.SeedCatalogWorldAsync("QuotesGateway");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();

        using var order = await client.PostAsJsonAsync($"{Root}/{id}/convert-to-order", new { });
        using var invoice = await client.PostAsJsonAsync($"{Root}/{id}/invoice", new { });
        using var note = await client.PostAsJsonAsync($"{Root}/{id}/delivery-note", new { carrier_name = "DHL", lines = new[] { 1m }, transport_by = "carrier" });

        Assert.Equal(HttpStatusCode.Created, order.StatusCode);
        Assert.Equal(HttpStatusCode.Created, invoice.StatusCode);
        Assert.Equal(HttpStatusCode.Created, note.StatusCode);
        Assert.Equal("order", (await order.ReadJsonAsync()).GetProperty("data").GetProperty("kind").GetString());
        Assert.Equal("invoice", (await invoice.ReadJsonAsync()).GetProperty("data").GetProperty("kind").GetString());
        Assert.Equal("delivery_note", (await note.ReadJsonAsync()).GetProperty("data").GetProperty("kind").GetString());
    }
}
