// <copyright file="UsTaxJurisdictionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class UsTaxJurisdictionTests
{
    [Fact]
    public void Constructor_KeepsTheFields()
    {
        var jurisdiction = new UsTaxJurisdiction(" US-CA ", " California ", "ca", "state");

        Assert.Equal(("US-CA", "California", "CA", "state", true), (jurisdiction.Code, jurisdiction.Name, jurisdiction.State, jurisdiction.Level, jurisdiction.IsActive));
        Assert.Null(jurisdiction.County);
    }

    [Fact]
    public void Constructor_RejectsAnUnknownLevel() =>
        Assert.Throws<ArgumentException>(() => new UsTaxJurisdiction("X", "X", "CA", "region"));

    [Fact]
    public void Constructor_RejectsABadState() =>
        Assert.Throws<ArgumentException>(() => new UsTaxJurisdiction("X", "X", "California", "state"));

    [Theory]
    [InlineData("county")]
    [InlineData("city")]
    [InlineData("special")]
    public void Constructor_RequiresTheLocatorOfTheLevel(string level) =>
        Assert.Throws<ArgumentException>(() => new UsTaxJurisdiction("X", "X", "CA", level, county: " ", city: null, zipPrefix: string.Empty));

    [Fact]
    public void Constructor_KeepsTheLocators()
    {
        var jurisdiction = new UsTaxJurisdiction("C", "County", "CA", "county", county: " Kern ", city: "Town", zipPrefix: "93");

        Assert.Equal(("Kern", "Town", "93"), (jurisdiction.County, jurisdiction.City, jurisdiction.ZipPrefix));
    }

    [Fact]
    public void Revise_ReplacesTheAttributes()
    {
        var jurisdiction = new UsTaxJurisdiction("C", "City", "NY", "city", city: "Albany");

        jurisdiction.Revise("C2", "City 2", null, "Troy", null, isActive: false);

        Assert.Equal(("C2", "City 2", "Troy", false), (jurisdiction.Code, jurisdiction.Name, jurisdiction.City, jurisdiction.IsActive));
    }

    [Fact]
    public void Revise_KeepsTheLocatorRequired()
    {
        var jurisdiction = new UsTaxJurisdiction("C", "City", "NY", "city", city: "Albany");

        Assert.Throws<ArgumentException>(() => jurisdiction.Revise("C", "City", null, null, null, isActive: true));
    }

    [Fact]
    public void Covers_AStateCoversEverything() =>
        Assert.True(new UsTaxJurisdiction("S", "S", "CA", "state").Covers(null, null, null));

    [Fact]
    public void Covers_ACountyMatchesIgnoringCase()
    {
        var jurisdiction = new UsTaxJurisdiction("C", "C", "CA", "county", county: "Kern");

        Assert.True(jurisdiction.Covers(" kern ", null, null));
        Assert.False(jurisdiction.Covers("Fresno", null, null));
        Assert.False(jurisdiction.Covers(null, null, null));
    }

    [Fact]
    public void Covers_ACityMatchesIgnoringCase()
    {
        var jurisdiction = new UsTaxJurisdiction("C", "C", "CA", "city", city: "Fresno");

        Assert.True(jurisdiction.Covers(null, "FRESNO", null));
        Assert.False(jurisdiction.Covers(null, "Kern", null));
    }

    [Fact]
    public void Covers_ASpecialDistrictMatchesTheZipPrefix()
    {
        var jurisdiction = new UsTaxJurisdiction("Z", "Z", "CA", "special", zipPrefix: "941");

        Assert.True(jurisdiction.Covers(null, null, "94105"));
        Assert.False(jurisdiction.Covers(null, null, "90001"));
        Assert.False(jurisdiction.Covers(null, null, null));
        Assert.False(jurisdiction.Covers(null, null, string.Empty));
    }

    [Fact]
    public void AssignTenant_KeepsTheTenant()
    {
        var jurisdiction = new UsTaxJurisdiction("S", "S", "CA", "state");
        var tenant = Guid.NewGuid();

        jurisdiction.AssignTenant(tenant);

        Assert.Equal(tenant, jurisdiction.TenantId);
    }
}
