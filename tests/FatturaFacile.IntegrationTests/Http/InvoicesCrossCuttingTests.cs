// <copyright file="InvoicesCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicesCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicesTestSupport.Root;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        using var index = await anonymous.GetAtAsync(Root);
        using var show = await anonymous.GetAtAsync($"{Root}/{id}");
        using var store = await anonymous.PostAsJsonAsync(Root, new { });
        using var delete = await anonymous.DeleteAtAsync($"{Root}/{id}");
        using var payments = await anonymous.GetAtAsync($"{Root}/{id}/payments");
        using var convert = await anonymous.PostAsJsonAsync($"{Root}/{id}/convert-proforma", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, show.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, payments.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, convert.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoicesGuard");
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
        var world = await factory.SeedCatalogWorldAsync("InvoicesGuard");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await owner.CreateInvoiceAsync(contact)).Id();

        using var index = await reader.GetAtAsync(Root);
        using var show = await reader.GetAtAsync($"{Root}/{id}");
        using var payments = await reader.GetAtAsync($"{Root}/{id}/payments");
        using var store = await reader.PostAsJsonAsync(Root, InvoicesTestSupport.Body(contact));
        using var patch = await reader.PatchAsJsonAsync($"{Root}/{id}", new { notes = "x" });
        using var delete = await reader.DeleteAtAsync($"{Root}/{id}");
        using var pay = await reader.PayAsync(id, 1m);
        using var convert = await reader.PostAsJsonAsync($"{Root}/{id}/convert-proforma", new { });

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.OK, payments.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, patch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, pay.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, convert.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var withoutToken = await client.PostAsJsonAsync(Root, new { });
        using var withoutTokenPay = await client.PayAsync(Guid.CreateVersion7().ToString(), 1m);
        using var request = new HttpRequestMessage(HttpMethod.Post, Root) { Content = JsonContent.Create(new { }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(419, (int)withoutTokenPay.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withToken.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoicesIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "invoice-" + Guid.NewGuid().ToString("N");
        var body = InvoicesTestSupport.Body(contact);

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var reused = await client.PostIdempotentAsync(Root, InvoicesTestSupport.Body(contact, description: "Other"), key);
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
    public async Task Payment_WithAnIdempotencyKey_IsRecordedOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoicesIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateInvoiceAsync(contact)).Id();
        var key = "pay-" + Guid.NewGuid().ToString("N");
        var body = new { amount = 10, paid_at = "2026-03-10" };

        using var first = await client.PostIdempotentAsync($"{Root}/{id}/payments", body, key);
        using var replay = await client.PostIdempotentAsync($"{Root}/{id}/payments", body, key);
        var current = await client.GetInvoiceAsync(id);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal("10.00", current.GetProperty("total_paid").GetString());
    }

    [Fact]
    public async Task OtherTenants_CannotSeeOrChangeTheInvoice()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoicesOwner");
        var other = await factory.SeedCatalogWorldAsync("InvoicesOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = (await owner.CreateInvoiceAsync(contact)).Id();

        using var show = await intruder.GetAtAsync($"{Root}/{id}");
        using var patch = await intruder.PatchAsJsonAsync($"{Root}/{id}", new { notes = "x" });
        using var delete = await intruder.DeleteAtAsync($"{Root}/{id}");
        using var pay = await intruder.PayAsync(id, 1m);
        using var payments = await intruder.GetAtAsync($"{Root}/{id}/payments");
        using var convert = await intruder.PostAsJsonAsync($"{Root}/{id}/convert-proforma", new { });
        using var list = await intruder.GetAtAsync(Root);
        using var foreignContactStore = await owner.PostAsJsonAsync(Root, InvoicesTestSupport.Body(foreignContact));

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, patch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, pay.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, payments.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, convert.StatusCode);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignContactStore.StatusCode);
    }

    [Fact]
    public async Task Numbering_IsIndependentPerTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoicesNumbering");
        var other = await factory.SeedCatalogWorldAsync("InvoicesNumbering");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var otherContact = await factory.AddContactAsync(other.Tenant, "Beta");
        using var one = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var two = await factory.CreateBearerClientAsync(other.OwnerEmail);

        var a1 = await one.CreateInvoiceAsync(contact);
        var b1 = await two.CreateInvoiceAsync(otherContact);
        var a2 = await one.CreateInvoiceAsync(contact);

        Assert.Equal("INV-2026-0001", a1.GetProperty("invoice_number").GetString());
        Assert.Equal("INV-2026-0001", b1.GetProperty("invoice_number").GetString());
        Assert.Equal("INV-2026-0002", a2.GetProperty("invoice_number").GetString());
    }
}
