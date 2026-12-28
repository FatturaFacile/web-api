// <copyright file="InventoryItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/items";

    [Fact]
    public async Task Store_CreatesAnItem_WithItsLogisticsFields_AndShowReadsItBack()
    {
        var world = await factory.SeedInventoryWorldAsync("Itm");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var category = await CategoryOfAsync(stock.ItemA);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await owner.PostAsJsonAsync(Root, new
        {
            category_id = category,
            sku = "NEW-1",
            name = "Industrial pump",
            uom = "PCE",
            tracking_type = "lot",
            description = "A pump",
            barcode_ean13 = "4006381333931",
            barcode_custom = "PUMP-1",
            standard_cost = 120.5m,
            moving_average_cost = 118m,
            weight_kg = 4.2m,
            net_weight_kg = 4m,
            volume_m3 = 0.02m,
            picking_strategy = "fefo",
            shelf_life_days = 365,
            min_remaining_shelf_life_days = 30,
            shelf_life_tracking_mode = "fefo_strict",
            default_min_residual_percent = 25.5m,
            alert_lead_days = 14,
            expiry_basis = "best_before_date",
            units_per_carton = 6,
            cartons_per_pallet = 40,
            carton_tare_kg = 0.4m,
            pallet_tare_kg = 20m,
            is_active = false,
        });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var shown = await owner.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var item = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("NEW-1", item.GetProperty("sku").GetString());
        Assert.Equal("lot", item.GetProperty("tracking_type").GetString());
        Assert.Equal(120.5m, item.GetProperty("standard_cost").GetDecimal());
        Assert.Equal(118m, item.GetProperty("moving_average_cost").GetDecimal());
        Assert.Equal("fefo", item.GetProperty("picking_strategy").GetString());
        Assert.Equal(365, item.GetProperty("shelf_life_days").GetInt32());
        Assert.Equal(30, item.GetProperty("min_remaining_shelf_life_days").GetInt32());
        Assert.Equal("fefo_strict", item.GetProperty("shelf_life_tracking_mode").GetString());
        Assert.Equal(25.5m, item.GetProperty("default_min_residual_percent").GetDecimal());
        Assert.Equal(14, item.GetProperty("alert_lead_days").GetInt32());
        Assert.Equal("best_before_date", item.GetProperty("expiry_basis").GetString());
        Assert.Equal(6, item.GetProperty("units_per_carton").GetInt32());
        Assert.Equal(40, item.GetProperty("cartons_per_pallet").GetInt32());
        Assert.Equal(0.4m, item.GetProperty("carton_tare_kg").GetDecimal());
        Assert.Equal(20m, item.GetProperty("pallet_tare_kg").GetDecimal());
        Assert.False(item.GetProperty("is_active").GetBoolean());
        Assert.Equal(0m, item.GetProperty("total_on_hand").GetDecimal());
        Assert.Equal(0, item.GetProperty("quants").GetArrayLength());
    }

    [Fact]
    public async Task Show_ListsTheQuants_AndTheirTotals()
    {
        var world = await factory.SeedInventoryWorldAsync("Itm");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var shown = await reader.GetAtAsync($"{Root}/{stock.ItemA}");
        using var missing = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        var item = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(500m, item.GetProperty("total_on_hand").GetDecimal());
        Assert.Equal(500m, item.GetProperty("total_available").GetDecimal());
        Assert.Equal(1, item.GetProperty("quants").GetArrayLength());
        Assert.Equal("Goods", item.GetProperty("category").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Index_PagesBySku_AndFilters()
    {
        var world = await factory.SeedInventoryWorldAsync("Itm");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var category = await CategoryOfAsync(stock.ItemA);
        var other = await CategoryAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var extra = await owner.PostAsJsonAsync(Root, new { category_id = other, sku = "ZZ-LAST", name = "Zed", uom = "PCE", tracking_type = "serial" });

        using var all = await owner.GetAtAsync(Root);
        using var byCategory = await owner.GetAtAsync($"{Root}?category_id={other}");
        using var byTracking = await owner.GetAtAsync($"{Root}?tracking_type=serial");
        using var bySearch = await owner.GetAtAsync($"{Root}?search=zed");
        using var byEan = await owner.GetAtAsync($"{Root}?search=4006381333931");
        using var byOwnCategory = await owner.GetAtAsync($"{Root}?category_id={category}&per_page=1");
        using var badCategory = await owner.GetAtAsync($"{Root}?category_id=nope");

        Assert.Equal(HttpStatusCode.Created, extra.StatusCode);
        var skus = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(i => i.GetProperty("sku").GetString()).ToArray();
        Assert.Equal(skus.Order(StringComparer.Ordinal), skus);
        Assert.Equal(3, skus.Length);
        Assert.Equal(["ZZ-LAST"], (await byCategory.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(i => i.GetProperty("sku").GetString()));
        Assert.Equal(1, (await byTracking.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await bySearch.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var ean = (await byEan.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, ean.GetArrayLength());
        Assert.Equal(500m, ean[0].GetProperty("total_on_hand").GetDecimal());
        Assert.Equal(1, (await byOwnCategory.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCategory.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsSent_ViaPutOrPatch()
    {
        var world = await factory.SeedInventoryWorldAsync("Itm");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var other = await CategoryAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var put = await owner.PutAsJsonAsync($"{Root}/{stock.ItemB}", new { name = "Renamed", sku = "SKU-NEW", category_id = other, standard_cost = 9.5m, is_active = false, description = (string?)null, product_id = (Guid?)null });
        using var patch = await owner.PatchAsJsonAsync($"{Root}/{stock.ItemB}", new { uom = "KGM", tracking_type = "serial", weight_kg = 2m, shelf_life_days = 10 });
        using var untouched = await owner.PutAsJsonAsync($"{Root}/{stock.ItemB}", new { });
        using var missing = await owner.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { name = "x" });

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var item = (await untouched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Renamed", item.GetProperty("name").GetString());
        Assert.Equal("SKU-NEW", item.GetProperty("sku").GetString());
        Assert.Equal(other.ToString(), item.GetProperty("category_id").GetString());
        Assert.Equal(9.5m, item.GetProperty("standard_cost").GetDecimal());
        Assert.False(item.GetProperty("is_active").GetBoolean());
        Assert.Equal("KGM", item.GetProperty("uom").GetString());
        Assert.Equal("serial", item.GetProperty("tracking_type").GetString());
        Assert.Equal(2m, item.GetProperty("weight_kg").GetDecimal());
        Assert.Equal(10, item.GetProperty("shelf_life_days").GetInt32());
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Store_ValidatesTheBody_AndRefusesADuplicateSku()
    {
        var world = await factory.SeedInventoryWorldAsync("Itm");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var category = await CategoryOfAsync(stock.ItemA);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var valid = new Dictionary<string, object?> { ["category_id"] = category, ["sku"] = "OK-1", ["name"] = "Name", ["uom"] = "PCE", ["tracking_type"] = "none" };

        async Task<HttpResponseMessage> With(string key, object? value)
        {
            var body = new Dictionary<string, object?>(valid) { [key] = value };
            return await owner.PostAsJsonAsync(Root, body);
        }

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        var invalid = new List<HttpResponseMessage>
        {
            await With("category_id", Guid.NewGuid()),
            await With("product_id", Guid.NewGuid()),
            await With("sku", new string('s', 101)),
            await With("name", new string('n', 256)),
            await With("uom", new string('u', 21)),
            await With("description", new string('d', 2001)),
            await With("barcode_ean13", new string('1', 14)),
            await With("barcode_custom", new string('c', 101)),
            await With("tracking_type", "pallet"),
            await With("picking_strategy", "random"),
            await With("shelf_life_tracking_mode", "sometimes"),
            await With("expiry_basis", "birthday"),
            await With("standard_cost", -1),
            await With("default_min_residual_percent", 101),
            await With("shelf_life_days", 0),
            await With("min_remaining_shelf_life_days", -1),
            await With("alert_lead_days", -1),
            await With("units_per_carton", 0),
            await With("cartons_per_pallet", 0),
            await With("is_active", "maybe"),
        };
        using var first = await owner.PostAsJsonAsync(Root, valid);
        using var duplicate = await owner.PostAsJsonAsync(Root, valid);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.All(invalid, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        invalid.ForEach(r => r.Dispose());
    }

    [Fact]
    public async Task Update_ValidatesTheBody_AndRefusesADuplicateSku()
    {
        var world = await factory.SeedInventoryWorldAsync("Itm");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var item = await owner.GetAtAsync($"{Root}/{stock.ItemA}");
        var ownSku = (await item.ReadJsonAsync()).GetProperty("data").GetProperty("sku").GetString();

        using var nullSku = await owner.PutAsJsonAsync($"{Root}/{stock.ItemB}", new { sku = (string?)null });
        using var nullCategory = await owner.PutAsJsonAsync($"{Root}/{stock.ItemB}", new { category_id = (Guid?)null });
        using var nullCost = await owner.PutAsJsonAsync($"{Root}/{stock.ItemB}", new { standard_cost = (decimal?)null });
        using var nullActive = await owner.PutAsJsonAsync($"{Root}/{stock.ItemB}", new { is_active = (bool?)null });
        using var taken = await owner.PutAsJsonAsync($"{Root}/{stock.ItemB}", new { sku = ownSku });
        using var keep = await owner.PutAsJsonAsync($"{Root}/{stock.ItemA}", new { sku = ownSku });
        using var badTracking = await owner.PutAsJsonAsync($"{Root}/{stock.ItemB}", new { tracking_type = "pallet" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullSku.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullCategory.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullCost.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullActive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, keep.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTracking.StatusCode);
    }

    [Fact]
    public async Task Destroy_DeletesAnUnusedItem_AndKeepsOneWithStock()
    {
        var world = await factory.SeedInventoryWorldAsync("Itm");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unused = await owner.DeleteAsync($"{Root}/{stock.ItemB}");
        using var again = await owner.DeleteAsync($"{Root}/{stock.ItemB}");
        using var withStock = await owner.DeleteAsync($"{Root}/{stock.ItemA}");

        Assert.Equal(HttpStatusCode.OK, unused.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withStock.StatusCode);
    }

    [Fact]
    public async Task Destroy_KeepsAnItemWithMovements()
    {
        var world = await factory.SeedInventoryWorldAsync("Itm");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.AddConsumptionAsync(world.Tenant, stock.ItemB, stock.Bin, 5m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.DeleteAsync($"{Root}/{stock.ItemB}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Items_AreTenantScoped_AndNeedTheModuleAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("Itm");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("Itm");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var write = await reader.PostAsJsonAsync(Root, new { sku = "X" });
        using var readDenied = await denied.GetAtAsync(Root);
        using var anonymousRead = await anonymous.GetAtAsync(Root);
        using var foreignShow = await stranger.GetAtAsync($"{Root}/{stock.ItemA}");
        using var foreignList = await stranger.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readDenied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Empty((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    private async Task<Guid> CategoryAsync(Guid tenant) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var category = new StockItemCategory("CAT-" + Guid.NewGuid().ToString("N")[..8], "Extra");
            category.AssignTenant(tenant);
            _ = ctx.StockItemCategories.Add(category);
            _ = await ctx.SaveChangesAsync();
            return category.Id;
        });

    private async Task<Guid> CategoryOfAsync(Guid item) =>
        await factory.InGlobalScopeAsync(async ctx => (await ctx.StockItems.IgnoreQueryFilters().AsNoTracking().SingleAsync(i => i.Id == item)).CategoryId);
}
