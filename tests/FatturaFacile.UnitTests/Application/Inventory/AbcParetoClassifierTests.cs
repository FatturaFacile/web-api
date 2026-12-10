// <copyright file="AbcParetoClassifierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Abc;
using FatturaFacile.Application.Inventory.Shared;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class AbcParetoClassifierTests
{
    private static readonly Guid One = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1);
    private static readonly Guid Two = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2);
    private static readonly Guid Three = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3);
    private static readonly Guid Four = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4);

    [Fact]
    public void Classify_SplitsTheCumulativeShareIntoClasses()
    {
        var rows = AbcParetoClassifier.Classify([new AbcEntry(One, 70m), new AbcEntry(Two, 20m), new AbcEntry(Three, 7m), new AbcEntry(Four, 3m)], 80m, 95m);

        Assert.Equal([One, Two, Three, Four], rows.Select(r => r.Id));
        Assert.Equal(["A", "B", "B", "C"], rows.Select(r => r.AbcClass));
        Assert.Equal([1, 2, 3, 4], rows.Select(r => r.Rank));
        Assert.Equal(70m, rows[0].CumulativeShare);
        Assert.Equal(100m, rows[3].CumulativeShare);
    }

    [Fact]
    public void Classify_AlwaysPutsTheBiggestConsumerInClassA()
    {
        var rows = AbcParetoClassifier.Classify([new AbcEntry(One, 95m), new AbcEntry(Two, 5m)], 50m, 60m);

        Assert.Equal("A", rows[0].AbcClass);
        Assert.Equal("C", rows[1].AbcClass);
    }

    [Fact]
    public void Classify_KeepsTiedItemsInTheSameClass()
    {
        var rows = AbcParetoClassifier.Classify([new AbcEntry(One, 50m), new AbcEntry(Two, 25m), new AbcEntry(Three, 25m)], 60m, 90m);

        Assert.Equal("A", rows[0].AbcClass);
        Assert.Equal(rows[1].AbcClass, rows[2].AbcClass);
        Assert.Equal(rows[1].CumulativeShare, rows[2].CumulativeShare);
        Assert.Equal("B", rows[1].AbcClass);
    }

    [Fact]
    public void Classify_PutsItemsWithoutConsumptionInClassC()
    {
        var rows = AbcParetoClassifier.Classify([new AbcEntry(One, 0m), new AbcEntry(Two, 0m)], 80m, 95m);

        Assert.All(rows, row => Assert.Equal("C", row.AbcClass));
        Assert.All(rows, row => Assert.Equal(100m, row.CumulativeShare));
    }

    [Fact]
    public void Classify_HandlesNoItems_AndRequiresItsArgument()
    {
        Assert.Empty(AbcParetoClassifier.Classify([], 80m, 95m));
        Assert.Throws<ArgumentNullException>(() => AbcParetoClassifier.Classify(null!, 80m, 95m));
    }

    [Fact]
    public void InventoryMath_RoundsQuantitiesAndAmounts()
    {
        Assert.Equal(1.2346m, InventoryMath.Quantity(1.23455m));
        Assert.Equal(1.24m, InventoryMath.Amount(1.235m));
        Assert.Equal(7.5m, InventoryMath.ValueOf(3m, 2.5m));
    }
}
