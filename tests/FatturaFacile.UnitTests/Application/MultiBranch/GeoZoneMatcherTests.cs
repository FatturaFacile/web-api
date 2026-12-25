// <copyright file="GeoZoneMatcherTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Domain.MultiBranch;

namespace FatturaFacile.UnitTests.Application.MultiBranch;

/// <summary>Zone matching of the geographic price lists.</summary>
public sealed class GeoZoneMatcherTests
{
    private static readonly Guid Branch = new(0x0190aaaa, 0, 0x7000, 0x80, 0, 0, 0, 0, 0, 0, 0x01);

    private static readonly GeoZones Zones = new(["CH"], ["TI"], ["Lombardia"], ["CO"], [Branch.ToString("D")]);

    /// <summary>The closest match gives the specificity.</summary>
    /// <param name="country">The country.</param>
    /// <param name="canton">The canton.</param>
    /// <param name="region">The region.</param>
    /// <param name="province">The province.</param>
    /// <param name="expected">The specificity.</param>
    [Theory]
    [InlineData("CH", "TI", null, null, 3)]
    [InlineData("IT", null, null, "co", 3)]
    [InlineData("IT", null, "LOMBARDIA", "MI", 2)]
    [InlineData("ch", "ZH", null, null, 1)]
    public void Specificity_RanksTheMatch(string? country, string? canton, string? region, string? province, int expected) =>
        Assert.Equal(expected, GeoZoneMatcher.Specificity(Zones, country, canton, region, province, branchId: null));

    /// <summary>The branch is the closest match, and a list without zones applies everywhere.</summary>
    [Fact]
    public void Specificity_HandlesBranchesEverywhereAndNoMatch()
    {
        Assert.Equal(4, GeoZoneMatcher.Specificity(Zones, "CH", "TI", null, null, Branch));
        Assert.Equal(0, GeoZoneMatcher.Specificity(null, "FR", null, null, null, branchId: null));
        Assert.Equal(0, GeoZoneMatcher.Specificity(GeoZones.Everywhere, null, null, null, null, branchId: null));
        Assert.Null(GeoZoneMatcher.Specificity(Zones, "FR", null, null, null, Guid.NewGuid()));
    }

    /// <summary>Codes are trimmed, upper-cased and deduplicated.</summary>
    [Fact]
    public void Normalize_CleansTheCodes()
    {
        var clean = GeoZoneMatcher.Normalize(new GeoZones([" ch ", "CH", " "], ["ti"], [], [], [Branch.ToString("D").ToUpperInvariant()]));

        Assert.Equal(["CH"], clean.Countries);
        Assert.Equal(["TI"], clean.Cantons);
        Assert.Equal([Branch.ToString("D")], clean.BranchIds);
    }
}
