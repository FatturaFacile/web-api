// <copyright file="UsSalesTaxRateCatalogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class UsSalesTaxRateCatalogTests
{
    [Fact]
    public void States_HoldFiftyOneEntriesWithSaneFigures()
    {
        Assert.Equal(51, UsSalesTaxRateCatalog.States.Count);
        Assert.All(UsSalesTaxRateCatalog.States, pair =>
        {
            Assert.Equal(2, pair.Key.Length);
            Assert.False(string.IsNullOrWhiteSpace(pair.Value.Name));
            Assert.InRange(pair.Value.RatePercent, 0m, 25m);
        });
        Assert.Equal(7.25m, UsSalesTaxRateCatalog.States["CA"].RatePercent);
        Assert.True(UsSalesTaxRateCatalog.States["TX"].TaxesShipping);
    }

    [Fact]
    public void EffectiveFrom_IsTheFirstDayOf2025() =>
        Assert.Equal(new DateOnly(2025, 1, 1), UsSalesTaxRateCatalog.EffectiveFrom);

    [Theory]
    [InlineData("CA", true)]
    [InlineData("DC", true)]
    [InlineData("ca", false)]
    [InlineData("XX", false)]
    [InlineData(null, false)]
    public void IsState_KnowsTheCatalogCodes(string? state, bool expected) =>
        Assert.Equal(expected, UsSalesTaxRateCatalog.IsState(state));

    [Theory]
    [InlineData("94105", "CA")]
    [InlineData("94105-1234", "CA")]
    [InlineData("010", "MA")]
    [InlineData("027", "MA")]
    [InlineData("028", "RI")]
    [InlineData("100", "NY")]
    [InlineData("20001", "DC")]
    [InlineData("20100", "VA")]
    [InlineData("20600", "MD")]
    [InlineData("33101", "FL")]
    [InlineData("39900", "GA")]
    [InlineData("75001", "TX")]
    [InlineData("88501", "TX")]
    [InlineData("99501", "AK")]
    [InlineData("96701", "HI")]
    public void StateOfZip_FindsTheStateByTheFirstThreeDigits(string zip, string expected) =>
        Assert.Equal(expected, UsSalesTaxRateCatalog.StateOfZip(zip));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("94")]
    [InlineData("9a105")]
    [InlineData("004")]
    [InlineData("969")]
    [InlineData("26900")]
    public void StateOfZip_ReturnsNullForMalformedOrUnassignedCodes(string? zip) =>
        Assert.Null(UsSalesTaxRateCatalog.StateOfZip(zip));
}
