// <copyright file="SupplierIdentifiersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierMaster;

namespace FatturaFacile.UnitTests.Application.SupplierMaster;

/// <summary>The identifier checks.</summary>
public sealed class SupplierIdentifiersTests
{
    /// <summary>A UID is normalised and keeps its VAT suffix; a wrong check digit is refused.</summary>
    [Fact]
    public void SwissUid_ChecksTheDigit()
    {
        var uid = SupplierIdentifiers.SwissUid("che116281710 mwst");

        Assert.Equal("CHE-116.281.710", uid!.Number);
        Assert.Equal("CHE-116.281.710 MWST", uid.WithSuffix);
        Assert.Null(SupplierIdentifiers.SwissUid("CHE-116.281.711"));
        Assert.Null(SupplierIdentifiers.SwissUid(null));
    }

    /// <summary>A partita IVA accepts the country prefix and checks the digit.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The normalised digits.</param>
    [Theory]
    [InlineData("IT 00743110157", "00743110157")]
    [InlineData("00743110158", null)]
    [InlineData("00000000000", null)]
    [InlineData("123", null)]
    public void PartitaIva_ChecksTheDigit(string value, string? expected) => Assert.Equal(expected, SupplierIdentifiers.PartitaIva(value));

    /// <summary>A codice fiscale checks its letter, and companies use the partita IVA rule.</summary>
    /// <param name="value">The value.</param>
    /// <param name="valid">Whether it is valid.</param>
    [Theory]
    [InlineData("rssmra80a01h501u", true)]
    [InlineData("RSSMRA80A01H501X", false)]
    [InlineData("00743110157", true)]
    [InlineData("ABC", false)]
    public void CodiceFiscale_ChecksTheLetter(string value, bool valid) => Assert.Equal(valid, SupplierIdentifiers.CodiceFiscale(value) is not null);

    /// <summary>Swiss IBANs give their clearing number; recipient codes have seven characters.</summary>
    [Fact]
    public void Iban_AndSdiCode()
    {
        var iban = SupplierIdentifiers.Iban("CH93 0076 2011 6238 5295 7");

        Assert.Equal("CH9300762011623852957", iban);
        Assert.Equal("00762", SupplierIdentifiers.ClearingNumber(iban!));
        Assert.Null(SupplierIdentifiers.Iban("CH00 0000"));
        Assert.True(SupplierIdentifiers.IsSdiCode("ABC1234"));
        Assert.False(SupplierIdentifiers.IsSdiCode("ABC"));
    }
}
