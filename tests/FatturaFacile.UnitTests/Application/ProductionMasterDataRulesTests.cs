// <copyright file="ProductionMasterDataRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The bill of materials calculations and the item derivations.</summary>
public sealed class ProductionMasterDataRulesTests
{
    [Theory]
    [InlineData("A", "B")]
    [InlineData("9", "10")]
    [InlineData("Z", "Z.3")]
    [InlineData("B1", "B1.3")]
    public void After_ProposesTheNextLabel(string current, string expected) =>
        Assert.Equal(expected, BomRevisionLabel.After(current, 3));

    [Fact]
    public void GrossQuantity_AddsScrapYieldAndFixedScrap()
    {
        var line = new BillOfMaterialsComponent { QuantityPer = 2m, ScrapPercentage = 10m, YieldPercentage = 50m, FixedScrapQuantity = 1m };

        Assert.Equal(9.8m, line.GrossQuantity(2m));
    }

    [Fact]
    public void Item_DerivesProcurementTypeAndUnitCost()
    {
        var raw = new ManufacturingItem { ItemType = "raw_material", StandardCost = 3m };
        var made = new ManufacturingItem { ItemType = "finished_good", StandardMaterialCost = 2m, StandardLaborCost = 1m, StandardCost = 9m };
        var subcontracted = new ManufacturingItem { ItemType = "subassembly", ProcurementType = "subcontract" };

        Assert.Equal(("buy", "make", "subcontract"), (raw.EffectiveProcurementType, made.EffectiveProcurementType, subcontracted.EffectiveProcurementType));
        Assert.Equal((3m, 3m), (raw.StandardUnitCost, made.StandardUnitCost));
    }

    [Fact]
    public void Apply_ChangesRemovesAndAddsLines()
    {
        var first = new BillOfMaterialsComponent { ComponentItemId = Guid.NewGuid(), QuantityPer = 1m, Notes = "kept" };
        var second = new BillOfMaterialsComponent { ComponentItemId = Guid.NewGuid(), QuantityPer = 2m };
        var third = Guid.NewGuid();

        var lines = BomLineChanges.Apply(
            [first, second],
            [
                Change("update", first.ComponentItemId, 5m),
                Change("remove", second.ComponentItemId, null),
                Change("add", third, 3m),
            ]);

        Assert.Equal([first.ComponentItemId, third], lines.Select(l => l.ComponentItemId.Value!.Value));
        Assert.Equal((5m, "kept"), (lines[0].QuantityPer.Value!.Value, lines[0].Notes.Value));
    }

    [Theory]
    [InlineData("add", true)]
    [InlineData("update", false)]
    [InlineData("remove", false)]
    public void Apply_RefusesAChangeThatDoesNotFit(string action, bool existing)
    {
        var line = new BillOfMaterialsComponent { ComponentItemId = Guid.NewGuid(), QuantityPer = 1m };
        var item = existing ? line.ComponentItemId : Guid.NewGuid();

        _ = Assert.Throws<FieldRuleViolationException>(() => BomLineChanges.Apply([line], [Change(action, item, 1m)]));
    }

    [Fact]
    public void Apply_RefusesAnEmptyResult()
    {
        var line = new BillOfMaterialsComponent { ComponentItemId = Guid.NewGuid(), QuantityPer = 1m };

        _ = Assert.Throws<FieldRuleViolationException>(() => BomLineChanges.Apply([line], [Change("remove", line.ComponentItemId, null)]));
    }

    private static BomComponentInput Change(string action, Guid item, decimal? quantity) => new()
    {
        Action = new Optional<string?>(action),
        ComponentItemId = new Optional<Guid?>(item),
        QuantityPer = new Optional<decimal?>(quantity),
    };
}
