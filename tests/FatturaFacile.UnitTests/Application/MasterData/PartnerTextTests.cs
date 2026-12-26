// <copyright file="PartnerTextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterData;

namespace FatturaFacile.UnitTests.Application.MasterData;

/// <summary>Normalization, similarity and masking of partner texts.</summary>
public sealed class PartnerTextTests
{
    /// <summary>Accents, punctuation and legal suffixes are ignored.</summary>
    /// <param name="name">The name.</param>
    /// <param name="expected">The normalized name.</param>
    [Theory]
    [InlineData("Società Rossi S.p.A.", "societa rossi")]
    [InlineData("MÜLLER & Söhne AG", "muller sohne")]
    [InlineData("SA", "sa")]
    [InlineData(null, "")]
    public void NormalizeName_Cleans(string? name, string expected) => Assert.Equal(expected, PartnerText.NormalizeName(name));

    /// <summary>Equal names are fully similar and empty names are not.</summary>
    [Fact]
    public void Similarity_Range()
    {
        var rossi = PartnerText.Trigrams("rossi");

        Assert.Equal(1d, PartnerText.Similarity(rossi, rossi));
        Assert.Equal(0d, PartnerText.Similarity(rossi, PartnerText.Trigrams(string.Empty)));
        Assert.InRange(PartnerText.Similarity(rossi, PartnerText.Trigrams("rosso")), 0.5d, 0.9d);
    }

    /// <summary>Names that sound alike share the code, whatever the word order.</summary>
    [Fact]
    public void Phonetic_IgnoresOrder()
    {
        Assert.Equal(PartnerText.Phonetic("meyer hans"), PartnerText.Phonetic("hans meier"));
        Assert.Empty(PartnerText.Phonetic("123"));
    }

    /// <summary>Phones, domains and accounts are reduced to what identifies them.</summary>
    [Fact]
    public void Keys_AreReduced()
    {
        Assert.Equal("916001020", PartnerText.PhoneKey("+41 91 600 10 20"));
        Assert.Null(PartnerText.PhoneKey("123"));
        Assert.Equal("acme.ch", PartnerText.CompanyDomain("Info@ACME.ch"));
        Assert.Null(PartnerText.CompanyDomain("someone@gmail.com"));
        Assert.Null(PartnerText.CompanyDomain("nobody"));
        Assert.Equal("CH93****2957", PartnerText.MaskIban("CH9300762011623852957"));
        Assert.Equal("****", PartnerText.MaskIban("CH93"));
        Assert.Null(PartnerText.MaskIban(" "));
    }
}
