// <copyright file="VatCodePackCatalogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatCodePackCatalogTests
{
    [Fact]
    public void All_HasThePacksOfTheCountriesTheProductServes() =>
        Assert.Equal(["IT", "DE", "FR", "ES", "CH"], VatCodePackCatalog.All.Select(p => p.Country));

    [Theory]
    [InlineData("it")]
    [InlineData(" IT ")]
    [InlineData("It")]
    public void Find_IgnoresCaseAndSpaces(string country) =>
        Assert.Equal("Italy", VatCodePackCatalog.Find(country)!.Name);

    [Theory]
    [InlineData("XX")]
    [InlineData("")]
    [InlineData(null)]
    public void Find_ReturnsNullForACountryWithoutAPack(string? country) =>
        Assert.Null(VatCodePackCatalog.Find(country));

    [Fact]
    public void EveryCode_IsUniqueAndFitsTheVatCodeEntity()
    {
        var codes = VatCodePackCatalog.All.SelectMany(p => p.Codes).ToList();

        Assert.Equal(codes.Count, codes.Select(c => c.Code).Distinct(StringComparer.Ordinal).Count());
        Assert.All(codes, c => Assert.NotNull(new LedgerVatCode(c.Code, c.Description, "IT", c.Rate)));
    }

    [Fact]
    public void ThePacks_CarryTheTreatmentOfTheirCodes()
    {
        var italy = VatCodePackCatalog.Find("IT")!.Codes;
        var switzerland = VatCodePackCatalog.Find("CH")!.Codes;

        Assert.True(italy.Single(c => string.Equals(c.Code, "IT-RC", StringComparison.Ordinal)).IsReverseCharge);
        Assert.True(italy.Single(c => string.Equals(c.Code, "IT-SP", StringComparison.Ordinal)).IsSplitPayment);
        Assert.Equal("N4", italy.Single(c => string.Equals(c.Code, "IT-N4", StringComparison.Ordinal)).Nature);
        Assert.Equal("302", switzerland.Single(c => string.Equals(c.Code, "CH-8_1", StringComparison.Ordinal)).EstvBox);
    }
}
