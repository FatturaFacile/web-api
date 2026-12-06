// <copyright file="FiscalIdentifiersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.UnitTests.Domain.Crm;

public sealed class FiscalIdentifiersTests
{
    [Theory]
    [InlineData("IT", "00743110157", true)]
    [InlineData("IT", "IT 00743110157", true)]
    [InlineData("IT", "00743110158", false)]
    [InlineData("IT", "0074311015", false)]
    [InlineData("IT", "ABCDEFGHIJK", false)]
    [InlineData("CH", "CHE-116.281.710", true)]
    [InlineData("CH", "CHE-116.281.710 MWST", true)]
    [InlineData("CH", "CHE-116.281.711", false)]
    [InlineData("CH", "CHE116281710XYZ", false)]
    [InlineData("CH", "116281710", false)]
    [InlineData("CH", "CHE-100.000.006", true)]
    [InlineData("CH", "CHE-900.000.000", false)]
    [InlineData("DE", "123456789", false)]
    [InlineData("IT", null, false)]
    [InlineData("IT", " ", false)]
    public void IsValid_ChecksFormatAndCheckDigit(string country, string? identifier, bool expected) =>
        Assert.Equal(expected, FiscalIdentifiers.IsValid(country, identifier));

    [Fact]
    public void IsValid_NullCountryIsInvalid() =>
        Assert.False(FiscalIdentifiers.IsValid(null, "00743110157"));

    [Theory]
    [InlineData("IT", true)]
    [InlineData("CH", true)]
    [InlineData("DE", false)]
    [InlineData(null, false)]
    public void IsSupportedCountry_OnlyItalyAndSwitzerland(string? country, bool expected) =>
        Assert.Equal(expected, FiscalIdentifiers.IsSupportedCountry(country));

    [Fact]
    public void Validators_RejectNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => FiscalIdentifiers.IsValidItalianVat(null!));
        Assert.Throws<ArgumentNullException>(() => FiscalIdentifiers.IsValidSwissUid(null!));
    }
}
