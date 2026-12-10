// <copyright file="PricingResolutionMathTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Resolution;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PricingResolutionMathTests
{
    [Theory]
    [InlineData("1.23456789", 4, "1.2345")]
    [InlineData("-1.239", 2, "-1.23")]
    [InlineData("5", 0, "5")]
    [InlineData("0.99999", 2, "0.99")]
    public void Truncate_DropsTheExcessTowardsZero(string value, int scale, string expected) =>
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), PricingMath.Truncate(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture), scale));

    [Fact]
    public void Format_WritesAFixedNumberOfDecimals()
    {
        Assert.Equal("5.0000", PricingMath.Format(5m, 4));
        Assert.Equal("1.99", PricingMath.Format(1.999m, 2));
        Assert.Equal("-0.50", PricingMath.Format(-0.5m, 2));
        Assert.Equal("12.35", PricingMath.Format((decimal?)12.3519m, 2));
        Assert.Null(PricingMath.Format(null, 2));
    }

    [Fact]
    public void Cascade_Multiplicative_ChainsTheSteps()
    {
        var cascade = DiscountCascade.Parse("20+5");

        Assert.Equal(76m, cascade.Apply(100m));
        Assert.Equal(24m, cascade.EffectivePercent());
        Assert.Equal("20+5", cascade.Notation());
        Assert.Equal("MULTIPLICATIVE", cascade.Mode);
        Assert.False(cascade.IsEmpty);
    }

    [Fact]
    public void Cascade_Additive_SumsTheSteps()
    {
        var cascade = DiscountCascade.Parse("20+5", "ADDITIVE");

        Assert.Equal(75m, cascade.Apply(100m));
        Assert.Equal(25m, cascade.EffectivePercent());
        Assert.Equal("ADDITIVE", cascade.Mode);
    }

    [Fact]
    public void Cascade_Additive_NeverGoesBelowZero()
    {
        var cascade = DiscountCascade.Parse("80+50", "ADDITIVE");

        Assert.Equal(100m, cascade.EffectivePercent());
        Assert.Equal(0m, cascade.Apply(40m));
    }

    [Fact]
    public void Cascade_AcceptsDecimalCommasAndSpaces()
    {
        var cascade = DiscountCascade.Parse("10,5 + 5");

        Assert.Equal("10.5+5", cascade.Notation());
        Assert.Equal(85.025m, cascade.Apply(100m));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    public void Cascade_WithoutAValidStep_IsEmpty(string? notation)
    {
        var cascade = DiscountCascade.Parse(notation);

        Assert.True(cascade.IsEmpty);
        Assert.Equal(string.Empty, cascade.Notation());
        Assert.Equal(0m, cascade.EffectivePercent());
        Assert.Equal(50m, cascade.Apply(50m));
    }

    [Fact]
    public void Cascade_IgnoresMalformedAndOutOfRangeSteps_AndUnknownModes()
    {
        var cascade = DiscountCascade.Parse("abc+150+10", "WEIRD");

        Assert.Equal("10", cascade.Notation());
        Assert.Equal("MULTIPLICATIVE", cascade.Mode);
    }
}
