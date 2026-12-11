// <copyright file="StockItemAndPlanTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class StockItemAndPlanTests
{
    [Fact]
    public void Plan_Revise_ChangesTheWarehouseTheNameAndTheInterval()
    {
        var plan = new CycleCountPlan(Guid.NewGuid(), "Old", 30);
        var warehouse = Guid.NewGuid();

        plan.Revise(warehouse, "New", 90);

        Assert.Equal(warehouse, plan.WarehouseId);
        Assert.Equal("New", plan.Name);
        Assert.Equal(90, plan.IntervalDays);
    }

    [Fact]
    public void Plan_Revise_RefusesABlankName()
    {
        var plan = new CycleCountPlan(Guid.NewGuid(), "Old", 30);

        _ = Assert.Throws<ArgumentException>(() => plan.Revise(Guid.NewGuid(), " ", 30));
    }

    [Fact]
    public void Item_Rename_ChangesTheCategoryTheSkuAndTheName()
    {
        var item = new StockItem(Guid.NewGuid(), "OLD", "Old");
        var category = Guid.NewGuid();

        item.Rename(category, "NEW", "New");

        Assert.Equal(category, item.CategoryId);
        Assert.Equal("NEW", item.Sku);
        Assert.Equal("New", item.Name);
    }

    [Theory]
    [InlineData(" ", "name")]
    [InlineData("sku", " ")]
    public void Item_Rename_RefusesBlankValues(string sku, string name)
    {
        var item = new StockItem(Guid.NewGuid(), "OLD", "Old");

        _ = Assert.ThrowsAny<ArgumentException>(() => item.Rename(Guid.NewGuid(), sku, name));
    }

    [Fact]
    public void Item_SetLogistics_StoresThePackagingAndShelfLifeData()
    {
        var item = new StockItem(Guid.NewGuid(), "SKU", "Name");

        item.SetLogistics(new StockItemLogistics(365, 25m, 14, 1.5m, 6, 40, 0.4m, 20m));

        Assert.Equal(365, item.ShelfLifeDays);
        Assert.Equal(25m, item.DefaultMinResidualPercent);
        Assert.Equal(14, item.AlertLeadDays);
        Assert.Equal(1.5m, item.NetWeightKg);
        Assert.Equal(6, item.UnitsPerCarton);
        Assert.Equal(40, item.CartonsPerPallet);
        Assert.Equal(0.4m, item.CartonTareKg);
        Assert.Equal(20m, item.PalletTareKg);
    }

    [Fact]
    public void Item_SetLogistics_RefusesNull()
    {
        var item = new StockItem(Guid.NewGuid(), "SKU", "Name");

        _ = Assert.Throws<ArgumentNullException>(() => item.SetLogistics(null!));
    }

    [Fact]
    public void Item_AllowedValues_AreTheLegacyEnums()
    {
        Assert.Equal(["none", "lot", "serial"], StockItem.TrackingTypes);
        Assert.Equal(["fifo", "fefo", "lifo"], StockItem.PickingStrategies);
        Assert.Equal(["none", "fifo", "fefo", "fefo_strict"], StockItem.ShelfLifeModes);
        Assert.Equal(["expiry_date", "best_before_date"], StockItem.ExpiryBases);
    }
}
