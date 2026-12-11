// <copyright file="PackagingCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Packing;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class PackagingCalculatorTests
{
    [Fact]
    public void ForItem_CountsPartlyFilledCartonsAndPalletsAsOne()
    {
        var item = Item(new StockItemLogistics(null, null, null, 0.5m, 12, 10, 0.2m, 15m), volume: 0.001m);

        var plan = PackagingCalculator.ForItem(item, 250m);

        Assert.Equal(item.Id, plan.StockItemId);
        Assert.Equal(12, plan.UnitsPerCarton);
        Assert.Equal(21, plan.Cartons);
        Assert.Equal(3, plan.Pallets);
        Assert.Equal(125m, plan.NetWeightKg);
        Assert.Equal(49.2m, plan.TareWeightKg);
        Assert.Equal(174.2m, plan.GrossWeightKg);
        Assert.Equal(0.25m, plan.VolumeM3);
    }

    [Fact]
    public void ForItem_KeepsAnItemWithoutPackagingLoose_AndWeighsItWithTheItemWeight()
    {
        var loose = Item(weight: 2m);
        var noPallet = Item(new StockItemLogistics(null, null, null, null, 6, null, 0.1m, 9m));

        var plan = PackagingCalculator.ForItem(loose, 3.5m);
        var cartonsOnly = PackagingCalculator.ForItem(noPallet, 13m);

        Assert.Null(plan.UnitsPerCarton);
        Assert.Equal(0, plan.Cartons);
        Assert.Equal(0, plan.Pallets);
        Assert.Equal(7m, plan.NetWeightKg);
        Assert.Equal(0m, plan.TareWeightKg);
        Assert.Equal(0m, plan.VolumeM3);
        Assert.Equal(3, cartonsOnly.Cartons);
        Assert.Equal(0, cartonsOnly.Pallets);
        Assert.Equal(0.3m, cartonsOnly.TareWeightKg);
    }

    [Fact]
    public void ForItem_TruncatesLikeTheLegacyDecimalArithmetic()
    {
        var item = Item(new StockItemLogistics(null, null, null, 0.3333m, null, null, null, null), volume: 0.123456m);

        var plan = PackagingCalculator.ForItem(item, 1.23456m);

        Assert.Equal(1.2345m, plan.Quantity);
        Assert.Equal(0.411m, plan.NetWeightKg);
        Assert.Equal(0.1524m, plan.VolumeM3);
    }

    [Fact]
    public void ForLines_SumsThePlansOfTheItems()
    {
        var packed = Item(new StockItemLogistics(null, null, null, 1m, 10, 2, 0.5m, 5m), volume: 0.01m);
        var loose = Item(weight: 1m, volume: 0.02m);

        var plan = PackagingCalculator.ForLines([(packed, 25m), (loose, 4m)]);

        Assert.Equal(2, plan.Lines.Count);
        Assert.Equal(3, plan.Cartons);
        Assert.Equal(2, plan.Pallets);
        Assert.Equal(29m, plan.NetWeightKg);
        Assert.Equal(40.5m, plan.GrossWeightKg);
        Assert.Equal(0.33m, plan.VolumeM3);
    }

    [Fact]
    public void Calculator_RequiresItsArguments()
    {
        Assert.Throws<ArgumentNullException>(() => PackagingCalculator.ForItem(null!, 1m));
        Assert.Throws<ArgumentNullException>(() => PackagingCalculator.ForLines(null!));
    }

    private static StockItem Item(StockItemLogistics? logistics = null, decimal? weight = null, decimal? volume = null)
    {
        var item = new StockItem(Guid.CreateVersion7(), "SKU", "Item");
        item.SetCostAndSize(1m, 1m, weight, volume);
        if (logistics is not null)
        {
            item.SetLogistics(logistics);
        }

        return item;
    }
}
