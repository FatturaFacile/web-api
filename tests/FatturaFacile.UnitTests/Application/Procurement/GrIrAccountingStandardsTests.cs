// <copyright file="GrIrAccountingStandardsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrAccountingStandardsTests
{
    [Theory]
    [InlineData("CH", "swiss_or")]
    [InlineData("li", "swiss_or")]
    [InlineData(" ch ", "swiss_or")]
    [InlineData("IT", "oic")]
    [InlineData("SM", "oic")]
    [InlineData("DE", "oic")]
    [InlineData("", "oic")]
    [InlineData(null, "oic")]
    public void ForCountry_MapsTheCountryToItsStandard(string? country, string expected) =>
        Assert.Equal(expected, GrIrAccountingStandards.ForCountry(country));

    [Fact]
    public void DefaultAccounts_AreThoseOfTheStandard()
    {
        var (clearingCode, clearingName, accruedCode, _) = GrIrAccountingStandards.DefaultAccounts(GrIrAccountingStandards.SwissOr);
        Assert.Equal(("2010", "GR/IR Clearing Account", "2300"), (clearingCode, clearingName, accruedCode));
        Assert.Equal("Fatture da ricevere (OIC 19)", GrIrAccountingStandards.DefaultAccounts(GrIrAccountingStandards.Oic).AccruedName);
        Assert.Equal("2020", GrIrAccountingStandards.DefaultAccounts("unknown").AccruedCode);
    }
}
