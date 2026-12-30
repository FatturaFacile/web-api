// <copyright file="InventoryScanAndBinsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryScanAndBinsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root;
    private const string Ean = "4006381333931";

    [Fact]
    public async Task Availability_ListsTheQuantsOfTheItemInTheWarehouse()
    {
        var world = await factory.SeedInventoryWorldAsync("Scan");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Root}/availability?stock_item_id={stock.ItemA}&warehouse_id={stock.Warehouse}");
        using var empty = await client.GetAtAsync($"{Root}/availability?stock_item_id={stock.ItemB}&warehouse_id={stock.Warehouse}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("fifo", data.GetProperty("strategy").GetString());
        var quant = Assert.Single(data.GetProperty("quants").EnumerateArray());
        Assert.Equal(stock.Bin.ToString(), quant.GetProperty("warehouse_bin_id").GetString());
        Assert.Equal(500m, quant.GetProperty("quantity_available").AsDecimal());
        Assert.Equal(stock.Lot.ToString(), quant.GetProperty("lot_id").GetString());
        Assert.Empty((await empty.ReadJsonAsync()).GetProperty("data").GetProperty("quants").EnumerateArray());
    }

    [Fact]
    public async Task Availability_ValidatesTheFilters()
    {
        var world = await factory.SeedInventoryWorldAsync("Scan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.GetAtAsync($"{Root}/availability");
        using var invalid = await client.GetAtAsync($"{Root}/availability?stock_item_id=x&warehouse_id=y");
        using var unknown = await client.GetAtAsync($"{Root}/availability?stock_item_id={Guid.CreateVersion7()}&warehouse_id={Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("stock_item_id"));
        // Well formed identifiers of records that do not exist
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Lookup_ResolvesItemsLotsAndBins()
    {
        var world = await factory.SeedInventoryWorldAsync("Scan");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var (binBarcode, lotNumber, sku) = await ReadCodesAsync(stock);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var byEan = await client.GetAtAsync($"{Root}/barcode/lookup?code={Ean}");
        using var bySku = await client.GetAtAsync($"{Root}/barcode/lookup?code={sku}&warehouse_id={stock.Warehouse}");
        using var byLot = await client.GetAtAsync($"{Root}/barcode/lookup?code={lotNumber}");
        using var byBin = await client.GetAtAsync($"{Root}/barcode/lookup?code={binBarcode}");
        using var none = await client.GetAtAsync($"{Root}/barcode/lookup?code=NOPE-0000");
        using var gs1 = await client.GetAtAsync($"{Root}/barcode/lookup?code={Uri.EscapeDataString($"(01)0{Ean}(10){lotNumber}")}");

        Assert.Equal(HttpStatusCode.OK, byEan.StatusCode);
        var item = Assert.Single((await byEan.ReadJsonAsync()).GetProperty("data").GetProperty("matches").EnumerateArray());
        Assert.Equal("item", item.GetProperty("type").GetString());
        Assert.Equal(sku, item.GetProperty("sku").GetString());
        Assert.Equal("item", (await bySku.ReadJsonAsync()).GetProperty("data").GetProperty("matches")[0].GetProperty("type").GetString());
        Assert.Equal("lot", (await byLot.ReadJsonAsync()).GetProperty("data").GetProperty("matches")[0].GetProperty("type").GetString());
        Assert.Equal("bin", (await byBin.ReadJsonAsync()).GetProperty("data").GetProperty("matches")[0].GetProperty("type").GetString());
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").GetProperty("matches").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, gs1.StatusCode);
        Assert.NotEmpty((await gs1.ReadJsonAsync()).GetProperty("data").GetProperty("matches").EnumerateArray());
    }

    [Fact]
    public async Task Lookup_ValidatesTheQuery()
    {
        var world = await factory.SeedInventoryWorldAsync("Scan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.GetAtAsync($"{Root}/barcode/lookup");
        using var tooLong = await client.GetAtAsync($"{Root}/barcode/lookup?code={new string('9', 201)}");
        using var unknownWarehouse = await client.GetAtAsync($"{Root}/barcode/lookup?code=X&warehouse_id={Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownWarehouse.StatusCode);
    }

    [Fact]
    public async Task Scan_ResolvesEachKindOfPayload()
    {
        var world = await factory.SeedInventoryWorldAsync("Scan");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var (binBarcode, lotNumber, sku) = await ReadCodesAsync(stock);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var bin = await ScanAsync(client, binBarcode);
        var lot = await ScanAsync(client, lotNumber);
        var item = await ScanAsync(client, Ean);
        var bySku = await ScanAsync(client, sku);
        var composite = await ScanAsync(client, "(01)09999999999994(10)ABC123(17)261231(21)SN9");
        var unknown = await ScanAsync(client, "ZZZ-NOTHING");

        Assert.Equal("bin", bin.GetProperty("type").GetString());
        Assert.Equal(stock.Warehouse.ToString(), bin.GetProperty("data").GetProperty("warehouse_id").GetString());
        Assert.Equal("lot", lot.GetProperty("type").GetString());
        Assert.Equal("item", item.GetProperty("type").GetString());
        Assert.Equal(500m, item.GetProperty("data").GetProperty("total_available").AsDecimal());
        Assert.Equal("item", bySku.GetProperty("type").GetString());
        Assert.Equal("gs1_composite", composite.GetProperty("type").GetString());
        Assert.Equal("ABC123", composite.GetProperty("data").GetProperty("lot").GetString());
        Assert.Equal("261231", composite.GetProperty("data").GetProperty("expiry_yymmdd").GetString());
        Assert.Equal("SN9", composite.GetProperty("data").GetProperty("serial").GetString());
        Assert.Equal("unknown", unknown.GetProperty("type").GetString());
        Assert.Equal("ZZZ-NOTHING", unknown.GetProperty("raw").GetString());
    }

    [Fact]
    public async Task Scan_ResolvesSerialNumbers()
    {
        var world = await factory.SeedInventoryWorldAsync("Scan");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var serial = "SER-" + Guid.NewGuid().ToString("N")[..8];
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new Domain.Inventory.StockSerialNumber(stock.ItemA, serial);
            row.AssignTenant(world.Tenant);
            _ = ctx.StockSerialNumbers.Add(row);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var result = await ScanAsync(client, serial);

        Assert.Equal("serial_number", result.GetProperty("type").GetString());
        Assert.Equal(serial, result.GetProperty("data").GetProperty("serial_number").GetString());
    }

    [Fact]
    public async Task Scan_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Scan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync($"{Root}/barcode/scan", new { });
        using var badSymbology = await client.PostAsJsonAsync($"{Root}/barcode/scan", new { raw_payload = "X", symbology = "PDF417" });
        using var tooLong = await client.PostAsJsonAsync($"{Root}/barcode/scan", new { raw_payload = new string('A', 501), symbology = "auto" });
        using var wrongTypes = await client.PostAsJsonAsync($"{Root}/barcode/scan", new { raw_payload = 5, symbology = "auto", warehouse_id = "x" });
        using var unknownWarehouse = await client.PostAsJsonAsync($"{Root}/barcode/scan", new { raw_payload = "X", symbology = "auto", warehouse_id = Guid.CreateVersion7() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = await empty.ReadJsonAsync();
        Assert.True(errors.HasError("raw_payload"));
        Assert.True(errors.HasError("symbology"));
        Assert.True((await badSymbology.ReadJsonAsync()).HasError("symbology"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("raw_payload"));
        Assert.True((await wrongTypes.ReadJsonAsync()).HasError("warehouse_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownWarehouse.StatusCode);
    }

    [Fact]
    public async Task Bin_UpdateAppliesTheRules_AndDescribesTheOccupancy()
    {
        var world = await factory.SeedInventoryWorldAsync("Scan");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var updated = await client.PatchAsJsonAsync($"{Root}/bins/{stock.Bin}", new
        {
            bin_type = "picking",
            storage_type = "flow_rack",
            max_quantity = 1000,
            max_weight_kg = 800,
            max_volume_cbm = 12.5,
            max_handling_units = 4,
            pick_sequence = 7,
            coord_x = 1.5,
            coord_y = 2,
            coord_z = 0,
            length_cm = 120,
            width_cm = 80,
            height_cm = 100,
            allow_mixed_skus = false,
            allow_mixed_lots = true,
            is_hazmat_allowed = false,
            min_temp_c = 2,
            max_temp_c = 8,
            abc_velocity_class = "A",
        });
        using var locked = await client.PatchAsJsonAsync($"{Root}/bins/{stock.Bin}", new { is_locked = true, block_reason = "Inventory check" });
        using var untouched = await client.PatchAsJsonAsync($"{Root}/bins/{stock.OtherBin}", new { });

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var data = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("picking", data.GetProperty("bin_type").GetString());
        Assert.Equal(1000m, data.GetProperty("max_quantity").AsDecimal());
        Assert.Equal(7, data.GetProperty("pick_sequence").GetInt32());
        Assert.Equal(stock.Warehouse.ToString(), data.GetProperty("warehouse_id").GetString());
        Assert.Equal(500m, data.GetProperty("occupancy").GetProperty("quantity").AsDecimal());
        Assert.Equal(1, data.GetProperty("occupancy").GetProperty("items").GetInt32());
        Assert.True((await locked.ReadJsonAsync()).GetProperty("data").GetProperty("is_locked").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);

        var stored = await factory.InGlobalScopeAsync(async ctx => await ctx.WarehouseBins.IgnoreQueryFilters().AsNoTracking().SingleAsync(b => b.Id == stock.Bin));
        Assert.Equal("flow_rack", stored.StorageType);
        Assert.Equal("Inventory check", stored.BlockReason);
        Assert.True(stored.AllowMixedLots);
        Assert.Equal(8m, stored.MaxTempC);
    }

    [Fact]
    public async Task Bin_UpdateValidatesTheBody_AndHidesForeignBins()
    {
        var world = await factory.SeedInventoryWorldAsync("Scan");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedStockAsync(world.Foreign);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await client.PatchAsJsonAsync($"{Root}/bins/{stock.Bin}", new { bin_type = "attic", storage_type = "cloud", max_quantity = -1, pick_sequence = 0, abc_velocity_class = "Z" });
        using var wrongTypes = await client.PatchAsJsonAsync($"{Root}/bins/{stock.Bin}", new { max_quantity = "lots", is_locked = "yes", pick_sequence = "first" });
        using var missing = await client.PatchAsJsonAsync($"{Root}/bins/{Guid.CreateVersion7()}", new { });
        using var other = await client.PatchAsJsonAsync($"{Root}/bins/{foreign.Bin}", new { is_locked = true });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("bin_type"));
        Assert.True(errors.HasError("storage_type"));
        Assert.True(errors.HasError("max_quantity"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.True((await wrongTypes.ReadJsonAsync()).HasError("max_quantity"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }

    [Fact]
    public async Task Endpoints_RequireAuthentication_TheModule_AndWriteAccessForBins()
    {
        var world = await factory.SeedInventoryWorldAsync("Scan");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = Guid.CreateVersion7();

        foreach (var response in new[]
        {
            await anonymous.GetAtAsync($"{Root}/availability"),
            await anonymous.GetAtAsync($"{Root}/barcode/lookup"),
            await anonymous.PostAsJsonAsync($"{Root}/barcode/scan", new { }),
            await anonymous.PatchAsJsonAsync($"{Root}/bins/{id}", new { }),
        })
        {
            using (response)
            {
                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
        }

        foreach (var response in new[]
        {
            await denied.GetAtAsync($"{Root}/availability"),
            await denied.GetAtAsync($"{Root}/barcode/lookup"),
            await denied.PostAsJsonAsync($"{Root}/barcode/scan", new { }),
            await denied.PatchAsJsonAsync($"{Root}/bins/{id}", new { }),
        })
        {
            using (response)
            {
                Assert.Equal("module_access_denied", (await response.ReadJsonAsync()).GetProperty("code").GetString());
            }
        }

        using var readOnly = await reader.PatchAsJsonAsync($"{Root}/bins/{id}", new { });
        Assert.Equal("read_only_access", (await readOnly.ReadJsonAsync()).GetProperty("code").GetString());
    }

    private static async Task<JsonElement> ScanAsync(HttpClient client, string payload)
    {
        using var response = await client.PostAsJsonAsync($"{Root}/barcode/scan", new { raw_payload = payload, symbology = "auto" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private async Task<(string BinBarcode, string LotNumber, string Sku)> ReadCodesAsync(InventoryStockWorld stock) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var bin = await ctx.WarehouseBins.IgnoreQueryFilters().AsNoTracking().SingleAsync(b => b.Id == stock.Bin);
            var lot = await ctx.StockLots.IgnoreQueryFilters().AsNoTracking().SingleAsync(l => l.Id == stock.Lot);
            var item = await ctx.StockItems.IgnoreQueryFilters().AsNoTracking().SingleAsync(i => i.Id == stock.ItemA);
            return (bin.Barcode, lot.LotNumber, item.Sku);
        });
}
