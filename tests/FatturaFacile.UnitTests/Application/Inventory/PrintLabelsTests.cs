// <copyright file="PrintLabelsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.Inventory.Labels;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class PrintLabelsTests
{
    private static readonly LabelLayoutInput TwoByTwo = new(100m, 100m, 5m, 5m, 5m, 5m, 2, 2, 40m, 40m, 5m, 5m);

    [Fact]
    public async Task Print_FillsAPresetSheetFromTheStartOffset()
    {
        var rig = new Rig();
        var shirt = rig.AddProduct("SKU-1", "Blue Shirt", 10m, 8.1m, rig.Brand("Acme"));
        var mug = rig.AddProduct("SKU-2", "Mug", 5m, 0m);

        var file = await rig.Handler.Handle(
            new PrintLabelsCommand
            {
                Preset = Opt<string?>("a4_3x8_65x33"),
                StartOffset = Opt<int?>(2),
                Items = Items((shirt.Id, 3), (mug.Id, 2)),
            },
            CancellationToken.None);

        var pdf = Text(file);
        Assert.Equal("Labels-20260115-093000.pdf", file.FileName);
        Assert.False(file.Inline);
        Assert.StartsWith("%PDF-1.4", pdf, StringComparison.Ordinal);
        Assert.Contains("/Count 1", pdf, StringComparison.Ordinal);
        Assert.Contains("(Blue Shirt)", pdf, StringComparison.Ordinal);
        Assert.Contains("(SKU: SKU-1 - Acme)", pdf, StringComparison.Ordinal);
        Assert.Contains("(10.81 CHF \\(incl. VAT\\))", pdf, StringComparison.Ordinal);
        Assert.Contains("(5.00 CHF \\(incl. VAT\\))", pdf, StringComparison.Ordinal);
        Assert.Contains("%%EOF", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Print_PricesWithoutTaxAndInlineAreHonoured()
    {
        var rig = new Rig();
        var shirt = rig.AddProduct("SKU-1", "Shirt", 10m, 8.1m);

        var file = await rig.Handler.Handle(
            new PrintLabelsCommand
            {
                Preset = Opt<string?>("thermal_50x30"),
                Items = Items((shirt.Id, 1)),
                ContentOptions = Opt<LabelContentOptionsInput?>(new LabelContentOptionsInput(PriceIncludesTax: false, ShowBarcode: false)),
                Inline = true,
            },
            CancellationToken.None);

        Assert.True(file.Inline);
        Assert.Contains("(10.00 CHF \\(excl. VAT\\))", Text(file), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Print_UsesTheTranslationsAndTheDefaultCurrency()
    {
        var rig = new Rig(tenantCurrency: null);
        _ = rig.Translator.Setup(t => t.TranslateAsync("labels.price.including_tax", null, null, It.IsAny<CancellationToken>())).ReturnsAsync("TVA incl.");
        var shirt = rig.AddProduct("SKU-1", "Shirt", 10m, 0m);

        var file = await rig.Handler.Handle(
            new PrintLabelsCommand { Preset = Opt<string?>("thermal_60x40"), Items = Items((shirt.Id, 1)) },
            CancellationToken.None);

        Assert.Contains("(10.00 EUR \\(TVA incl.\\))", Text(file), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Print_CanHideEveryElement()
    {
        var rig = new Rig();
        var shirt = rig.AddProduct("SKU-1", "Shirt", 10m, 8.1m);

        var file = await rig.Handler.Handle(
            new PrintLabelsCommand
            {
                Preset = Opt<string?>("thermal_50x30"),
                Items = Items((shirt.Id, 1)),
                ContentOptions = Opt<LabelContentOptionsInput?>(new LabelContentOptionsInput(false, false, false, true, false)),
            },
            CancellationToken.None);

        Assert.DoesNotContain("(Shirt)", Text(file), StringComparison.Ordinal);
        Assert.DoesNotContain("SKU:", Text(file), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Print_CustomLayoutSpillsOverToANewPage()
    {
        var rig = new Rig();
        var shirt = rig.AddProduct("SKU-1", "Shirt", 10m, 0m);

        var file = await rig.Handler.Handle(
            new PrintLabelsCommand
            {
                LayoutMode = Opt<string?>("custom"),
                Layout = Opt<LabelLayoutInput?>(TwoByTwo),
                Items = Items((shirt.Id, 5), (Guid.NewGuid(), 3)),
            },
            CancellationToken.None);

        Assert.Contains("/Count 2", Text(file), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Print_EscapesTextWrapsNamesAndDrawsQrCodes()
    {
        var rig = new Rig();
        var odd = rig.AddProduct("SKU-(1)", "Café (large) \\ € " + string.Join(' ', Enumerable.Repeat("verylongword", 12)), 10m, 0m);
        var plain = rig.AddProduct("SKU-2", "Plain", 10m, 0m);
        plain.SetBarcode("https://example.org/p");

        var file = await rig.Handler.Handle(
            new PrintLabelsCommand
            {
                Preset = Opt<string?>("thermal_50x30"),
                Items = Items((odd.Id, 1), (plain.Id, 1), (odd.Id, 1)),
                ContentOptions = Opt<LabelContentOptionsInput?>(new LabelContentOptionsInput(BarcodeType: "qrcode", FontSizePt: 12m)),
            },
            CancellationToken.None);

        var pdf = Text(file);
        Assert.Contains("\\(large\\)", pdf, StringComparison.Ordinal);
        Assert.Contains("\\\\ ?)", pdf, StringComparison.Ordinal);
        Assert.Contains(" re f", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Print_DrawsLinearBarcodesAndTheirText()
    {
        var rig = new Rig();
        var shirt = rig.AddProduct("SKU-1", "Shirt", 10m, 0m);
        shirt.SetBarcode("4006381333931");

        var file = await rig.Handler.Handle(
            new PrintLabelsCommand
            {
                Preset = Opt<string?>("a4_2x7_105x42"),
                Items = Items((shirt.Id, 1)),
                ContentOptions = Opt<LabelContentOptionsInput?>(new LabelContentOptionsInput(ShowName: false, ShowPrice: false, BarcodeType: "ean13")),
            },
            CancellationToken.None);

        Assert.Contains("(4006381333931)", Text(file), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null, "Product \"ABC\" cannot be encoded")]
    [InlineData("Not encodable", "Not encodable")]
    public async Task Print_ReportsProductsThatCannotBeEncoded(string? translation, string expected)
    {
        var rig = new Rig();
        _ = rig.Translator.Setup(t => t.TranslateAsync("labels.errors.product_not_encodable", null, It.IsAny<IReadOnlyDictionary<string, object?>>(), It.IsAny<CancellationToken>())).ReturnsAsync(translation);
        var bad = rig.AddProduct("ABC", "Bad", 1m, 0m);
        var good = rig.AddProduct("4006381333931", "Good", 1m, 0m);

        var failure = await Assert.ThrowsAsync<RequestValidationException>(() => rig.Handler.Handle(
            new PrintLabelsCommand
            {
                Preset = Opt<string?>("thermal_50x30"),
                Items = Items((good.Id, 1), (bad.Id, 1), (bad.Id, 1)),
                ContentOptions = Opt<LabelContentOptionsInput?>(new LabelContentOptionsInput(BarcodeType: "ean13")),
            },
            CancellationToken.None));

        var message = Assert.Single(failure.Errors["items.1.product_id"]);
        Assert.StartsWith(expected, message, StringComparison.Ordinal);
        Assert.False(failure.Errors.ContainsKey("items.0.product_id"));
    }

    [Fact]
    public async Task Print_UnresolvableLayoutAndNullRequest_Fail()
    {
        var rig = new Rig();

        var failure = await Assert.ThrowsAsync<RequestValidationException>(() => rig.Handler.Handle(new PrintLabelsCommand { Preset = Opt<string?>("nope") }, CancellationToken.None));

        Assert.True(failure.Errors.ContainsKey("preset"));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await rig.Handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void PdfWriter_WritesAnEmptyDocument()
    {
        var bytes = LabelSheetPdfWriter.Write(LabelPresetCatalog.SystemPresets[0].Geometry, LabelContentOptions.Resolve(), []);

        var pdf = Encoding.Latin1.GetString(bytes);
        Assert.Contains("/Count 0", pdf, StringComparison.Ordinal);
        Assert.EndsWith("%%EOF\n", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Validator_AcceptsAValidRequest()
    {
        var rig = new Rig();
        var shirt = rig.AddProduct("SKU-1", "Shirt", 1m, 0m);

        var result = await rig.Validator.ValidateAsync(new PrintLabelsCommand
        {
            Preset = Opt<string?>("thermal_50x30"),
            LayoutMode = Opt<string?>("preset"),
            StartOffset = Opt<int?>(0),
            Items = Items((shirt.Id, 1)),
            ContentOptions = Opt<LabelContentOptionsInput?>(new LabelContentOptionsInput(BarcodeType: "qrcode", FontSizePt: 10m)),
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validator_ReportsEveryInvalidField()
    {
        var rig = new Rig();
        var shirt = rig.AddProduct("SKU-1", "Shirt", 1m, 0m);

        var fields = await rig.FieldsAsync(new PrintLabelsCommand
        {
            LayoutMode = Opt<string?>("grid"),
            Preset = Opt<string?>(new string('p', 51)),
            StartOffset = Opt<int?>(-1),
            ContentOptions = Opt<LabelContentOptionsInput?>(new LabelContentOptionsInput(BarcodeType: "code39", FontSizePt: 99m)),
            Layout = Opt<LabelLayoutInput?>(TwoByTwo with { PageWidthMm = 5m, Rows = 0, GapXMm = null }),
            Items = Items((shirt.Id, 1)),
        });

        Assert.Equal(["layout_mode", "preset", "start_offset", "content_options.barcode_type", "content_options.font_size_pt", "layout.page_width_mm", "layout.rows"], fields);
    }

    [Fact]
    public async Task Validator_CustomLayoutRequiresEveryMeasureAndTheLayoutItself()
    {
        var rig = new Rig();
        var shirt = rig.AddProduct("SKU-1", "Shirt", 1m, 0m);
        var empty = new LabelLayoutInput(null, null, null, null, null, null, null, null, null, null, null, null);

        var noLayout = await rig.FieldsAsync(new PrintLabelsCommand { LayoutMode = Opt<string?>("custom"), Items = Items((shirt.Id, 1)) });
        var noMeasures = await rig.FieldsAsync(new PrintLabelsCommand { LayoutMode = Opt<string?>("custom"), Layout = Opt<LabelLayoutInput?>(empty), Items = Items((shirt.Id, 1)) });
        var presetWithEmptyLayout = await rig.FieldsAsync(new PrintLabelsCommand { Preset = Opt<string?>("thermal_50x30"), Layout = Opt<LabelLayoutInput?>(empty), Items = Items((shirt.Id, 1)) });

        Assert.Equal(["layout"], noLayout);
        Assert.Equal(12, noMeasures.Length);
        Assert.Empty(presetWithEmptyLayout);
    }

    [Fact]
    public async Task Validator_ChecksTheItems()
    {
        var rig = new Rig();
        var shirt = rig.AddProduct("SKU-1", "Shirt", 1m, 0m);
        var many = new Optional<IReadOnlyList<LabelItemInput>?>([.. Enumerable.Repeat(new LabelItemInput(shirt.Id, 1), LabelPresetCatalog.MaxItems + 1)]);

        var missing = await rig.FieldsAsync(new PrintLabelsCommand { Preset = Opt<string?>("thermal_50x30") });
        var empty = await rig.FieldsAsync(new PrintLabelsCommand { Preset = Opt<string?>("thermal_50x30"), Items = new Optional<IReadOnlyList<LabelItemInput>?>([]) });
        var tooMany = await rig.FieldsAsync(new PrintLabelsCommand { Preset = Opt<string?>("thermal_50x30"), Items = many });
        var bad = await rig.FieldsAsync(new PrintLabelsCommand
        {
            Preset = Opt<string?>("thermal_50x30"),
            Items = new Optional<IReadOnlyList<LabelItemInput>?>([new LabelItemInput(null, null), new LabelItemInput(Guid.NewGuid(), 0), new LabelItemInput(shirt.Id, LabelPresetCatalog.MaxQuantityPerItem + 1)]),
        });

        Assert.Equal(["items"], missing);
        Assert.Equal(["items"], empty);
        Assert.Equal(["items"], tooMany);
        Assert.Equal(["items.0.product_id", "items.0.quantity", "items.1.product_id", "items.1.quantity", "items.2.quantity"], bad);
    }

    [Fact]
    public async Task Validator_AppendsTheLayoutResolutionFailuresOnceTheShapeIsValid()
    {
        var rig = new Rig();
        var shirt = rig.AddProduct("SKU-1", "Shirt", 1m, 0m);

        var unknown = await rig.FieldsAsync(new PrintLabelsCommand { Preset = Opt<string?>("nope"), Items = Items((shirt.Id, 1)) });
        var offset = await rig.FieldsAsync(new PrintLabelsCommand { Preset = Opt<string?>("thermal_50x30"), StartOffset = Opt<int?>(1), Items = Items((shirt.Id, 1)) });
        var total = await rig.FieldsAsync(new PrintLabelsCommand { Preset = Opt<string?>("thermal_50x30"), Items = Items((shirt.Id, LabelPresetCatalog.MaxQuantityPerItem), (shirt.Id, 500), (shirt.Id, 500), (shirt.Id, 500), (shirt.Id, 1)) });

        Assert.Equal(["preset"], unknown);
        Assert.Equal(["start_offset"], offset);
        Assert.Equal(["items"], total);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await rig.Validator.ValidateAsync((FluentValidation.ValidationContext<PrintLabelsCommand>)null!));
    }

    private static string Text(LabelPdfFile file) => Encoding.Latin1.GetString(file.Content.Span);

    private static Optional<T> Opt<T>(T value) => new(value);

    private static Optional<IReadOnlyList<LabelItemInput>?> Items(params (Guid Id, int Quantity)[] entries) =>
        new([.. entries.Select(i => new LabelItemInput(i.Id, i.Quantity))]);

    private sealed class Rig
    {
        private readonly InMemoryRepository<CatalogProduct> _products = new();
        private readonly InMemoryRepository<ProductBrand> _brands = new();

        public Rig(string? tenantCurrency = "CHF")
        {
            var tenant = new Tenant("Acme", "Acme SA", "CH", tenantCurrency ?? "EUR");
            var provider = new Mock<ITenantProvider>();
            _ = provider.SetupGet(p => p.TenantId).Returns(tenantCurrency is null ? null : tenant.Id);
            var tenants = new InMemoryRepository<Tenant>(tenant);
            var registry = new LabelPresetRegistry(tenants, provider.Object);
            var resolver = new LabelLayoutResolver(registry);
            var encoder = new Mock<IQrCodeEncoder>();
            _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(() =>
            {
                var matrix = new QrCodeMatrix(21);
                matrix.Set(0, 0, true);
                matrix.Set(5, 5, true);
                return matrix;
            });
            _ = Translator.Setup(t => t.TranslateAsync(It.IsAny<string>(), null, It.IsAny<IReadOnlyDictionary<string, object?>>(), It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);
            _ = Translator.Setup(t => t.TranslateAsync(It.IsAny<string>(), null, null, It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);
            var clock = new Mock<IDateTimeProvider>();
            _ = clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 1, 15, 9, 30, 0, DateTimeKind.Utc));
            Handler = new PrintLabelsCommandHandler(_products, _brands, tenants, provider.Object, resolver, new BarcodeService(encoder.Object), Translator.Object, clock.Object);
            Validator = new PrintLabelsCommandValidator(_products, resolver);
        }

        public Mock<ITranslator> Translator { get; } = new();

        public PrintLabelsCommandHandler Handler { get; }

        public PrintLabelsCommandValidator Validator { get; }

        public Guid Brand(string name)
        {
            var brand = new ProductBrand(name);
            _brands.Items.Add(brand);
            return brand.Id;
        }

        public CatalogProduct AddProduct(string sku, string name, decimal price, decimal taxRate, Guid? brandId = null)
        {
            var product = new CatalogProduct(sku, name);
            product.SetPricing(0m, price, taxRate);
            product.Classify(categoryId: null, brandId, unitOfMeasureId: null);
            _products.Items.Add(product);
            return product;
        }

        public async Task<string[]> FieldsAsync(PrintLabelsCommand command)
        {
            var result = await Validator.ValidateAsync(command);
            return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
        }
    }
}
