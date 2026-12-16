// <copyright file="ManufacturingCostingRollupTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Rollup;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ManufacturingCosting;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rollup engine and the joint cost allocation.</summary>
public sealed class ManufacturingCostingRollupTests
{
    private static readonly DateOnly Date = new(2027, 1, 1);

    private readonly Mock<IProductionStructureSource> _source = new();
    private readonly List<CostingItem> _items = [];

    [Fact]
    public async Task RollUp_AddsMaterialLaborMachineAndSubcontracting_AndBuildsTheTree()
    {
        var steel = Item("RM", purchased: true, standard: 0m, current: 4m);
        var part = Item("SF");
        var good = Item("FG");
        Bom(part, 2m, [new CostingBomComponent(steel.Id, 4m, 10m)]);
        Bom(good, 1m, [new CostingBomComponent(part.Id, 3m, 0m)]);
        _source.Setup(s => s.FindEffectiveRoutingAsync(good.Id, Date, It.IsAny<CancellationToken>())).ReturnsAsync(new CostingRouting(
            Guid.NewGuid(),
            [
                new CostingOperation(Guid.NewGuid(), "10", "Assemble", Guid.NewGuid(), IsSubcontracted: false, 0m, 30m, 60m, 0m, 20m, 30m, 40m, 10m),
                new CostingOperation(Guid.NewGuid(), "20", "Paint", null, IsSubcontracted: true, 7m, 0m, 0m, 0m, 0m, 0m, 0m, 0m),
            ]));

        var result = await Engine().RollUpAsync([], Date, [], CancellationToken.None);
        var tree = StandardCostRollupEngine.Tree(result, good.Id);

        // Part: 4 x 4 / 2 = 8. Good: 3 x 8 = 24 material, 30 labor, machine setup 15 + run 40, overhead 15, subcontracting 7.
        Assert.Equal([good.Id], result.Roots);
        Assert.Equal((24m, 30m, 55m, 7m, 15m, 131m), Figures(result.Items[good.Id].Costs));
        Assert.Equal(2, result.Items[good.Id].LowLevel);
        Assert.Equal(5, tree.Count);
        Assert.Equal(["item", "operation", "operation", "item", "item"], tree.Select(r => r.NodeType));
        Assert.Equal(24m, tree[3].ExtendedCost);
        Assert.NotNull(tree[2].SubcontractingPhaseId);
    }

    [Fact]
    public async Task RollUp_RefusesACircularBill()
    {
        var a = Item("A");
        var b = Item("B");
        Bom(a, 1m, [new CostingBomComponent(b.Id, 1m, 0m)]);
        Bom(b, 1m, [new CostingBomComponent(a.Id, 1m, 0m)]);

        var error = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Engine().RollUpAsync([a.Id], Date, [], CancellationToken.None));

