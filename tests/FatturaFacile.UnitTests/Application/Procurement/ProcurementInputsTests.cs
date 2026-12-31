// <copyright file="ProcurementInputsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ProcurementInputsTests
{
    [Theory]
    [InlineData("1.5", 1.5)]
    [InlineData(" 2 ", 2)]
    [InlineData("-0.25", -0.25)]
    [InlineData("10.0000", 10)]
    public void DecimalNumber_ReadsAPlainDecimalWithADot(string text, double expected) =>
        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), ProcurementInputs.DecimalNumber(text));

    [Theory]
    [InlineData("abc")]
    [InlineData("1,5")]
    [InlineData("1e3")]
    [InlineData("")]
    [InlineData(null)]
    public void DecimalNumber_ReturnsNullWhenTheTextIsNotANumber(string? text) =>
        Assert.Null(ProcurementInputs.DecimalNumber(text));

    [Theory]
    [InlineData("1.2345", 4, true)]
    [InlineData("1.23456", 4, false)]
    [InlineData("5", 0, true)]
    [InlineData("5.5", 0, false)]
    public void HasAtMostDecimals_ComparesTheRoundedValue(string value, int decimals, bool expected) =>
        Assert.Equal(expected, ProcurementInputs.HasAtMostDecimals(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture), decimals));

    [Fact]
    public void HasAtMostTwoDecimals_AllowsCents()
    {
        Assert.True(ProcurementInputs.HasAtMostTwoDecimals(1.25m));
        Assert.False(ProcurementInputs.HasAtMostTwoDecimals(1.255m));
    }

    [Fact]
    public void Text_TrimsAndTurnsBlankIntoNull()
    {
        Assert.Equal("a", ProcurementInputs.Text("  a "));
        Assert.Null(ProcurementInputs.Text("   "));
        Assert.Null(ProcurementInputs.Text(null));
    }

    [Fact]
    public void StrictDay_RequiresTheFormat()
    {
        Assert.Equal(new DateOnly(2026, 5, 4), ProcurementInputs.StrictDay(" 2026-05-04 "));
        Assert.Null(ProcurementInputs.StrictDay("04/05/2026"));
        Assert.Null(ProcurementInputs.StrictDay(null));
    }

    [Fact]
    public void LooseDay_AcceptsCommonFormats()
    {
        Assert.Equal(new DateOnly(2026, 5, 4), ProcurementInputs.LooseDay("2026-05-04T10:00:00"));
        Assert.Null(ProcurementInputs.LooseDay("not a date"));
    }

    [Fact]
    public void WholeNumber_ReadsIntegersOnly()
    {
        Assert.Equal(-7, ProcurementInputs.WholeNumber(" -7 "));
        Assert.Null(ProcurementInputs.WholeNumber("1.5"));
        Assert.Null(ProcurementInputs.WholeNumber(null));
    }
}
