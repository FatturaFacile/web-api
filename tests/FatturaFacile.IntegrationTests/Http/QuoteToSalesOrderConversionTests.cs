// <copyright file="QuoteToSalesOrderConversionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class QuoteToSalesOrderConversionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string QuotesRoot = "/api/v1/sales/quotes";

    [Fact]
    public async Task ConvertToOrder_CreatesAConfirmedOrderAndAcceptsTheQuote()
    {
        var world = await factory.SeedCatalogWorldAsync("QuoteToOrder");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quoteId = (await client.CreateQuoteForConversionAsync(contact)).Id();

        using var response = await client.PostAsJsonAsync($"{QuotesRoot}/{quoteId}/convert-to-order", new { });
        var order = (await response.ReadJsonAsync()).GetProperty("data");
        using var quote = await client.GetAtAsync($"{QuotesRoot}/{quoteId}");
        var quoteBody = (await quote.ReadJsonAsync()).GetProperty("data");
        using var show = await client.GetAtAsync($"{SalesOrdersTestSupport.Root}/{order.Id()}");
        using var list = await client.GetAtAsync(SalesOrdersTestSupport.Root);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Matches(@"^SO-\d{4}-0001$", order.GetProperty("order_number").GetString());
        Assert.Equal("confirmed", order.GetProperty("status").GetString());
        Assert.Equal(quoteId, order.GetProperty("quote_id").GetString());
        Assert.Equal(contact.ToString(), order.GetProperty("contact_id").GetString());
        Assert.StartsWith("Converted from Quote QT-2026-0001", order.GetProperty("notes").GetString(), StringComparison.Ordinal);
        Assert.Equal((200m, 32m, 232m), (order.GetProperty("total_net").AsDecimal(), order.GetProperty("total_tax").AsDecimal(), order.GetProperty("total_gross").AsDecimal()));
        Assert.Equal(["Widget", "Gadget"], order.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("description").GetString()));
        Assert.Equal("30.0000", order.GetProperty("items")[0].GetProperty("cost_price").GetString());
        Assert.Equal(JsonValueKind.Array, order.GetProperty("holds").ValueKind);
        Assert.Equal("accepted", quoteBody.GetProperty("status").GetString());
        Assert.Equal(order.Id(), quoteBody.GetProperty("converted_to_order_id").GetString());
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task ConvertToOrder_OfAConvertedQuoteIsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("QuoteToOrder");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quoteId = (await client.CreateQuoteForConversionAsync(contact)).Id();
        using var first = await client.PostAsJsonAsync($"{QuotesRoot}/{quoteId}/convert-to-order", new { });

        using var second = await client.PostAsJsonAsync($"{QuotesRoot}/{quoteId}/convert-to-order", new { });
        using var list = await client.GetAtAsync(SalesOrdersTestSupport.Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.True((await second.ReadJsonAsync()).HasError("quote"));
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task ConvertToOrder_ValidatesTheQuoteFirst()
    {
        var world = await factory.SeedCatalogWorldAsync("QuoteToOrder");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rejected = (await client.CreateQuoteForConversionAsync(contact)).Id();
        _ = await client.PatchAsJsonAsync($"{QuotesRoot}/{rejected}", new { status = "sent" });
        _ = await client.PatchAsJsonAsync($"{QuotesRoot}/{rejected}", new { status = "rejected" });
        var overdue = (await client.CreateQuoteForConversionAsync(contact, "2026-01-01", "2026-01-02")).Id();

        using var notConvertible = await client.PostAsJsonAsync($"{QuotesRoot}/{rejected}/convert-to-order", new { });
        using var expired = await client.PostAsJsonAsync($"{QuotesRoot}/{overdue}/convert-to-order", new { });
        using var unknown = await client.PostAsJsonAsync($"{QuotesRoot}/{Guid.CreateVersion7()}/convert-to-order", new { });
        using var list = await client.GetAtAsync(SalesOrdersTestSupport.Root);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notConvertible.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, expired.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task ConvertToOrder_AnAcceptedQuoteStaysConvertible()
    {
        var world = await factory.SeedCatalogWorldAsync("QuoteToOrder");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quoteId = (await client.CreateQuoteForConversionAsync(contact, "2026-01-01", "2026-01-02")).Id();
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var quote = await ctx.Quotes.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(q => q.Id == Guid.Parse(quoteId));
            quote.ChangeStatus("accepted");
            return await ctx.SaveChangesAsync();
        });

        using var response = await client.PostAsJsonAsync($"{QuotesRoot}/{quoteId}/convert-to-order", new { });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task ConvertToOrder_IsolatesTenantsAndNeedsWriteAccess()
    {
        var world = await factory.SeedCatalogWorldAsync("QuoteToOrderOwner");
        var other = await factory.SeedCatalogWorldAsync("QuoteToOrderOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var quoteId = (await owner.CreateQuoteForConversionAsync(contact)).Id();

        using var foreign = await intruder.PostAsJsonAsync($"{QuotesRoot}/{quoteId}/convert-to-order", new { });
        using var readOnly = await reader.PostAsJsonAsync($"{QuotesRoot}/{quoteId}/convert-to-order", new { });

        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    [Fact]
    public async Task ConvertToOrder_WithAnIdempotencyKey_CreatesOneOrder()
    {
        var world = await factory.SeedCatalogWorldAsync("QuoteToOrderIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quoteId = (await client.CreateQuoteForConversionAsync(contact)).Id();
        var key = "convert-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync($"{QuotesRoot}/{quoteId}/convert-to-order", new { }, key);
        using var replay = await client.PostIdempotentAsync($"{QuotesRoot}/{quoteId}/convert-to-order", new { }, key);
        using var list = await client.GetAtAsync(SalesOrdersTestSupport.Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }
}
