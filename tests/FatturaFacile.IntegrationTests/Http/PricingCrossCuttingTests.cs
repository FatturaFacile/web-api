// <copyright file="PricingCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Access control, CSRF and idempotency of the advanced pricing endpoints.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class PricingCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Pricing = "/api/v1/pricing";

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        foreach (var path in ReadPaths())
        {
            using var response = await client.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        using var store = await client.PostAsJsonAsync(SpecialPrices(), new { });
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
    }

    [Fact]
    public async Task UserWithoutThePricingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("PricingDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        foreach (var path in ReadPaths())
        {
            using var response = await client.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        using var store = await client.PostAsJsonAsync(MarginPolicies(), new { scope = "GLOBAL", min_margin_percent = 1 });
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("PricingReader");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await PricingItemsTests.CreateListAsync(owner);
        var item = (await owner.CreateAsync(PricingItemsTests.Root(list), new { product_id = Guid.CreateVersion7(), price = 1 })).Id();
        var special = (await owner.CreateAsync(SpecialPrices(), SpecialPricesTests.Valid(customer))).Id();
        var policy = (await owner.CreateAsync(MarginPolicies(), new { scope = "GLOBAL", min_margin_percent = 1 })).Id();
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { PricingItemsTests.Root(list), $"{Pricing}/price-history", SpecialPrices(), $"{SpecialPrices()}/{special}", MarginPolicies(), $"{MarginPolicies()}/{policy}" })
        {
            using var response = await client.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        var writes = new List<HttpResponseMessage>
        {
            await client.PostAsJsonAsync(PricingItemsTests.Root(list), new { product_id = Guid.CreateVersion7(), price = 1 }),
            await client.PostAsJsonAsync($"{PricingItemsTests.Root(list)}/bulk", new { items = new[] { new { product_id = Guid.CreateVersion7(), price = 1 } } }),
            await client.PutAsJsonAsync($"{PricingItemsTests.Root(list)}/{item}", new { price = 2 }),
            await client.DeleteAtAsync($"{PricingItemsTests.Root(list)}/{item}"),
            await client.PostAsJsonAsync(SpecialPrices(), SpecialPricesTests.Valid(customer)),
            await client.PatchAsJsonAsync($"{SpecialPrices()}/{special}", new { fixed_price = 2 }),
            await client.DeleteAtAsync($"{SpecialPrices()}/{special}"),
            await client.PostAsJsonAsync(MarginPolicies(), new { scope = "GLOBAL", min_margin_percent = 1 }),
            await client.PutAsJsonAsync($"{MarginPolicies()}/{policy}", new { scope = "GLOBAL", min_margin_percent = 2 }),
            await client.DeleteAtAsync($"{MarginPolicies()}/{policy}"),
        };
        foreach (var response in writes)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task Accountant_CanWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("PricingAccountant");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(await factory.AddAccountantAsync(world.Tenant, "PricingAccountant"));

        using var store = await client.PostAsJsonAsync(SpecialPrices(), SpecialPricesTests.Valid(customer));
        using var policy = await client.PostAsJsonAsync(MarginPolicies(), new { scope = "GLOBAL", min_margin_percent = 1 });

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.Equal(HttpStatusCode.Created, policy.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var list = Guid.CreateVersion7();

        using var item = await client.PostAsJsonAsync(PricingItemsTests.Root(list.ToString()), new { });
        using var bulk = await client.PostAsJsonAsync($"{PricingItemsTests.Root(list.ToString())}/bulk", new { });
        using var special = await client.PostAsJsonAsync(SpecialPrices(), new { });
        using var policy = await client.PatchAsJsonAsync($"{MarginPolicies()}/{Guid.CreateVersion7()}", new { });
        using var delete = await client.DeleteAtAsync($"{SpecialPrices()}/{Guid.CreateVersion7()}");

        foreach (var response in new[] { item, bulk, special, policy, delete })
        {
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("PricingIdem");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "special-" + Guid.NewGuid().ToString("N");
        var body = SpecialPricesTests.Valid(customer);

        using var first = await client.PostIdempotentAsync(SpecialPrices(), body, key);
        using var replay = await client.PostIdempotentAsync(SpecialPrices(), body, key);
        using var different = await client.PostIdempotentAsync(SpecialPrices(), SpecialPricesTests.Valid(customer), key);
        using var list = await client.GetAtAsync(SpecialPrices());

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).Strings("customer_id"));
    }

    private static string SpecialPrices() => Pricing + "/special-prices";

    private static string MarginPolicies() => Pricing + "/margin-policies";

    private static string[] ReadPaths() =>
    [
        PricingItemsTests.Root(Guid.CreateVersion7().ToString()),
        Pricing + "/price-history",
        SpecialPrices(),
        $"{SpecialPrices()}/{Guid.CreateVersion7()}",
        MarginPolicies(),
        $"{MarginPolicies()}/{Guid.CreateVersion7()}",
    ];
}
