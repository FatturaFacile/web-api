// <copyright file="ProductCategoriesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProductCategoriesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CatalogTestSupport.Root + "/categories";

    [Fact]
    public async Task Crud_FollowsTheLaravelContract()
    {
        var world = await factory.SeedCatalogWorldAsync("Categories");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var parent = await client.CreateAsync(Path, new { name = "Parent" });

        using var created = await client.PostAsJsonAsync(Path, new { name = " Child ", parent_id = parent.Id() });
        var createdBody = await created.ReadJsonAsync();
        var data = createdBody.GetProperty("data");
        var id = data.Id();
        using var fetched = await client.GetAtAsync($"{Path}/{id}");
        using var detached = await client.PatchAsJsonAsync($"{Path}/{id}", new { parent_id = (string?)null });
        using var reattached = await client.PutAsJsonAsync($"{Path}/{id}", new { name = "Renamed", parent_id = parent.Id() });
        using var deleted = await client.DeleteAtAsync($"{Path}/{id}");
        using var gone = await client.GetAtAsync($"{Path}/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Path}/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.Equal("Child", data.GetProperty("name").GetString());
        Assert.Equal(parent.Id(), data.GetProperty("parent_id").GetString());
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        Assert.Equal(parent.Id(), (await fetched.ReadJsonAsync()).GetProperty("data").GetProperty("parent_id").GetString());
        var detachedData = (await detached.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, detached.StatusCode);
        Assert.Equal(JsonValueKind.Null, detachedData.GetProperty("parent_id").ValueKind);
        Assert.Equal("Child", detachedData.GetProperty("name").GetString());
        var reattachedData = (await reattached.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Renamed", reattachedData.GetProperty("name").GetString());
        Assert.Equal(parent.Id(), reattachedData.GetProperty("parent_id").GetString());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Index_ListsTheCategoriesOrderedByName()
    {
        var world = await factory.SeedCatalogWorldAsync("Categories");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        foreach (var name in new[] { "Tools", "Accessories", "Machines" })
        {
            _ = await client.CreateAsync(Path, new { name });
        }

        using var list = await client.GetAtAsync(Path);

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(["Accessories", "Machines", "Tools"], (await list.ReadJsonAsync()).Strings("name"));
    }

    [Fact]
    public async Task Parents_MustBeAnotherCategoryOfTheTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("Categories");
        var foreignId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var category = new ProductCategory("Foreign parent");
            category.AssignTenant(world.Foreign);
            ctx.ProductCategories.Add(category);
            await ctx.SaveChangesAsync();
            return category.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var category = await client.CreateAsync(Path, new { name = "Root" });

        using var unknown = await client.PostAsJsonAsync(Path, new { name = "A", parent_id = Guid.CreateVersion7() });
        using var foreign = await client.PostAsJsonAsync(Path, new { name = "B", parent_id = foreignId });
        using var self = await client.PatchAsJsonAsync($"{Path}/{category.Id()}", new { parent_id = category.Id() });
        using var notAUuid = await client.PostAsJsonAsync(Path, new { name = "C", parent_id = "nope" });
        using var wrongType = await client.PostAsJsonAsync(Path, new { name = "D", parent_id = 5 });

        foreach (var response in new[] { unknown, foreign, self, notAUuid, wrongType })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("parent_id"));
        }
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems_AndNamesAreUniquePerTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("Categories");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var existing = await client.CreateAsync(Path, new { name = "Existing" });

        using var missing = await client.PostAsJsonAsync(Path, new { });
        using var tooLong = await client.PostAsJsonAsync(Path, new { name = new string('c', ProductCategory.NameMaxLength + 1) });
        using var wrongType = await client.PostAsJsonAsync(Path, new { name = new[] { "x" } });
        using var duplicate = await client.PostAsJsonAsync(Path, new { name = "Existing" });
        using var sameOnSelf = await client.PatchAsJsonAsync($"{Path}/{existing.Id()}", new { name = "Existing" });

        foreach (var response in new[] { missing, tooLong, wrongType, duplicate })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("name"));
        }

        Assert.Equal(HttpStatusCode.OK, sameOnSelf.StatusCode);
    }

    [Fact]
    public async Task UnknownAndForeignCategories_AreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("Categories");
        var foreignId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var category = new ProductCategory("Foreign secret");
            category.AssignTenant(world.Foreign);
            ctx.ProductCategories.Add(category);
            await ctx.SaveChangesAsync();
            return category.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var list = await client.GetAtAsync(Path);
        using var missing = await client.GetAtAsync($"{Path}/{Guid.CreateVersion7()}");
        using var show = await client.GetAtAsync($"{Path}/{foreignId}");
        using var update = await client.PatchAsJsonAsync($"{Path}/{foreignId}", new { name = "Hijacked" });
        using var delete = await client.DeleteAtAsync($"{Path}/{foreignId}");

        Assert.Empty((await list.ReadJsonAsync()).Strings("name"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
