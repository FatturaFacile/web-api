// <copyright file="ProductionPlanningRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionPlanning;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The lot size rules and the horizon of MRP inputs.</summary>
public sealed class ProductionPlanningRulesTests
{
    [Theory]
    [InlineData(3, 5, null, null, new[] { 5.0 })]
    [InlineData(7, 1, 5.0, null, new[] { 10.0 })]
    [InlineData(20, 5, 5.0, 15.0, new[] { 15.0, 5.0 })]
    [InlineData(2.5, 0, 0.0, 0.0, new[] { 2.5 })]
    public void Lots_ApplyMinimumMultipleAndMaximum(double shortfall, double minimum, double? multiple, double? maximum, double[] expected)
    {
        var lots = MrpLotSizing.Lots(Math.Round((decimal)shortfall, 8, MidpointRounding.ToEven), Math.Round((decimal)minimum, 8, MidpointRounding.ToEven), (decimal?)multiple, (decimal?)maximum);

        Assert.Equal(expected.Select(v => (decimal)v), lots);
    }

    [Fact]
    public void Inputs_KeepPlannedItemsInsideTheHorizon_AndMovePastDatesToItsStart()
    {
        var item = new ManufacturingItem();
        var start = new DateOnly(2026, 3, 1);
        var inputs = new MrpInputs(new Dictionary<Guid, ManufacturingItem> { [item.Id] = item }, start, start.AddDays(30));

        inputs.Require(item.Id, new(start.AddDays(-5), 2m, "forecast", null));
        inputs.Require(item.Id, new(start.AddDays(31), 2m, "forecast", null));
        inputs.Require(Guid.NewGuid(), new(start, 2m, "forecast", null));
        inputs.Require(item.Id, new(start, 0m, "forecast", null));
        inputs.Expect(item.Id, new(start.AddDays(-1), 3m));
        inputs.Expect(item.Id, new(start.AddDays(31), 3m));
        inputs.Expect(Guid.NewGuid(), new(start, 3m));

        Assert.Equal(start, Assert.Single(inputs.Demand[item.Id]).Date);
        Assert.Equal(start, Assert.Single(inputs.Receipts[item.Id]).Date);
        Assert.Single(inputs.Demand);
        Assert.Single(inputs.Receipts);
    }
}
