// <copyright file="HoneyRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Beekeeping;
using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.UnitTests.Beekeeping;

/// <summary>
/// Tests of the honey quality and foraging geometry rules.
/// </summary>
public sealed class HoneyRulesTests
{
    /// <summary>Moisture and HMF are rated against the statutory ceilings.</summary>
    /// <param name="moisture">The moisture.</param>
    /// <param name="hmf">The HMF.</param>
    /// <param name="moistureStatus">The expected moisture status.</param>
    /// <param name="hmfStatus">The expected HMF status.</param>
    /// <param name="marketable">Whether the honey may be sold.</param>
    [Theory]
    [InlineData(null, null, "unknown", "unknown", true)]
    [InlineData(18.0, 29.9, "ok", "ok", true)]
    [InlineData(18.1, 30.0, "warning", "warning", true)]
    [InlineData(20.1, 40.0, "critical", "warning", false)]
    [InlineData(17.0, 40.1, "ok", "critical", false)]
    public void Quality_RatesAgainstLimits(double? moisture, double? hmf, string moistureStatus, string hmfStatus, bool marketable)
    {
        var quality = new HoneyQuality((decimal?)moisture, (decimal?)hmf);

        Assert.Equal(moistureStatus, quality.MoistureStatus);
        Assert.Equal(hmfStatus, quality.HmfStatus);
        Assert.Equal(marketable, quality.IsMarketable);
        Assert.Equal(new[] { moistureStatus, hmfStatus }.Count(IsWarning), quality.GetWarnings().Count);
    }

    /// <summary>Circles overlap only when closer than the sum of their radii; apiaries without coordinates are ignored.</summary>
    [Fact]
    public void Overlaps_OnlyForTouchingCircles()
    {
        var near = new[] { Apiary(46m, 9m), Apiary(46m, 9m), Apiary(47m, 9m), new Apiary() };

        var pair = Assert.Single(ForagingGeometry.Overlaps(near));

        Assert.Equal(0d, pair.DistanceM);
        Assert.Equal(100d, pair.OverlapPercent);
        Assert.InRange(ForagingGeometry.DistanceM(46, 9, 47, 9), 111_000, 111_400);
        Assert.Equal(0d, Assert.Single(ForagingGeometry.Overlaps([Apiary(46m, 9m, 0), Apiary(46m, 9m)])).OverlapPercent);
    }

    private static bool IsWarning(string status) =>
        string.Equals(status, "warning", StringComparison.Ordinal) || string.Equals(status, "critical", StringComparison.Ordinal);

    private static Apiary Apiary(decimal latitude, decimal longitude, int radius = 3000) =>
        new() { Latitude = latitude, Longitude = longitude, ForagingRadiusM = radius };
}
