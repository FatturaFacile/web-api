// <copyright file="PickRouteOptimizerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class PickRouteOptimizerTests
{
    private readonly Guid _item = Guid.NewGuid();

    [Fact]
    public void Sequence_WalksTheAislesInSNotation_UpOneAndDownTheNext()
    {
        var a1 = Place("A1-R1-B1", "Z1", "A1", "R1");
        var a1High = Place("A1-R2-B1", "Z1", "A1", "R2");
        var a2 = Place("A2-R1-B1", "Z1", "A2", "R1");
        var a2High = Place("A2-R2-B1", "Z1", "A2", "R2");
        Spot[] all = [a1, a1High, a2, a2High];

        var ordered = PickRouteOptimizer.Sequence([Stop(a2High), Stop(a1High), Stop(a2), Stop(a1)], Locations(all), Bins(all));

        Assert.Equal([a1.Bin.Id, a1High.Bin.Id, a2High.Bin.Id, a2.Bin.Id], ordered.Select(s => s.WarehouseBinId));
    }

    [Fact]
    public void Sequence_PutsBinsWithAManualPickSequenceFirst_InThatOrder()
    {
        var plain = Place("B1", "Z1", "A1", "R1");
        var second = Place("B2", "Z1", "A1", "R1", pickSequence: 20);
        var first = Place("B3", "Z1", "A1", "R1", pickSequence: 5);
        var tied = Place("B10", "Z1", "A1", "R1", pickSequence: 20);
        Spot[] all = [plain, second, first, tied];

        var ordered = PickRouteOptimizer.Sequence([Stop(plain), Stop(tied), Stop(second), Stop(first)], Locations(all), Bins(all));

        Assert.Equal([first.Bin.Id, second.Bin.Id, tied.Bin.Id, plain.Bin.Id], ordered.Select(s => s.WarehouseBinId));
    }

    [Fact]
    public void Sequence_ToleratesBinsWithoutALocation_AndKeepsEqualStopsInTheirOrder()
    {
        var unknown = Guid.NewGuid();
        var known = Place("B1", "Z1", "A1", "R1");
        var first = new PickStop(_item, unknown, null, 1m);
        var second = new PickStop(_item, unknown, null, 2m);

        var ordered = PickRouteOptimizer.Sequence([first, second, Stop(known)], Locations(known), Bins(known));

        Assert.Equal(3, ordered.Count);
        Assert.Equal(1m, ordered.First(s => s.WarehouseBinId == unknown).Quantity);
        Assert.Equal(2m, ordered.Last(s => s.WarehouseBinId == unknown).Quantity);
    }

    [Fact]
    public void Sequence_OrdersZonesBeforeAisles()
    {
        var late = Place("B1", "Z2", "A1", "R1");
        var early = Place("B1", "Z1", "A9", "R1");
        Spot[] all = [late, early];

        var ordered = PickRouteOptimizer.Sequence([Stop(late), Stop(early)], Locations(all), Bins(all));

        Assert.Equal([early.Bin.Id, late.Bin.Id], ordered.Select(s => s.WarehouseBinId));
    }

    private static Dictionary<Guid, BinLocation> Locations(params Spot[] spots) => spots.ToDictionary(s => s.Bin.Id, s => s.Location);

    private static Dictionary<Guid, WarehouseBin> Bins(params Spot[] spots) => spots.ToDictionary(s => s.Bin.Id, s => s.Bin);

    private static Spot Place(string code, string zone, string aisle, string rack, int? pickSequence = null)
    {
        var bin = new WarehouseBin(Guid.NewGuid(), code, "BC-" + code);
        bin.SetGeometry(pickSequence, null, null, null, null, null, null);
        return new Spot(bin, new BinLocation(bin.Id, Guid.NewGuid(), Guid.NewGuid(), zone, "standard", aisle, rack));
    }

    private PickStop Stop(Spot spot) => new(_item, spot.Bin.Id, null, 1m);

    private sealed record Spot(WarehouseBin Bin, BinLocation Location);
}
