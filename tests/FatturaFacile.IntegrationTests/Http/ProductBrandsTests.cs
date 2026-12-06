// <copyright file="ProductBrandsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProductBrandsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CatalogTestSupport.Root + "/brands";

    [Fact]
    public async Task Crud_FollowsTheLaravelContract()
    {
        var world = await factory.SeedCatalogWorldAsync("Brands");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Path, new { name = "  Acme  " });
        var createdBody = await created.ReadJsonAsync();
        var data = createdBody.GetProperty("data");
        var id = data.Id();
        using var fetched = await client.GetAtAsync($"{Path}/{id}");
        using var patched = await client.PatchAsJsonAsync($"{Path}/{id}", new { name = "Acme Renamed" });
        using var put = await client.PutAsJsonAsync($"{Path}/{id}", new { });
        using var deleted = await client.DeleteAtAsync($"{Path}/{id}");
        var deletedBody = await deleted.ReadJsonAsync();
        using var gone = await client.GetAtAsync($"{Path}/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Path}/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.True(createdBody.GetProperty("success").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(createdBody.GetProperty("message").GetString()));
        Assert.Equal("Acme", data.GetProperty("name").GetString());
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal(world.Owner.ToString(), data.GetProperty("created_by").GetString());
        Assert.False(data.TryGetProperty("deleted_at", out _));
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        Assert.Equal("Acme", (await fetched.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.OK, patched.StatusCode);
        Assert.Equal("Acme Renamed", (await patched.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal("Acme Renamed", (await put.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, deletedBody.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Index_ListsTheBrandsOrderedByName()
    {
        var world = await factory.SeedCatalogWorldAsync("Brands");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        foreach (var name in new[] { "Charlie", "Alpha", "Bravo" })
        {
            _ = await client.CreateAsync(Path, new { name });
        }

        using var list = await client.GetAtAsync(Path);
        var body = await list.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.Equal(["Alpha", "Bravo", "Charlie"], body.Strings("name"));
    }

    [Fact]
    public async Task Names_AreUniquePerTenantAndReusableAfterADelete()
    {
        var world = await factory.SeedCatalogWorldAsync("Brands");
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var other = new ProductBrand("Shared name");
            other.AssignTenant(world.Foreign);
            ctx.ProductBrands.Add(other);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await client.CreateAsync(Path, new { name = "Shared name" });
        using var duplicate = await client.PostAsJsonAsync(Path, new { name = "Shared name" });
        using var sameNameOnSelf = await client.PatchAsJsonAsync($"{Path}/{first.Id()}", new { name = "Shared name" });
        using var deleted = await client.DeleteAtAsync($"{Path}/{first.Id()}");
        using var recreated = await client.PostAsJsonAsync(Path, new { name = "Shared name" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("name"));
        Assert.Equal(HttpStatusCode.OK, sameNameOnSelf.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recreated.StatusCode);
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems()
    {
        var world = await factory.SeedCatalogWorldAsync("Brands");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var existing = await client.CreateAsync(Path, new { name = "Existing" });

        using var missing = await client.PostAsJsonAsync(Path, new { });
        using var blank = await client.PostAsJsonAsync(Path, new { name = "   " });
        using var tooLong = await client.PostAsJsonAsync(Path, new { name = new string('n', ProductBrand.NameMaxLength + 1) });
        using var wrongType = await client.PostAsJsonAsync(Path, new { name = 5 });
        using var notAnObject = await client.PostAsync(new Uri(Path, UriKind.Relative), new StringContent("[1]", Encoding.UTF8, "application/json"));
        using var malformed = await client.PostAsync(new Uri(Path, UriKind.Relative), new StringContent("{ nope", Encoding.UTF8, "application/json"));
        using var nullName = await client.PatchAsJsonAsync($"{Path}/{existing.Id()}", new { name = (string?)null });

        foreach (var response in new[] { missing, blank, tooLong, wrongType, notAnObject, nullName })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("name"));
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
    }

    [Fact]
    public async Task UnknownBrands_AreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("Brands");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var missing = $"{Path}/{Guid.CreateVersion7()}";

        using var show = await client.GetAtAsync(missing);
        using var update = await client.PatchAsJsonAsync(missing, new { name = "x" });
        using var delete = await client.DeleteAtAsync(missing);
        using var notAGuid = await client.GetAtAsync($"{Path}/not-a-guid");

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, notAGuid.StatusCode);
    }

    [Fact]
    public async Task OtherTenantsBrands_AreInvisible()
    {
        var world = await factory.SeedCatalogWorldAsync("Brands");
        var foreignId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var brand = new ProductBrand("Foreign secret");
            brand.AssignTenant(world.Foreign);
            ctx.ProductBrands.Add(brand);
            await ctx.SaveChangesAsync();
            return brand.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var list = await client.GetAtAsync(Path);
        using var show = await client.GetAtAsync($"{Path}/{foreignId}");
        using var update = await client.PatchAsJsonAsync($"{Path}/{foreignId}", new { name = "Hijacked" });
        using var delete = await client.DeleteAtAsync($"{Path}/{foreignId}");

        Assert.Empty((await list.ReadJsonAsync()).Strings("name"));
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task Authorization_RequiresAuthenticationAndTheInvoicingModule()
    {
        var world = await factory.SeedCatalogWorldAsync("Brands");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Path);
        using var deniedRead = await denied.GetAtAsync(Path);
        using var deniedWrite = await denied.PostAsJsonAsync(Path, new { name = "Nope" });
        using var readerRead = await reader.GetAtAsync(Path);
        using var readerWrite = await reader.PostAsJsonAsync(Path, new { name = "Nope" });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal("module_access_denied", (await deniedRead.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var name = "Cookie " + Guid.NewGuid().ToString("N")[..8];

        using var withoutToken = await client.PostAsJsonAsync(Path, new { name });
        using var request = new HttpRequestMessage(HttpMethod.Post, Path) { Content = JsonContent.Create(new { name }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.Created, withToken.StatusCode);
    }

    [Fact]
    public async Task Create_WithIdempotencyKey_Replays()
    {
        var world = await factory.SeedCatalogWorldAsync("Brands");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { name = "Idempotent brand" };

        using var first = await client.PostIdempotentAsync(Path, body, "brand-key-1");
        using var replay = await client.PostIdempotentAsync(Path, body, "brand-key-1");
        using var list = await client.GetAtAsync(Path);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Single((await list.ReadJsonAsync()).Strings("name"));
    }
}
