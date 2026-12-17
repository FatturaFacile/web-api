// <copyright file="QmcConditionAndPeriodTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Kpis;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.UnitTests.Application.QualityMaintenance;

/// <summary>Tests of the condition evaluation, KPI periods.</summary>
public sealed class QmcConditionAndPeriodTests
{
    /// <summary>Thresholds are reached from the side of the direction.</summary>
    /// <param name="value">The value.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="warning">The warning threshold.</param>
    /// <param name="critical">The critical threshold.</param>
    /// <param name="expected">The status expected.</param>
    [Theory]
    [InlineData(69, "above", 70, 90, "normal")]
    [InlineData(70, "above", 70, 90, "warning")]
    [InlineData(90, "above", 70, 90, "critical")]
    [InlineData(5, "below", 3, 1, "normal")]
    [InlineData(3, "below", 3, 1, "warning")]
    [InlineData(1, "below", 3, 1, "critical")]
    public void Evaluate_FollowsTheDirection(int value, string direction, int warning, int critical, string expected) =>
        Assert.Equal(expected, QmcConditionEvaluator.Evaluate(value, direction, warning, critical));

    /// <summary>The warning threshold must come first.</summary>
    /// <param name="direction">The direction.</param>
    /// <param name="warning">The warning threshold.</param>
    /// <param name="critical">The critical threshold.</param>
    /// <param name="expected">The answer expected.</param>
    [Theory]
    [InlineData("above", 1, 2, true)]
    [InlineData("above", 3, 2, false)]
    [InlineData("below", 3, 2, true)]
    [InlineData("below", 1, 2, false)]
    public void AreCoherent_ChecksTheOrder(string direction, int warning, int critical, bool expected) =>
        Assert.Equal(expected, QmcConditionEvaluator.AreCoherent(direction, warning, critical));

    /// <summary>The default period is the last 90 days.</summary>
    [Fact]
    public void Period_DefaultsToNinetyDays()
    {
        var period = QmcKpiPeriod.Of(from: null, to: null, new DateOnly(2026, 3, 31));

        Assert.Equal(new DateOnly(2026, 1, 1), period.From);
        Assert.Equal(90 * 24m, period.Hours);
        Assert.Equal(24m, QmcKpiPeriod.Of("2026-05-01", to: null, new DateOnly(2026, 3, 31)).Hours);
    }

    /// <summary>A share of nothing is empty.</summary>
    [Fact]
    public void Percent_IsEmptyWithoutWhole()
    {
        Assert.Null(QmcPercent.Of(0, 0));
        Assert.Equal(33.33m, QmcPercent.Of(1, 3));
    }
}
