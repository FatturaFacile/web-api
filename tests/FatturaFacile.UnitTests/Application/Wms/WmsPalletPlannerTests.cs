// <copyright file="WmsPalletPlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Pallets;

namespace FatturaFacile.UnitTests.Application.Wms;

/// <summary>
/// The pallet planner and the address parser.
/// </summary>
public sealed class WmsPalletPlannerTests
{
    private static readonly PalletSpec Spec = new("euro_pallet", 120m, 80m, 25m, 100m, 60m, 85m);

    [Theory]
    [InlineData(null, 30, 20, 5, "dimensions")]
    [InlineData(130, 30, 20, 5, "footprint")]
    [InlineData(40, 30, 61, 5, "height")]
    [InlineData(40, 30, 20, 76, "weight")]
    public void Plan_LeavesOutWhatFitsNoPallet(int? length, int width, int height, int weight, string reason)
    {
        var parcel = new PalletCandidate(Guid.NewGuid(), Guid.NewGuid(), weight, length, width, height, true);

        var result = PalletPlanner.Plan([parcel], Spec);

        Assert.Empty(result.Pallets);
        Assert.Equal(reason, Assert.Single(result.Unplaced).Reason);
    }

    [Fact]
    public void Plan_FillsLayersThenOpensPalletsByWeightAndHeight()
    {
        var order = Guid.NewGuid();
        var parcels = Enumerable.Range(0, 5).Select(_ => new PalletCandidate(Guid.NewGuid(), order, 20m, 60m, 40m, 30m, true)).ToList();

        var result = PalletPlanner.Plan(parcels, Spec);

        Assert.Equal(2, result.Pallets.Count);
        Assert.Equal((3, 1, 60m, 85m), (result.Pallets[0].ParcelsCount, result.Pallets[0].OrdersCount, result.Pallets[0].ParcelsWeightKg, result.Pallets[0].GrossWeightKg));
        Assert.Equal((2, 30m), (result.Pallets[1].ParcelsCount, result.Pallets[1].StackHeightCm));
    }

    [Fact]
    public void Plan_PutsNothingOnTopOfAParcelThatCannotCarry()
    {
        var order = Guid.NewGuid();
        var flat = new PalletCandidate(Guid.NewGuid(), order, 1m, 100m, 80m, 10m, false);
        var other = new PalletCandidate(Guid.NewGuid(), order, 1m, 100m, 80m, 10m, false);

        var result = PalletPlanner.Plan([flat, other], Spec);

        Assert.Equal(2, result.Pallets.Count);
        Assert.All(result.Pallets, p => Assert.True(p.IsCapped));
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData("Via Roma 1, 20100 Milano it", "IT", "20100")]
    [InlineData(/*lang=json,strict*/ "{\"country_code\":\"ch\",\"zip\":8001}", "CH", "8001")]
    [InlineData("{broken", null, null)]
    public void Parse_ReadsCountryAndPostalCode(string? address, string? country, string? postal)
    {
        var parsed = ShippingAddressParser.Parse(address);

        Assert.Equal((country, postal), (parsed.Country, parsed.PostalCode));
    }
}
