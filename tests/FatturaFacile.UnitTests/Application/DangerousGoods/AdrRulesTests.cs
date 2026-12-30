// <copyright file="AdrRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DangerousGoods.Calculation;
using FatturaFacile.Domain.DangerousGoods;

namespace FatturaFacile.UnitTests.Application.DangerousGoods;

/// <summary>The ADR points, codes and mixed loading rules.</summary>
public sealed class AdrRulesTests
{
    /// <summary>Category 2 litres count three points each; above 1,000 the full ADR applies.</summary>
    /// <param name="litres">The quantity.</param>
    /// <param name="points">The expected points.</param>
    /// <param name="full">Whether the full ADR applies.</param>
    [Theory]
    [InlineData(100, 300, false)]
    [InlineData(333, 999, false)]
    [InlineData(400, 1200, true)]
    public void Points_FollowThe1000Rule(int litres, int points, bool full)
    {
        var result = AdrPointsCalculator.Calculate([Line("a", "3", 2, litres)]);

        Assert.Equal(points, result.TotalPoints);
        Assert.Equal(full, result.RequiresFullAdr);
    }

    /// <summary>Any quantity of category 0 requires the full ADR.</summary>
    [Fact]
    public void CategoryZero_AlwaysRequiresTheFullAdr()
    {
        var result = AdrPointsCalculator.Calculate([Line("a", "6.1", 0, 1)]);

        Assert.True(result.RequiresFullAdr);
        Assert.True(result.HasCategoryZero);
        Assert.Contains("DRIVER_CFP_ADR", result.Requirements);
    }

    /// <summary>The most restrictive tunnel code wins and decides which tunnels may be used.</summary>
    [Fact]
    public void Tunnels_AreNormalizedAndCompared()
    {
        Assert.Equal("D/E", AdrCodes.NormalizeTunnel("(D/E)"));
        Assert.Null(AdrCodes.NormalizeTunnel("Z"));
        Assert.Equal("B", AdrCodes.MostRestrictiveTunnel(["(E)", "(B)", null]));
        Assert.False(AdrCodes.MayPass("(D)", "E"));
        Assert.True(AdrCodes.MayPass("(D)", "C"));
        Assert.True(AdrCodes.MayPass(null, "E"));
    }

    /// <summary>A unique formula identifier has sixteen characters in four groups.</summary>
    [Fact]
    public void Ufi_IsNormalized()
    {
        Assert.Equal("N1QS-U5A2-9009-2U5H", AdrCodes.NormalizeUfi("n1qs u5a2-9009 2u5h"));
        Assert.Null(AdrCodes.NormalizeUfi("too-short"));
        Assert.Null(AdrCodes.NormalizeUfi(null));
    }

    /// <summary>Units of mass and volume are converted; counts are not.</summary>
    [Fact]
    public void Units_AreConverted()
    {
        Assert.Equal((0.001m, AdrValues.Kilograms), AdrCodes.ResolveUnit("g"));
        Assert.Equal((0.01m, AdrValues.Litres), AdrCodes.ResolveUnit("CL"));
        Assert.Null(AdrCodes.ResolveUnit("PZ"));
    }

    /// <summary>A rule refuses a pair of classes.</summary>
    [Fact]
    public void MixedLoading_RefusesProhibitedPairs()
    {
        var rules = new[] { new AdrMixedLoadingRule { ClassA = "3", ClassB = "5.1", Rule = MixedLoadingValidator.Prohibited, ReasonCode = "R" } };

        var violations = MixedLoadingValidator.Validate([Line("a", "3", 2, 1), Line("b", "5.1", 2, 1)], rules);

        Assert.Equal(MixedLoadingValidator.Prohibited, Assert.Single(violations).Rule);
        Assert.Empty(MixedLoadingValidator.Validate([Line("a", "3", 2, 1), Line("b", "8", 2, 1)], rules));
    }

    private static AdrLine Line(string key, string hazardClass, int category, decimal quantity) => new()
    {
        Key = key,
        ProductId = Guid.NewGuid(),
        Label = key,
        UnNumber = "1203",
        HazardClass = hazardClass,
        Labels = [hazardClass],
        TransportCategory = category,
        Basis = AdrValues.Litres,
        Quantity = quantity,
        ContentPerUnit = 1m,
        ContentUnit = AdrValues.Litres,
    };
}
