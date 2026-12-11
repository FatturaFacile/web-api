// <copyright file="PutawayLayoutTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Inventory.Putaway;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class PutawayLayoutTests
{
    private static readonly BinOccupancyDto Empty = new("0.0000", "0.000", "0.00000", 0);

    [Fact]
    public void DistanceToDock_IsTheStraightLineToTheNearestDock()
    {
        var bin = Bin("B", x: 3m, y: 4m, z: 0m);
        var near = Bin("D1", x: 0m, y: 0m);
        var far = Bin("D2", x: 30m, y: 40m, z: 0m);

        Assert.Equal(5d, PutawayLayout.DistanceToDock(bin, [far, near]));
        Assert.Equal(7d, PutawayLayout.DistanceToDock(Bin("E", x: 0m, y: 0m, z: 7m), [near]));
    }

    [Fact]
    public void DistanceToDock_IsUnknownWithoutDocksOrCoordinates()
    {
        var dock = Bin("D", x: 0m, y: 0m);

        Assert.Null(PutawayLayout.DistanceToDock(Bin("B", x: 1m, y: 1m), []));
        Assert.Null(PutawayLayout.DistanceToDock(Bin("B"), [dock]));
        Assert.Null(PutawayLayout.DistanceToDock(Bin("B", x: 1m), [dock]));
        Assert.Throws<ArgumentNullException>(() => PutawayLayout.DistanceToDock(null!, []));
        Assert.Throws<ArgumentNullException>(() => PutawayLayout.DistanceToDock(dock, null!));
    }

    [Fact]
    public void Docks_AreShippingBinsForFastMoversAndReceivingBinsForSlowOnes()
    {
        var shipping = Bin("S", x: 0m, y: 0m, type: "shipping");
        var receiving = Bin("R", x: 1m, y: 1m, type: "receiving");
        var unplaced = Bin("U", type: "shipping");
        var layout = Layout([shipping, receiving, unplaced]);

        Assert.Equal([shipping.Id], layout.Docks("A").Select(b => b.Id));
        Assert.Equal([receiving.Id], layout.Docks("C").Select(b => b.Id));
        Assert.Empty(layout.Docks("B"));
        Assert.Empty(layout.Docks(null));
    }

    [Fact]
    public void Storable_ExcludesLockedBinsOtherTypesAndBlockedZones()
    {
        var storage = Bin("A");
        var locked = Bin("B");
        locked.SetLock(true, "Broken");
        var dock = Bin("C", type: "receiving");
        var quarantine = Bin("D");
        var layout = Layout([storage, locked, dock, quarantine], zoneTypeOf: bin => bin.Id == quarantine.Id ? "quarantine" : "storage");

        Assert.Equal([storage.Id], layout.Storable.Select(b => b.Id));
    }

    [Fact]
    public void Candidates_FollowTheTargetOfTheRule()
    {
        var first = Bin("A", type: "storage");
        var second = Bin("B", type: "picking");
        var third = Bin("C", type: "picking");
        var zones = new Dictionary<Guid, Guid> { [first.Id] = Guid.CreateVersion7(), [second.Id] = Guid.CreateVersion7(), [third.Id] = Guid.CreateVersion7() };
        var layout = Layout([first, second, third], zoneIdOf: bin => zones[bin.Id]);
        var byBin = Rule();
        byBin.Target(null, second.Id, null);
        var byZone = Rule();
        byZone.Target(zones[third.Id], null, null);
        var byType = Rule();
        byType.Target(null, null, "picking");
        var narrowed = Rule();
        narrowed.Target(zones[second.Id], null, "storage");

        Assert.Equal([second.Id], layout.Candidates(byBin).Select(b => b.Id));
        Assert.Equal([third.Id], layout.Candidates(byZone).Select(b => b.Id));
        Assert.Equal([second.Id, third.Id], layout.Candidates(byType).Select(b => b.Id));
        Assert.Empty(layout.Candidates(narrowed));
        Assert.Throws<ArgumentNullException>(() => layout.Candidates(null!));
    }

    [Fact]
    public void Rank_PutsTheBinsOfTheItemFirstWhenConsolidating_AndTheEmptyOnesFirstOtherwise()
    {
        var holds = Bin("C-holds");
        var other = Bin("B-other");
        var empty = Bin("A-empty");
        var item = Guid.CreateVersion7();
        var stock = new[] { Quant(holds.Id, item), Quant(other.Id, Guid.CreateVersion7()) };
        var layout = Layout([holds, other, empty], stock: stock);
        IReadOnlyList<WarehouseBin> bins = [other, empty, holds];

        var consolidate = layout.Rank(bins, item, PutawayRule.Consolidate, []);
        var emptyFirst = layout.Rank(bins, item, PutawayRule.EmptyBin, []);
        var fixedLocation = layout.Rank(bins, item, PutawayRule.FixedLocation, []);

        Assert.Equal(["C-holds", "A-empty", "B-other"], consolidate.Select(b => b.Code));
        Assert.Equal(["A-empty", "B-other", "C-holds"], emptyFirst.Select(b => b.Code));
        Assert.Equal(["A-empty", "B-other", "C-holds"], fixedLocation.Select(b => b.Code));
        Assert.Throws<ArgumentNullException>(() => layout.Rank(null!, item, PutawayRule.Consolidate, []));
    }

    [Fact]
    public void Rank_BreaksTiesByDistanceThenPickSequenceThenCode()
    {
        var dock = Bin("D", x: 0m, y: 0m, type: "shipping");
        var near = Bin("Z-near", x: 1m, y: 0m);
        var sequenced = Bin("Y-seq");
        sequenced.SetGeometry(1, null, null, null, null, null, null);
        var unsequenced = Bin("A-none");
        var layout = Layout([near, sequenced, unsequenced]);

        var ranked = layout.Rank([unsequenced, sequenced, near], Guid.CreateVersion7(), PutawayRule.FixedLocation, [dock]);

        Assert.Equal(["Z-near", "Y-seq", "A-none"], ranked.Select(b => b.Code));
    }

    [Fact]
    public void PathOf_JoinsTheCodesOfTheLocationAndTheBin()
    {
        var bin = Bin("B7");
        var layout = Layout([bin]);

        Assert.Equal("Z-A-R-B7", layout.PathOf(bin));
        Assert.Equal("Z", layout.LocationOf(bin).ZoneCode);
        Assert.Equal(Empty, layout.OccupancyOf(bin));
        Assert.Empty(layout.HeldIn(bin));
        Assert.Throws<ArgumentNullException>(() => layout.OccupancyOf(null!));
        Assert.Throws<ArgumentNullException>(() => layout.HeldIn(null!));
        Assert.Throws<ArgumentNullException>(() => layout.LocationOf(null!));
    }

    [Fact]
    public void HeldIn_ListsTheStockRecordsOfTheBin()
    {
        var bin = Bin("B");
        var item = Guid.CreateVersion7();
        var layout = Layout([bin, Bin("C")], stock: [Quant(bin.Id, item)]);

        Assert.Equal([item], layout.HeldIn(bin).Select(q => q.StockItemId));
    }

    [Fact]
    public void Context_CanBeEmpty() =>
        Assert.Equal(new PutawayContext(null, null, null, null), PutawayContext.Empty);

    private static PutawayRule Rule() => new(Guid.CreateVersion7(), PutawayRule.FixedLocation);

    private static StockQuant Quant(Guid bin, Guid item)
    {
        var quant = new StockQuant(bin, item, null);
        quant.Add(5m);
        return quant;
    }

    private static WarehouseBin Bin(string code, decimal? x = null, decimal? y = null, decimal? z = null, string type = "storage")
    {
        var bin = new WarehouseBin(Guid.CreateVersion7(), code, "BIN-" + code);
        bin.SetTypes(type, WarehouseBin.DefaultStorageType);
        bin.SetGeometry(null, x, y, z, null, null, null);
        return bin;
    }

    private static PutawayLayout Layout(
        IReadOnlyList<WarehouseBin> bins,
        Func<WarehouseBin, string>? zoneTypeOf = null,
        Func<WarehouseBin, Guid>? zoneIdOf = null,
        IReadOnlyList<StockQuant>? stock = null)
    {
        var warehouse = Guid.CreateVersion7();
        var located = bins.ToDictionary(
            b => b.Id,
            b => new BinLocation(b.Id, warehouse, zoneIdOf?.Invoke(b) ?? Guid.Empty, "Z", zoneTypeOf?.Invoke(b) ?? "storage", "A", "R"));
        var occupancy = bins.ToDictionary(b => b.Id, _ => Empty);
        return new PutawayLayout(bins, located, occupancy, stock ?? []);
    }
}
