// <copyright file="ConsolidationNumbersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationNumbersTests
{
    [Fact]
    public void Amount_RoundsToFourDecimalsAwayFromZero()
    {
        Assert.Equal(1.2346m, ConsolidationNumbers.Amount(1.23455m));
        Assert.Equal(-1.2346m, ConsolidationNumbers.Amount(-1.23455m));
    }

    [Fact]
    public void Rate_RoundsToSixDecimalsAwayFromZero() =>
        Assert.Equal(1.123457m, ConsolidationNumbers.Rate(1.1234565m));

    [Fact]
    public void Text_WritesFourDecimalsWithTheInvariantCulture() =>
        Assert.Equal("1234.5000", ConsolidationNumbers.Text(1234.5m));

    [Fact]
    public void RateText_WritesSixDecimals() =>
        Assert.Equal("0.912300", ConsolidationNumbers.RateText(0.9123m));

    [Theory]
    [InlineData(0, true)]
    [InlineData(0.00004, true)]
    [InlineData(-0.00004, true)]
    [InlineData(0.00005, false)]
    [InlineData(1, false)]
    public void IsZero_TellsWhetherTheRoundedAmountIsZero(double value, bool expected) =>
        Assert.Equal(expected, ConsolidationNumbers.IsZero(Math.Round((decimal)value, 8, MidpointRounding.ToEven)));
}
