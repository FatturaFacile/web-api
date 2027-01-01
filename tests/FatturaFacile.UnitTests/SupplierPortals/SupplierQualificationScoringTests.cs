// <copyright file="SupplierQualificationScoringTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>Weighted score, bands, risk levels and the newest check of each kind.</summary>
public sealed class SupplierQualificationScoringTests
{
    /// <summary>The score is normalised by the weights and the highest score of each criterion.</summary>
    [Fact]
    public void WeightedScore_NormalisesWeightsAndMaximums()
    {
        var quality = new SupplierQualificationCriterion { Weight = 3m, MaxScore = 5 };
        var price = new SupplierQualificationCriterion { Weight = 1m, MaxScore = 10 };
        var scores = new Dictionary<Guid, decimal> { [quality.Id] = 4m, [price.Id] = 5m };

        Assert.Equal(72.50m, SupplierQualificationScoring.WeightedScore([quality, price], scores));
        Assert.Equal(0m, SupplierQualificationScoring.WeightedScore([], scores));
    }

    /// <summary>The bands start at 80 and 60.</summary>
    /// <param name="total">The score.</param>
    /// <param name="band">The expected band.</param>
    /// <param name="outcome">The expected outcome.</param>
    [Theory]
    [InlineData(80, "A", "qualified")]
    [InlineData(79.99, "B", "conditional")]
    [InlineData(60, "B", "conditional")]
    [InlineData(59.99, "C", "not_qualified")]
    public void BandOf_FollowsThresholds(double total, string band, string outcome) =>
        Assert.Equal((band, outcome), SupplierQualificationScoring.BandOf((decimal)total));

    /// <summary>The level follows the points.</summary>
    /// <param name="points">The points.</param>
    /// <param name="level">The expected level.</param>
    [Theory]
    [InlineData(0, "none")]
    [InlineData(5, "low")]
    [InlineData(20, "medium")]
    [InlineData(50, "high")]
    [InlineData(100, "critical")]
    public void LevelOf_FollowsPoints(int points, string level) => Assert.Equal(level, SupplierRiskEvaluator.LevelOf(points));

    /// <summary>Only the newest check of a kind counts.</summary>
    [Fact]
    public void Newest_KeepsTheLatestOfEachKind()
    {
        var old = new SupplierCheck { CheckType = "vies_vat", Result = "failed", CheckedAt = new DateOnly(2026, 1, 1) };
        var recent = new SupplierCheck { CheckType = "vies_vat", Result = "passed", CheckedAt = new DateOnly(2026, 6, 1) };
        var other = new SupplierCheck { CheckType = "sanctions", Result = "passed" };

        var newest = SupplierRiskEvaluator.Newest([old, recent, other]);

        Assert.Equal(2, newest.Count);
        Assert.Contains(recent, newest);
        Assert.DoesNotContain(old, newest);
    }
}
