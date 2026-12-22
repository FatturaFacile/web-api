// <copyright file="IntrastatLineBuilderProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intrastat;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The lines that the rows of the invoices make with the profiles of the products.</summary>
public sealed class IntrastatLineBuilderProfileTests
{
    private static readonly DateOnly Day = new(2026, 3, 10);
    private static readonly Guid Laptop = Guid.NewGuid();
    private static readonly Guid Consulting = Guid.NewGuid();

    /// <summary>The profile fills the CN8 code, the net mass, the units, the origin and the province of the goods.</summary>
    [Fact]
    public void Build_FillsTheGoodsFromTheProfile()
    {
        var profiles = Profiles(Goods(Laptop, cn8: "84713000", mass: 1.5m, units: 2m, origin: "CN", province: "MI"));

        var build = IntrastatLineBuilder.Build([Row("A-1", 100, Laptop, quantity: 4m)], IntrastatPeriodicities.Monthly, unclassifiedAs: null, new IntrastatLineDefaults { ProvinceCode = "RM" }, profiles);

        var line = Assert.Single(build.Lines);
        Assert.Equal(IntrastatSections.Goods, line.Section);
        Assert.Equal("84713000", line.Cn8Code);
        Assert.Equal(6, line.NetMassKg);
        Assert.Equal(8, line.SupplementaryUnits);
        Assert.Equal("CN", line.OriginCountryCode);
        Assert.Equal("MI", line.ProvinceCode);
        Assert.Empty(build.Warnings);
    }

    /// <summary>The CN8 code and the origin of the row win over the profile, and the defaults give way to the profile.</summary>
    [Fact]
    public void Build_PrefersTheRowToTheProfile()
    {
        var profiles = Profiles(Goods(Laptop, cn8: "84713000", mass: 1m, origin: "CN"));

        var build = IntrastatLineBuilder.Build([Row("A-1", 100, Laptop, cn8: "85044090", origin: "JP")], IntrastatPeriodicities.Monthly, null, new IntrastatLineDefaults(), profiles);

        Assert.Equal("85044090", build.Lines[0].Cn8Code);
        Assert.Equal("JP", build.Lines[0].OriginCountryCode);
        Assert.Equal(1, build.Lines[0].NetMassKg);
        Assert.Null(build.Lines[0].SupplementaryUnits);
    }

    /// <summary>A product that is a service makes a service line with the service code of the profile, even when the row has a CN8 code.</summary>
    [Fact]
    public void Build_MakesAServiceOfAServiceProfile()
    {
        var profiles = Profiles(new IntrastatProductProfile { ProductId = Consulting, SupplyKind = IntrastatSupplyKinds.Services, ServiceCode = "620100" });

        var build = IntrastatLineBuilder.Build(
            [Row("A-1", 100, Consulting), Row("A-1", 50, Consulting, cn8: "84713000")],
            IntrastatPeriodicities.Monthly,
            unclassifiedAs: null,
            new IntrastatLineDefaults { ServiceCode = "999999" },
            profiles);

        var line = Assert.Single(build.Lines);
        Assert.Equal(IntrastatSections.Services, line.Section);
        Assert.Equal("620100", line.ServiceCode);
        Assert.Equal(150, line.AmountEur);
        Assert.Null(line.NetMassKg);
    }

    /// <summary>Rows of the same line add up their net mass and units, and a net mass of less than a kilogram is one.</summary>
    [Fact]
    public void Build_AddsUpTheNetMassAndTheMinimumIsOneKilogram()
    {
        var profiles = Profiles(Goods(Laptop, cn8: "84713000", mass: 0.1m, units: 0.2m));

        var build = IntrastatLineBuilder.Build(
            [Row("A-1", 10, Laptop, quantity: 3m), Row("A-1", 10, Laptop, quantity: 3m), Row("A-1", 10, null)],
            IntrastatPeriodicities.Monthly,
            IntrastatSupplyKinds.Goods,
            new IntrastatLineDefaults(),
            profiles);

        Assert.Equal(2, build.Lines.Count);
        var withMass = build.Lines.Single(l => l.Cn8Code is not null);
        Assert.Equal(2, withMass.NetMassKg);
        Assert.Equal(2, withMass.SupplementaryUnits);
        Assert.Equal(["net_mass_missing", "goods_without_cn8"], build.Warnings);
        Assert.Null(build.Lines.Single(l => l.Cn8Code is null).NetMassKg);
    }

    /// <summary>A row without a quantity, a profile without a mass or an unknown product leaves the net mass empty.</summary>
    [Fact]
    public void Build_LeavesTheNetMassEmptyWhenItIsUnknown()
    {
        var profiles = Profiles(Goods(Laptop, cn8: "84713000", mass: 1m), Goods(Consulting, cn8: "84713001"));

        var build = IntrastatLineBuilder.Build(
            [Row("A-1", 10, Laptop, quantity: 0m), Row("A-2", 10, Consulting, quantity: 2m), Row("A-3", 10, Guid.NewGuid(), cn8: "85044090")],
            IntrastatPeriodicities.Monthly,
            null,
            new IntrastatLineDefaults(),
            profiles);

        Assert.Equal(3, build.Lines.Count);
        Assert.All(build.Lines, l => Assert.Null(l.NetMassKg));
        Assert.Equal(["net_mass_missing"], build.Warnings);
    }

    private static Dictionary<Guid, IntrastatProductProfile> Profiles(params IntrastatProductProfile[] profiles) => profiles.ToDictionary(p => p.ProductId);

    private static IntrastatProductProfile Goods(Guid product, string? cn8 = null, decimal? mass = null, decimal? units = null, string? origin = null, string? province = null) => new()
    {
        ProductId = product,
        SupplyKind = IntrastatSupplyKinds.Goods,
        Cn8Code = cn8,
        NetMassKg = mass,
        SupplementaryUnitsPerUnit = units,
        OriginCountryCode = origin,
        OriginProvinceCode = province,
    };

    private static IntrastatSourceLine Row(string document, long amount, Guid? product, decimal quantity = 1m, string? cn8 = null, string? origin = null) =>
        new(document, Day, "DE", "123456789", "Row", amount, amount, IsCredit: false, Day, cn8, origin, DeliveryTerm: null, product, quantity);
}
