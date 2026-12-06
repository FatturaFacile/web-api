// <copyright file="BillingPlansCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BillingPlansTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BillingPlansCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var responses = await SendEveryEndpointAsync(client, Guid.CreateVersion7());

        Assert.Equal(6, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("BpDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var responses = await SendEveryEndpointAsync(client, Guid.CreateVersion7());

        Assert.Equal(6, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("module_access_denied", (await response.ReadJsonAsync()).GetProperty("code").GetString());
            response.Dispose();
        }
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("BpReader");
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await owner.CreateOrderWithRatesAsync(contact);
        var plan = await owner.CreatePlanAsync(order.Id(), Percent("A", 50m, -1), Percent("B", 50m, 1));
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{plan.Id()}");
        using var store = await client.PostAsJsonAsync(Root, Body(order.Id(), Percent("C", 10m, 1)));
        using var run = await client.RunAsync(60);
        using var cancel = await client.CancelPlanAsync(plan.Id());
        using var invoice = await client.InvoiceItemAsync(plan.Id(), plan.ItemIds()[0]);
        var untouched = await owner.GetPlanAsync(plan.Id());

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        foreach (var response in new[] { store, run, cancel, invoice })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        Assert.Equal(("active", 0m), (untouched.GetProperty("status").GetString(), untouched.GetProperty("billed_amount").AsDecimal()));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var path = $"{Root}/{Guid.CreateVersion7()}";

        using var store = await client.PostAsJsonAsync(Root, new { });
        using var run = await client.PostAsJsonAsync($"{Root}/run", new { });
        using var cancel = await client.PostAsJsonAsync(path + "/cancel", new { });
        using var invoice = await client.PostAsJsonAsync($"{path}/items/{Guid.CreateVersion7()}/invoice", new { });

        foreach (var response in new[] { store, run, cancel, invoice })
        {
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("BpIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);
        var key = "bp-" + Guid.NewGuid().ToString("N");
        var body = Body(order.Id(), Percent("A", 50m, 1));

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var different = await client.PostIdempotentAsync(Root, Body(order.Id(), Percent("A", 40m, 1)), key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).Strings("id"));
    }

    [Fact]
    public async Task InvoiceItem_WithAnIdempotencyKey_InvoicesTheItemOnlyOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("BpIdemInvoice");
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);
        var plan = await client.CreatePlanAsync(order.Id(), Percent("A", 50m, -1), Percent("B", 50m, 1));
        var items = plan.ItemIds();
        var path = $"{Root}/{plan.Id()}/items/{items[0]}/invoice";
        var key = "bp-invoice-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(path, new { }, key);
        using var replay = await client.PostIdempotentAsync(path, new { }, key);
        using var different = await client.PostIdempotentAsync(path, new { notes = "Other" }, key);
        var afterReplay = await client.GetPlanAsync(plan.Id());

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Equal(100m, afterReplay.GetProperty("billed_amount").AsDecimal());
    }

    private static async Task<List<HttpResponseMessage>> SendEveryEndpointAsync(HttpClient client, Guid id)
    {
        var path = $"{Root}/{id}";
        return
        [
            await client.GetAtAsync(Root),
            await client.PostAsJsonAsync(Root, new { }),
            await client.PostAsJsonAsync($"{Root}/run", new { }),
            await client.GetAtAsync(path),
            await client.PostAsJsonAsync(path + "/cancel", new { }),
            await client.PostAsJsonAsync($"{path}/items/{Guid.CreateVersion7()}/invoice", new { }),
        ];
    }
}
