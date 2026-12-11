// <copyright file="InventoryBarcodeLabelTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryBarcodeLabelTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Url = InventoryTestSupport.Root + "/labels/barcode";

    [Fact]
    public async Task Barcode_RendersAnItemAsEan13Svg_AndPng()
    {
        var world = await factory.SeedInventoryWorldAsync("Lbl");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var svg = await reader.PostAsJsonAsync(Url, new { target = "item", id = stock.ItemA, symbology = "ean13" });
        using var png = await reader.PostAsJsonAsync(Url, new { target = "item", id = stock.ItemA, symbology = "ean13", format = "png" });

        Assert.Equal(HttpStatusCode.OK, svg.StatusCode);
        var label = (await svg.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("4006381333931", label.GetProperty("value").GetString());
        Assert.Equal("svg", label.GetProperty("format").GetString());
        Assert.StartsWith("<svg", label.GetProperty("content").GetString(), StringComparison.Ordinal);
        var image = (await png.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("png", image.GetProperty("format").GetString());
        Assert.Equal(0x89, Convert.FromBase64String(image.GetProperty("content").GetString()!)[0]);
    }

    [Fact]
    public async Task Barcode_PrintsTheCodeOfALotASerialAndABin()
    {
        var world = await factory.SeedInventoryWorldAsync("Lbl");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var serial = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new StockSerialNumber(stock.ItemA, "SER-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant());
            row.AssignTenant(world.Tenant);
            _ = ctx.StockSerialNumbers.Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var lot = await reader.PostAsJsonAsync(Url, new { target = "lot", id = stock.Lot, symbology = "code39" });
        using var number = await reader.PostAsJsonAsync(Url, new { target = "serial", id = serial, symbology = "code39" });
        using var bin = await reader.PostAsJsonAsync(Url, new { target = "bin", id = stock.Bin, symbology = "code39" });
        using var custom = await reader.PostAsJsonAsync(Url, new { target = "item", id = stock.ItemB, symbology = "code39" });

        Assert.Equal(HttpStatusCode.OK, lot.StatusCode);
        Assert.StartsWith("LOT-", (await lot.ReadJsonAsync()).GetProperty("data").GetProperty("value").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("SER-", (await number.ReadJsonAsync()).GetProperty("data").GetProperty("value").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("BIN-", (await bin.ReadJsonAsync()).GetProperty("data").GetProperty("value").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("SKU-B-", (await custom.ReadJsonAsync()).GetProperty("data").GetProperty("value").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Barcode_RefusesWhatItCannotPrint()
    {
        var world = await factory.SeedInventoryWorldAsync("Lbl");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("Lbl");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var noEan = await reader.PostAsJsonAsync(Url, new { target = "item", id = stock.ItemB, symbology = "ean13" });
        using var badEan = await reader.PostAsJsonAsync(Url, new { target = "lot", id = stock.Lot, symbology = "ean13" });
        using var empty = await reader.PostAsJsonAsync(Url, new { });
        using var badTarget = await reader.PostAsJsonAsync(Url, new { target = "pallet", id = stock.ItemA, symbology = "ean13" });
        using var badSymbology = await reader.PostAsJsonAsync(Url, new { target = "item", id = stock.ItemA, symbology = "qrcode" });
        using var badFormat = await reader.PostAsJsonAsync(Url, new { target = "item", id = stock.ItemA, symbology = "ean13", format = "gif" });
        using var badId = await reader.PostAsJsonAsync(Url, new { target = "item", id = "nope", symbology = "ean13" });
        using var unknownItem = await reader.PostAsJsonAsync(Url, new { target = "item", id = Guid.NewGuid(), symbology = "ean13" });
        using var unknownLot = await reader.PostAsJsonAsync(Url, new { target = "lot", id = Guid.NewGuid(), symbology = "code39" });
        using var unknownSerial = await reader.PostAsJsonAsync(Url, new { target = "serial", id = Guid.NewGuid(), symbology = "code39" });
        using var unknownBin = await reader.PostAsJsonAsync(Url, new { target = "bin", id = Guid.NewGuid(), symbology = "code39" });
        using var package = await reader.PostAsJsonAsync(Url, new { target = "package", id = Guid.NewGuid(), symbology = "code39" });
        using var foreignItem = await stranger.PostAsJsonAsync(Url, new { target = "item", id = stock.ItemA, symbology = "ean13" });
        using var forbidden = await denied.PostAsJsonAsync(Url, new { target = "item", id = stock.ItemA, symbology = "ean13" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noEan.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badEan.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTarget.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSymbology.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badId.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownItem.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownLot.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownSerial.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownBin.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, package.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignItem.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }
}
