// <copyright file="ProductBarcodeAndStockTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.Inventory.Labels;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class ProductBarcodeAndStockTests
{
    [Fact]
    public async Task Handler_UsesTheBarcodeWhenPresentAndTheSkuOtherwise()
    {
        var withBarcode = new CatalogProduct("SKU-1", "One");
        withBarcode.SetBarcode("4006381333931");
        var withoutBarcode = new CatalogProduct("SKU-2", "Two");
        var handler = Handler(new InMemoryRepository<CatalogProduct>(withBarcode, withoutBarcode));

        var first = await handler.Handle(new GetProductBarcodeQuery(withBarcode.Id) { Type = "ean13" }, CancellationToken.None);
        var second = await handler.Handle(new GetProductBarcodeQuery(withoutBarcode.Id) { Format = "png", Scale = "3", Height = "50" }, CancellationToken.None);

        Assert.Equal("4006381333931", first.Value);
        Assert.Equal("ean13", first.Type);
        Assert.Equal("SKU-2", second.Value);
        Assert.Equal("image/png", second.ContentType);
    }

    [Fact]
    public async Task Handler_UnknownProduct_IsNotFound()
    {
        var handler = Handler(new InMemoryRepository<CatalogProduct>());

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetProductBarcodeQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Theory]
    [InlineData("Translated reason", "Translated reason")]
    [InlineData(null, null)]
    public async Task Handler_UnencodableValue_BecomesAFieldRuleViolation(string? translation, string? expected)
    {
        var product = new CatalogProduct("SKU-1", "One");
        var handler = Handler(new InMemoryRepository<CatalogProduct>(product), translation);

        var failure = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new GetProductBarcodeQuery(product.Id) { Type = "ean13" }, CancellationToken.None));

        Assert.Equal(GetProductBarcodeQueryHandler.FailureCode, failure.Code);
        Assert.Equal(GetProductBarcodeQueryHandler.FailureField, failure.Field);
        if (expected is not null)
        {
            Assert.Equal(expected, failure.Message);
        }
    }

    [Fact]
    public void Handler_NullRequest_Throws()
    {
        var handler = Handler(new InMemoryRepository<CatalogProduct>());

        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = handler.Handle(null!, CancellationToken.None);
        });
    }

    [Theory]
    [InlineData(null, null, null, null, true)]
    [InlineData("png", "ean13", "3", "50", true)]
    [InlineData("gif", null, null, null, false)]
    [InlineData(null, "nope", null, null, false)]
    [InlineData(null, null, "0", null, false)]
    [InlineData(null, null, "11", null, false)]
    [InlineData(null, null, "x", null, false)]
    [InlineData(null, null, null, "9", false)]
    [InlineData(null, null, null, "301", false)]
    [InlineData(null, null, null, "-5", false)]
    public void Validator_ChecksFormatTypeScaleAndHeight(string? format, string? type, string? scale, string? height, bool valid)
    {
        var result = new GetProductBarcodeQueryValidator().Validate(new GetProductBarcodeQuery(Guid.NewGuid())
        {
            Format = format,
            Type = type,
            Scale = scale,
            Height = height,
        });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task StockReader_SumsSignedMovementsPerProduct()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var repository = new InMemoryRepository<StockMovement>(
            new StockMovement(a, StockMovement.In, 10m),
            new StockMovement(a, StockMovement.Out, 3m),
            new StockMovement(a, StockMovement.Adjustment, -2m),
            new StockMovement(b, StockMovement.In, 5m));
        var reader = new ProductStockReader(repository);

        var levels = await reader.LevelsAsync([a, b, Guid.NewGuid()], CancellationToken.None);

        Assert.Equal(5m, levels[a]);
        Assert.Equal(5m, levels[b]);
        Assert.Equal(2, levels.Count);
        Assert.Equal(5m, await reader.QuantityOfAsync(a, CancellationToken.None));
        Assert.Equal(0m, await reader.QuantityOfAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Empty(await reader.LevelsAsync([], CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => reader.LevelsAsync(null!, CancellationToken.None));
    }

    [Fact]
    public void StockMovement_DocumentsAndPlacesTheMovement()
    {
        var movement = new StockMovement(Guid.NewGuid(), StockMovement.Out, 4m);
        var warehouse = Guid.NewGuid();
        var reference = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        movement.AssignWarehouse(warehouse);
        movement.AssignTenant(tenant);
        movement.Document(1.5m, "order", reference, "note");

        Assert.Equal(warehouse, movement.WarehouseId);
        Assert.Equal(tenant, movement.TenantId);
        Assert.Equal(1.5m, movement.UnitCost);
        Assert.Equal("order", movement.ReferenceType);
        Assert.Equal(reference, movement.ReferenceId);
        Assert.Equal("note", movement.Notes);
        Assert.Equal(-4m, movement.SignedQuantity);
    }

    [Fact]
    public void CatalogProduct_VariantInheritsTheParentAndTracksItsAttributes()
    {
        var parent = new CatalogProduct("TSHIRT", "T-Shirt");
        parent.SetSalePrice(20m);
        parent.SetMinStock(3m);
        var attributes = new Dictionary<string, string> { ["size"] = "M" };

        var variant = CatalogProduct.CreateVariant(parent, "TSHIRT-M", "T-Shirt M", 22m, attributes, discontinueOnZeroStock: true);
        attributes["size"] = "XL";

        Assert.True(variant.IsVariant);
        Assert.Equal(parent.Id, variant.ParentId);
        Assert.Equal(22m, variant.SalePrice);
        Assert.Equal(3m, variant.MinStock);
        Assert.True(variant.DiscontinueOnZeroStock);
        Assert.Equal("M", variant.OptionAttributes["size"]);

        variant.SetVariantAttributes(new Dictionary<string, string> { ["color"] = "red" }, discontinueOnZeroStock: false);
        Assert.Single(variant.OptionAttributes);
        Assert.False(variant.DiscontinueOnZeroStock);
        Assert.Throws<ArgumentNullException>(() => CatalogProduct.CreateVariant(null!, "S", "N", 1m, attributes, false));
    }

    [Fact]
    public void LabelContentOptions_LaterLayersWin()
    {
        var defaults = LabelContentOptions.Resolve();
        var merged = LabelContentOptions.Resolve(
            new LabelContentOptionsInput(ShowName: false, BarcodeType: "ean13"),
            null,
            new LabelContentOptionsInput(ShowName: true, FontSizePt: 12m));
        var unknownType = LabelContentOptions.Resolve(new LabelContentOptionsInput(BarcodeType: "nope"));

        Assert.True(defaults.ShowName);
        Assert.Equal(8m, defaults.FontSizePt);
        Assert.Equal(BarcodeType.Code128, defaults.BarcodeType);
        Assert.True(merged.ShowName);
        Assert.Equal(BarcodeType.Ean13, merged.BarcodeType);
        Assert.Equal(12m, merged.FontSizePt);
        Assert.Equal(BarcodeType.Code128, unknownType.BarcodeType);
        Assert.Throws<ArgumentNullException>(() => LabelContentOptions.Resolve(null!));
    }

    [Fact]
    public void LabelSheetConfig_ComputesTheGridAndChecksThatItFits()
    {
        var json = System.Text.Json.JsonElement.Parse("{\"page_width_mm\":100,\"page_height_mm\":100,\"margin_top_mm\":5,\"margin_left_mm\":5,\"margin_right_mm\":5,\"margin_bottom_mm\":5,\"rows\":2,\"cols\":2,\"label_width_mm\":40,\"label_height_mm\":40,\"gap_x_mm\":5,\"gap_y_mm\":5}");

        var config = LabelSheetConfig.FromJson(json, startOffset: 1);
        var tooBig = config with { LabelWidthMm = 60m };
        var empty = LabelSheetConfig.FromJson(default);

        Assert.Equal(4, config.LabelsPerPage);
        Assert.Equal(85m, config.GridWidthMm);
        Assert.Equal(85m, config.GridHeightMm);
        Assert.Equal(1, config.StartOffset);
        Assert.True(config.Fits());
        Assert.False(tooBig.Fits());
        Assert.False(empty.Fits());
    }

    private static GetProductBarcodeQueryHandler Handler(InMemoryRepository<CatalogProduct> products, string? translation = null)
    {
        var encoder = new Mock<IQrCodeEncoder>();
        _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(new QrCodeMatrix(21));
        var translator = new Mock<ITranslator>();
        _ = translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(translation);
        return new GetProductBarcodeQueryHandler(products, new BarcodeService(encoder.Object), translator.Object);
    }
}
