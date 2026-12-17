// <copyright file="BomEngineeringRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.BomEngineering;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.EngineeringChanges;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The pure rules of BOM engineering.</summary>
public sealed class BomEngineeringRulesTests
{
    [Theory]
    [InlineData("1", true)]
    [InlineData("true", true)]
    [InlineData("0", false)]
    [InlineData("false", false)]
    [InlineData("yes", null)]
    [InlineData(null, null)]
    public void Flag_IsParsed(string? text, bool? expected) => Assert.Equal(expected, BomAnalysisParameters.Flag(text));

    [Fact]
    public void NumberAndDate_AreParsedInvariantly()
    {
        Assert.Equal(1.5m, BomAnalysisParameters.Number("1.5"));
        Assert.Null(BomAnalysisParameters.Number("x"));
        Assert.Equal(new DateOnly(2026, 2, 1), BomAnalysisParameters.Date("2026-02-01"));
        Assert.Null(BomAnalysisParameters.Date("01/02/2026"));
    }

    [Fact]
    public void ComponentChange_RoundTrips_AndKeepsUnsetValuesUnchanged()
    {
        var id = Guid.NewGuid();
        var full = new BomComponentInput
        {
            Action = new("add"),
            ComponentItemId = new(id),
            QuantityPer = new(2m),
            Sequence = new(10),
            ScrapPercentage = new(1m),
            YieldPercentage = new(99m),
            IsPhantom = new(true),
            IssueMethod = new("manual"),
            OperationSequence = new(20),
            FixedScrapQuantity = new(0.5m),
            SubstituteItemIds = new(["a"]),
            Notes = new("n"),
        };

        var restored = EngineeringComponentChange.From(full).ToInput();
        var empty = EngineeringComponentChange.From(new BomComponentInput()).ToInput();

        Assert.Equal(full with { SubstituteItemIds = restored.SubstituteItemIds }, restored);
        Assert.False(empty.QuantityPer.HasValue);
        Assert.False(empty.IssueMethod.HasValue);
        Assert.False(empty.SubstituteItemIds.HasValue);
        Assert.False(empty.Notes.HasValue);
    }

    [Fact]
    public void Allocation_LeavesTheRemainderToTheProducedItem()
    {
        var bom = new BillOfMaterials { ItemId = Guid.NewGuid() };

        var allocation = BomCostAllocations.Of(bom, [new BomCoProductDto { CostAllocationPercentage = 30m }]);

        Assert.Equal(70m, allocation.PrimaryPercentage);
        Assert.Equal(100m, allocation.TotalPercentage);
        Assert.Equal(bom.ItemId, allocation.PrimaryItemId);
    }
}
