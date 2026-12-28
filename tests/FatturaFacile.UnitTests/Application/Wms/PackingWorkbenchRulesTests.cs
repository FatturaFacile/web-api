// <copyright file="PackingWorkbenchRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.PackingWorkbench;

namespace FatturaFacile.UnitTests.Application.Wms;

/// <summary>
/// The pure rules of the packing workbench: the carton packer, the shipping address lines and the number and label formats.
/// </summary>
public sealed class PackingWorkbenchRulesTests
{
    private static readonly PackagingType Box = new("BOX", "Box", 40m, 30m, 20m, 0.5m, 20m, 1m, "default", Cartonizable: true);

    [Fact]
    public void Pack_PutsSmallItemsInOneCarton_AndReportsWhatHasNoDimensions()
    {
        var items = new List<CartonPackerItem>
        {
            new(Guid.NewGuid(), "A", 2m, 1m, 10m, 10m, 10m),
            new(Guid.NewGuid(), "B", 1m, 1m, null, null, null),
        };

        var plan = CartonPacker.Pack(items, [Box], 85m);

        Assert.Single(plan.Parcels);
        Assert.Equal(0, plan.Summary.UnpackableCount);
        Assert.Contains("B", plan.MissingDimensions);
        Assert.Equal("BOX", plan.Parcels[0].CartonCode);
        Assert.True(plan.Parcels[0].GrossWeightKg >= plan.Parcels[0].ContentWeightKg + plan.Parcels[0].TareKg);
    }

    [Fact]
    public void Pack_ReportsAnItemThatFitsNoCarton()
    {
        var items = new List<CartonPackerItem> { new(Guid.NewGuid(), "HUGE", 1m, 1m, 100m, 100m, 100m) };

        var plan = CartonPacker.Pack(items, [Box], 85m);

        Assert.Empty(plan.Parcels);
        Assert.Equal("HUGE", Assert.Single(plan.Unpackable).Sku);
        Assert.Equal("dimensions", plan.Unpackable[0].Reason);
    }

    [Fact]
    public void Pack_ReportsAnItemThatIsTooHeavyForTheCarton()
    {
        var items = new List<CartonPackerItem> { new(Guid.NewGuid(), "LEAD", 1m, 50m, 10m, 10m, 10m) };

        var plan = CartonPacker.Pack(items, [Box], 85m);

        Assert.Equal("weight", Assert.Single(plan.Unpackable).Reason);
    }

    [Fact]
    public void Pack_SplitsAcrossCartons_WhenOneIsNotEnough()
    {
        var items = new List<CartonPackerItem> { new(Guid.NewGuid(), "BULK", 20m, 1m, 30m, 20m, 10m) };

        var plan = CartonPacker.Pack(items, [Box], 85m);

        Assert.True(plan.Parcels.Count > 1);
        Assert.Equal(plan.Parcels.Count, plan.Summary.ParcelCount);
        Assert.Equal(20m, plan.Parcels.SelectMany(p => p.Items).Sum(i => i.Quantity));
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("  ", 0)]
    [InlineData("Via Roma 1\r\n20100 Milano\n\nItalia", 3)]
    [InlineData(/*lang=json,strict*/ "{\"street\":\"Via Roma 1\",\"zip\":20100,\"flag\":true,\"city\":\" \"}", 2)]
    [InlineData("[\"Via Roma 1\",\"Milano\"]", 2)]
    [InlineData("42", 1)]
    [InlineData("{broken", 1)]
    public void AddressLines_ReadsJsonObjectsArraysAndFreeText(string? address, int count) =>
        Assert.Equal(count, PackingWorkbenchRules.AddressLines(address).Count);

    [Fact]
    public void Formats_AreNormalized()
    {
        Assert.Equal("PDF", PackingWorkbenchRules.NormalizeLabelFormat("pdf"));
        Assert.Equal("ZPL", PackingWorkbenchRules.NormalizeLabelFormat(null));
        Assert.Equal("ZPL", PackingWorkbenchRules.NormalizeLabelFormat("zpl"));
        Assert.Equal("1.5", PackingWorkbenchRules.Number(1.5000m));
        Assert.Equal("3", PackingWorkbenchRules.Number(3m));
    }
}
