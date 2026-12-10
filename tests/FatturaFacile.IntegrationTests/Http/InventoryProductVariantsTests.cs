// <copyright file="InventoryProductVariantsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryProductVariantsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Products = InventoryTestSupport.Root + "/products";

    [Fact]
    public async Task Crud_FollowsTheLaravelContract()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "TSHIRT");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync($"{Products}/{parent}/variants", new
        {
            attributes = new { size = " M ", color = "Red" },
            price = 25.5,
            barcode = "123456",
            min_stock = 2,
        });
        var createdBody = await created.ReadJsonAsync();
        var data = createdBody.GetProperty("data");
        var id = data.Id();
        await factory.AddStockMovementAsync(world.Tenant, Guid.Parse(id), "in", 10m);
        await factory.AddStockMovementAsync(world.Tenant, Guid.Parse(id), "out", 3m);
        using var shown = await client.GetAtAsync($"{Products}/variants/{id}");
        using var listed = await client.GetAtAsync($"{Products}/{parent}/variants");
        using var updated = await client.PutAsJsonAsync($"{Products}/variants/{id}", new
        {
            sku = "TS-L",
            price = 30,
            attributes = new { size = "L", discontinue_on_zero_stock = true },
            is_active = false,
            barcode = (string?)null,
            min_stock = (decimal?)null,
        });
        using var deleted = await client.DeleteAtAsync($"{Products}/variants/{id}");
        using var gone = await client.GetAtAsync($"{Products}/variants/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Products}/variants/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.Equal("TSHIRT-M-RED", data.GetProperty("sku").GetString());
        Assert.Equal("T-Shirt (size: M, color: Red)", data.GetProperty("name").GetString());
        Assert.Equal(parent.ToString(), data.GetProperty("parent_id").GetString());
        Assert.Equal(25.5m, data.GetProperty("price").AsDecimal());
        Assert.Equal(8m, data.GetProperty("cost_price").AsDecimal());
        Assert.Equal(8.1m, data.GetProperty("tax_rate").AsDecimal());
        Assert.Equal(2m, data.GetProperty("min_stock").AsDecimal());
        Assert.Equal("123456", data.GetProperty("barcode").GetString());
        Assert.Equal("M", data.GetProperty("attributes").GetProperty("size").GetString());
        Assert.False(data.GetProperty("discontinue_on_zero_stock").GetBoolean());
        Assert.True(data.GetProperty("track_inventory").GetBoolean());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.Equal(0m, data.GetProperty("stock").AsDecimal());

        var shownData = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(7m, shownData.GetProperty("stock").AsDecimal());
        var listedRows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(7m, Assert.Single(listedRows).GetProperty("stock").AsDecimal());

        var updatedData = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("TS-L", updatedData.GetProperty("sku").GetString());
        Assert.Equal(30m, updatedData.GetProperty("price").AsDecimal());
        Assert.Equal("T-Shirt (size: L)", updatedData.GetProperty("name").GetString());
        Assert.True(updatedData.GetProperty("discontinue_on_zero_stock").GetBoolean());
        Assert.False(updatedData.GetProperty("attributes").TryGetProperty("discontinue_on_zero_stock", out _));
        Assert.False(updatedData.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, updatedData.GetProperty("barcode").ValueKind);
        Assert.Equal(JsonValueKind.Null, updatedData.GetProperty("min_stock").ValueKind);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, deleted.StatusCode);
        Assert.True((await deleted.ReadJsonAsync()).HasError("variant"));
        Assert.Equal(HttpStatusCode.OK, gone.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesAVariantNothingRefersTo()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "DEL");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var variant = await client.CreateVariantAsync(parent, new { size = "S" });

        using var deleted = await client.DeleteAtAsync($"{Products}/variants/{variant.Id()}");
        using var gone = await client.GetAtAsync($"{Products}/variants/{variant.Id()}");
        using var again = await client.DeleteAtAsync($"{Products}/variants/{variant.Id()}");
        var recreated = await client.CreateVariantAsync(parent, new { size = "S" });

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await deleted.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal("DEL-S", recreated.GetProperty("sku").GetString());
    }

    [Fact]
    public async Task Index_ListsTheVariantsOrderedBySku_AndTheParentMustBeAProduct()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "ORD");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var second = await client.CreateVariantAsync(parent, new { size = "Z" });
        _ = await client.CreateVariantAsync(parent, new { size = "A" });

        using var list = await client.GetAtAsync($"{Products}/{parent}/variants");
        using var ofVariant = await client.GetAtAsync($"{Products}/{second.Id()}/variants");
        using var unknown = await client.GetAtAsync($"{Products}/{Guid.CreateVersion7()}/variants");
        using var createUnderVariant = await client.PostAsJsonAsync($"{Products}/{second.Id()}/variants", new { attributes = new { size = "Q" } });
        using var showParent = await client.GetAtAsync($"{Products}/variants/{parent}");

        Assert.Equal(["ORD-A", "ORD-Z"], (await list.ReadJsonAsync()).Strings("sku"));
        Assert.Equal(HttpStatusCode.NotFound, ofVariant.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, createUnderVariant.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, showParent.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutOptions_InheritsTheParentAndDefaultsTheFlags()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "inh", salePrice: 12.34567m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var variant = await client.CreateVariantAsync(parent, new { size = "S" }, new { discontinue_on_zero_stock = true, is_active = false, price = 0, min_stock = 0 });

        Assert.Equal("INH-S", variant.GetProperty("sku").GetString());
        Assert.Equal(0m, variant.GetProperty("price").AsDecimal());
        Assert.Equal(0m, variant.GetProperty("min_stock").AsDecimal());
        Assert.False(variant.GetProperty("is_active").GetBoolean());
        Assert.True(variant.GetProperty("discontinue_on_zero_stock").GetBoolean());
        var inherited = await client.CreateVariantAsync(parent, new { size = "M", discontinue_on_zero_stock = "yes" });
        Assert.Equal(12.3457m, inherited.GetProperty("price").AsDecimal());
        Assert.True(inherited.GetProperty("discontinue_on_zero_stock").GetBoolean());
        Assert.True(inherited.GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Create_RejectsInvalidAttributes()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "BAD");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Products}/{parent}/variants";
        _ = await client.CreateVariantAsync(parent, new { size = "M", color = "Red" });

        using var missing = await client.PostAsJsonAsync(path, new { });
        using var empty = await client.PostAsJsonAsync(path, new { attributes = new { } });
        using var notAnObject = await client.PostAsJsonAsync(path, new { attributes = "size" });
        using var onlyFlag = await client.PostAsJsonAsync(path, new { attributes = new { discontinue_on_zero_stock = true } });
        using var tooMany = await client.PostAsJsonAsync(path, new { attributes = new { a = "1", b = "2", c = "3", d = "4", e = "5", f = "6" } });
        using var blankValue = await client.PostAsJsonAsync(path, new { attributes = new { size = "  " } });
        using var boolValue = await client.PostAsJsonAsync(path, new { attributes = new { size = true } });
        using var longValue = await client.PostAsJsonAsync(path, new { attributes = new { size = new string('v', 101) } });
        using var blankName = await client.PostAsJsonAsync(path, new { attributes = new Dictionary<string, string> { [" "] = "x" } });
        using var longName = await client.PostAsJsonAsync(path, new { attributes = new Dictionary<string, string> { [new string('n', 51)] = "x" } });
        using var badFlag = await client.PostAsJsonAsync(path, new { attributes = new { size = "S", discontinue_on_zero_stock = "maybe" } });
        using var duplicate = await client.PostAsJsonAsync(path, new { attributes = new { COLOR = " red ", Size = "m" } });

        foreach (var response in new[] { missing, empty, notAnObject, onlyFlag, tooMany, blankName, longName, duplicate })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("attributes"));
        }

        Assert.True((await blankValue.ReadJsonAsync()).HasError("attributes.size"));
        Assert.True((await boolValue.ReadJsonAsync()).HasError("attributes.size"));
        Assert.True((await longValue.ReadJsonAsync()).HasError("attributes.size"));
        Assert.True((await badFlag.ReadJsonAsync()).HasError("attributes.discontinue_on_zero_stock"));
    }

    [Fact]
    public async Task Create_RejectsInvalidFields()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "FLD");
        _ = await factory.AddProductAsync(world.Tenant, "TAKEN");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Products}/{parent}/variants";
        var attributes = new { size = "XL" };

        using var taken = await client.PostAsJsonAsync(path, new { attributes, sku = "TAKEN" });
        using var longSku = await client.PostAsJsonAsync(path, new { attributes, sku = new string('s', 51) });
        using var longBarcode = await client.PostAsJsonAsync(path, new { attributes, barcode = new string('1', 51) });
        using var negativePrice = await client.PostAsJsonAsync(path, new { attributes, price = -1 });
        using var negativeStock = await client.PostAsJsonAsync(path, new { attributes, min_stock = -1 });
        using var nullActive = await client.PostAsJsonAsync(path, new { attributes, is_active = (bool?)null });
        using var nullFlag = await client.PostAsJsonAsync(path, new { attributes, discontinue_on_zero_stock = (bool?)null });
        using var wrongTypes = await client.PostAsJsonAsync(path, new { attributes, price = "cheap", is_active = "maybe", sku = 5 });

        Assert.True((await taken.ReadJsonAsync()).HasError("sku"));
        Assert.True((await longSku.ReadJsonAsync()).HasError("sku"));
        Assert.True((await longBarcode.ReadJsonAsync()).HasError("barcode"));
        Assert.True((await negativePrice.ReadJsonAsync()).HasError("price"));
        Assert.True((await negativeStock.ReadJsonAsync()).HasError("min_stock"));
        Assert.True((await nullActive.ReadJsonAsync()).HasError("is_active"));
        Assert.True((await nullFlag.ReadJsonAsync()).HasError("discontinue_on_zero_stock"));
        var typed = await wrongTypes.ReadJsonAsync();
        Assert.True(typed.HasError("price"));
        Assert.True(typed.HasError("is_active"));
        Assert.True(typed.HasError("sku"));
    }

    [Fact]
    public async Task Update_ValidatesAndKeepsTheUnchangedFields()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "UPD");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreateVariantAsync(parent, new { size = "S" });
        var second = await client.CreateVariantAsync(parent, new { size = "M" });
        var path = $"{Products}/variants/{first.Id()}";

        using var sameSku = await client.PutAsJsonAsync(path, new { sku = "UPD-S" });
        using var onlyFlag = await client.PutAsJsonAsync(path, new { discontinue_on_zero_stock = "1" });
        using var duplicateCombination = await client.PutAsJsonAsync(path, new { attributes = new { Size = "m" } });
        using var sameCombination = await client.PutAsJsonAsync(path, new { attributes = new { size = "S", color = "Blue" } });
        using var takenSku = await client.PutAsJsonAsync(path, new { sku = second.GetProperty("sku").GetString() });
        using var blankSku = await client.PutAsJsonAsync(path, new { sku = (string?)null });
        using var nullPrice = await client.PutAsJsonAsync(path, new { price = (decimal?)null });
        using var negativePrice = await client.PutAsJsonAsync(path, new { price = -2 });
        using var emptyAttributes = await client.PutAsJsonAsync(path, new { attributes = new { } });
        using var nullAttributes = await client.PutAsJsonAsync(path, new { attributes = (object?)null });
        using var nullActive = await client.PutAsJsonAsync(path, new { is_active = (bool?)null });
        using var nullFlag = await client.PutAsJsonAsync(path, new { discontinue_on_zero_stock = (bool?)null });
        using var invalidAttributes = await client.PutAsJsonAsync(path, new { attributes = new { size = string.Empty } });
        using var nothing = await client.PutAsJsonAsync(path, new { });
        using var unknown = await client.PutAsJsonAsync($"{Products}/variants/{Guid.CreateVersion7()}", new { price = 1 });

        Assert.Equal(HttpStatusCode.OK, sameSku.StatusCode);
        var flagged = (await onlyFlag.ReadJsonAsync()).GetProperty("data");
        Assert.True(flagged.GetProperty("discontinue_on_zero_stock").GetBoolean());
        Assert.Equal("S", flagged.GetProperty("attributes").GetProperty("size").GetString());
        Assert.Equal("UPD-S", flagged.GetProperty("sku").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicateCombination.StatusCode);
        Assert.True((await duplicateCombination.ReadJsonAsync()).HasError("attributes"));
        Assert.Equal(HttpStatusCode.OK, sameCombination.StatusCode);
        Assert.True((await takenSku.ReadJsonAsync()).HasError("sku"));
        Assert.True((await blankSku.ReadJsonAsync()).HasError("sku"));
        Assert.True((await nullPrice.ReadJsonAsync()).HasError("price"));
        Assert.True((await negativePrice.ReadJsonAsync()).HasError("price"));
        Assert.True((await emptyAttributes.ReadJsonAsync()).HasError("attributes"));
        Assert.True((await nullAttributes.ReadJsonAsync()).HasError("attributes"));
        Assert.True((await nullActive.ReadJsonAsync()).HasError("is_active"));
        Assert.True((await nullFlag.ReadJsonAsync()).HasError("discontinue_on_zero_stock"));
        Assert.True((await invalidAttributes.ReadJsonAsync()).HasError("attributes.size"));
        Assert.Equal(HttpStatusCode.OK, nothing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Generate_CreatesTheMissingCombinationsOfTheMatrix()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "GEN", salePrice: 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateVariantAsync(parent, new { size = "S", color = "Red" });
        var path = $"{Products}/{parent}/variants/generate";

        using var first = await client.PostAsJsonAsync(path, new
        {
            attributes = new { size = new[] { "S", "M" }, color = new[] { "Red", "Blue" } },
            price_modifier = new { type = "percent", value = 10 },
            min_stock = 3,
            discontinue_on_zero_stock = true,
        });
        using var again = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S", "M" }, color = new[] { "Red", "Blue" } } });
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");
        var againData = (await again.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(3, firstData.GetProperty("created_count").GetInt32());
        Assert.Equal(1, firstData.GetProperty("skipped_count").GetInt32());
        var created = firstData.GetProperty("created").EnumerateArray().ToArray();
        Assert.Equal(["GEN-S-BLUE", "GEN-M-RED", "GEN-M-BLUE"], created.Select(v => v.GetProperty("sku").GetString()));
        Assert.All(created, v => Assert.Equal(110m, v.GetProperty("price").AsDecimal()));
        Assert.All(created, v => Assert.Equal(3m, v.GetProperty("min_stock").AsDecimal()));
        Assert.All(created, v => Assert.True(v.GetProperty("discontinue_on_zero_stock").GetBoolean()));
        Assert.Equal(0, againData.GetProperty("created_count").GetInt32());
        Assert.Equal(4, againData.GetProperty("skipped_count").GetInt32());
        Assert.Empty(againData.GetProperty("created").EnumerateArray());
    }

    [Fact]
    public async Task Generate_SupportsSequentialSkusFixedModifiersAndBarcodes()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var sequential = await factory.AddProductAsync(world.Tenant, "SEQ", salePrice: 50m);
        var coded = await factory.AddProductAsync(world.Tenant, "COD");
        var plain = await factory.AddProductAsync(world.Tenant, "PLN");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var numbered = await client.PostAsJsonAsync($"{Products}/{sequential}/variants/generate", new
        {
            attributes = new { size = new[] { "S", "M" } },
            auto_generate_sku = false,
            price_modifier = new { type = "fixed", value = -5 },
        });
        using var ean = await client.PostAsJsonAsync($"{Products}/{coded}/variants/generate", new
        {
            attributes = new { size = new[] { "S", "M" } },
            generate_barcode = true,
        });
        using var code128 = await client.PostAsJsonAsync($"{Products}/{plain}/variants/generate", new
        {
            attributes = new { size = new[] { "S" } },
            generate_barcode = true,
            barcode_type = "code128",
        });

        var numberedRows = (await numbered.ReadJsonAsync()).GetProperty("data").GetProperty("created").EnumerateArray().ToArray();
        Assert.Equal(["SEQ-001", "SEQ-002"], numberedRows.Select(v => v.GetProperty("sku").GetString()));
        Assert.All(numberedRows, v => Assert.Equal(45m, v.GetProperty("price").AsDecimal()));
        var eanRows = (await ean.ReadJsonAsync()).GetProperty("data").GetProperty("created").EnumerateArray().ToArray();
        Assert.All(eanRows, v =>
        {
            var barcode = v.GetProperty("barcode").GetString()!;
            Assert.Equal(13, barcode.Length);
            Assert.StartsWith("2", barcode, StringComparison.Ordinal);
        });
        Assert.NotEqual(eanRows[0].GetProperty("barcode").GetString(), eanRows[1].GetProperty("barcode").GetString());
        var codeRow = Assert.Single((await code128.ReadJsonAsync()).GetProperty("data").GetProperty("created").EnumerateArray());
        Assert.Equal("PLN-S", codeRow.GetProperty("barcode").GetString());
    }

    [Fact]
    public async Task Generate_RejectsInvalidMatrices()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "MTX", salePrice: 10m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Products}/{parent}/variants/generate";
        var seven = new[] { "1", "2", "3", "4", "5", "6", "7" };

        using var missing = await client.PostAsJsonAsync(path, new { });
        using var empty = await client.PostAsJsonAsync(path, new { attributes = new { } });
        using var tooManyAttributes = await client.PostAsJsonAsync(path, new { attributes = new { a = new[] { "1" }, b = new[] { "1" }, c = new[] { "1" }, d = new[] { "1" }, e = new[] { "1" }, f = new[] { "1" } } });
        using var notAList = await client.PostAsJsonAsync(path, new { attributes = new { size = "S" } });
        using var emptyList = await client.PostAsJsonAsync(path, new { attributes = new { size = Array.Empty<string>() } });
        using var blankValue = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { " " } } });
        using var repeated = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S", " s " } } });
        using var flagName = await client.PostAsJsonAsync(path, new { attributes = new Dictionary<string, string[]> { ["discontinue_on_zero_stock"] = ["x"] } });
        using var tooManyCombinations = await client.PostAsJsonAsync(path, new { attributes = new { a = seven, b = seven, c = seven } });
        using var badModifier = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S" } }, price_modifier = new { type = "double", value = "x" } });
        using var missingModifierValue = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S" } }, price_modifier = new { type = "fixed" } });
        using var hugeModifier = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S" } }, price_modifier = new { type = "fixed", value = 2_000_000 } });
        using var tooLowPercent = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S" } }, price_modifier = new { type = "percent", value = -150 } });
        using var negativePrice = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S" } }, price_modifier = new { type = "fixed", value = -11 } });
        using var badBarcodeType = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S" } }, barcode_type = "qrcode" });
        using var negativeStock = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S" } }, min_stock = -1 });
        using var nullFlag = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S" } }, generate_barcode = (bool?)null });
        using var emptyModifier = await client.PostAsJsonAsync(path, new { attributes = new { size = new[] { "S" } }, price_modifier = new { } });
        using var unknown = await client.PostAsJsonAsync($"{Products}/{Guid.CreateVersion7()}/variants/generate", new { attributes = new { size = new[] { "S" } } });

        foreach (var response in new[] { missing, empty, tooManyAttributes, tooManyCombinations, flagName })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("attributes"));
        }

        foreach (var response in new[] { notAList, emptyList, blankValue, repeated })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("attributes.size"));
        }

        var modifier = await badModifier.ReadJsonAsync();
        Assert.True(modifier.HasError("price_modifier.type"));
        Assert.True(modifier.HasError("price_modifier.value"));
        Assert.True((await missingModifierValue.ReadJsonAsync()).HasError("price_modifier.value"));
        Assert.True((await hugeModifier.ReadJsonAsync()).HasError("price_modifier.value"));
        Assert.True((await tooLowPercent.ReadJsonAsync()).HasError("price_modifier.value"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negativePrice.StatusCode);
        Assert.True((await negativePrice.ReadJsonAsync()).HasError("price_modifier"));
        Assert.True((await badBarcodeType.ReadJsonAsync()).HasError("barcode_type"));
        Assert.True((await negativeStock.ReadJsonAsync()).HasError("min_stock"));
        Assert.True((await nullFlag.ReadJsonAsync()).HasError("generate_barcode"));
        Assert.Equal(HttpStatusCode.Created, emptyModifier.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Delete_RefusesAVariantThatIsStillReferenced()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "REF");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var variant = await client.CreateVariantAsync(parent, new { size = "S" });
        await factory.AddStockMovementAsync(world.Tenant, Guid.Parse(variant.Id()), "in", 1m);

        using var refused = await client.DeleteAtAsync($"{Products}/variants/{variant.Id()}");
        using var stillThere = await client.GetAtAsync($"{Products}/variants/{variant.Id()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, stillThere.StatusCode);
    }

    [Fact]
    public async Task ForeignProducts_AreInvisible_AndGlobalProductsAreShared()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var foreignParent = await factory.AddProductAsync(world.Foreign, "FOREIGN");
        var global = await factory.AddProductAsync(tenantId: null, "GLOBAL");
        var foreignVariant = await factory.InGlobalScopeAsync(async ctx =>
        {
            var parent = await ctx.CatalogProducts.IgnoreQueryFilters().FirstAsync(p => p.Id == foreignParent);
            var variant = FatturaFacile.Domain.Catalog.CatalogProduct.CreateVariant(parent, "FOREIGN-X", "Foreign (x)", 1m, new Dictionary<string, string> { ["x"] = "1" }, discontinueOnZeroStock: false);
            variant.AssignTenant(world.Foreign);
            _ = ctx.CatalogProducts.Add(variant);
            _ = await ctx.SaveChangesAsync();
            return variant.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var list = await client.GetAtAsync($"{Products}/{foreignParent}/variants");
        using var create = await client.PostAsJsonAsync($"{Products}/{foreignParent}/variants", new { attributes = new { size = "S" } });
        using var generate = await client.PostAsJsonAsync($"{Products}/{foreignParent}/variants/generate", new { attributes = new { size = new[] { "S" } } });
        using var show = await client.GetAtAsync($"{Products}/variants/{foreignVariant}");
        using var update = await client.PutAsJsonAsync($"{Products}/variants/{foreignVariant}", new { price = 1 });
        using var delete = await client.DeleteAtAsync($"{Products}/variants/{foreignVariant}");
        var shared = await client.CreateVariantAsync(global, new { size = "S" });

        foreach (var response in new[] { list, create, generate, show, update, delete })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal("GLOBAL-S", shared.GetProperty("sku").GetString());
    }

    [Fact]
    public async Task SameSku_IsAllowedInAnotherTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var other = await factory.SeedInventoryWorldAsync("Variants");
        var mine = await factory.AddProductAsync(world.Tenant, "SHARED");
        var theirs = await factory.AddProductAsync(other.Tenant, "SHARED");
        using var first = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var second = await factory.CreateBearerClientAsync(other.OwnerEmail);

        var a = await first.CreateVariantAsync(mine, new { size = "S" }, new { sku = "SAME" });
        var b = await second.CreateVariantAsync(theirs, new { size = "S" }, new { sku = "SAME" });

        Assert.Equal("SAME", a.GetProperty("sku").GetString());
        Assert.Equal("SAME", b.GetProperty("sku").GetString());
    }

    [Fact]
    public async Task Create_WithIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "IDEM");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "variant-" + Guid.NewGuid().ToString("N");
        var body = new { attributes = new { size = "S" } };

        using var first = await client.PostIdempotentAsync($"{Products}/{parent}/variants", body, key);
        using var replay = await client.PostIdempotentAsync($"{Products}/{parent}/variants", body, key);
        using var reused = await client.PostIdempotentAsync($"{Products}/{parent}/variants", new { attributes = new { size = "M" } }, key);
        using var generated = await client.PostIdempotentAsync($"{Products}/{parent}/variants/generate", new { attributes = new { size = new[] { "L" } } }, key + "-g");
        using var generatedReplay = await client.PostIdempotentAsync($"{Products}/{parent}/variants/generate", new { attributes = new { size = new[] { "L" } } }, key + "-g");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal("idempotency_key_reused", (await reused.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, generated.StatusCode);
        Assert.Equal("true", generatedReplay.Headers.GetValues("Idempotent-Replayed").Single());
    }

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        foreach (var response in new[]
        {
            await anonymous.GetAtAsync($"{Products}/{id}/variants"),
            await anonymous.PostAsJsonAsync($"{Products}/{id}/variants", new { }),
            await anonymous.PostAsJsonAsync($"{Products}/{id}/variants/generate", new { }),
            await anonymous.GetAtAsync($"{Products}/variants/{id}"),
            await anonymous.PutAsJsonAsync($"{Products}/variants/{id}", new { }),
            await anonymous.DeleteAtAsync($"{Products}/variants/{id}"),
        })
        {
            using (response)
            {
                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
        }
    }

    [Fact]
    public async Task UserWithoutTheInventoryModule_IsDenied()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var id = Guid.CreateVersion7();

        foreach (var response in new[]
        {
            await denied.GetAtAsync($"{Products}/{id}/variants"),
            await denied.PostAsJsonAsync($"{Products}/{id}/variants", new { }),
            await denied.PostAsJsonAsync($"{Products}/{id}/variants/generate", new { }),
            await denied.GetAtAsync($"{Products}/variants/{id}"),
            await denied.PutAsJsonAsync($"{Products}/variants/{id}", new { }),
            await denied.DeleteAtAsync($"{Products}/variants/{id}"),
        })
        {
            using (response)
            {
                Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
                Assert.Equal("module_access_denied", (await response.ReadJsonAsync()).GetProperty("code").GetString());
            }
        }
    }

    [Fact]
    public async Task ReadOnlyRole_CanReadButNotWrite()
    {
        var world = await factory.SeedInventoryWorldAsync("Variants");
        var parent = await factory.AddProductAsync(world.Tenant, "RO");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var variant = await owner.CreateVariantAsync(parent, new { size = "S" });
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync($"{Products}/{parent}/variants");
        using var show = await reader.GetAtAsync($"{Products}/variants/{variant.Id()}");
        using var store = await reader.PostAsJsonAsync($"{Products}/{parent}/variants", new { attributes = new { size = "M" } });
        using var generate = await reader.PostAsJsonAsync($"{Products}/{parent}/variants/generate", new { attributes = new { size = new[] { "M" } } });
        using var update = await reader.PutAsJsonAsync($"{Products}/variants/{variant.Id()}", new { price = 1 });
        using var delete = await reader.DeleteAtAsync($"{Products}/variants/{variant.Id()}");

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        foreach (var response in new[] { store, generate, update, delete })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("read_only_access", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var store = await client.PostAsJsonAsync($"{Products}/{id}/variants", new { });
        using var update = await client.PutAsJsonAsync($"{Products}/variants/{id}", new { });
        using var delete = await client.DeleteAtAsync($"{Products}/variants/{id}");

        Assert.Equal(419, (int)store.StatusCode);
        Assert.Equal(419, (int)update.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
    }
}
