// <copyright file="InventoryLabelsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed partial class InventoryLabelsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Presets = InventoryTestSupport.Root + "/labels/presets";
    private const string Print = InventoryTestSupport.Root + "/labels/print";

    private const string CustomPresets = """
        {
          "default_preset": "mine",
          "custom_presets": {
            "mine": {
              "name": "My sheet",
              "page_width_mm": 100, "page_height_mm": 100,
              "margin_top_mm": 5, "margin_right_mm": 5, "margin_bottom_mm": 5, "margin_left_mm": 5,
              "rows": 2, "cols": 2, "label_width_mm": 40, "label_height_mm": 40, "gap_x_mm": 5, "gap_y_mm": 5,
              "defaults": { "show_price": false, "barcode_type": "qrcode", "font_size_pt": 9, "show_name": true, "show_sku": false, "show_barcode": true, "price_includes_tax": false }
            },
            "thermal_50x30": { "name": "Cannot override a system preset" },
            "broken": "not an object"
          }
        }
        """;

    [Fact]
    public async Task Presets_ListTheFactoryAndTheCustomPresetsOfTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Labels");
        await factory.SetLabelPreferencesAsync(world.Tenant, CustomPresets);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Presets);
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["a4_3x8_65x33", "a4_2x7_105x42", "thermal_50x30", "thermal_60x40", "mine"], rows.Select(r => r.GetProperty("key").GetString()));
        Assert.Equal([true, true, true, true, false], rows.Select(r => r.GetProperty("system").GetBoolean()));
        Assert.Equal(["mine"], rows.Where(r => r.GetProperty("default").GetBoolean()).Select(r => r.GetProperty("key").GetString()));
        var first = rows[0].GetProperty("geometry");
        Assert.Equal(210m, first.GetProperty("page_width_mm").AsDecimal());
        Assert.Equal(13.3m, first.GetProperty("margin_top_mm").AsDecimal());
        Assert.Equal(8, first.GetProperty("rows").GetInt32());
        Assert.Equal(3, first.GetProperty("cols").GetInt32());
        Assert.Equal(33.8m, first.GetProperty("label_height_mm").AsDecimal());
        Assert.Equal(0, first.GetProperty("start_offset").GetInt32());
        Assert.Equal("My sheet", rows[4].GetProperty("name").GetString());
        Assert.Equal(5m, rows[4].GetProperty("geometry").GetProperty("gap_x_mm").AsDecimal());
    }

    [Fact]
    public async Task Presets_WithoutPreferences_ListOnlyTheFactoryPresets()
    {
        var world = await factory.SeedInventoryWorldAsync("Labels");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Presets);
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();

        Assert.Equal(4, rows.Length);
        Assert.DoesNotContain(rows, r => r.GetProperty("default").GetBoolean());
    }

    [Fact]
    public async Task Print_RendersAPdfSheet()
    {
        var world = await factory.SeedInventoryWorldAsync("Labels");
        var shirt = await factory.AddProductAsync(world.Tenant, "SHIRT", "Blue shirt with a very long name that has to wrap on several lines", 19.99m, "4006381333931");
        var cap = await factory.AddProductAsync(world.Tenant, "CAP", "Cap", 5m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Print, new
        {
            preset = "a4_3x8_65x33",
            items = new object[] { new { product_id = shirt, quantity = 3 }, new { product_id = cap, quantity = 30 }, new { product_id = shirt, quantity = 1 } },
            content_options = new { barcode_type = "ean13" },
        });
        var pdf = Encoding.Latin1.GetString(await response.Content.ReadAsByteArrayAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal("attachment", response.Content.Headers.ContentDisposition!.DispositionType);
        Assert.Matches("^Labels-\\d{8}-\\d{6}\\.pdf$", response.Content.Headers.ContentDisposition.FileName!.Trim('"'));
        Assert.StartsWith("%PDF-1.4", pdf, StringComparison.Ordinal);
        Assert.EndsWith("%%EOF\n", pdf, StringComparison.Ordinal);
        Assert.Equal(2, PageCount().Matches(pdf).Count);
        Assert.Contains("(SKU: SHIRT)", pdf, StringComparison.Ordinal);
        Assert.Contains("(21.61 CHF", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Print_InlineShowsThePdfInTheBrowser_AndTheStartOffsetSkipsCells()
    {
        var world = await factory.SeedInventoryWorldAsync("Labels");
        var product = await factory.AddProductAsync(world.Tenant, "OFF");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { preset = "a4_3x8_65x33", start_offset = 23, items = new[] { new { product_id = product, quantity = 2 } } };

        using var inline = await client.PostAsJsonAsync(Print + "?inline=1", body);
        using var download = await client.PostAsJsonAsync(Print + "?inline=0", body);
        var pdf = Encoding.Latin1.GetString(await inline.Content.ReadAsByteArrayAsync());

        Assert.Equal("inline", inline.Content.Headers.ContentDisposition!.DispositionType);
        Assert.Equal("attachment", download.Content.Headers.ContentDisposition!.DispositionType);
        Assert.Equal(2, PageCount().Matches(pdf).Count);
    }

    [Fact]
    public async Task Print_UsesACustomLayoutOrACustomPresetWithItsDefaults()
    {
        var world = await factory.SeedInventoryWorldAsync("Labels");
        await factory.SetLabelPreferencesAsync(world.Tenant, CustomPresets);
        var product = await factory.AddProductAsync(world.Tenant, "CUS", "Custom", 10m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var items = new[] { new { product_id = product, quantity = 5 } };

        using var fallbackToDefault = await client.PostAsJsonAsync(Print, new { items });
        using var byKey = await client.PostAsJsonAsync(Print, new { preset = "mine", items, content_options = new { show_price = true, show_sku = true } });
        using var custom = await client.PostAsJsonAsync(Print, new
        {
            layout_mode = "custom",
            layout = new
            {
                page_width_mm = 100,
                page_height_mm = 50,
                margin_top_mm = 0,
                margin_right_mm = 0,
                margin_bottom_mm = 0,
                margin_left_mm = 0,
                rows = 1,
                cols = 2,
                label_width_mm = 50,
                label_height_mm = 50,
                gap_x_mm = 0,
                gap_y_mm = 0,
            },
            items,
            content_options = new { show_barcode = false, show_name = false, show_sku = false, show_price = true, price_includes_tax = false },
        });

        var defaultPdf = Encoding.Latin1.GetString(await fallbackToDefault.Content.ReadAsByteArrayAsync());
        var keyPdf = Encoding.Latin1.GetString(await byKey.Content.ReadAsByteArrayAsync());
        var customPdf = Encoding.Latin1.GetString(await custom.Content.ReadAsByteArrayAsync());
        Assert.Equal(HttpStatusCode.OK, fallbackToDefault.StatusCode);
        Assert.Equal(2, PageCount().Matches(defaultPdf).Count);
        Assert.DoesNotContain("SKU:", defaultPdf, StringComparison.Ordinal);
        Assert.Contains("SKU: CUS", keyPdf, StringComparison.Ordinal);
        Assert.Contains("(10.00 CHF", keyPdf, StringComparison.Ordinal);
        Assert.Equal(3, PageCount().Matches(customPdf).Count);
        Assert.Contains("(10.00 CHF", customPdf, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Print_EncodesGlobalProducts_AndAllBarcodeTypes()
    {
        var world = await factory.SeedInventoryWorldAsync("Labels");
        var global = await factory.AddProductAsync(tenantId: null, "GLB", "Global");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var type in new[] { "ean13", "code128", "qrcode" })
        {
            var body = new { preset = "thermal_50x30", items = new[] { new { product_id = global, quantity = 1 } }, content_options = new { barcode_type = type, show_name = false } };
            using var response = await client.PostAsJsonAsync(Print, body);
            if (type == "ean13")
            {
                Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
                var error = (await response.ReadJsonAsync()).GetProperty("errors").GetProperty("items.0.product_id")[0].GetString();
                Assert.Contains("GLB", error, StringComparison.Ordinal);
            }
            else
            {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }
    }

    [Fact]
    public async Task Print_RejectsInvalidRequests()
    {
        var world = await factory.SeedInventoryWorldAsync("Labels");
        var product = await factory.AddProductAsync(world.Tenant, "BAD");
        var foreign = await factory.AddProductAsync(world.Foreign, "FOR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ok = new[] { new { product_id = product, quantity = 1 } };

        using var noItems = await client.PostAsJsonAsync(Print, new { preset = "thermal_50x30" });
        using var emptyItems = await client.PostAsJsonAsync(Print, new { preset = "thermal_50x30", items = Array.Empty<object>() });
        using var tooManyItems = await client.PostAsJsonAsync(Print, new { preset = "thermal_50x30", items = Enumerable.Repeat(ok[0], 201) });
        using var badItems = await client.PostAsJsonAsync(Print, new { preset = "thermal_50x30", items = new object[] { new { quantity = 0 }, new { product_id = Guid.CreateVersion7(), quantity = 501 }, new { product_id = foreign, quantity = 1 }, new { product_id = "nope", quantity = "many" } } });
        using var noPreset = await client.PostAsJsonAsync(Print, new { items = ok });
        using var unknownPreset = await client.PostAsJsonAsync(Print, new { preset = "nope", items = ok });
        using var longPreset = await client.PostAsJsonAsync(Print, new { preset = new string('p', 51), items = ok });
        using var badMode = await client.PostAsJsonAsync(Print, new { layout_mode = "free", preset = "thermal_50x30", items = ok });
        using var customWithoutLayout = await client.PostAsJsonAsync(Print, new { layout_mode = "custom", items = ok });
        using var customBadLayout = await client.PostAsJsonAsync(Print, new { layout_mode = "custom", layout = new { page_width_mm = 5, rows = 0, cols = "x" }, items = ok });
        using var notFitting = await client.PostAsJsonAsync(Print, new { layout_mode = "custom", layout = Layout(rows: 5, labelHeight: 30), items = ok });
        using var negativeOffset = await client.PostAsJsonAsync(Print, new { preset = "thermal_50x30", start_offset = -1, items = ok });
        using var offsetTooLarge = await client.PostAsJsonAsync(Print, new { preset = "thermal_50x30", start_offset = 1, items = ok });
        using var tooManyLabels = await client.PostAsJsonAsync(Print, new { preset = "thermal_50x30", items = Enumerable.Range(0, 5).Select(_ => new { product_id = product, quantity = 500 }) });
        using var badOptions = await client.PostAsJsonAsync(Print, new { preset = "thermal_50x30", items = ok, content_options = new { barcode_type = "code39", font_size_pt = 3, show_name = "maybe" } });
        using var wrongShapes = await client.PostAsJsonAsync(Print, new { preset = "thermal_50x30", items = "all", layout = "wide", content_options = "plain", start_offset = "later" });

        foreach (var response in new[] { noItems, emptyItems, tooManyItems, tooManyLabels })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("items"));
        }

        var bad = await badItems.ReadJsonAsync();
        Assert.True(bad.HasError("items.0.product_id"));
        Assert.True(bad.HasError("items.0.quantity"));
        Assert.True(bad.HasError("items.1.quantity"));
        Assert.True(bad.HasError("items.2.product_id"));
        Assert.True(bad.HasError("items.3.product_id"));
        Assert.True(bad.HasError("items.3.quantity"));
        Assert.True((await noPreset.ReadJsonAsync()).HasError("preset"));
        Assert.True((await unknownPreset.ReadJsonAsync()).HasError("preset"));
        Assert.True((await longPreset.ReadJsonAsync()).HasError("preset"));
        Assert.True((await badMode.ReadJsonAsync()).HasError("layout_mode"));
        Assert.True((await customWithoutLayout.ReadJsonAsync()).HasError("layout"));
        var layout = await customBadLayout.ReadJsonAsync();
        Assert.True(layout.HasError("layout.page_width_mm"));
        Assert.True(layout.HasError("layout.rows"));
        Assert.True(layout.HasError("layout.cols"));
        Assert.True(layout.HasError("layout.margin_top_mm"));
        Assert.True((await notFitting.ReadJsonAsync()).HasError("layout"));
        Assert.True((await negativeOffset.ReadJsonAsync()).HasError("start_offset"));
        Assert.True((await offsetTooLarge.ReadJsonAsync()).HasError("start_offset"));
        var options = await badOptions.ReadJsonAsync();
        Assert.True(options.HasError("content_options.barcode_type"));
        Assert.True(options.HasError("content_options.font_size_pt"));
        Assert.True(options.HasError("content_options.show_name"));
        var shapes = await wrongShapes.ReadJsonAsync();
        Assert.True(shapes.HasError("items"));
        Assert.True(shapes.HasError("layout"));
        Assert.True(shapes.HasError("content_options"));
        Assert.True(shapes.HasError("start_offset"));
    }

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var presets = await anonymous.GetAtAsync(Presets);
        using var print = await anonymous.PostAsJsonAsync(Print, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, presets.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, print.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInventoryModule_IsDenied()
    {
        var world = await factory.SeedInventoryWorldAsync("Labels");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var presets = await denied.GetAtAsync(Presets);
        using var print = await denied.PostAsJsonAsync(Print, new { });

        foreach (var response in new[] { presets, print })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("module_access_denied", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task ReadOnlyRole_CanPrintLabels()
    {
        var world = await factory.SeedInventoryWorldAsync("Labels");
        var product = await factory.AddProductAsync(world.Tenant, "RDR");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var presets = await reader.GetAtAsync(Presets);
        using var print = await reader.PostAsJsonAsync(Print, new { preset = "thermal_50x30", items = new[] { new { product_id = product, quantity = 1 } } });

        Assert.Equal(HttpStatusCode.OK, presets.StatusCode);
        Assert.Equal(HttpStatusCode.OK, print.StatusCode);
    }

    private static object Layout(int rows, int labelHeight) => new
    {
        page_width_mm = 100,
        page_height_mm = 100,
        margin_top_mm = 0,
        margin_right_mm = 0,
        margin_bottom_mm = 0,
        margin_left_mm = 0,
        rows,
        cols = 1,
        label_width_mm = 100,
        label_height_mm = labelHeight,
        gap_x_mm = 0,
        gap_y_mm = 0,
    };

    [GeneratedRegex("/Type /Page /", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PageCount();
}
