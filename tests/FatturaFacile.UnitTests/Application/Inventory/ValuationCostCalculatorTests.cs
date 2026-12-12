// <copyright file="ValuationCostCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class ValuationCostCalculatorTests
{
    private static readonly Guid SharedBin = Guid.NewGuid();

    [Theory]
    [InlineData("fifo", "fifo")]
    [InlineData("FIFO", "fifo")]
    [InlineData("weighted_average", "weighted_average")]
    [InlineData("moving_average", "weighted_average")]
    [InlineData(" avco ", "weighted_average")]
    [InlineData("WAC", "weighted_average")]
    [InlineData("standard", "standard_cost")]
    [InlineData("standard_cost", "standard_cost")]
    public void Normalize_MapsEverySpellingToTheCanonicalName(string input, string expected) => Assert.Equal(expected, ValuationMethods.Normalize(input));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("lifo")]
    public void Normalize_RefusesUnknownSpellings(string? input) => Assert.Null(ValuationMethods.Normalize(input));

    [Fact]
    public void Effective_PrefersTheItem_ThenTheCategory_ThenTheWeightedAverage()
    {
        Assert.Equal(("standard_cost", "item"), ValuationMethods.Effective("STANDARD", "fifo"));
        Assert.Equal(("fifo", "category"), ValuationMethods.Effective(null, "fifo"));
        Assert.Equal(("weighted_average", "category"), ValuationMethods.Effective("bogus", "moving_average"));
        Assert.Equal(("weighted_average", "default"), ValuationMethods.Effective(null, null));
    }

    [Fact]
    public void StandardCost_ReadsTheItem()
    {
        var item = Item(standard: 2.5m, average: 9m);

        var cost = ValuationCostCalculator.Calculate(item, ValuationMethods.StandardCost, 10m, []);

        Assert.Equal(new ValuationCost(2.5m, "standard_cost"), cost);
    }

    [Fact]
    public void WeightedAverage_IsTheLedgerValueOverTheLedgerQuantity()
    {
        var item = Item(standard: 1m, average: 9m);
        var history = new[] { In(10m, 100m, 1), In(10m, 200m, 2), Out(5m, 75m, 3), Move(1m, 1m, 4) };

        var cost = ValuationCostCalculator.Calculate(item, ValuationMethods.WeightedAverage, 15m, history);

        Assert.Equal(new ValuationCost(15m, "movements"), cost);
    }

    [Fact]
    public void WeightedAverage_FallsBackToTheItemAverage_WhenTheLedgerHoldsNothing()
    {
        var item = Item(standard: 1m, average: 4.25m);

        Assert.Equal(new ValuationCost(4.25m, "current_moving_average"), ValuationCostCalculator.Calculate(item, ValuationMethods.WeightedAverage, 3m, []));
        Assert.Equal(new ValuationCost(4.25m, "current_moving_average"), ValuationCostCalculator.Calculate(item, ValuationMethods.WeightedAverage, 3m, [In(2m, 10m, 1), Out(2m, 10m, 2)]));
        Assert.Equal(new ValuationCost(4.25m, "current_moving_average"), ValuationCostCalculator.Calculate(item, ValuationMethods.WeightedAverage, 3m, [In(2m, 10m, 1), Out(1m, 50m, 2)]));
    }

    [Fact]
    public void Fifo_ValuesTheLatestReceiptsFirst()
    {
        var item = Item(standard: 1m, average: 9m);
        var history = new[] { In(10m, 100m, 1, unitCost: 10m), In(10m, 200m, 2, unitCost: 20m), Move(5m, 5m, 3) };

        var cost = ValuationCostCalculator.Calculate(item, ValuationMethods.Fifo, 12m, history);

        Assert.Equal(new ValuationCost(18.3333m, "fifo_layers"), cost);
    }

    [Fact]
    public void Fifo_ValuesWhatTheReceiptsDoNotCoverAtTheAverage()
    {
        var item = Item(standard: 1m, average: 9m);
        var history = new[] { In(4m, 40m, 1, unitCost: 10m) };

        var cost = ValuationCostCalculator.Calculate(item, ValuationMethods.Fifo, 8m, history);

        Assert.Equal(new ValuationCost(10m, "fifo_layers_and_moving_average"), cost);
    }

    [Fact]
    public void Fifo_OfNoQuantity_IsTheAverage()
    {
        var item = Item(standard: 1m, average: 9m);

        Assert.Equal(new ValuationCost(9m, "current_moving_average"), ValuationCostCalculator.Calculate(item, ValuationMethods.Fifo, 0m, []));
    }

    [Fact]
    public void Calculate_RefusesNull()
    {
        Assert.Throws<ArgumentNullException>(() => ValuationCostCalculator.Calculate(null!, ValuationMethods.Fifo, 1m, []));
        Assert.Throws<ArgumentNullException>(() => ValuationCostCalculator.Calculate(Item(1m, 1m), ValuationMethods.Fifo, 1m, null!));
    }

    [Fact]
    public void Utilization_IsTheShareOfTheDeclaredLimit()
    {
        Assert.Equal(50m, WarehouseUtilization.Percent(5m, 10m));
        Assert.Equal(33.33m, WarehouseUtilization.Percent(1m, 3m));
        Assert.Null(WarehouseUtilization.Percent(5m, null));
        Assert.Null(WarehouseUtilization.Percent(5m, 0m));
        Assert.Equal(12.5m, WarehouseUtilization.Parse("12.5000"));
        Assert.Throws<ArgumentNullException>(() => WarehouseUtilization.Parse(null!));
    }

    private static StockItem Item(decimal standard, decimal average)
    {
        var item = new StockItem(Guid.NewGuid(), "SKU", "Item");
        item.SetCostAndSize(standard, average, null, null);
        return item;
    }

    private static StockMovement In(decimal quantity, decimal value, int minutes, decimal unitCost = 0m) => Movement((null, SharedBin), quantity, value, minutes, unitCost);

    private static StockMovement Out(decimal quantity, decimal value, int minutes) => Movement((SharedBin, null), quantity, value, minutes, 0m);

    private static StockMovement Move(decimal quantity, decimal value, int minutes) => Movement((SharedBin, Guid.NewGuid()), quantity, value, minutes, 0m);

    private static StockMovement Movement((Guid? Source, Guid? Destination) ends, decimal quantity, decimal value, int minutes, decimal unitCost)
    {
        var movement = new StockMovement(null, StockMovement.In, quantity);
        movement.Document(unitCost, null, null, null);
        movement.RecordDoubleEntry(Guid.NewGuid(), ends.Source, ends.Destination, null, "PCE", value, "TEST");
        movement.Execute(null, null, null, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMinutes(minutes));
        return movement;
    }
}
