// <copyright file="PiiChecksumsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.UnitTests.Domain.AiGovernance;

public sealed class PiiChecksumsTests
{
    [Theory]
    [InlineData("CH9300762011623852957", true)]
    [InlineData("CH93 0076 2011 6238 5295 7", true)]
    [InlineData("ch9300762011623852957", true)]
    [InlineData("IT60X0542811101000000123456", true)]
    [InlineData("CH9300762011623852958", false)]
    [InlineData("CH930076201162385295", false)]
    [InlineData("XX0000000000000000", false)]
    [InlineData("1234", false)]
    [InlineData("CH9X00762011623852957", false)]
    [InlineData("CH93007620116238529-7", false)]
    [InlineData("", false)]
    public void IbanValid_ChecksShapeLengthAndMod97(string iban, bool expected) => Assert.Equal(expected, PiiChecksums.IbanValid(iban));

    [Fact]
    public void IbanValid_AcceptsAnIbanOfACountryTheTableDoesNotKnowWhenTheCheckPasses()
    {
        // Albania: 28 characters, not in the table of lengths.
        Assert.True(PiiChecksums.IbanValid("AL47212110090000000235698741"));
        Assert.False(PiiChecksums.IbanValid("AL48212110090000000235698741"));
    }

    [Fact]
    public void IbanLength_KnowsTheCountriesOfTheTable()
    {
        Assert.Equal(21, PiiChecksums.IbanLength("ch"));
        Assert.Equal(27, PiiChecksums.IbanLength("IT"));
        Assert.Null(PiiChecksums.IbanLength("ZZ"));
        Assert.Throws<ArgumentNullException>(() => PiiChecksums.IbanLength(null!));
        Assert.Throws<ArgumentNullException>(() => PiiChecksums.IbanValid(null!));
    }

    [Theory]
    [InlineData("756.1234.5678.97", true)]
    [InlineData("7561234567897", true)]
    [InlineData("756.1234.5678.98", false)]
    [InlineData("757.1234.5678.97", false)]
    [InlineData("75612345678", false)]
    public void AvsValid_NeedsThe756PrefixAndTheEan13Digit(string number, bool expected) => Assert.Equal(expected, PiiChecksums.AvsValid(number));

    [Theory]
    [InlineData("7561234567897", true)]
    [InlineData("7561234567890", false)]
    [InlineData("756123456789", false)]
    [InlineData("75612345678a7", false)]
    public void Ean13_ChecksTheLastDigit(string digits, bool expected) => Assert.Equal(expected, PiiChecksums.Ean13(digits));

    [Theory]
    [InlineData("CHE-123.456.788", true)]
    [InlineData("CHE123456788", true)]
    [InlineData("CHE-123.456.789", false)]
    [InlineData("CHE-123.456", false)]
    public void UidValid_UsesTheModulo11Weights(string uid, bool expected) => Assert.Equal(expected, PiiChecksums.UidValid(uid));

    [Fact]
    public void UidValid_RejectsANumberWhoseCheckDigitWouldBeTen()
    {
        // The weighted sum of 000000017 is 4: check 11 - 4 = 7.
        Assert.True(PiiChecksums.UidValid("000000017"));
        Assert.False(PiiChecksums.UidValid("000000011"));

        // The weighted sum of 000000030 is 12, a remainder of 1: the check would be 10, which no digit can match.
        Assert.False(PiiChecksums.UidValid("000000030"));
        Assert.False(PiiChecksums.UidValid("000000031"));
    }

    [Fact]
    public void UidValid_TreatsARemainderOfZeroAsAZeroCheckDigit()
    {
        // The weighted sum of 000000000 is 0: check 11 -> 0.
        Assert.True(PiiChecksums.UidValid("000000000"));
        Assert.Throws<ArgumentNullException>(() => PiiChecksums.UidValid(null!));
    }

    [Theory]
    [InlineData("RSSMRA80A01H501U", true)]
    [InlineData("rssmra80a01h501u", true)]
    [InlineData("RSSMRA80A01H501X", false)]
    [InlineData("RSSMRA80A01H501", false)]
    [InlineData("RSSMRA80A01H50-U", false)]
    public void CodiceFiscaleValid_ChecksTheLastCharacter(string code, bool expected) => Assert.Equal(expected, PiiChecksums.CodiceFiscaleValid(code));

    [Theory]
    [InlineData("12345678903", true)]
    [InlineData("IT12345678903", true)]
    [InlineData(" IT 12345678903", true)]
    [InlineData("12345678904", false)]
    [InlineData("00000000000", false)]
    [InlineData("1234567890", false)]
    public void PartitaIvaValid_UsesTheLuhnVariant(string number, bool expected) => Assert.Equal(expected, PiiChecksums.PartitaIvaValid(number));

    [Theory]
    [InlineData("4111 1111 1111 1111", true)]
    [InlineData("4111-1111-1111-1112", false)]
    [InlineData("1111111111111", false)]
    [InlineData("411111111111", false)]
    [InlineData("41111111111111111111", false)]
    public void LuhnValid_NeedsThirteenToNineteenDigitsThatPassTheCheck(string number, bool expected) => Assert.Equal(expected, PiiChecksums.LuhnValid(number));

    [Fact]
    public void Checks_RefuseNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => PiiChecksums.AvsValid(null!));
        Assert.Throws<ArgumentNullException>(() => PiiChecksums.Ean13(null!));
        Assert.Throws<ArgumentNullException>(() => PiiChecksums.CodiceFiscaleValid(null!));
        Assert.Throws<ArgumentNullException>(() => PiiChecksums.PartitaIvaValid(null!));
        Assert.Throws<ArgumentNullException>(() => PiiChecksums.LuhnValid(null!));
    }
}
