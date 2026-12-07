// <copyright file="SwissAnhangFteBandsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class SwissAnhangFteBandsTests
{
    [Fact]
    public void All_ListsTheFourBandsFromTheSmallestUp() =>
        Assert.Equal(["up_to_10", "up_to_50", "up_to_250", "over_250"], SwissAnhangFteBands.All);

    [Theory]
    [InlineData("up_to_10", true)]
    [InlineData("over_250", true)]
    [InlineData("up_to_11", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_AcceptsOnlyTheBands(string? value, bool expected) =>
        Assert.Equal(expected, SwissAnhangFteBands.IsValid(value));

    [Fact]
    public void EveryBandFitsTheColumn() =>
        Assert.All(SwissAnhangFteBands.All, band => Assert.InRange(band.Length, 1, SwissAnhangFteBands.MaxLength));
}
