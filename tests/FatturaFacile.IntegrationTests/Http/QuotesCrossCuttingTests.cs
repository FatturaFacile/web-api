// <copyright file="QuotesCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class QuotesCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = QuotesTestSupport.Root;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        using var index = await anonymous.GetAtAsync(Root);
        using var show = await anonymous.GetAtAsync($"{Root}/{id}");
        using var store = await anonymous.PostAsJsonAsync(Root, new { });
        using var delete = await anonymous.DeleteAtAsync($"{Root}/{id}");
        using var expire = await anonymous.PostAsJsonAsync(Root + "/expire", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, show.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, expire.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("QuotesGuard");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var id = Guid.CreateVersion7();

        using var index = await denied.GetAtAsync(Root);
        using var show = await denied.GetAtAsync($"{Root}/{id}");
        using var store = await denied.PostAsJsonAsync(Root, new { });

        Assert.Equal(HttpStatusCode.Forbidden, index.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyRole_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("QuotesGuard");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await owner.CreateQuoteAsync(contact)).Id();

        using var index = await reader.GetAtAsync(Root);
        using var store = await reader.PostAsJsonAsync(Root, QuotesTestSupport.Body(contact));
        using var patch = await reader.PatchAsJsonAsync($"{Root}/{id}", new { notes = "x" });
        using var delete = await reader.DeleteAtAsync($"{Root}/{id}");
        using var expire = await reader.PostAsJsonAsync(Root + "/expire", new { });
        using var revise = await reader.PostAsJsonAsync($"{Root}/{id}/revise", new { });
        using var sign = await reader.PostAsJsonAsync($"{Root}/{id}/signature", new { });

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, patch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, expire.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, revise.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, sign.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var withoutToken = await client.PostAsJsonAsync(Root, new { });
        using var withoutTokenDelete = await client.DeleteAtAsync($"{Root}/{Guid.CreateVersion7()}");
        using var request = new HttpRequestMessage(HttpMethod.Post, Root) { Content = JsonContent.Create(new { }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(419, (int)withoutTokenDelete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withToken.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("QuotesIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "quote-" + Guid.NewGuid().ToString("N");
        var body = QuotesTestSupport.Body(contact);

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var reused = await client.PostIdempotentAsync(Root, QuotesTestSupport.Body(contact, description: "Other"), key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").Id(),
            (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Revise_WithAnIdempotencyKey_CreatesOneRevision()
    {
        var world = await factory.SeedCatalogWorldAsync("QuotesIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();
        var key = "revise-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync($"{Root}/{id}/revise", new { }, key);
        using var replay = await client.PostIdempotentAsync($"{Root}/{id}/revise", new { }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").Id(),
            (await replay.ReadJsonAsync()).GetProperty("data").Id());
    }

    [Fact]
    public async Task OtherTenants_CannotSeeOrChangeTheQuote()
    {
        var world = await factory.SeedCatalogWorldAsync("QuotesOwner");
        var other = await factory.SeedCatalogWorldAsync("QuotesOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = (await owner.CreateQuoteAsync(contact)).Id();

        using var show = await intruder.GetAtAsync($"{Root}/{id}");
        using var patch = await intruder.PatchAsJsonAsync($"{Root}/{id}", new { notes = "x" });
        using var delete = await intruder.DeleteAtAsync($"{Root}/{id}");
        using var list = await intruder.GetAtAsync(Root);
        using var foreignContactStore = await owner.PostAsJsonAsync(Root, QuotesTestSupport.Body(foreignContact));

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, patch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignContactStore.StatusCode);
    }

    [Fact]
    public async Task Numbering_IsIndependentPerTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("QuotesNumbering");
        var other = await factory.SeedCatalogWorldAsync("QuotesNumbering");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var otherContact = await factory.AddContactAsync(other.Tenant, "Beta");
        using var one = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var two = await factory.CreateBearerClientAsync(other.OwnerEmail);

        var a1 = await one.CreateQuoteAsync(contact);
        var b1 = await two.CreateQuoteAsync(otherContact);
        var a2 = await one.CreateQuoteAsync(contact);
        var a3 = await one.CreateQuoteAsync(contact, "2027-01-05");

        Assert.Equal("QT-2026-0001", a1.GetProperty("quote_number").GetString());
        Assert.Equal("QT-2026-0001", b1.GetProperty("quote_number").GetString());
        Assert.Equal("QT-2026-0002", a2.GetProperty("quote_number").GetString());
        Assert.Equal("QT-2027-0001", a3.GetProperty("quote_number").GetString());
    }

    [Fact]
    public async Task Conversions_ToInvoice_CreatesAnIssuedInvoice()
    {
        var world = await factory.SeedCatalogWorldAsync("QuotesConvert");
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();

        using var invoice = await client.PostAsJsonAsync($"{Root}/{id}/invoice", new { });
        var body = (await invoice.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, invoice.StatusCode);
        Assert.StartsWith("INV-", body.GetProperty("invoice_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("posted", id), (body.GetProperty("status").GetString(), body.GetProperty("quote_id").GetString()));
    }

    [Fact]
    public async Task Conversions_ValidateTheQuoteBeforeCallingTheGateway()
    {
        var world = await factory.SeedCatalogWorldAsync("QuotesConvert");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rejected = (await client.CreateQuoteAsync(contact)).Id();
        _ = await client.PatchQuoteAsync(rejected, new { status = "sent" });
        _ = await client.PatchQuoteAsync(rejected, new { status = "rejected" });
        var overdue = (await client.CreateQuoteAsync(contact, "2026-01-01", "2026-01-02")).Id();

        using var notConvertible = await client.PostAsJsonAsync($"{Root}/{rejected}/convert-to-order", new { });
        using var expired = await client.PostAsJsonAsync($"{Root}/{overdue}/invoice", new { });
        using var invalidTransport = await client.PostAsJsonAsync($"{Root}/{overdue}/delivery-note", new { transport_by = "drone", packages_count = 0 });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/delivery-note", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notConvertible.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, expired.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidTransport.StatusCode);
        Assert.True((await invalidTransport.ReadJsonAsync()).HasError("transport_by"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
