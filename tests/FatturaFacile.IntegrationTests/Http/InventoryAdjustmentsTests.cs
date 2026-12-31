// <copyright file="InventoryAdjustmentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryAdjustmentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/adjustments";

    [Fact]
    public async Task SmallAdjustment_IsPostedAtOnce()
    {
        var world = await factory.SeedInventoryWorldAsync("Adj");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, Body(stock, delta: 10m, unitCost: 2m));
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var shown = await client.GetAtAsync($"{Root}/{data.Id()}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Root}/{data.Id()}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.Equal("approved", data.GetProperty("status").GetString());
        Assert.StartsWith("ADJ-", data.GetProperty("adjustment_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(20m, data.GetProperty("net_valuation_change").AsDecimal());
        Assert.Equal("found_stock", data.GetProperty("reason").GetString());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(stock.Warehouse.ToString(), (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("warehouse_id").GetString());
        Assert.Equal(510m, await OnHandAsync(stock));
        var movements = await factory.InGlobalScopeAsync(async ctx => await ctx.StockMovements.IgnoreQueryFilters().AsNoTracking().CountAsync(m => m.MovementType == "ADJUSTMENT_IN" && m.StockItemId == stock.ItemA));
        Assert.Equal(1, movements);
    }

    [Fact]
    public async Task NegativeAdjustment_RemovesStock_AndCannotExceedWhatIsAvailable()
    {
        var world = await factory.SeedInventoryWorldAsync("Adj");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var removed = await client.PostAsJsonAsync(Root, Body(stock, delta: -20m, unitCost: 2m));
        using var tooMuch = await client.PostAsJsonAsync(Root, Body(stock, delta: -1000m, unitCost: 0.1m));

        Assert.Equal(HttpStatusCode.Created, removed.StatusCode);
        Assert.Equal(-40m, (await removed.ReadJsonAsync()).GetProperty("data").GetProperty("net_valuation_change").AsDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("lines"));
        Assert.Equal(480m, await OnHandAsync(stock));
    }

    [Fact]
    public async Task LargeAdjustment_WaitsForAnotherManagerToApprove()
    {
        var world = await factory.SeedInventoryWorldAsync("Adj");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);

        using var created = await owner.PostAsJsonAsync(Root, Body(stock, delta: 400m, unitCost: 2m));
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        using var own = await owner.PostAsync($"{Root}/{id}/approve", content: null);
        using var pending = await owner.GetAtAsync($"{Root}/{id}");
        using var approved = await admin.PostAsJsonAsync($"{Root}/{id}/approve", new { notes = "Checked on site" });
        using var again = await admin.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var rejectApproved = await admin.PostAsJsonAsync($"{Root}/{id}/reject", new { reason = "late" });

        Assert.Equal("pending_approval", (await created.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);
        Assert.Equal("inventory_adjustment_decision_denied", (await own.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, pending.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        var data = (await approved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", data.GetProperty("status").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
        Assert.Equal(HttpStatusCode.Forbidden, again.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, rejectApproved.StatusCode);
        Assert.Equal(900m, await OnHandAsync(stock));
    }

    [Fact]
    public async Task LargeAdjustment_CanBeRejected_WithoutTouchingTheStock()
    {
        var world = await factory.SeedInventoryWorldAsync("Adj");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);
        var created = await owner.PostAsJsonAsync(Root, Body(stock, delta: 400m, unitCost: 2m));
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();

        using var ownApproval = await owner.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var rejected = await admin.PostAsJsonAsync($"{Root}/{id}/reject", new { reason = "Miscount", notes = "Recount first" });
        using var approveRejected = await admin.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var missing = await admin.PostAsync($"{Root}/{Guid.CreateVersion7()}/reject", content: null);

        Assert.Equal(HttpStatusCode.Forbidden, ownApproval.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("rejected", (await rejected.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, approveRejected.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(500m, await OnHandAsync(stock));
    }

    [Fact]
    public async Task Creation_ValidatesTheBodyAndTheReferences()
    {
        var world = await factory.SeedInventoryWorldAsync("Adj");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var otherWarehouse = await factory.AddWarehouseAsync(world.Tenant, "Elsewhere");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var badReason = await client.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, reason = "because", lines = Array.Empty<object>() });
        using var badLine = await client.PostAsJsonAsync(Root, new
        {
            warehouse_id = stock.Warehouse,
            reason = "scrap",
            lines = new object[] { new { stock_item_id = Guid.CreateVersion7(), warehouse_bin_id = "x", quantity_delta = 0, unit_cost = -1, lot_id = Guid.CreateVersion7() } },
        });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { warehouse_id = "x", reason = 5, notes = 4, lines = "x" });
        using var outside = await client.PostAsJsonAsync(Root, new
        {
            warehouse_id = otherWarehouse,
            reason = "scrap",
            lines = new[] { new { stock_item_id = stock.ItemA, warehouse_bin_id = stock.Bin, quantity_delta = 1m, unit_cost = 1m, lot_id = (Guid?)null } },
        });
        using var unknownWarehouse = await client.PostAsJsonAsync(Root, new { warehouse_id = Guid.CreateVersion7(), reason = "scrap", lines = new[] { new { stock_item_id = stock.ItemA, warehouse_bin_id = stock.Bin, quantity_delta = 1m, unit_cost = 1m } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyErrors = await empty.ReadJsonAsync();
        Assert.True(emptyErrors.HasError("warehouse_id"));
        Assert.True(emptyErrors.HasError("reason"));
        Assert.True(emptyErrors.HasError("lines"));
        Assert.True((await badReason.ReadJsonAsync()).HasError("reason"));
        var lineErrors = await badLine.ReadJsonAsync();
        Assert.True(lineErrors.HasError("lines.0.stock_item_id"));
        Assert.True(lineErrors.HasError("lines.0.quantity_delta"));
        Assert.True(lineErrors.HasError("lines.0.unit_cost"));
        Assert.True(lineErrors.HasError("lines.0.lot_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.True((await wrongTypes.ReadJsonAsync()).HasError("warehouse_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        Assert.True((await outside.ReadJsonAsync()).HasError("lines"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownWarehouse.StatusCode);
        Assert.True((await unknownWarehouse.ReadJsonAsync()).HasError("warehouse_id"));
    }

    [Fact]
    public async Task List_FiltersAndPaginates_AndIsTenantScoped()
    {
        var world = await factory.SeedInventoryWorldAsync("Adj");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedStockAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await owner.PostAsJsonAsync(Root, Body(stock, 400m, 2m));
        using var second = await owner.PostAsJsonAsync(Root, Body(stock, 5m, 2m));
        var foreignId = Guid.CreateVersion7();

        using var all = await owner.GetAtAsync(Root);
        using var pending = await owner.GetAtAsync($"{Root}?status=pending_approval");
        using var byWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}");
        using var byForeignWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={foreign.Warehouse}");
        using var invalid = await owner.GetAtAsync($"{Root}?warehouse_id=nope");
        using var foreignShow = await owner.GetAtAsync($"{Root}/{foreignId}");

        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Single((await pending.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(2, (await byWarehouse.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Empty((await byForeignWarehouse.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
    }

    [Fact]
    public async Task Creation_WithIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedInventoryWorldAsync("Adj");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "adj-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(Root, Body(stock, 10m, 2m), key);
        using var replay = await client.PostIdempotentAsync(Root, Body(stock, 10m, 2m), key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(510m, await OnHandAsync(stock));
    }

    [Fact]
    public async Task Endpoints_RequireAuthentication_TheModule_AndWriteAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("Adj");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = Guid.CreateVersion7();

        foreach (var response in new[]
        {
            await anonymous.GetAtAsync(Root),
            await anonymous.PostAsJsonAsync(Root, new { }),
            await anonymous.GetAtAsync($"{Root}/{id}"),
            await anonymous.PostAsJsonAsync($"{Root}/{id}/approve", new { }),
            await anonymous.PostAsJsonAsync($"{Root}/{id}/reject", new { }),
        })
        {
            using (response)
            {
                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
        }

        foreach (var response in new[]
        {
            await denied.GetAtAsync(Root),
            await denied.PostAsJsonAsync(Root, new { }),
            await denied.GetAtAsync($"{Root}/{id}"),
            await denied.PostAsJsonAsync($"{Root}/{id}/approve", new { }),
            await denied.PostAsJsonAsync($"{Root}/{id}/reject", new { }),
        })
        {
            using (response)
            {
                Assert.Equal("module_access_denied", (await response.ReadJsonAsync()).GetProperty("code").GetString());
            }
        }

        foreach (var response in new[]
        {
            await reader.PostAsJsonAsync(Root, new { }),
            await reader.PostAsJsonAsync($"{Root}/{id}/approve", new { }),
            await reader.PostAsJsonAsync($"{Root}/{id}/reject", new { }),
        })
        {
            using (response)
            {
                Assert.Equal("read_only_access", (await response.ReadJsonAsync()).GetProperty("code").GetString());
            }
        }
    }

    private static object Body(InventoryStockWorld stock, decimal delta, decimal unitCost) => new
    {
        warehouse_id = stock.Warehouse,
        reason = "found_stock",
        notes = "Counted on the shelf",
        lines = new[] { new { stock_item_id = stock.ItemA, warehouse_bin_id = stock.Bin, quantity_delta = delta, unit_cost = unitCost, lot_id = stock.Lot } },
    };

    private async Task<decimal> OnHandAsync(InventoryStockWorld stock) =>
        await factory.InGlobalScopeAsync(async ctx =>
            (await ctx.StockQuants.IgnoreQueryFilters().AsNoTracking().Where(q => q.WarehouseBinId == stock.Bin && q.StockItemId == stock.ItemA).ToListAsync()).Sum(q => q.QuantityOnHand));
}
