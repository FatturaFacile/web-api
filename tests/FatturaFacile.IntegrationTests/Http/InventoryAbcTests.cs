// <copyright file="InventoryAbcTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryAbcTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root;

    [Fact]
    public async Task Classification_RanksTheItemsByConsumptionValue()
    {
        var world = await factory.SeedInventoryWorldAsync("Abc");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.AddConsumptionAsync(world.Tenant, stock.ItemA, stock.Bin, 100m);
        await factory.AddConsumptionAsync(world.Tenant, stock.ItemB, stock.Bin, 10m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var yearly = await client.PostAsJsonAsync($"{Root}/abc-classification/run", new { period_days = 365 });
        using var custom = await client.PostAsJsonAsync($"{Root}/abc-classification/run", new { period_days = 30, a_share = 50, b_share = 90 });

        Assert.Equal(HttpStatusCode.OK, yearly.StatusCode);
        var rows = (await yearly.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(2, rows.Length);
        Assert.Equal(stock.ItemA.ToString(), rows[0].GetProperty("stock_item_id").GetString());
        Assert.Equal("A", rows[0].GetProperty("abc_class").GetString());
        Assert.Equal(1, rows[0].GetProperty("rank").GetInt32());
        Assert.Equal(100m, rows[0].GetProperty("consumption_value").AsDecimal());
        Assert.Equal("C", rows[1].GetProperty("abc_class").GetString());
        Assert.Equal(HttpStatusCode.OK, custom.StatusCode);
    }

    [Fact]
    public async Task Classification_RejectsInvalidShares()
    {
        var world = await factory.SeedInventoryWorldAsync("Abc");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var inverted = await client.PostAsJsonAsync($"{Root}/abc-classification/run", new { a_share = 90, b_share = 80 });
        using var wrongType = await client.PostAsJsonAsync($"{Root}/abc-classification/run", new { period_days = "many", a_share = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, inverted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        var errors = await wrongType.ReadJsonAsync();
        Assert.True(errors.HasError("period_days"));
        Assert.True(errors.HasError("a_share"));
    }

    [Fact]
    public async Task Runs_AreSavedListedAndShown()
    {
        var world = await factory.SeedInventoryWorldAsync("Abc");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.AddConsumptionAsync(world.Tenant, stock.ItemA, stock.Bin, 100m);
        await factory.AddConsumptionAsync(world.Tenant, stock.ItemB, stock.Bin, 10m);

        // A run of one warehouse ranks the items it holds: put the second one on a shelf too
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var quant = new StockQuant(stock.Bin, stock.ItemB, lotId: null);
            quant.AssignTenant(world.Tenant);
            quant.Add(5m);
            _ = ctx.StockQuants.Add(quant);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync($"{Root}/abc-runs", new { warehouse_id = stock.Warehouse, apply = true });
        var run = (await created.ReadJsonAsync()).GetProperty("data");
        var id = run.Id();
        using var shown = await client.GetAtAsync($"{Root}/abc-runs/{id}");
        using var listed = await client.GetAtAsync($"{Root}/abc-runs");
        using var filtered = await client.GetAtAsync($"{Root}/abc-runs?warehouse_id={stock.Warehouse}");
        using var other = await client.GetAtAsync($"{Root}/abc-runs?warehouse_id={Guid.CreateVersion7()}");
        using var invalid = await client.GetAtAsync($"{Root}/abc-runs?warehouse_id=nope");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(2, run.GetProperty("item_count").GetInt32());
        Assert.True(run.GetProperty("applied").GetBoolean());
        Assert.Equal(1, run.GetProperty("class_a_count").GetInt32());
        Assert.Equal(2, run.GetProperty("items").GetArrayLength());
        Assert.EndsWith($"{Root}/abc-runs/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        var shownRun = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, shownRun.GetProperty("items").GetArrayLength());
        Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, (await listed.ReadJsonAsync()).GetProperty("data")[0].GetProperty("items").ValueKind);
        Assert.Single((await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await other.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        var classes = await factory.InGlobalScopeAsync(async ctx =>
            await ctx.StockItems.IgnoreQueryFilters().AsNoTracking().Where(i => i.Id == stock.ItemA || i.Id == stock.ItemB).OrderBy(i => i.Sku).Select(i => i.AbcClass).ToListAsync());
        Assert.Equal(["A", "C"], classes);
    }

    [Fact]
    public async Task Run_WithoutApply_LeavesTheItemsUntouched_AndUnknownRunsAre404()
    {
        var world = await factory.SeedInventoryWorldAsync("Abc");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.AddConsumptionAsync(world.Tenant, stock.ItemA, stock.Bin, 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync($"{Root}/abc-runs", new { apply = false });
        using var invalid = await client.PostAsJsonAsync($"{Root}/abc-runs", new { a_share = 99, b_share = 10, apply = "yes" });
        using var missing = await client.GetAtAsync($"{Root}/abc-runs/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.False((await created.ReadJsonAsync()).GetProperty("data").GetProperty("applied").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var stored = await factory.InGlobalScopeAsync(async ctx => await ctx.StockItems.IgnoreQueryFilters().AsNoTracking().SingleAsync(i => i.Id == stock.ItemA));
        Assert.Null(stored.AbcClass);
    }

    [Fact]
    public async Task Overrides_PinTheClass_AndKeepItAcrossAppliedRuns()
    {
        var world = await factory.SeedInventoryWorldAsync("Abc");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.AddConsumptionAsync(world.Tenant, stock.ItemA, stock.Bin, 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync($"{Root}/abc-overrides", new { stock_item_id = stock.ItemA, abc_class = "C", reason = "Slow mover" });
        using var run = await client.PostAsJsonAsync($"{Root}/abc-runs", new { apply = true });
        using var listed = await client.GetAtAsync($"{Root}/abc-overrides");
        using var filtered = await client.GetAtAsync($"{Root}/abc-overrides?stock_item_id={stock.ItemB}");
        using var invalid = await client.PostAsJsonAsync($"{Root}/abc-overrides", new { stock_item_id = stock.ItemA, abc_class = "Z" });
        using var unknown = await client.PostAsJsonAsync($"{Root}/abc-overrides", new { stock_item_id = Guid.CreateVersion7(), abc_class = "A", reason = "x" });
        using var release = await client.PostAsJsonAsync($"{Root}/abc-overrides", new { stock_item_id = stock.ItemA, abc_class = (string?)null, reason = "Back to automatic" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("C", data.GetProperty("new_class").GetString());
        Assert.Equal("Slow mover", data.GetProperty("reason").GetString());
        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        var runRows = (await run.ReadJsonAsync()).GetProperty("data").GetProperty("items").EnumerateArray().ToArray();
        var pinned = Assert.Single(runRows, row => string.Equals(row.GetProperty("stock_item_id").GetString(), stock.ItemA.ToString(), StringComparison.Ordinal));
        Assert.Equal("C", pinned.GetProperty("abc_class").GetString());
        Assert.True(pinned.GetProperty("is_manual_override").GetBoolean());
        Assert.NotEmpty((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("abc_class"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Created, release.StatusCode);
    }

    [Fact]
    public async Task Writes_NeedAManagerRole()
    {
        var world = await factory.SeedInventoryWorldAsync("Abc");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var email = await factory.AddWriterAsync(world.Tenant);
        using var writer = await factory.CreateBearerClientAsync(email);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var overrideResponse = await writer.PostAsJsonAsync($"{Root}/abc-overrides", new { stock_item_id = stock.ItemA, abc_class = "A", reason = "x" });
        using var run = await writer.PostAsJsonAsync($"{Root}/abc-runs", new { });
        using var read = await reader.GetAtAsync($"{Root}/abc-runs");
        using var readOnlyWrite = await reader.PostAsJsonAsync($"{Root}/abc-runs", new { });

        Assert.Equal(HttpStatusCode.Forbidden, overrideResponse.StatusCode);
        Assert.Equal("inventory_manager_required", (await overrideResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, run.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyWrite.StatusCode);
        Assert.Equal("read_only_access", (await readOnlyWrite.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Runs_WithIdempotencyKey_ReplayTheStoredResponse()
    {
        var world = await factory.SeedInventoryWorldAsync("Abc");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "abc-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync($"{Root}/abc-runs", new { }, key);
        using var replay = await client.PostIdempotentAsync($"{Root}/abc-runs", new { }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
    }

    [Fact]
    public async Task Endpoints_RequireAuthenticationAndTheInventoryModule()
    {
        var world = await factory.SeedInventoryWorldAsync("Abc");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var id = Guid.CreateVersion7();

        foreach (var response in new[]
        {
            await anonymous.PostAsJsonAsync($"{Root}/abc-classification/run", new { }),
            await anonymous.GetAtAsync($"{Root}/abc-overrides"),
            await anonymous.PostAsJsonAsync($"{Root}/abc-overrides", new { }),
            await anonymous.GetAtAsync($"{Root}/abc-runs"),
            await anonymous.PostAsJsonAsync($"{Root}/abc-runs", new { }),
            await anonymous.GetAtAsync($"{Root}/abc-runs/{id}"),
        })
        {
            using (response)
            {
                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
        }

        foreach (var response in new[]
        {
            await denied.PostAsJsonAsync($"{Root}/abc-classification/run", new { }),
            await denied.GetAtAsync($"{Root}/abc-overrides"),
            await denied.PostAsJsonAsync($"{Root}/abc-overrides", new { }),
            await denied.GetAtAsync($"{Root}/abc-runs"),
            await denied.PostAsJsonAsync($"{Root}/abc-runs", new { }),
            await denied.GetAtAsync($"{Root}/abc-runs/{id}"),
        })
        {
            using (response)
            {
                Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
                Assert.Equal("module_access_denied", (await response.ReadJsonAsync()).GetProperty("code").GetString());
            }
        }
    }
}
