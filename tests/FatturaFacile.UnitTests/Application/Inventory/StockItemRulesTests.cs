// <copyright file="StockItemRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Items;
using FatturaFacile.Application.Inventory.Labels;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class StockItemRulesTests
{
    [Fact]
    public async Task Create_AcceptsAValidRequest()
    {
        var result = await CreateValidator().ValidateAsync(ValidCreate());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Create_RequiresTheMandatoryFields()
    {
        var result = await CreateValidator().ValidateAsync(new CreateStockItemCommand());

        Assert.Equal(["category_id", "sku", "name", "uom", "tracking_type"], result.Errors.Select(e => e.PropertyName).Distinct());
    }

    [Fact]
    public async Task Create_ReportsUnknownRecords()
    {
        var command = ValidCreate() with { ProductId = Opt<Guid?>(Guid.NewGuid()) };

        var result = await CreateValidator(exists: false).ValidateAsync(command);

        Assert.Equal(["category_id", "product_id"], result.Errors.Select(e => e.PropertyName).Distinct());
    }

    [Fact]
    public async Task Create_ReportsEveryOutOfRangeValue()
    {
        var command = ValidCreate() with
        {
            Sku = Opt<string?>(new string('s', 101)),
            Name = Opt<string?>(new string('n', 256)),
            Uom = Opt<string?>(new string('u', 21)),
            Description = Opt<string?>(new string('d', 2001)),
            BarcodeEan13 = Opt<string?>(new string('1', 14)),
            BarcodeCustom = Opt<string?>(new string('c', 101)),
            TrackingType = Opt<string?>("x"),
            PickingStrategy = Opt<string?>("x"),
            ShelfLifeTrackingMode = Opt<string?>("x"),
            ExpiryBasis = Opt<string?>("x"),
            StandardCost = Opt<decimal?>(-1m),
            MovingAverageCost = Opt<decimal?>(-1m),
            DefaultMinResidualPercent = Opt<decimal?>(101m),
            NetWeightKg = Opt<decimal?>(-1m),
            VolumeM3 = Opt<decimal?>(-1m),
            CartonTareKg = Opt<decimal?>(-1m),
            PalletTareKg = Opt<decimal?>(-1m),
            WeightKg = Opt<decimal?>(-1m),
            ShelfLifeDays = Opt<int?>(0),
            MinRemainingShelfLifeDays = Opt<int?>(-1),
            AlertLeadDays = Opt<int?>(-1),
            UnitsPerCarton = Opt<int?>(0),
            CartonsPerPallet = Opt<int?>(0),
        };

        var result = await CreateValidator().ValidateAsync(command);

        Assert.Equal(23, result.Errors.Select(e => e.PropertyName).Distinct().Count());
    }

    [Fact]
    public async Task Update_AcceptsAnEmptyRequest_ButNotNullsInRequiredFields()
    {
        var empty = await UpdateValidator().ValidateAsync(new UpdateStockItemCommand(Guid.NewGuid()));
        var nulls = await UpdateValidator().ValidateAsync(new UpdateStockItemCommand(Guid.NewGuid())
        {
            CategoryId = Opt<Guid?>(null),
            Sku = Opt<string?>(null),
            Name = Opt<string?>(null),
            Uom = Opt<string?>(null),
            TrackingType = Opt<string?>(null),
            StandardCost = Opt<decimal?>(null),
            MovingAverageCost = Opt<decimal?>(null),
            IsActive = Opt<bool?>(null),
        });

        Assert.True(empty.IsValid);
        Assert.Equal(["category_id", "sku", "name", "uom", "tracking_type", "standard_cost", "moving_average_cost", "is_active"], nulls.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task BarcodeLabel_ValidatesTheTargetTheSymbologyAndTheFormat()
    {
        var validator = new RenderBarcodeLabelQueryValidator();

        var valid = await validator.ValidateAsync(new RenderBarcodeLabelQuery { Target = Opt<string?>("bin"), Id = Opt<Guid?>(Guid.NewGuid()), Symbology = Opt<string?>("code39"), Format = Opt<string?>("png") });
        var invalid = await validator.ValidateAsync(new RenderBarcodeLabelQuery { Target = Opt<string?>("x"), Symbology = Opt<string?>("x"), Format = Opt<string?>("x") });
        var empty = await validator.ValidateAsync(new RenderBarcodeLabelQuery());

        Assert.True(valid.IsValid);
        Assert.Equal(["target", "id", "symbology", "format"], invalid.Errors.Select(e => e.PropertyName).Distinct());
        Assert.Equal(["target", "id", "symbology"], empty.Errors.Select(e => e.PropertyName).Distinct());
    }

    [Fact]
    public void Applier_AppliesOnlyThePresentFields()
    {
        var item = new StockItem(Guid.NewGuid(), "SKU", "Name");
        item.Describe("Old", "123", "CUSTOM", "PCE", "none");
        item.SetCostAndSize(5m, 6m, 1m, 2m);
        var category = Guid.NewGuid();
        var product = Guid.NewGuid();

        StockItemApplier.Apply(item, new UpdateStockItemCommand(item.Id)
        {
            CategoryId = Opt<Guid?>(category),
            Description = Opt<string?>(null),
            Uom = Opt<string?>("KGM"),
            StandardCost = Opt<decimal?>(7m),
            ProductId = Opt<Guid?>(product),
            PickingStrategy = Opt<string?>("lifo"),
            ShelfLifeDays = Opt<int?>(10),
            IsActive = Opt<bool?>(false),
        });

        Assert.Equal(category, item.CategoryId);
        Assert.Equal("SKU", item.Sku);
        Assert.Null(item.Description);
        Assert.Equal("123", item.BarcodeEan13);
        Assert.Equal("KGM", item.Uom);
        Assert.Equal(7m, item.StandardCost);
        Assert.Equal(6m, item.CurrentMovingAverageCost);
        Assert.Equal(1m, item.WeightKg);
        Assert.Equal(product, item.ProductId);
        Assert.Equal("lifo", item.PickingStrategy);
        Assert.Equal(10, item.ShelfLifeDays);
        Assert.False(item.IsActive);
    }

    [Fact]
    public void Dto_SumsTheQuants_AndListsThemOnlyOnRequest()
    {
        var item = new StockItem(Guid.NewGuid(), "SKU", "Name");
        var category = new StockItemCategory("C", "Cat");
        var quant = new StockQuant(Guid.NewGuid(), item.Id, null);
        quant.Add(10m);
        quant.SetReserved(4m);

        var listed = StockItemDto.From(item, category, [quant], includeQuants: true);
        var summed = StockItemDto.From(item, category: null, [quant], includeQuants: false);

        Assert.Equal(10m, listed.TotalOnHand);
        Assert.Equal(6m, listed.TotalAvailable);
        Assert.Single(listed.Quants!);
        Assert.Equal("Cat", listed.Category!.Name);
        Assert.Null(summed.Quants);
        Assert.Null(summed.Category);
    }

    [Fact]
    public void Errors_CarryTheirCodesAndParameters()
    {
        var open = InventoryErrors.PlanCountStillOpen("CNT-1");
        var noCode = InventoryErrors.NoCode("bin");

        Assert.Equal(InventoryErrors.PlanInactive, InventoryErrors.InactivePlan().Code);
        Assert.Equal(InventoryErrors.PlanCountOpen, open.Code);
        Assert.Equal("CNT-1", open.Parameters["number"]);
        Assert.Equal(InventoryErrors.PlanNothingInScope, InventoryErrors.NothingInScope().Code);
        Assert.Equal(InventoryErrors.ItemInUse, InventoryErrors.ItemHasHistory().Code);
        Assert.IsType<FieldRuleViolationException>(InventoryErrors.SkuTaken());
        Assert.Equal("bin", noCode.Parameters["target"]);
    }

    private static Optional<T> Opt<T>(T value) => new(value);

    private static IRepository<T> Repository<T>(bool exists)
        where T : class, FatturaFacile.Domain.Primitives.IEntity
    {
        var repository = new Mock<IRepository<T>>();
        _ = repository.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<T, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(exists);
        return repository.Object;
    }

    private static CreateStockItemCommandValidator CreateValidator(bool exists = true) =>
        new(Repository<StockItemCategory>(exists), Repository<CatalogProduct>(exists));

    private static UpdateStockItemCommandValidator UpdateValidator(bool exists = true) =>
        new(Repository<StockItemCategory>(exists), Repository<CatalogProduct>(exists));

    private static CreateStockItemCommand ValidCreate() => new()
    {
        CategoryId = Opt<Guid?>(Guid.NewGuid()),
        Sku = Opt<string?>("SKU"),
        Name = Opt<string?>("Name"),
        Uom = Opt<string?>("PCE"),
        TrackingType = Opt<string?>("none"),
    };
}
