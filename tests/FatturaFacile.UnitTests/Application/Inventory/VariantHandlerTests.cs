// <copyright file="VariantHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.VariantHarness;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class VariantHandlerTests
{
    [Fact]
    public async Task Create_BuildsStoresAndReturnsTheVariant()
    {
        var harness = new VariantHarness();
        var handler = new CreateProductVariantCommandHandler(harness.Factory, harness.Products, harness.UnitOfWork.Object);

        var dto = await handler.Handle(
            new CreateProductVariantCommand(harness.Parent.Id) { Attributes = Attrs(/*lang=json,strict*/ "{\"size\":\"M\",\"discontinue_on_zero_stock\":true}") },
            CancellationToken.None);

        Assert.Equal("TSHIRT-M", dto.Sku);
        Assert.Equal(harness.Parent.Id, dto.ParentId);
        Assert.Equal(20m, dto.Price);
        Assert.True(dto.DiscontinueOnZeroStock);
        Assert.True(dto.IsActive);
        Assert.Equal(0m, dto.Stock);
        Assert.Equal("M", dto.Attributes["size"]);
        Assert.Single(harness.Products.Added);
        harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_AppliesTheOverrides()
    {
        var harness = new VariantHarness();
        var handler = new CreateProductVariantCommandHandler(harness.Factory, harness.Products, harness.UnitOfWork.Object);

        var dto = await handler.Handle(
            new CreateProductVariantCommand(harness.Parent.Id)
            {
                Attributes = Attrs(/*lang=json,strict*/ "{\"size\":\"M\"}"),
                Sku = Opt<string?>("MY-SKU"),
                Price = Opt<decimal?>(15m),
                Barcode = Opt<string?>("123456"),
                IsActive = Opt<bool?>(false),
                MinStock = Opt<decimal?>(3m),
                DiscontinueOnZeroStock = Opt<bool?>(true),
            },
            CancellationToken.None);

        Assert.Equal("MY-SKU", dto.Sku);
        Assert.Equal(15m, dto.Price);
        Assert.Equal("123456", dto.Barcode);
        Assert.False(dto.IsActive);
        Assert.Equal(3m, dto.MinStock);
        Assert.True(dto.DiscontinueOnZeroStock);
    }

    [Fact]
    public async Task Create_UnknownParentOrNullRequest_Fails()
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        var handler = new CreateProductVariantCommandHandler(harness.Factory, harness.Products, harness.UnitOfWork.Object);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new CreateProductVariantCommand(Guid.NewGuid()) { Attributes = Attrs(/*lang=json,strict*/ "{\"size\":\"M\"}") }, CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new CreateProductVariantCommand(variant.Id) { Attributes = Attrs(/*lang=json,strict*/ "{\"size\":\"M\"}") }, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Update_ChangesEveryGivenField()
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        harness.Movements.Items.Add(new StockMovement(variant.Id, StockMovement.In, 7m));
        var handler = new UpdateProductVariantCommandHandler(harness.Factory, harness.Stock, harness.UnitOfWork.Object);

        var dto = await handler.Handle(
            new UpdateProductVariantCommand(variant.Id)
            {
                Sku = Opt<string?>("NEW-SKU"),
                Barcode = Opt<string?>("999"),
                IsActive = Opt<bool?>(false),
                MinStock = Opt<decimal?>(4m),
                Price = Opt<decimal?>(12.34567m),
                Attributes = Attrs(/*lang=json,strict*/ "{\"size\":\"L\",\"discontinue_on_zero_stock\":true}"),
            },
            CancellationToken.None);

        Assert.Equal("NEW-SKU", dto.Sku);
        Assert.Equal("999", dto.Barcode);
        Assert.False(dto.IsActive);
        Assert.Equal(4m, dto.MinStock);
        Assert.Equal(12.3457m, dto.Price);
        Assert.Equal("L", dto.Attributes["size"]);
        Assert.Equal("T-Shirt (size: L)", dto.Name);
        Assert.True(dto.DiscontinueOnZeroStock);
        Assert.Equal(7m, dto.Stock);
        harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_OnlyTheFlag_KeepsTheAttributes()
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        var handler = new UpdateProductVariantCommandHandler(harness.Factory, harness.Stock, harness.UnitOfWork.Object);

        var dto = await handler.Handle(new UpdateProductVariantCommand(variant.Id) { DiscontinueOnZeroStock = Opt<bool?>(true) }, CancellationToken.None);

        Assert.True(dto.DiscontinueOnZeroStock);
        Assert.Equal("S", dto.Attributes["size"]);
        Assert.Equal("T-Shirt (size: S)", dto.Name);
    }

    [Fact]
    public async Task Update_NullValues_ResetThem()
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        var handler = new UpdateProductVariantCommandHandler(harness.Factory, harness.Stock, harness.UnitOfWork.Object);

        var dto = await handler.Handle(
            new UpdateProductVariantCommand(variant.Id) { Price = Opt<decimal?>(null), IsActive = Opt<bool?>(null), MinStock = Opt<decimal?>(null), Barcode = Opt<string?>(null) },
            CancellationToken.None);

        Assert.Equal(0m, dto.Price);
        Assert.False(dto.IsActive);
        Assert.Null(dto.MinStock);
        Assert.Null(dto.Barcode);
    }

    [Fact]
    public async Task Update_WithoutChanges_LeavesTheVariantAlone()
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        var handler = new UpdateProductVariantCommandHandler(harness.Factory, harness.Stock, harness.UnitOfWork.Object);

        var dto = await handler.Handle(new UpdateProductVariantCommand(variant.Id), CancellationToken.None);

        Assert.Equal("TSHIRT-S", dto.Sku);
        Assert.Equal(20m, dto.Price);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new UpdateProductVariantCommand(harness.Parent.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Generate_CreatesTheCartesianProductAndSkipsExistingCombinations()
    {
        var harness = new VariantHarness();
        var handler = new GenerateProductVariantsCommandHandler(harness.Factory, harness.Products, harness.UnitOfWork.Object);
        var command = new GenerateProductVariantsCommand(harness.Parent.Id) { Attributes = Attrs(/*lang=json,strict*/ "{\"size\":[\"S\",\"M\"],\"color\":[\"red\",\"blue\"]}") };

        var first = await handler.Handle(command, CancellationToken.None);
        var second = await handler.Handle(command, CancellationToken.None);

        Assert.Equal(4, first.CreatedCount);
        Assert.Equal(0, first.SkippedCount);
        Assert.Equal(["TSHIRT-S-RED", "TSHIRT-S-BLUE", "TSHIRT-M-RED", "TSHIRT-M-BLUE"], first.Created.Select(v => v.Sku));
        Assert.Equal(0, second.CreatedCount);
        Assert.Equal(4, second.SkippedCount);
    }

    [Fact]
    public async Task Generate_AppliesTheModifierBarcodesMinStockAndSequentialSkus()
    {
        var harness = new VariantHarness();
        _ = harness.AddVariant("OLD", "XL");
        var handler = new GenerateProductVariantsCommandHandler(harness.Factory, harness.Products, harness.UnitOfWork.Object);

        var result = await handler.Handle(
            new GenerateProductVariantsCommand(harness.Parent.Id)
            {
                Attributes = Attrs(/*lang=json,strict*/ "{\"size\":[\"S\",\"XL\",\"M\"]}"),
                PriceModifier = Opt<PriceModifier?>(new PriceModifier(PriceModifier.PercentType, 10m)),
                AutoGenerateSku = Opt<bool?>(false),
                GenerateBarcode = Opt<bool?>(true),
                BarcodeType = Opt<string?>("code128"),
                DiscontinueOnZeroStock = Opt<bool?>(true),
                MinStock = Opt<decimal?>(5m),
            },
            CancellationToken.None);

        Assert.Equal(2, result.CreatedCount);
        Assert.Equal(1, result.SkippedCount);
        Assert.Equal(["TSHIRT-002", "TSHIRT-003"], result.Created.Select(v => v.Sku));
        Assert.All(result.Created, v =>
        {
            Assert.Equal(22m, v.Price);
            Assert.Equal(v.Sku, v.Barcode);
            Assert.Equal(5m, v.MinStock);
            Assert.True(v.DiscontinueOnZeroStock);
        });
    }

    [Fact]
    public async Task Generate_UnknownBarcodeTypeFallsBackToEan13()
    {
        var harness = new VariantHarness();
        var handler = new GenerateProductVariantsCommandHandler(harness.Factory, harness.Products, harness.UnitOfWork.Object);

        var result = await handler.Handle(
            new GenerateProductVariantsCommand(harness.Parent.Id)
            {
                Attributes = Attrs(/*lang=json,strict*/ "{\"size\":[\"S\"]}"),
                GenerateBarcode = Opt<bool?>(true),
                BarcodeType = Opt<string?>("nope"),
            },
            CancellationToken.None);

        Assert.Equal(13, result.Created[0].Barcode!.Length);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await handler.Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GenerateProductVariantsCommand(Guid.NewGuid()) { Attributes = Attrs(/*lang=json,strict*/ "{\"size\":[\"S\"]}") }, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesAnUnreferencedVariant()
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        var references = new Mock<IProductReferenceChecker>();
        _ = references.Setup(r => r.ExistsAsync(variant.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var handler = new DeleteProductVariantCommandHandler(harness.Factory, references.Object, harness.Products, harness.UnitOfWork.Object);

        var deleted = await handler.Handle(new DeleteProductVariantCommand(variant.Id), CancellationToken.None);

        Assert.True(deleted);
        Assert.DoesNotContain(variant, harness.Products.Items);
        harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_ReferencedOrUnknownVariant_Fails()
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        var references = new Mock<IProductReferenceChecker>();
        _ = references.Setup(r => r.ExistsAsync(variant.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new DeleteProductVariantCommandHandler(harness.Factory, references.Object, harness.Products, harness.UnitOfWork.Object);

        var failure = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new DeleteProductVariantCommand(variant.Id), CancellationToken.None));

        Assert.Equal(DeleteProductVariantCommandHandler.ReferencedCode, failure.Code);
        Assert.Contains(variant, harness.Products.Items);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteProductVariantCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_ReturnsTheVariantsOrderedBySkuWithTheirStock()
    {
        var harness = new VariantHarness();
        var b = harness.AddVariant("TSHIRT-B", "B");
        var a = harness.AddVariant("TSHIRT-A", "A");
        harness.Movements.Items.Add(new StockMovement(a.Id, StockMovement.In, 5m));
        harness.Movements.Items.Add(new StockMovement(a.Id, StockMovement.Out, 2m));
        var handler = new ListProductVariantsQueryHandler(harness.Factory, harness.Stock);

        var rows = await handler.Handle(new ListProductVariantsQuery(harness.Parent.Id), CancellationToken.None);

        Assert.Equal(["TSHIRT-A", "TSHIRT-B"], rows.Select(r => r.Sku));
        Assert.Equal(3m, rows[0].Stock);
        Assert.Equal(0m, rows[1].Stock);
        Assert.NotEqual(a.Id, b.Id);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ListProductVariantsQuery(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_ReturnsTheVariantWithItsStock()
    {
        var harness = new VariantHarness();
        var variant = harness.AddVariant("TSHIRT-S", "S");
        harness.Movements.Items.Add(new StockMovement(variant.Id, StockMovement.In, 4m));
        var handler = new GetProductVariantQueryHandler(harness.Factory, harness.Stock);

        var dto = await handler.Handle(new GetProductVariantQuery(variant.Id), CancellationToken.None);

        Assert.Equal(4m, dto.Stock);
        Assert.Equal("TSHIRT-S", dto.Sku);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetProductVariantQuery(harness.Parent.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => await handler.Handle(null!, CancellationToken.None));
    }
}
