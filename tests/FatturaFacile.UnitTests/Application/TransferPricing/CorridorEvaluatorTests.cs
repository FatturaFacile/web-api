// <copyright file="CorridorEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;

namespace FatturaFacile.UnitTests.Application.TransferPricing;

/// <summary>Covers the profit level indicators and their position in the range.</summary>
public sealed class CorridorEvaluatorTests
{
    /// <summary>A value is placed against the range, with a warning zone inside its boundaries.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The status.</param>
    [Theory]
    [InlineData(3.9, CorridorEvaluator.Below)]
    [InlineData(4, CorridorEvaluator.Warning)]
    [InlineData(6, CorridorEvaluator.Within)]
    [InlineData(8, CorridorEvaluator.Warning)]
    [InlineData(8.1, CorridorEvaluator.Above)]
    public void Status_PlacesTheValue(double value, string expected) =>
        Assert.Equal(expected, CorridorEvaluator.Status(Math.Round((decimal)value, 8, MidpointRounding.ToEven), 4m, 8m, 10m));

    /// <summary>The profit for a target gives that indicator back.</summary>
    /// <param name="indicator">The indicator.</param>
    /// <param name="target">The target.</param>
    [Theory]
    [InlineData(CorridorEvaluator.NetCostPlus, 8)]
    [InlineData(CorridorEvaluator.Ros, 5)]
    [InlineData(CorridorEvaluator.Berry, 1.1)]
    [InlineData(CorridorEvaluator.Roce, 12)]
    public void MarkupForTarget_ReachesTheTarget(string indicator, double target)
    {
        var markup = CorridorEvaluator.MarkupForTarget(indicator, Math.Round((decimal)target, 8, MidpointRounding.ToEven), 1000m, 200m, 500m);

        var value = CorridorEvaluator.Indicator(indicator, markup, 1000m, 200m, 500m);

        Assert.Equal(Math.Round((decimal)target, 8, MidpointRounding.ToEven), Math.Round(value!.Value, 2, MidpointRounding.AwayFromZero));
    }

    /// <summary>A zero denominator has no value, and the direction follows the sign.</summary>
    [Fact]
    public void EdgeCases_AreHandled()
    {
        Assert.Null(CorridorEvaluator.Indicator(CorridorEvaluator.NetCostPlus, 10m, 0m, 0m, 0m));
        Assert.Null(CorridorEvaluator.Indicator(CorridorEvaluator.Berry, 10m, 0m, 0m, 0m));
        Assert.Null(CorridorEvaluator.Indicator(CorridorEvaluator.Roce, 10m, 100m, 0m, 0m));
        Assert.Equal(0m, CorridorEvaluator.MarkupForTarget(CorridorEvaluator.Ros, 100m, 1000m, 0m, 0m));
        Assert.Equal("TRUE_UP", CorridorEvaluator.Direction(1m));
        Assert.Equal("TRUE_DOWN", CorridorEvaluator.Direction(-1m));
        Assert.Equal("NONE", CorridorEvaluator.Direction(0m));
    }
}
