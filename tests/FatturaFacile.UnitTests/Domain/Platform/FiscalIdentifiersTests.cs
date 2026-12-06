// <copyright file="FiscalIdentifiersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class FiscalIdentifiersTests
{
    [Theory]
    [InlineData("IT12345678901")]
    [InlineData("it 123.456-78901")]
    [InlineData("ITABCDEF12G34H567I")]
    [InlineData("CHE123456788")]
    [InlineData("CHE-123.456.788")]
    [InlineData("DE123456789012345")]
    [InlineData("FR12")]
    public void IsValidEori_AcceptsValidNumbers(string eori) => Assert.True(FiscalIdentifiers.IsValidEori(eori));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("X")]
    [InlineData("12345678901")]
    [InlineData("IT123")]
    [InlineData("IT1234567890")]
    [InlineData("CHE123456789")]
    [InlineData("CHE12345678")]
    [InlineData("CHE000000030")]
    [InlineData("DE1234567890123456")]
    public void IsValidEori_RejectsInvalidNumbers(string? eori) => Assert.False(FiscalIdentifiers.IsValidEori(eori));

    [Theory]
    [InlineData("IT 012.345-67890", "01234567890")]
    [InlineData("01234567890", "01234567890")]
    [InlineData("it01234567890", "01234567890")]
    [InlineData("DE 123", "DE123")]
    [InlineData("  ", "")]
    [InlineData(null, "")]
    public void CompactVatNumber_DropsSeparatorsAndTheItalianPrefix(string? input, string expected) =>
        Assert.Equal(expected, FiscalIdentifiers.CompactVatNumber(input));
}
