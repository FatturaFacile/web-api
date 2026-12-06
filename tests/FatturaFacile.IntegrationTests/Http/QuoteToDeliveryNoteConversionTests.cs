// <copyright file="QuoteToDeliveryNoteConversionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class QuoteToDeliveryNoteConversionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Quotes = QuotesTestSupport.Root;

    [Fact]
    public async Task Convert_ShipsEveryLineOfTheQuoteAndAcceptsIt()
    {
        var world = await factory.SeedCatalogWorldAsync("QuoteNotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = await client.CreateQuoteForConversionAsync(contact);

        using var response = await client.PostAsJsonAsync($"{Quotes}/{quote.Id()}/delivery-note", new { carrier_name = "DHL", transport_by = "carrier", show_prices = true, lines = new[] { 1m } });
        var note = (await response.ReadJsonAsync()).GetProperty("data");
        using var quoteAfter = await client.GetAtAsync($"{Quotes}/{quote.Id()}");
        using var show = await client.GetAtAsync($"{DeliveryNotesTestSupport.Root}/{note.Id()}");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.EndsWith("-0001", note.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("issued", "dispatched", "DHL", "carrier"), (note.GetProperty("status").GetString(), note.GetProperty("shipping_status").GetString(), note.GetProperty("carrier_name").GetString(), note.GetProperty("transport_by").GetString()));
        Assert.Equal(JsonValueKind.Null, note.GetProperty("sales_order_id").ValueKind);
        Assert.False(note.TryGetProperty("contact", out _));
        var lines = note.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(["Widget", "Gadget"], lines.Select(l => l.GetProperty("description").GetString()));
        Assert.Equal(["2.0000", "1.0000"], lines.Select(l => l.GetProperty("quantity").GetString()));
        Assert.Equal(["50.0000", "100.0000"], lines.Select(l => l.GetProperty("unit_price").GetString()));
        Assert.Equal(["22.00", "10.00"], lines.Select(l => l.GetProperty("tax_rate").GetString()));
        Assert.All(lines, l => Assert.Equal(JsonValueKind.Null, l.GetProperty("sales_order_item_id").ValueKind));
        Assert.Equal("accepted", (await quoteAfter.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
    }

    [Fact]
    public async Task Convert_WithoutABody_UsesTheDefaultsAndANewNumberEachTime()
    {
        var world = await factory.SeedCatalogWorldAsync("QuoteNotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = await client.CreateQuoteForConversionAsync(contact);

        using var first = await client.PostAsJsonAsync($"{Quotes}/{quote.Id()}/delivery-note", new { });
        using var second = await client.PostAsJsonAsync($"{Quotes}/{quote.Id()}/delivery-note", new { notes = "Again" });
        var firstNote = (await first.ReadJsonAsync()).GetProperty("data");
        var secondNote = (await second.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.False(firstNote.GetProperty("show_prices").GetBoolean());
        Assert.False(firstNote.GetProperty("items")[0].TryGetProperty("unit_price", out _));
        Assert.EndsWith("-0001", firstNote.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
        Assert.EndsWith("-0002", secondNote.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("Again", secondNote.GetProperty("notes").GetString());
    }

    [Fact]
    public async Task Convert_OfAnotherTenantsQuote_IsNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("QuoteNotesOwner");
        var other = await factory.SeedCatalogWorldAsync("QuoteNotesOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var quote = await owner.CreateQuoteForConversionAsync(contact);

        using var response = await intruder.PostAsJsonAsync($"{Quotes}/{quote.Id()}/delivery-note", new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
