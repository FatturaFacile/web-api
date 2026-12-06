// <copyright file="PriceRoundingModesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class PriceRoundingModesTests
{
    [Fact]
    public void All_ListsEveryMode() =>
        Assert.Equal([PriceRoundingModes.None, PriceRoundingModes.Swiss005, PriceRoundingModes.HalfUp001], PriceRoundingModes.All);

    [Theory]
    [InlineData("NONE", true)]
    [InlineData("SWISS_005", true)]
    [InlineData("HALF_UP_001", true)]
    [InlineData("none", false)]
    [InlineData(null, false)]
    public void IsValid_ChecksTheSupportedModes(string? mode, bool expected) =>
        Assert.Equal(expected, PriceRoundingModes.IsValid(mode));

    [Theory]
    [InlineData(1.02, 1.0)]
    [InlineData(1.03, 1.05)]
    [InlineData(1.025, 1.05)]
    [InlineData(1.07, 1.05)]
    [InlineData(1.08, 1.10)]
    public void Apply_Swiss005_RoundsToTheNearestFiveCents(double price, double expected) =>
        Assert.Equal((decimal)expected, PriceRoundingModes.Apply((decimal)price, PriceRoundingModes.Swiss005));

    [Theory]
    [InlineData(1.004, 1.00)]
    [InlineData(1.005, 1.01)]
    [InlineData(1.994, 1.99)]
    public void Apply_HalfUp_RoundsToTwoDecimals(double price, double expected) =>
        Assert.Equal((decimal)expected, PriceRoundingModes.Apply((decimal)price, PriceRoundingModes.HalfUp001));

    [Theory]
    [InlineData(PriceRoundingModes.None)]
    [InlineData("UNKNOWN")]
    public void Apply_NoneOrUnknown_LeavesThePriceUnchanged(string mode) =>
        Assert.Equal(1.23456m, PriceRoundingModes.Apply(1.23456m, mode));
}
