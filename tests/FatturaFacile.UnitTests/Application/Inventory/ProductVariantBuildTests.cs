// <copyright file="ProductVariantBuildTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class ProductVariantBuildTests
{
    [Fact]
    public async Task Build_DerivesTheSkuNameAndPriceFromTheParent()
    {
        var harness = new VariantHarness();
        var taken = new HashSet<string>(StringComparer.Ordinal);

        var variant = await harness.Factory.BuildAsync(harness.Parent, Size("M"), new VariantBuildOptions(), overrides: null, taken, new HashSet<string>(StringComparer.Ordinal), CancellationToken.None);

        Assert.Equal("TSHIRT-M", variant.Sku);
        Assert.Equal("T-Shirt (size: M)", variant.Name);
        Assert.Equal(20m, variant.SalePrice);
        Assert.True(variant.IsActive);
        Assert.Null(variant.Barcode);
        Assert.Null(variant.MinStock);
        Assert.Contains("TSHIRT-M", taken);
    }

    [Fact]
    public async Task Build_KeepsTheSkuUniqueAmongTakenAndStoredSkus()
    {
        var harness = new VariantHarness();
        _ = harness.AddVariant("TSHIRT-M", "M");
        var taken = new HashSet<string>(StringComparer.Ordinal) { "TSHIRT-M-2" };

        var sku = await harness.Factory.SkuForAsync(harness.Parent, Size("m"), taken, CancellationToken.None);

        Assert.Equal("TSHIRT-M-3", sku);
    }

    [Theory]
    [InlineData("ÄÖ", "TSHIRT-AO")]
    [InlineData("x y/z", "TSHIRT-XYZ")]
    public async Task SkuFor_StripsAccentsAndSymbols(string value, string expected)
    {
        var harness = new VariantHarness();

        var sku = await harness.Factory.SkuForAsync(harness.Parent, Size(value), new HashSet<string>(StringComparer.Ordinal), CancellationToken.None);

        Assert.Equal(expected, sku);
    }

    [Fact]
    public async Task SkuFor_FallsBackToAHashWhenNothingIsLeft()
    {
        var harness = new VariantHarness();

        var sku = await harness.Factory.SkuForAsync(harness.Parent, Size("@@"), new HashSet<string>(StringComparer.Ordinal), CancellationToken.None);

        Assert.Matches("^TSHIRT-[0-9A-F]{4}$", sku);
    }

    [Fact]
    public async Task SkuFor_TruncatesLongSkusWithAHashSuffix()
    {
        var harness = new VariantHarness();
        var attributes = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["a"] = new string('a', 30),
            ["b"] = new string('b', 30),
        };

        var sku = await harness.Factory.SkuForAsync(harness.Parent, attributes, new HashSet<string>(StringComparer.Ordinal), CancellationToken.None);

        Assert.Equal(CatalogProduct.SkuMaxLength, sku.Length);
        Assert.Matches("-[0-9A-F]{6}$", sku);
    }

    [Fact]
    public async Task SkuFor_ValidatesItsArguments()
    {
        var harness = new VariantHarness();
        var taken = new HashSet<string>(StringComparer.Ordinal);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await harness.Factory.SkuForAsync(null!, Size("M"), taken, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await harness.Factory.SkuForAsync(harness.Parent, null!, taken, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await harness.Factory.SkuForAsync(harness.Parent, Size("M"), null!, CancellationToken.None));
    }

    [Fact]
    public async Task Build_ValidatesItsArguments()
    {
        var harness = new VariantHarness();
        var options = new VariantBuildOptions();
        var taken = new HashSet<string>(StringComparer.Ordinal);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await harness.Factory.BuildAsync(null!, Size("M"), options, null, taken, taken, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await harness.Factory.BuildAsync(harness.Parent, null!, options, null, taken, taken, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await harness.Factory.BuildAsync(harness.Parent, Size("M"), null!, null, taken, taken, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await harness.Factory.BuildAsync(harness.Parent, Size("M"), options, null, null!, taken, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await harness.Factory.BuildAsync(harness.Parent, Size("M"), options, null, taken, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Build_SequentialSkusSkipTheOnesInUse()
    {
        var harness = new VariantHarness();
        _ = harness.AddVariant("TSHIRT-001", "S");
        var taken = new HashSet<string>(StringComparer.Ordinal) { "TSHIRT-002" };
        var options = new VariantBuildOptions { AutoGenerateSku = false, Sequence = 1 };

        var variant = await harness.Factory.BuildAsync(harness.Parent, Size("M"), options, overrides: null, taken, new HashSet<string>(StringComparer.Ordinal), CancellationToken.None);
        var first = await harness.Factory.BuildAsync(harness.Parent, Size("L"), options with { Sequence = 0 }, overrides: null, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal), CancellationToken.None);

        Assert.Equal("TSHIRT-003", variant.Sku);
        Assert.Equal("TSHIRT-002", first.Sku);
    }

    [Fact]
    public async Task Build_OverridesReplaceTheDerivedValues()
    {
        var harness = new VariantHarness();
        var options = new VariantBuildOptions { MinStock = 2m, DiscontinueOnZeroStock = true };
        var overrides = new VariantOverrides("CUSTOM", 12.34567m, "BAR-1", IsActive: false, MinStock: 9m);

        var variant = await harness.Factory.BuildAsync(harness.Parent, Size("M"), options, overrides, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal), CancellationToken.None);
        var fallback = await harness.Factory.BuildAsync(harness.Parent, Size("L"), options, new VariantOverrides(), new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal), CancellationToken.None);

        Assert.Equal("CUSTOM", variant.Sku);
        Assert.Equal(12.3457m, variant.SalePrice);
        Assert.Equal("BAR-1", variant.Barcode);
        Assert.False(variant.IsActive);
        Assert.Equal(9m, variant.MinStock);
        Assert.True(variant.DiscontinueOnZeroStock);
        Assert.Equal(2m, fallback.MinStock);
        Assert.Equal(20m, fallback.SalePrice);
    }

    [Fact]
    public async Task Build_GeneratesAnInternalEan13Barcode()
    {
        var harness = new VariantHarness();
        var barcodes = new HashSet<string>(StringComparer.Ordinal);

        var variant = await harness.Factory.BuildAsync(harness.Parent, Size("M"), new VariantBuildOptions { GenerateBarcode = true }, overrides: null, new HashSet<string>(StringComparer.Ordinal), barcodes, CancellationToken.None);

        Assert.Equal(13, variant.Barcode!.Length);
        Assert.StartsWith("2", variant.Barcode, StringComparison.Ordinal);
        Assert.Contains(variant.Barcode, barcodes);
    }

    [Fact]
    public async Task Build_Code128BarcodeEncodesTheSku()
    {
        var harness = new VariantHarness();
        var options = new VariantBuildOptions { GenerateBarcode = true, BarcodeType = BarcodeType.Code128 };

        var variant = await harness.Factory.BuildAsync(harness.Parent, Size("M"), options, overrides: null, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal), CancellationToken.None);

        Assert.Equal("TSHIRT-M", variant.Barcode);
    }

    [Fact]
    public async Task Build_Code128BarcodeAlreadyUsed_IsRejected()
    {
        var harness = new VariantHarness();
        harness.Parent.SetBarcode("TSHIRT-M");
        var options = new VariantBuildOptions { GenerateBarcode = true, BarcodeType = BarcodeType.Code128 };

        var failure = await Assert.ThrowsAsync<FieldRuleViolationException>(() => harness.Factory.BuildAsync(harness.Parent, Size("M"), options, overrides: null, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal), CancellationToken.None));

        Assert.Equal(ProductVariantFactory.BarcodeUniqueFailedCode, failure.Code);
        Assert.Equal("barcode", failure.Field);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Not encodable")]
    public async Task Build_UnencodableSku_BecomesAFieldRuleViolation(string? translation)
    {
        var harness = new VariantHarness();
        _ = harness.Translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(translation);
        var options = new VariantBuildOptions { GenerateBarcode = true, BarcodeType = BarcodeType.Code39 };
        var overrides = new VariantOverrides(Sku: "a@b");

        var failure = await Assert.ThrowsAsync<FieldRuleViolationException>(() => harness.Factory.BuildAsync(harness.Parent, Size("M"), options, overrides, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal), CancellationToken.None));

        Assert.Equal(ProductVariantFactory.BarcodeGenerationFailedCode, failure.Code);
        if (translation is not null)
        {
            Assert.Equal(translation, failure.Message);
        }
    }

    private static Dictionary<string, string> Size(string value) => new(StringComparer.Ordinal) { ["size"] = value };
}
