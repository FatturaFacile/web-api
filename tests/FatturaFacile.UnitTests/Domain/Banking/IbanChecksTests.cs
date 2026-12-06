// <copyright file="IbanChecksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Domain.Banking;

public sealed class IbanChecksTests
{
    [Theory]
    [InlineData("CH9300762011623852957")]
    [InlineData("ch93 0076 2011 6238 5295 7")]
    [InlineData("DE89370400440532013000")]
    [InlineData("IT60X0542811101000000123456")]
    [InlineData("GB82WEST12345698765432")]
    [InlineData("CH4431999123000889012")]
    public void IsChecksumValid_AcceptsRealIbans(string iban) => Assert.True(IbanChecks.IsChecksumValid(iban));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("CH93")]
    [InlineData("CH9300762011623852958")]
    [InlineData("CH93-0076-2011-6238-5295-7")]
    [InlineData("CH93007620116238529570000000000000000")]
    public void IsChecksumValid_RejectsBadIbans(string? iban) => Assert.False(IbanChecks.IsChecksumValid(iban));

    [Theory]
    [InlineData("CH4431999123000889012")]
    [InlineData("ch44 3199 9123 0008 8901 2")]
    public void IsValidQrIban_AcceptsAQrIid(string iban) => Assert.True(IbanChecks.IsValidQrIban(iban));

    [Theory]
    [InlineData(null)]
    [InlineData("CH9300762011623852957")]
    [InlineData("DE89370400440532013000")]
    [InlineData("CH4431999123000889013")]
    [InlineData("CH44319991230008890")]
    public void IsValidQrIban_RejectsOthers(string? iban) => Assert.False(IbanChecks.IsValidQrIban(iban));

    [Fact]
    public void IsValidQrIban_RejectsAnIidOutsideTheRangeEvenWithAValidChecksum()
    {
        // 32000 is a valid IBAN shape with a correct checksum but outside the QR-IID range 30000..31999.
        var outside = WithChecksum("CH", "32000", "000889012345");

        Assert.True(IbanChecks.IsChecksumValid(outside));
        Assert.False(IbanChecks.IsValidQrIban(outside));
        Assert.Equal(30000, IbanChecks.MinQrIid);
        Assert.Equal(31999, IbanChecks.MaxQrIid);
    }

    [Fact]
    public void IsValidQrIban_AcceptsLiechtenstein()
    {
        var liechtenstein = WithChecksum("LI", "31000", "000889012345");

        Assert.True(IbanChecks.IsValidQrIban(liechtenstein));
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData(" ch93 0076\t2011 ", "CH9300762011")]
    public void Normalize_RemovesWhitespaceAndUpperCases(string? input, string expected) => Assert.Equal(expected, IbanChecks.Normalize(input));

    private static string WithChecksum(string country, string iid, string account)
    {
        var bban = iid + account;
        var rearranged = bban + country + "00";
        var digits = string.Concat(rearranged.Select(c => char.IsAsciiDigit(c) ? c.ToString() : (c - 'A' + 10).ToString(System.Globalization.CultureInfo.InvariantCulture)));
        var remainder = System.Numerics.BigInteger.Parse(digits, System.Globalization.CultureInfo.InvariantCulture) % 97;
        var check = 98 - (int)remainder;
        return country + check.ToString("00", System.Globalization.CultureInfo.InvariantCulture) + bban;
    }
}
