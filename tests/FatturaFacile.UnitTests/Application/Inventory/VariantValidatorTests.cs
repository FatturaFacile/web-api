// <copyright file="VariantValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.VariantHarness;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class VariantValidatorTests
{
    [Fact]
    public async Task Create_AcceptsAValidRequest()
    {
        var harness = new VariantHarness();
        var validator = new CreateProductVariantCommandValidator(harness.Products, harness.Tenants.Object, harness.Factory);

        var fields = await FieldsAsync(validator, new CreateProductVariantCommand(harness.Parent.Id)
        {
            Attributes = Attrs(/*lang=json,strict*/ "{\"size\":\"M\",\"discontinue_on_zero_stock\":\"yes\"}"),
            Sku = Opt<string?>("FREE-SKU"),
            Barcode = Opt<string?>("123"),
            Price = Opt<decimal?>(1m),
            MinStock = Opt<decimal?>(0m),
            IsActive = Opt<bool?>(true),
            DiscontinueOnZeroStock = Opt<bool?>(false),
        });

        Assert.Empty(fields);
    }

    [Fact]
    public async Task Create_ReportsEveryInvalidField()
    {
        var harness = new VariantHarness();
        var validator = new CreateProductVariantCommandValidator(harness.Products, harness.Tenants.Object, harness.Factory);

        var fields = await FieldsAsync(validator, new CreateProductVariantCommand(harness.Parent.Id)
        {
            Sku = Opt<string?>("TSHIRT"),
            Barcode = Opt<string?>(new string('9', CatalogProduct.BarcodeMaxLength + 1)),
            Price = Opt<decimal?>(-1m),
            MinStock = Opt<decimal?>(-1m),
            IsActive = Opt<bool?>(null),
            DiscontinueOnZeroStock = Opt<bool?>(null),
        });

        Assert.Equal(["sku", "barcode", "price", "min_stock", "is_active", "discontinue_on_zero_stock", "attributes"], fields);
    }

    [Fact]
    public async Task Create_RejectsTooLongSkusAndEmptySkusPass()
    {
        var harness = new VariantHarness();
        var validator = new CreateProductVariantCommandValidator(harness.Products, harness.Tenants.Object, harness.Factory);
        var attributes = Attrs(/*lang=json,strict*/ "{\"size\":\"M\"}");

        var tooLong = await FieldsAsync(validator, new CreateProductVariantCommand(harness.Parent.Id) { Attributes = attributes, Sku = Opt<string?>(new string('S', CatalogProduct.SkuMaxLength + 1)) });
        var empty = await FieldsAsync(validator, new CreateProductVariantCommand(harness.Parent.Id) { Attributes = attributes, Sku = Opt<string?>(string.Empty) });

        Assert.Equal(["sku"], tooLong);
        Assert.Empty(empty);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"size\":\"\"}", "attributes.size")]
    [InlineData(/*lang=json,strict*/ "{\"discontinue_on_zero_stock\":\"maybe\",\"size\":\"M\"}", "attributes.discontinue_on_zero_stock")]
    [InlineData(/*lang=json,strict*/ "{\"discontinue_on_zero_stock\":true}", "attributes")]
    [InlineData("{}", "attributes")]
    public async Task Create_ValidatesTheAttributes(string json, string field)
    {
        var harness = new VariantHarness();
        var validator = new CreateProductVariantCommandValidator(harness.Products, harness.Tenants.Object, harness.Factory);

        var fields = await FieldsAsync(validator, new CreateProductVariantCommand(harness.Parent.Id) { Attributes = Attrs(json) });

        Assert.Contains(field, fields);
    }

    [Fact]
    public async Task Create_RejectsADuplicateCombination()
    {
        var harness = new VariantHarness();
        _ = harness.AddVariant("TSHIRT-M", "M");
        var validator = new CreateProductVariantCommandValidator(harness.Products, harness.Tenants.Object, harness.Factory);

        var fields = await FieldsAsync(validator, new CreateProductVariantCommand(harness.Parent.Id) { Attributes = Attrs(/*lang=json,strict*/ "{\"SIZE\":\"m\"}") });

        Assert.Equal(["attributes"], fields);
    }

    [Fact]
    public async Task Update_AcceptsAnEmptyAndAValidRequest()
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        var validator = new UpdateProductVariantCommandValidator(harness.Products, harness.Tenants.Object, harness.Factory);

        var empty = await FieldsAsync(validator, new UpdateProductVariantCommand(variant.Id));
        var full = await FieldsAsync(validator, new UpdateProductVariantCommand(variant.Id)
        {
            Sku = Opt<string?>("TSHIRT-S"),
            Barcode = Opt<string?>("1"),
            Price = Opt<decimal?>(3m),
            MinStock = Opt<decimal?>(1m),
            IsActive = Opt<bool?>(true),
            DiscontinueOnZeroStock = Opt<bool?>(true),
            Attributes = Attrs(/*lang=json,strict*/ "{\"size\":\"S\"}"),
        });

        Assert.Empty(empty);
        Assert.Empty(full);
    }

    [Fact]
    public async Task Update_ReportsEveryInvalidField()
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        _ = harness.AddVariant("TSHIRT-M", "M");
        var validator = new UpdateProductVariantCommandValidator(harness.Products, harness.Tenants.Object, harness.Factory);

        var fields = await FieldsAsync(validator, new UpdateProductVariantCommand(variant.Id)
        {
            Sku = Opt<string?>("TSHIRT-M"),
            Barcode = Opt<string?>(new string('9', CatalogProduct.BarcodeMaxLength + 1)),
            Price = Opt<decimal?>(null),
            MinStock = Opt<decimal?>(-5m),
            IsActive = Opt<bool?>(null),
            DiscontinueOnZeroStock = Opt<bool?>(null),
            Attributes = Attrs(/*lang=json,strict*/ "{\"size\":\"M\"}"),
        });
        var emptySku = await FieldsAsync(validator, new UpdateProductVariantCommand(variant.Id) { Sku = Opt<string?>(string.Empty), Price = Opt<decimal?>(-1m) });

        Assert.Equal(["sku", "barcode", "price", "min_stock", "is_active", "discontinue_on_zero_stock", "attributes"], fields);
        Assert.Equal(["sku", "price"], emptySku);
    }

    [Theory]
    [InlineData("{}", "attributes")]
    [InlineData(/*lang=json,strict*/ "{\"size\":\"\"}", "attributes.size")]
    public async Task Update_ValidatesTheAttributes(string json, string field)
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        var validator = new UpdateProductVariantCommandValidator(harness.Products, harness.Tenants.Object, harness.Factory);

        var fields = await FieldsAsync(validator, new UpdateProductVariantCommand(variant.Id) { Attributes = Attrs(json) });

        Assert.Contains(field, fields);
    }

    [Fact]
    public async Task Update_UnknownVariantSkipsTheDuplicateCheck()
    {
        var harness = new VariantHarness();
        var validator = new UpdateProductVariantCommandValidator(harness.Products, harness.Tenants.Object, harness.Factory);

        var fields = await FieldsAsync(validator, new UpdateProductVariantCommand(Guid.NewGuid()) { Attributes = Attrs(/*lang=json,strict*/ "{\"size\":\"M\"}") });

        Assert.Empty(fields);
    }

    [Fact]
    public async Task Generate_AcceptsAValidMatrix()
    {
        var validator = new GenerateProductVariantsCommandValidator();

        var fields = await FieldsAsync(validator, new GenerateProductVariantsCommand(Guid.NewGuid())
        {
            Attributes = Attrs(/*lang=json,strict*/ "{\"size\":[\"S\",\"M\"],\"color\":[\"red\"]}"),
            PriceModifier = Opt<PriceModifier?>(new PriceModifier(PriceModifier.FixedType, 5m)),
            AutoGenerateSku = Opt<bool?>(true),
            GenerateBarcode = Opt<bool?>(false),
            BarcodeType = Opt<string?>("code128"),
            DiscontinueOnZeroStock = Opt<bool?>(false),
            MinStock = Opt<decimal?>(1m),
        });

        Assert.Empty(fields);
    }

    [Theory]
    [InlineData("{}", "attributes")]
    [InlineData(/*lang=json,strict*/ "{\"a\":[\"1\"],\"b\":[\"1\"],\"c\":[\"1\"],\"d\":[\"1\"],\"e\":[\"1\"],\"f\":[\"1\"]}", "attributes")]
    [InlineData(/*lang=json,strict*/ "{\"size\":\"S\"}", "attributes.size")]
    [InlineData(/*lang=json,strict*/ "{\"size\":[]}", "attributes.size")]
    [InlineData(/*lang=json,strict*/ "{\" \":[\"S\"]}", "attributes")]
    [InlineData(/*lang=json,strict*/ "{\"discontinue_on_zero_stock\":[\"S\"]}", "attributes")]
    [InlineData(/*lang=json,strict*/ "{\"size\":[\"\"]}", "attributes.size")]
    [InlineData(/*lang=json,strict*/ "{\"size\":[\"S\",\"s\"]}", "attributes.size")]
    public async Task Generate_ValidatesTheMatrix(string json, string field)
    {
        var validator = new GenerateProductVariantsCommandValidator();

        var fields = await FieldsAsync(validator, new GenerateProductVariantsCommand(Guid.NewGuid()) { Attributes = Attrs(json) });

        Assert.Contains(field, fields);
    }

    [Fact]
    public async Task Generate_RejectsMatricesWithTooManyCombinations()
    {
        var many = string.Join(',', Enumerable.Range(0, 20).Select(i => "\"v" + i.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\""));
        var validator = new GenerateProductVariantsCommandValidator();

        var fields = await FieldsAsync(validator, new GenerateProductVariantsCommand(Guid.NewGuid()) { Attributes = Attrs("{\"a\":[" + many + "],\"b\":[" + many + "]}") });

        Assert.Equal(["attributes"], fields);
    }

    [Fact]
    public async Task Generate_ValidatesTheOptions()
    {
        var validator = new GenerateProductVariantsCommandValidator();

        var fields = await FieldsAsync(validator, new GenerateProductVariantsCommand(Guid.NewGuid())
        {
            Attributes = Attrs(/*lang=json,strict*/ "{\"size\":[\"S\"]}"),
            PriceModifier = Opt<PriceModifier?>(new PriceModifier("multiply", null)),
            AutoGenerateSku = Opt<bool?>(null),
            GenerateBarcode = Opt<bool?>(null),
            DiscontinueOnZeroStock = Opt<bool?>(null),
            BarcodeType = Opt<string?>("qrcode"),
            MinStock = Opt<decimal?>(-1m),
        });
        var range = await FieldsAsync(validator, new GenerateProductVariantsCommand(Guid.NewGuid())
        {
            Attributes = Attrs(/*lang=json,strict*/ "{\"size\":[\"S\"]}"),
            PriceModifier = Opt<PriceModifier?>(new PriceModifier(PriceModifier.FixedType, 2_000_000m)),
        });
        var percent = await FieldsAsync(validator, new GenerateProductVariantsCommand(Guid.NewGuid())
        {
            Attributes = Attrs(/*lang=json,strict*/ "{\"size\":[\"S\"]}"),
            PriceModifier = Opt<PriceModifier?>(new PriceModifier(PriceModifier.PercentType, -150m)),
        });

        Assert.Equal(["price_modifier.type", "price_modifier.value", "auto_generate_sku", "generate_barcode", "discontinue_on_zero_stock", "barcode_type", "min_stock"], fields);
        Assert.Equal(["price_modifier.value"], range);
        Assert.Equal(["price_modifier.value"], percent);
    }

    private static async Task<string[]> FieldsAsync<T>(FluentValidation.IValidator<T> validator, T command)
    {
        var result = await validator.ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