        Assert.Equal("Circular bill of materials: A -> B -> A.", error.Message);
    }

    [Fact]
    public async Task RollUp_CreditsByProducts_AndCostsCoProductsFromTheBill()
    {
        var steel = Item("RM", purchased: true, standard: 100m);
        var good = Item("FG");
        var side = Item("CP");
        var scrap = Item("BY");
        var bomId = Bom(good, 1m, [new CostingBomComponent(steel.Id, 1m, 0m)], new CostingBomOutput(side.Id, CostingContract.CoProduct, 2m, 40m));
        CoProductAllocationRule[] rules =
        [
            new() { BomId = bomId, ProductItemId = side.Id, ProductType = CostingContract.CoProduct, AllocationMethod = CostingContract.RelativeSalesValue, OutputRatioQty = 1m, UnitSalesPrice = 30m },
            new() { BomId = bomId, ProductItemId = scrap.Id, ProductType = CostingContract.ByProduct, AllocationMethod = CostingContract.NetRealizableValue, OutputRatioQty = 1m, UnitSalesPrice = 12m, SellingCostUnit = 2m },
            new() { BomId = bomId, ProductItemId = good.Id, ProductType = CostingContract.MainProduct, AllocationMethod = CostingContract.RelativeSalesValue, OutputRatioQty = 1m, UnitSalesPrice = 60m },
        ];

        var ruled = await Engine().RollUpAsync([good.Id], Date, rules, CancellationToken.None);
        var fallback = await Engine().RollUpAsync([good.Id], Date, [], CancellationToken.None);

        // 100 - 10 recovered = 90, split 60/30.
        Assert.Equal(60m, ruled.Items[good.Id].Costs.Total);
        Assert.Equal(-40m, ruled.Items[good.Id].Costs.Credit);
        Assert.Equal(30m, ruled.Items[side.Id].Costs.Total);
        Assert.Equal(60m, fallback.Items[good.Id].Costs.Total);
        Assert.Equal(20m, fallback.Items[side.Id].Costs.Total);
    }

    [Theory]
    [InlineData(CostingContract.PhysicalQuantity, 25)]
    [InlineData(CostingContract.NetRealizableValue, 25)]
    [InlineData(CostingContract.FixedPercentage, 50)]
    public void Allocate_SharesByMethod_AndKeepsTheTotal(string method, int main)
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var shares = JointCostAllocator.Allocate(
            100m,
            [
                new JointCostOutput(first, CostingContract.MainProduct, method, 1m, 10m, 0m, 0m, 0m, null),
                new JointCostOutput(second, CostingContract.CoProduct, method, 3m, 10m, 0m, 0m, 1m, null),
            ]);

        Assert.Equal(main, shares[first].AllocatedCost);
        Assert.Equal(100m, shares.Values.Sum(s => s.AllocatedCost));
    }

    [Fact]
    public void Allocate_GivesTheRemainderToTheMainProduct_AndNormalizesWithoutOne()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        static JointCostOutput Fixed(Guid id, string type, decimal share) => new(id, type, CostingContract.FixedPercentage, 0m, 0m, 0m, 0m, 0m, share);

        var withMain = JointCostAllocator.Allocate(100m, [Fixed(first, CostingContract.MainProduct, 10m), Fixed(second, CostingContract.CoProduct, 30m)]);
        var withoutMain = JointCostAllocator.Allocate(100m, [Fixed(first, CostingContract.CoProduct, 10m), Fixed(second, CostingContract.CoProduct, 30m)]);
        var zero = JointCostAllocator.Allocate(100m, [Fixed(first, CostingContract.CoProduct, 0m)]);

        Assert.Equal(70m, withMain[first].AllocatedCost);
        Assert.Equal(25m, withoutMain[first].AllocatedCost);
        Assert.Equal(0m, zero[first].AllocatedCost);
    }

    [Fact]
    public async Task TheDefaultSource_HasNoStructure()
    {
        var source = new NoProductionStructureSource();
        var result = await new StandardCostRollupEngine(source).RollUpAsync([], Date, [], CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.False(await source.BomExistsAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Null(await source.FindItemAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Null(await source.FindEffectiveRoutingAsync(Guid.NewGuid(), Date, CancellationToken.None));
        await source.PublishStandardCostsAsync([], CancellationToken.None);
    }

    private static (decimal Material, decimal Labor, decimal Machine, decimal Subcontracting, decimal Overhead, decimal Total) Figures(CostFigures costs) =>
        (costs.Material, costs.Labor, costs.Machine, costs.Subcontracting, costs.Overhead, costs.Total);

    private StandardCostRollupEngine Engine()
    {
        _source.Setup(s => s.ListActiveItemsAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<Guid> ids, CancellationToken _) => [.. _items.Where(i => ids.Count == 0 || ids.Contains(i.Id))]);
        return new StandardCostRollupEngine(_source.Object);
    }

    private CostingItem Item(string code, bool purchased = false, decimal standard = 0m, decimal current = 0m)
    {
        var item = new CostingItem(Guid.NewGuid(), code, code, purchased, standard, current);
        _items.Add(item);
        _source.Setup(s => s.FindItemAsync(item.Id, It.IsAny<CancellationToken>())).ReturnsAsync(item);
        return item;
    }

    private Guid Bom(CostingItem item, decimal quantity, CostingBomComponent[] components, params CostingBomOutput[] outputs)
    {
        var bom = new CostingBom(Guid.NewGuid(), quantity, components, outputs);
        _source.Setup(s => s.FindEffectiveBomAsync(item.Id, Date, It.IsAny<CancellationToken>())).ReturnsAsync(bom);
        return bom.Id;
    }
}
