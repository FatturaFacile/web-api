// <copyright file="UnitsOfMeasureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class UnitsOfMeasureTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CatalogTestSupport.Root + "/units";

    [Fact]
    public async Task Crud_FollowsTheLaravelContract()
    {
        var world = await factory.SeedCatalogWorldAsync("Units");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Path, new { code = " BOX ", name = " Box of twelve " });
        var createdBody = await created.ReadJsonAsync();
        var data = createdBody.GetProperty("data");
        var id = data.Id();
        using var fetched = await client.GetAtAsync($"{Path}/{id}");
        using var patched = await client.PatchAsJsonAsync($"{Path}/{id}", new { name = "Box" });
        using var put = await client.PutAsJsonAsync($"{Path}/{id}", new { code = "BX" });
        using var deleted = await client.DeleteAtAsync($"{Path}/{id}");
        using var gone = await client.GetAtAsync($"{Path}/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Path}/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.Equal("BOX", data.GetProperty("code").GetString());
        Assert.Equal("Box of twelve", data.GetProperty("name").GetString());
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        var patchedData = (await patched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Box", patchedData.GetProperty("name").GetString());
        Assert.Equal("BOX", patchedData.GetProperty("code").GetString());
        var putData = (await put.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("BX", putData.GetProperty("code").GetString());
        Assert.Equal("Box", putData.GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Index_ListsSharedAndTenantUnitsOrderedByCode()
    {
        var world = await factory.SeedCatalogWorldAsync("Units");
        var prefix = "Z" + Guid.NewGuid().ToString("N")[..4].ToUpperInvariant();
        var codes = new[] { prefix + "C", prefix + "A", prefix + "B", prefix + "F" };
        await factory.InGlobalScopeAsync(async ctx =>
        {
            ctx.UnitsOfMeasure.Add(new UnitOfMeasure(codes[0], "Shared C"));
            var own = new UnitOfMeasure(codes[1], "Own A");
            own.AssignTenant(world.Tenant);
            var foreign = new UnitOfMeasure(codes[3], "Foreign F");
            foreign.AssignTenant(world.Foreign);
            ctx.UnitsOfMeasure.AddRange(own, foreign);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(Path, new { code = codes[2], name = "Created B" });

        using var list = await client.GetAtAsync(Path);
        var visible = (await list.ReadJsonAsync()).Strings("code").Where(c => c.StartsWith(prefix, StringComparison.Ordinal)).ToArray();

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal([codes[1], codes[2], codes[0]], visible);
    }

    [Fact]
    public async Task SharedUnits_AreReadableButReadOnlyForTenantUsers()
    {
        var world = await factory.SeedCatalogWorldAsync("Units");
        var code = "S" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var sharedId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var shared = new UnitOfMeasure(code, "Shared unit");
            ctx.UnitsOfMeasure.Add(shared);
            await ctx.SaveChangesAsync();
            return shared.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await client.GetAtAsync($"{Path}/{sharedId}");
        using var update = await client.PatchAsJsonAsync($"{Path}/{sharedId}", new { name = "Changed" });
        using var delete = await client.DeleteAtAsync($"{Path}/{sharedId}");
        using var stillThere = await client.GetAtAsync($"{Path}/{sharedId}");
        var shown = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(JsonValueKind.Null, shown.GetProperty("tenant_id").ValueKind);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal("global_record_read_only", (await update.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, stillThere.StatusCode);
        Assert.Equal("Shared unit", (await stillThere.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems_AndCodesAreUniquePerTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("Units");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var existing = await client.CreateAsync(Path, new { code = "KG", name = "Kilogram" });

        using var missing = await client.PostAsJsonAsync(Path, new { });
        using var codeTooLong = await client.PostAsJsonAsync(Path, new { code = new string('c', UnitOfMeasure.CodeMaxLength + 1), name = "x" });
        using var nameTooLong = await client.PostAsJsonAsync(Path, new { code = "NL", name = new string('n', UnitOfMeasure.NameMaxLength + 1) });
        using var wrongTypes = await client.PostAsJsonAsync(Path, new { code = 5, name = true });
        using var duplicate = await client.PostAsJsonAsync(Path, new { code = "KG", name = "Again" });
        using var sameOnSelf = await client.PatchAsJsonAsync($"{Path}/{existing.Id()}", new { code = "KG" });
        using var nullName = await client.PatchAsJsonAsync($"{Path}/{existing.Id()}", new { name = (string?)null });

        var missingBody = await missing.ReadJsonAsync();
        var typeBody = await wrongTypes.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True(missingBody.HasError("code"));
        Assert.True(missingBody.HasError("name"));
        Assert.True((await codeTooLong.ReadJsonAsync()).HasError("code"));
        Assert.True((await nameTooLong.ReadJsonAsync()).HasError("name"));
        Assert.True(typeBody.HasError("code"));
        Assert.True(typeBody.HasError("name"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.OK, sameOnSelf.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullName.StatusCode);
        Assert.True((await nullName.ReadJsonAsync()).HasError("name"));
    }

    [Fact]
    public async Task OtherTenantsUnits_AreInvisible()
    {
        var world = await factory.SeedCatalogWorldAsync("Units");
        var foreignId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var unit = new UnitOfMeasure("FRN" + Guid.NewGuid().ToString("N")[..5], "Foreign unit");
            unit.AssignTenant(world.Foreign);
            ctx.UnitsOfMeasure.Add(unit);
            await ctx.SaveChangesAsync();
            return unit.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.GetAtAsync($"{Path}/{Guid.CreateVersion7()}");
        using var show = await client.GetAtAsync($"{Path}/{foreignId}");
        using var update = await client.PatchAsJsonAsync($"{Path}/{foreignId}", new { name = "Hijacked" });
        using var delete = await client.DeleteAtAsync($"{Path}/{foreignId}");

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
