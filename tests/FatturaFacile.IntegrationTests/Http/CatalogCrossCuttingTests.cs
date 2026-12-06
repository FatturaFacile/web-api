// <copyright file="CatalogCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CatalogCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static int _sequence = 5000;

    public static TheoryData<string> Resources { get; } =
    [
        "brands",
        "categories",
        "units",
        "payment-terms",
        "price-lists",
        "customs-taric-codes",
        "free-trade-agreements",
    ];

    public static TheoryData<string> ModuleGuardedResources { get; } =
    [
        "brands",
        "categories",
        "units",
        "payment-terms",
        "price-lists",
    ];

    [Theory]
    [MemberData(nameof(Resources))]
    public async Task Index_RequiresAuthentication(string resource)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync($"{CatalogTestSupport.Root}/{resource}");
        using var show = await anonymous.GetAtAsync($"{CatalogTestSupport.Root}/{resource}/{Guid.CreateVersion7()}");
        using var store = await anonymous.PostAsJsonAsync($"{CatalogTestSupport.Root}/{resource}", new { });
        using var delete = await anonymous.DeleteAtAsync($"{CatalogTestSupport.Root}/{resource}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, show.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ModuleGuardedResources))]
    public async Task ModuleGuardedResources_DenyTheUserWithoutTheInvoicingModule(string resource)
    {
        var world = await factory.SeedCatalogWorldAsync("Cross");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var path = $"{CatalogTestSupport.Root}/{resource}";

        using var index = await denied.GetAtAsync(path);
        using var show = await denied.GetAtAsync($"{path}/{Guid.CreateVersion7()}");
        using var store = await denied.PostAsJsonAsync(path, ValidBody(resource));
        using var update = await denied.PatchAsJsonAsync($"{path}/{Guid.CreateVersion7()}", new { });
        using var delete = await denied.DeleteAtAsync($"{path}/{Guid.CreateVersion7()}");

        foreach (var response in new[] { index, show, store, update, delete })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("module_access_denied", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    [Theory]
    [MemberData(nameof(Resources))]
    public async Task ReadOnlyRole_CanReadButNotWrite(string resource)
    {
        var world = await factory.SeedCatalogWorldAsync("Cross");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var path = $"{CatalogTestSupport.Root}/{resource}";

        using var index = await reader.GetAtAsync(path);
        using var store = await reader.PostAsJsonAsync(path, ValidBody(resource));
        using var update = await reader.PutAsJsonAsync($"{path}/{Guid.CreateVersion7()}", new { });
        using var delete = await reader.DeleteAtAsync($"{path}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        foreach (var response in new[] { store, update, delete })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("read_only_access", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    [Theory]
    [MemberData(nameof(Resources))]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419(string resource)
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var path = $"{CatalogTestSupport.Root}/{resource}";

        using var withoutToken = await client.PostAsJsonAsync(path, ValidBody(resource));
        using var withoutTokenDelete = await client.DeleteAtAsync($"{path}/{Guid.CreateVersion7()}");
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(ValidBody(resource)) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(419, (int)withoutTokenDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Created, withToken.StatusCode);
    }

    [Theory]
    [MemberData(nameof(Resources))]
    public async Task Create_WithIdempotencyKey_ReplaysTheStoredResponse(string resource)
    {
        var world = await factory.SeedCatalogWorldAsync("Cross");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{CatalogTestSupport.Root}/{resource}";
        var key = "catalog-" + Guid.NewGuid().ToString("N");
        var body = ValidBody(resource);

        using var first = await client.PostIdempotentAsync(path, body, key);
        using var replay = await client.PostIdempotentAsync(path, body, key);
        using var reused = await client.PostIdempotentAsync(path, ValidBody(resource), key);
        var firstId = (await first.ReadJsonAsync()).GetProperty("data").Id();
        var replayBody = await replay.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.False(first.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(firstId, replayBody.GetProperty("data").Id());
        Assert.Equal(first.Headers.Location, replay.Headers.Location);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", (await reused.ReadJsonAsync()).GetProperty("code").GetString());
    }

    private static object ValidBody(string resource)
    {
        var n = Interlocked.Increment(ref _sequence).ToString(CultureInfo.InvariantCulture);
        return resource switch
        {
            "brands" => new { name = $"Brand {n}" },
            "categories" => new { name = $"Category {n}" },
            "units" => new { code = $"U{n}", name = $"Unit {n}" },
            "payment-terms" => new { code = $"PT{n}", name = $"Term {n}" },
            "price-lists" => new { name = $"List {n}", currency = "CHF" },
            "customs-taric-codes" => new { code = "86" + n, description = new { en = $"Code {n}" } },
            "free-trade-agreements" => new
            {
                code = $"FTA-{n}",
                name = new { en = "Agreement" },
                partner_countries = new[] { "CH", "IT" },
                proof_types = new[] { "EUR.1" },
                declaration_templates = new { en = "x" },
                declaration_templates_no_auth = new { en = "y" },
            },
            _ => throw new ArgumentOutOfRangeException(nameof(resource), resource, "Unknown catalog resource."),
        };
    }
}
