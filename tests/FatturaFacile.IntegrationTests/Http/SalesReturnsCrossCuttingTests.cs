// <copyright file="SalesReturnsCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesReturnsCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SalesReturnsTestSupport.Root;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{id}");
        using var store = await client.PostAsJsonAsync(Root, new { });
        using var approve = await client.PostAtAsync($"{Root}/{id}/approve");

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, show.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, approve.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsDenied");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await owner.RequestFromInvoiceAsync(contact);
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{created.Id()}");
        using var store = await client.PostAsJsonAsync(Root, new { });

        Assert.Equal(HttpStatusCode.Forbidden, index.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        foreach (var action in new[] { "approve", "cancel", "receive", "credit-note" })
        {
            using var response = await client.PostAtAsync($"{Root}/{created.Id()}/{action}");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        using var reject = await client.PostAtAsync($"{Root}/{created.Id()}/reject", new { reason = "x" });
        Assert.Equal(HttpStatusCode.Forbidden, reject.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsReader");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await owner.RequestFromInvoiceAsync(contact);
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{created.Id()}");
        using var store = await client.PostAsJsonAsync(Root, new { });
        using var approve = await client.PostAtAsync($"{Root}/{created.Id()}/approve");
        using var reject = await client.PostAtAsync($"{Root}/{created.Id()}/reject", new { reason = "x" });
        using var cancel = await client.PostAtAsync($"{Root}/{created.Id()}/cancel");
        using var receive = await client.PostAtAsync($"{Root}/{created.Id()}/receive");
        using var credit = await client.PostAtAsync($"{Root}/{created.Id()}/credit-note");

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        foreach (var response in new[] { store, approve, reject, cancel, receive, credit })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    [Fact]
    public async Task NonManager_MayRequestButNotApproveOrReject()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsNonManager");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await owner.CreateInvoiceAsync(contact);
        using var client = await factory.CreateBearerClientAsync(await factory.AddAccountantAsync(world.Tenant, "ReturnsNonManager"));
        var created = await client.CreateReturnAsync(SalesReturnsTestSupport.InvoiceBody(invoice.Id(), invoice.GetProperty("items")[0].Id()));

        using var approve = await client.PostAtAsync($"{Root}/{created.Id()}/approve");
        using var reject = await client.PostAtAsync($"{Root}/{created.Id()}/reject", new { reason = "x" });
        using var unknownApprove = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/approve");
        using var show = await client.GetAtAsync($"{Root}/{created.Id()}");
        var cancelled = await client.ActAsync(created.Id(), "cancel");

        Assert.Equal(HttpStatusCode.Forbidden, approve.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, reject.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownApprove.StatusCode);
        Assert.Equal("requested", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
    }

    [Fact]
    public async Task ReturnsOfAnotherTenant_AreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsTenant");
        var other = await factory.SeedCatalogWorldAsync("ReturnsTenantOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (invoice, created) = await owner.RequestFromInvoiceWithInvoiceAsync(contact);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var show = await intruder.GetAtAsync($"{Root}/{created.Id()}");
        using var list = await intruder.GetAtAsync(Root);
        using var store = await intruder.PostAsJsonAsync(Root, SalesReturnsTestSupport.InvoiceBody(invoice.Id(), invoice.GetProperty("items")[0].Id()));
        using var approve = await intruder.PostAtAsync($"{Root}/{created.Id()}/approve");
        using var reject = await intruder.PostAtAsync($"{Root}/{created.Id()}/reject", new { reason = "x" });
        using var cancel = await intruder.PostAtAsync($"{Root}/{created.Id()}/cancel");
        using var receive = await intruder.PostAtAsync($"{Root}/{created.Id()}/receive");
        using var credit = await intruder.PostAtAsync($"{Root}/{created.Id()}/credit-note");

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, store.StatusCode);
        foreach (var response in new[] { approve, reject, cancel, receive, credit })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var store = await client.PostAsJsonAsync(Root, new { });
        using var approve = await client.PostAtAsync($"{Root}/{id}/approve");
        using var reject = await client.PostAtAsync($"{Root}/{id}/reject", new { });
        using var cancel = await client.PostAtAsync($"{Root}/{id}/cancel");
        using var receive = await client.PostAtAsync($"{Root}/{id}/receive");
        using var credit = await client.PostAtAsync($"{Root}/{id}/credit-note");
        using var request = new HttpRequestMessage(HttpMethod.Post, Root) { Content = JsonContent.Create(new { }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        foreach (var response in new[] { store, approve, reject, cancel, receive, credit })
        {
            Assert.Equal(419, (int)response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, withToken.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var line = invoice.GetProperty("items")[0].Id();
        var key = "return-" + Guid.NewGuid().ToString("N");
        var body = SalesReturnsTestSupport.InvoiceBody(invoice.Id(), line);

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var different = await client.PostIdempotentAsync(Root, SalesReturnsTestSupport.InvoiceBody(invoice.Id(), line, 2m), key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }
}
