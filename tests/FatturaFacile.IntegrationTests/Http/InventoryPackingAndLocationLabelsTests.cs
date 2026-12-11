// <copyright file="InventoryPackingAndLocationLabelsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryPackingAndLocationLabelsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Packing = InventoryTestSupport.Root + "/packing/calculate";
    private const string Locations = InventoryTestSupport.Root + "/labels/locations";

    [Fact]
    public async Task Calculate_PlansCartonsPalletsAndWeights_FromThePackagingDataOfTheItems()
    {
        var world = await factory.SeedInventoryWorldAsync("Pack");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var patched = await owner.PatchAsJsonAsync($"{InventoryTestSupport.Root}/items/{stock.ItemA}", new { units_per_carton = 12, cartons_per_pallet = 10, net_weight_kg = 0.5m, carton_tare_kg = 0.2m, pallet_tare_kg = 15m, volume_m3 = 0.001m });
        Assert.Equal(HttpStatusCode.OK, patched.StatusCode);

        using var response = await owner.PostAsJsonAsync(Packing, new { items = new object[] { new { stock_item_id = stock.ItemA, quantity = 250 }, new { stock_item_id = stock.ItemB, quantity = 3.5m } } });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var lines = data.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(2, lines.Count);
        Assert.Equal(12, lines[0].GetProperty("units_per_carton").GetInt32());
        Assert.Equal(21, lines[0].GetProperty("cartons").GetInt32());
        Assert.Equal(3, lines[0].GetProperty("pallets").GetInt32());
        Assert.Equal(125m, lines[0].GetProperty("net_weight_kg").GetDecimal());
        Assert.Equal(49.2m, lines[0].GetProperty("tare_weight_kg").GetDecimal());
        Assert.Equal(174.2m, lines[0].GetProperty("gross_weight_kg").GetDecimal());
        Assert.Equal(0.25m, lines[0].GetProperty("volume_m3").GetDecimal());
        Assert.Equal(JsonValueKind.Null, lines[1].GetProperty("units_per_carton").ValueKind);
        Assert.Equal(0, lines[1].GetProperty("cartons").GetInt32());
        Assert.Equal(0, lines[1].GetProperty("pallets").GetInt32());
        Assert.Equal(21, data.GetProperty("cartons").GetInt32());
        Assert.Equal(3, data.GetProperty("pallets").GetInt32());
        Assert.Equal(125m, data.GetProperty("net_weight_kg").GetDecimal());
        Assert.Equal(174.2m, data.GetProperty("gross_weight_kg").GetDecimal());
        Assert.Equal(0.25m, data.GetProperty("volume_m3").GetDecimal());
    }

    [Fact]
    public async Task Calculate_ValidatesTheBody_AndRefusesUnknownItems()
    {
        var world = await factory.SeedInventoryWorldAsync("Pack");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("Pack");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var none = await owner.PostAsJsonAsync(Packing, new { });
        using var empty = await owner.PostAsJsonAsync(Packing, new { items = Array.Empty<object>() });
        using var broken = await owner.PostAsJsonAsync(Packing, new { items = new object[] { new { }, new { stock_item_id = stock.ItemA, quantity = 0 } } });
        using var typed = await owner.PostAsJsonAsync(Packing, new { items = new object[] { new { stock_item_id = "x", quantity = "y" } } });
        using var unknown = await owner.PostAsJsonAsync(Packing, new { items = new object[] { new { stock_item_id = Guid.NewGuid(), quantity = 1 } } });
        using var foreignItem = await stranger.PostAsJsonAsync(Packing, new { items = new object[] { new { stock_item_id = stock.ItemA, quantity = 1 } } });
        using var deniedCalc = await denied.PostAsJsonAsync(Packing, new { items = new object[] { new { stock_item_id = stock.ItemA, quantity = 1 } } });
        using var anonymousCalc = await anonymous.PostAsJsonAsync(Packing, new { items = new object[] { new { stock_item_id = stock.ItemA, quantity = 1 } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.True((await none.ReadJsonAsync()).GetProperty("errors").TryGetProperty("items", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = (await broken.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("items.0.stock_item_id", out _));
        Assert.True(errors.TryGetProperty("items.0.quantity", out _));
        Assert.True(errors.TryGetProperty("items.1.quantity", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignItem.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCalc.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousCalc.StatusCode);
    }

    [Fact]
    public async Task Locations_PrintsZplLabels_ForTheBinsInPathOrder()
    {
        var world = await factory.SeedInventoryWorldAsync("Loc");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Locations, new { bin_ids = new[] { stock.OtherBin, stock.Bin }, format = "zpl" });
        using var small = await owner.PostAsJsonAsync(Locations, new { bin_ids = new[] { stock.Bin }, format = "zpl", size = "50x25" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        var zpl = await response.Content.ReadAsStringAsync();
        Assert.Equal(2, zpl.Split("^XA", StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.Contains("^PW800\n^LL400\n", zpl, StringComparison.Ordinal);
        Assert.Contains("Z1 > A1 > R1 > B1^FS", zpl, StringComparison.Ordinal);
        Assert.True(zpl.IndexOf("R1 > B1^FS", StringComparison.Ordinal) < zpl.IndexOf("R1 > B2^FS", StringComparison.Ordinal));
        Assert.Contains("^BCN,", zpl, StringComparison.Ordinal);
        Assert.Contains("^BQN,2,", zpl, StringComparison.Ordinal);
        var smallZpl = await small.Content.ReadAsStringAsync();
        Assert.Contains("^PW400\n^LL200\n", smallZpl, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Locations_ValidatesTheBody_AndRefusesPdf()
    {
        var world = await factory.SeedInventoryWorldAsync("Loc");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("Loc");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var none = await owner.PostAsJsonAsync(Locations, new { });
        using var broken = await owner.PostAsJsonAsync(Locations, new { bin_ids = new[] { "nope", Guid.NewGuid().ToString() }, format = "docx", size = "10x10" });
        using var tooMany = await owner.PostAsJsonAsync(Locations, new { bin_ids = Enumerable.Range(0, 501).Select(_ => stock.Bin).ToArray(), format = "zpl" });
        using var pdf = await owner.PostAsJsonAsync(Locations, new { bin_ids = new[] { stock.Bin }, format = "pdf" });
        using var foreignBins = await stranger.PostAsJsonAsync(Locations, new { bin_ids = new[] { stock.Bin }, format = "zpl" });
        using var deniedPrint = await denied.PostAsJsonAsync(Locations, new { bin_ids = new[] { stock.Bin }, format = "zpl" });

        var errors = (await none.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("bin_ids", out _));
        Assert.True(errors.TryGetProperty("format", out _));
        var brokenErrors = (await broken.ReadJsonAsync()).GetProperty("errors");
        Assert.True(brokenErrors.TryGetProperty("bin_ids.0", out _));
        Assert.True(brokenErrors.TryGetProperty("bin_ids.1", out _));
        Assert.True(brokenErrors.TryGetProperty("format", out _));
        Assert.True(brokenErrors.TryGetProperty("size", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, pdf.StatusCode);
        Assert.Equal("inventory_pdf_unavailable", (await pdf.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignBins.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPrint.StatusCode);
    }
}
