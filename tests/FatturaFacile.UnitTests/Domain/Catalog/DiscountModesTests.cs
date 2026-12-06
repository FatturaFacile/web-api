// <copyright file="DiscountModesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class DiscountModesTests
{
    [Fact]
    public void All_ListsEveryMode() =>
        Assert.Equal([DiscountModes.Multiplicative, DiscountModes.Additive], DiscountModes.All);

    [Theory]
    [InlineData("MULTIPLICATIVE", true)]
    [InlineData("ADDITIVE", true)]
    [InlineData("additive", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_ChecksTheSupportedModes(string? mode, bool expected) =>
        Assert.Equal(expected, DiscountModes.IsValid(mode));

    [Theory]
    [InlineData("10", true)]
    [InlineData("10.5", true)]
    [InlineData(" 10 + 5 ", true)]
    [InlineData("10+5+2.5", true)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    [InlineData("10+", false)]
    [InlineData("+10", false)]
    [InlineData("10++5", false)]
    [InlineData("a+5", false)]
    [InlineData("10.", false)]
    [InlineData("-5", false)]
    public void IsValidCascade_ChecksTheFormat(string? cascade, bool expected) =>
        Assert.Equal(expected, DiscountModes.IsValidCascade(cascade));

    [Fact]
    public void Apply_Multiplicative_CompoundsTheSteps() =>
        Assert.Equal(85.5m, DiscountModes.Apply(100m, "10+5", DiscountModes.Multiplicative));

    [Fact]
    public void Apply_Additive_SumsTheSteps() =>
        Assert.Equal(85m, DiscountModes.Apply(100m, "10+5", DiscountModes.Additive));

    [Fact]
    public void Apply_UnknownMode_FallsBackToMultiplicative() =>
        Assert.Equal(85.5m, DiscountModes.Apply(100m, "10+5", "OTHER"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    public void Apply_MissingOrMalformedCascade_ReturnsThePriceUnchanged(string? cascade) =>
        Assert.Equal(100m, DiscountModes.Apply(100m, cascade, DiscountModes.Multiplicative));

    [Fact]
    public void Apply_AdditiveOverHundred_ClampsToZero() =>
        Assert.Equal(0m, DiscountModes.Apply(100m, "60+60", DiscountModes.Additive));

    [Fact]
    public void CascadeMaxLength_Is120() =>
        Assert.Equal(120, DiscountModes.CascadeMaxLength);
}
