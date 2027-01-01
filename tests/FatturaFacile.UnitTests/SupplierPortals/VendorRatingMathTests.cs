// <copyright file="VendorRatingMathTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>Scoring rules of the vendor rating.</summary>
public sealed class VendorRatingMathTests
{
    private static readonly IReadOnlyDictionary<string, string?> NoSample = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>The tier follows the thresholds.</summary>
    /// <param name="score">The score.</param>
    /// <param name="tier">The expected tier.</param>
    [Theory]
    [InlineData(100, "A")]
    [InlineData(85, "A")]
    [InlineData(84.99, "B")]
    [InlineData(70, "B")]
    [InlineData(50, "C")]
    [InlineData(49.99, "BLOCKED")]
    public void TierFor_FollowsThresholds(double score, string tier) =>
        Assert.Equal(tier, VendorRatingMath.TierFor(VendorRatingMath.Defaults, (decimal)score));

    /// <summary>Only a fall to C or below is a downgrade.</summary>
    /// <param name="previous">The previous tier.</param>
    /// <param name="tier">The new tier.</param>
    /// <param name="expected">Whether it is a downgrade.</param>
    [Theory]
    [InlineData("A", "C", true)]
    [InlineData(null, "BLOCKED", true)]
    [InlineData("C", "BLOCKED", true)]
    [InlineData("A", "B", false)]
    [InlineData("C", "C", false)]
    [InlineData("BLOCKED", "C", false)]
    [InlineData("A", null, false)]
    public void IsDowngrade_OnlyFallsIntoTheLowTiers(string? previous, string? tier, bool expected) =>
        Assert.Equal(expected, VendorRatingMath.IsDowngrade(previous, tier));

    /// <summary>A missing indicator gives its weight to the others.</summary>
    [Fact]
    public void Combine_RedistributesTheWeightOfMissingData()
    {
        var (score, kpis) = VendorRatingMath.Combine(
            [new("delivery", 80m, NoSample), new("quality", null, NoSample), new("price", null, NoSample), new("compliance", 100m, NoSample)],
            VendorRatingMath.Defaults);

        Assert.Equal(85.45m, score);
        Assert.Equal("72.73", kpis[0].EffectiveWeight);
        Assert.False(kpis[1].DataAvailable);
        Assert.Null(kpis[1].EffectiveWeight);
    }

    /// <summary>A dossier alone does not rate a supplier.</summary>
    [Fact]
    public void Combine_ComplianceAloneIsUnrated()
    {
        var (score, kpis) = VendorRatingMath.Combine([new("compliance", 100m, NoSample)], VendorRatingMath.Defaults);

        Assert.Null(score);
        Assert.Null(Assert.Single(kpis).EffectiveWeight);
    }

    /// <summary>The profile rules are all reported.</summary>
    [Fact]
    public void Violations_ReportsEveryBrokenRule()
    {
        Assert.Empty(VendorRatingMath.Violations(VendorRatingMath.Defaults));
        var codes = VendorRatingMath.Violations(new(120m, 30m, 15m, 15m, 60m, 70m, 50m, 0)).Select(v => v.Code);
        Assert.Equal(["weight_out_of_range", "weights_must_sum_to_100", "thresholds_must_descend", "window_out_of_range"], codes);
    }

    /// <summary>Numbers are written with two decimals and shares of nothing are empty.</summary>
    [Fact]
    public void Text_UsesTwoDecimals()
    {
        Assert.Equal("66.67", VendorRatingMath.Text(VendorRatingMath.Percent(2m, 3m)));
        Assert.Null(VendorRatingMath.Text(VendorRatingMath.Percent(1m, 0m)));
        Assert.Equal(VendorRatingMath.Defaults, VendorRatingMath.Of(profile: null));
        Assert.Equal(0m, VendorRatingMath.Weight(VendorRatingMath.Defaults, "unknown"));
    }
}
