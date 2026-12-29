// <copyright file="WmsLoadUnitActionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Wms;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP tests of the pack, unpack, nest, unnest and move operations of load units, and of the concurrency guards they rely on.
/// </summary>
/// <param name="factory">The application.</param>
public sealed class WmsLoadUnitActionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Units = "/api/v1/wms/load-units";

    [Fact]
    public async Task PackUnpackNestAndMove_FollowTheStock()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuMove");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var pallet = await CreateAsync(client, floor, "euro_pallet", "PAL-A", floor.Storage);
        var carton = await CreateAsync(client, floor, "carton", "CTN-A", floor.Storage);

        using var pack = await PostAsync(client, carton, "pack", new { stock_item_id = floor.Fast, quantity = 6 });
        using var tooMuch = await PostAsync(client, pallet, "pack", new { stock_item_id = floor.Fast, quantity = 5 });
        using var unpackMore = await PostAsync(client, carton, "unpack", new { stock_item_id = floor.Fast, quantity = 7 });
        using var unpack = await PostAsync(client, carton, "unpack", new { stock_item_id = floor.Fast, quantity = 2 });
        using var intoCarton = await PostAsync(client, pallet, "nest", new { target_load_unit_id = carton });
        using var nest = await PostAsync(client, carton, "nest", new { target_load_unit_id = pallet });
        using var loop = await PostAsync(client, pallet, "nest", new { target_load_unit_id = carton });
        using var moveNested = await PostAsync(client, carton, "move", new { destination_bin_id = floor.PickNear });
        using var scan = await PostAsync(client, pallet, "move", new { destination_bin_id = floor.PickNear, scanned_source_barcode = "WRONG" });
        using var locked = await PostAsync(client, pallet, "move", new { destination_bin_id = floor.PickLocked });
        using var move = await PostAsync(client, pallet, "move", new { destination_bin_id = floor.PickNear });
        using var unnest = await client.PostAsync(new Uri($"{Units}/{carton}/unnest", UriKind.Relative), null);

        Assert.Equal("open", (await pack.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unpackMore.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unpack.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, intoCarton.StatusCode);
        Assert.Equal(pallet.ToString(), (await nest.ReportDataAsync()).GetProperty("parent_load_unit_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, loop.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, moveNested.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, scan.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(floor.PickNear.ToString(), (await move.ReportDataAsync()).GetProperty("bin_id").GetString());
        Assert.Equal(HttpStatusCode.OK, unnest.StatusCode);
        Assert.Equal((6m, 4m), (await OnHandAsync(floor.Storage, floor.Fast), await OnHandAsync(floor.PickNear, floor.Fast)));
    }

    [Fact]
    public async Task Pack_RejectsOverweightAndUnknownRecords()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuPack");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var loose = await CreateAsync(client, floor, "tote", "TOT-A", bin: null);

        using var noBin = await PostAsync(client, loose, "pack", new { stock_item_id = floor.Fast, quantity = 1 });
        using var invalid = await PostAsync(client, loose, "pack", new { stock_item_id = Guid.NewGuid(), lot_id = Guid.NewGuid(), quantity = 0 });
        using var unknown = await PostAsync(client, Guid.NewGuid(), "pack", new { stock_item_id = floor.Fast, quantity = 1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBin.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("stock_item_id", "lot_id", "quantity");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task ConfirmingATaskOfARestrictedLot_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuLot");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = new StockLot(floor.Fast, "LOT-Q");
            lot.AssignTenant(world.Tenant);
            _ = ctx.Set<StockLot>().Add(lot);
            _ = await ctx.SaveChangesAsync();
            ctx.Entry(lot).Property(nameof(StockLot.IsQuarantined)).CurrentValue = true;
            var quant = new StockQuant(floor.PickFar, floor.Fast, lot.Id);
            quant.AssignTenant(world.Tenant);
            quant.Add(5m);
            _ = ctx.Set<StockQuant>().Add(quant);
            return await ctx.SaveChangesAsync();
        });
        using var create = await client.PostAsJsonAsync("/api/v1/wms/tasks", new { warehouse_id = floor.Warehouse, task_type = "move", source_bin_id = floor.PickFar, destination_bin_id = floor.PickNear, stock_item_id = floor.Fast, planned_quantity = 2 });
        var task = (await create.ReportDataAsync()).GetProperty("id").GetString();
        using var start = await client.PostAsJsonAsync($"/api/v1/wms/tasks/{task}/start", new { });

        using var confirm = await client.PostAsJsonAsync($"/api/v1/wms/tasks/{task}/confirm", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, confirm.StatusCode);
        Assert.Equal(5m, await OnHandAsync(floor.PickFar, floor.Fast));
    }

    [Fact]
    public async Task StockAndClaimRows_RefuseAStaleWrite()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuStale");
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var user = Guid.NewGuid();
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var claim = new WmsOperatorClaim(world.Tenant, companyId: null, user);
            _ = ctx.Set<WmsOperatorClaim>().Add(claim);
            return await ctx.SaveChangesAsync();
        });

        var error = await Record.ExceptionAsync(async () => _ = await factory.InGlobalScopeAsync(async first =>
        {
            var key = WmsOperatorClaim.KeyOf(world.Tenant, companyId: null, user);
            var stale = await first.Set<WmsOperatorClaim>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(c => c.Id == key);
            var quant = await first.Set<StockQuant>().IgnoreQueryFilters([QueryFilterNames.Tenant]).FirstAsync(q => q.WarehouseBinId == floor.Storage);
            await factory.InGlobalScopeAsync(async second =>
            {
                var fresh = await second.Set<WmsOperatorClaim>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(c => c.Id == key);
                fresh.Claim(DateTime.UtcNow);
                var other = await second.Set<StockQuant>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(q => q.Id == quant.Id);
                other.Add(-1m);
                return await second.SaveChangesAsync();
            });
            stale.Claim(DateTime.UtcNow);
            quant.Add(-1m);
            return await first.SaveChangesAsync();
        }));

        _ = Assert.IsType<DbUpdateConcurrencyException>(error);
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, Guid unit, string action, object body) =>
        client.PostAsJsonAsync($"{Units}/{unit}/{action}", body);

    private static async Task<Guid> CreateAsync(HttpClient client, WmsFloorWorld floor, string type, string lpn, Guid? bin)
    {
        using var response = await client.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = type, lpn, bin_id = bin });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private Task<decimal> OnHandAsync(Guid bin, Guid item) => factory.InGlobalScopeAsync(async ctx =>
        (await ctx.Set<StockQuant>().IgnoreQueryFilters().Where(q => q.WarehouseBinId == bin && q.StockItemId == item).ToListAsync()).Sum(q => q.QuantityOnHand));
}
