// <copyright file="LabelRegistryAndResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Labels;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class LabelRegistryAndResolverTests
{
    private const string Labels = "{\"default_preset\":\"mine\",\"custom_presets\":{"
        + "\"mine\":{\"name\":\"My sheet\",\"page_width_mm\":100,\"page_height_mm\":100,\"margin_top_mm\":5,\"margin_right_mm\":5,\"margin_bottom_mm\":5,\"margin_left_mm\":5,"
        + "\"rows\":2,\"cols\":2,\"label_width_mm\":40,\"label_height_mm\":40,\"gap_x_mm\":5,\"gap_y_mm\":5,"
        + "\"defaults\":{\"show_name\":false,\"show_sku\":true,\"show_price\":false,\"price_includes_tax\":false,\"show_barcode\":true,\"barcode_type\":\"qrcode\",\"font_size_pt\":9}},"
        + "\"nameless\":{\"page_width_mm\":50,\"page_height_mm\":30,\"rows\":1,\"cols\":1,\"label_width_mm\":50,\"label_height_mm\":30,\"defaults\":\"none\"},"
        + "\"thermal_50x30\":{\"name\":\"Cannot override a system preset\"},"
        + "\"broken\":\"not an object\"}}";

    [Fact]
    public async Task Registry_ListsSystemAndCustomPresetsAndMarksTheDefault()
    {
        var rig = new Rig(Labels);

        var presets = await rig.Registry.ListAsync(CancellationToken.None);

        Assert.Equal(["a4_3x8_65x33", "a4_2x7_105x42", "thermal_50x30", "thermal_60x40", "mine", "nameless"], presets.Select(p => p.Key));
        Assert.Equal(["mine"], presets.Where(p => p.Default).Select(p => p.Key));
        Assert.Equal([true, true, true, true, false, false], presets.Select(p => p.System));
        Assert.Equal("nameless", presets[5].Name);
        Assert.Equal("Thermal roll label 50 x 30 mm", presets[2].Name);
        Assert.Equal(2, presets[4].Geometry.Rows);
    }

    [Fact]
    public async Task Registry_FindReadsTheCustomDefaults()
    {
        var rig = new Rig(Labels);

        var mine = await rig.Registry.FindAsync("mine", CancellationToken.None);
        var nameless = await rig.Registry.FindAsync("nameless", CancellationToken.None);

        Assert.Equal("qrcode", mine!.Defaults!.BarcodeType);
        Assert.False(mine.Defaults.ShowName);
        Assert.False(mine.Defaults.PriceIncludesTax);
        Assert.Equal(9m, mine.Defaults.FontSizePt);
        Assert.Null(nameless!.Defaults);
        Assert.Null(await rig.Registry.FindAsync("missing", CancellationToken.None));
        Assert.NotNull(await rig.Registry.FindAsync("thermal_60x40", CancellationToken.None));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"default_preset\":\"\"}")]
    [InlineData(/*lang=json,strict*/ "{\"default_preset\":5}")]
    [InlineData(/*lang=json,strict*/ "{\"custom_presets\":[]}")]
    [InlineData("{}")]
    public async Task Registry_WithoutADefaultOrCustomPresets_ListsOnlyTheFactoryOnes(string labels)
    {
        var rig = new Rig(labels);

        var presets = await rig.Registry.ListAsync(CancellationToken.None);

        Assert.Equal(4, presets.Count);
        Assert.DoesNotContain(presets, p => p.Default);
        Assert.Null(await rig.Registry.DefaultKeyAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Registry_WithoutTenantOrPreferences_ListsOnlyTheFactoryPresets()
    {
        var noTenant = new Rig(labels: null, hasTenant: false);
        var unknownTenant = new Rig(Labels, tenantKnown: false);
        var noPreferences = new Rig(labels: null);

        Assert.Equal(4, (await noTenant.Registry.ListAsync(CancellationToken.None)).Count);
        Assert.Equal(4, (await unknownTenant.Registry.ListAsync(CancellationToken.None)).Count);
        Assert.Equal(4, (await noPreferences.Registry.ListAsync(CancellationToken.None)).Count);
    }

    [Fact]
    public async Task ListHandler_ReturnsTheRegistryList()
    {
        var rig = new Rig(Labels);
        var handler = new ListLabelPresetsQueryHandler(rig.Registry);

        var presets = await handler.Handle(new ListLabelPresetsQuery(), CancellationToken.None);

        Assert.Equal(6, presets.Count);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Resolver_UsesTheRequestedPresetOrTheDefault()
    {
        var rig = new Rig(Labels);

        var requested = await rig.Resolver.ResolveAsync(new PrintLabelsCommand { Preset = Opt<string?>("thermal_50x30"), StartOffset = Opt<int?>(0), Items = Items(2) }, CancellationToken.None);
        var byDefault = await rig.Resolver.ResolveAsync(new PrintLabelsCommand { Items = Items(1) }, CancellationToken.None);

        Assert.Empty(requested.Failures);
        Assert.Equal(1, requested.Config!.LabelsPerPage);
        Assert.Equal(7m, requested.PresetDefaults!.FontSizePt);
        Assert.Empty(byDefault.Failures);
        Assert.Equal(4, byDefault.Config!.LabelsPerPage);
        Assert.Equal("qrcode", byDefault.PresetDefaults!.BarcodeType);
    }

    [Fact]
    public async Task Resolver_AppliesTheStartOffset()
    {
        var rig = new Rig(Labels);

        var result = await rig.Resolver.ResolveAsync(new PrintLabelsCommand { Preset = Opt<string?>("mine"), StartOffset = Opt<int?>(3) }, CancellationToken.None);

        Assert.Equal(3, result.Config!.StartOffset);
        Assert.Empty(result.Failures);
    }

    [Fact]
    public async Task Resolver_ReportsMissingAndUnknownPresets()
    {
        var withoutDefault = new Rig(labels: null);
        var rig = new Rig(Labels);

        var missing = await withoutDefault.Resolver.ResolveAsync(new PrintLabelsCommand(), CancellationToken.None);
        var unknown = await rig.Resolver.ResolveAsync(new PrintLabelsCommand { Preset = Opt<string?>("nope") }, CancellationToken.None);

        Assert.Null(missing.Config);
        Assert.Equal("preset", missing.Failures[0].Key);
        Assert.Null(unknown.Config);
        Assert.Contains("nope", unknown.Failures[0].Value, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Resolver_ChecksTheCustomLayoutTheOffsetAndTheTotal()
    {
        var rig = new Rig(Labels);
        var fits = new LabelLayoutInput(100m, 100m, 5m, 5m, 5m, 5m, 2, 2, 40m, 40m, 5m, 5m);
        var tooBig = fits with { LabelWidthMm = 90m };

        var good = await rig.Resolver.ResolveAsync(new PrintLabelsCommand { LayoutMode = Opt<string?>("custom"), Layout = Opt<LabelLayoutInput?>(fits) }, CancellationToken.None);
        var oversize = await rig.Resolver.ResolveAsync(new PrintLabelsCommand { LayoutMode = Opt<string?>("custom"), Layout = Opt<LabelLayoutInput?>(tooBig) }, CancellationToken.None);
        var empty = await rig.Resolver.ResolveAsync(new PrintLabelsCommand { LayoutMode = Opt<string?>("custom") }, CancellationToken.None);
        var offset = await rig.Resolver.ResolveAsync(new PrintLabelsCommand { LayoutMode = Opt<string?>("custom"), Layout = Opt<LabelLayoutInput?>(fits), StartOffset = Opt<int?>(4) }, CancellationToken.None);
        var total = await rig.Resolver.ResolveAsync(new PrintLabelsCommand { Preset = Opt<string?>("mine"), Items = Items(LabelPresetCatalog.MaxLabelsPerRequest + 1) }, CancellationToken.None);

        Assert.Empty(good.Failures);
        Assert.Equal("layout", Assert.Single(oversize.Failures).Key);
        Assert.Equal(["layout", "start_offset"], empty.Failures.Select(f => f.Key));
        Assert.Equal("start_offset", Assert.Single(offset.Failures).Key);
        Assert.Equal("items", Assert.Single(total.Failures).Key);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await rig.Resolver.ResolveAsync(null!, CancellationToken.None));
    }

    [Fact]
    public void LayoutInput_ConvertsToAConfigWithZeroDefaults()
    {
        var empty = new LabelLayoutInput(null, null, null, null, null, null, null, null, null, null, null, null).ToConfig(2);
        var full = new LabelLayoutInput(1m, 2m, 3m, 4m, 5m, 6m, 7, 8, 9m, 10m, 11m, 12m).ToConfig(0);

        Assert.Equal(0m, empty.PageWidthMm);
        Assert.Equal(2, empty.StartOffset);
        Assert.Equal(56, full.LabelsPerPage);
        Assert.Equal(12m, full.GapYMm);
    }

    private static Optional<T> Opt<T>(T value) => new(value);

    private static Optional<IReadOnlyList<LabelItemInput>?> Items(int quantity) =>
        new([new LabelItemInput(Guid.NewGuid(), quantity)]);

    private sealed class Rig
    {
        public Rig(string? labels, bool hasTenant = true, bool tenantKnown = true)
        {
            var tenant = new Tenant("Acme", "Acme SA", "CH", "CHF");
            if (labels is not null)
            {
                _ = tenant.UpdatePreferences("labels", JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(labels)!);
            }

            var provider = new Mock<ITenantProvider>();
            _ = provider.SetupGet(p => p.TenantId).Returns(hasTenant ? tenant.Id : null);
            Registry = new LabelPresetRegistry(tenantKnown ? new InMemoryRepository<Tenant>(tenant) : new InMemoryRepository<Tenant>(), provider.Object);
            Resolver = new LabelLayoutResolver(Registry);
        }

        public LabelPresetRegistry Registry { get; }

        public LabelLayoutResolver Resolver { get; }
    }
}
