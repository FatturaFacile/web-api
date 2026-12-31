// <copyright file="BranchComplianceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.MultiBranch;

/// <summary>Tests of the registry rules and letterheads of the branches.</summary>
public sealed class BranchComplianceTests
{
    /// <summary>Each broken Swiss rule reports its code.</summary>
    /// <param name="canton">The canton.</param>
    /// <param name="language">The language.</param>
    /// <param name="country">The country.</param>
    /// <param name="burRee">The BUR number.</param>
    /// <param name="uid">The UID.</param>
    /// <param name="qrIban">The QR-IBAN.</param>
    /// <param name="expected">The code.</param>
    [Theory]
    [InlineData("XX", "de", "CH", "12345678", "CHE-123.456.789", null, "canton_invalid")]
    [InlineData("ZH", "it", "CH", "12345678", "CHE-123.456.789", null, "language_not_cantonal")]
    [InlineData("ZH", "de", "IT", "12345678", "CHE-123.456.789", null, "country_not_swiss")]
    [InlineData("ZH", "de", "CH", null, "CHE-123.456.789", null, "bur_ree_required")]
    [InlineData("ZH", "de", "CH", "12", "CHE-123.456.789", null, "bur_ree_invalid")]
    [InlineData("ZH", "de", "CH", "12345678", null, null, "zefix_uid_required")]
    [InlineData("ZH", "de", "CH", "12345678", "CHE1", null, "zefix_uid_invalid")]
    [InlineData("ZH", "de", "CH", "12345678", "CHE-123.456.789", "CH9300762011623852957", "qr_iban_invalid")]
    [InlineData("ZH", "de", "LI", "CH 1234.5678", "CHE-123.456.789 MWST", "CH4431999123000889012", null)]
    public void Swiss_ReportsTheBrokenRule(string canton, string language, string country, string? burRee, string? uid, string? qrIban, string? expected)
    {
        var branch = new Branch("B", "Branch", BranchType.RegisteredBranch)
        {
            CantonCode = canton,
            DefaultLanguage = language,
            AddressCountry = country,
            BurReeEstablishmentId = burRee,
            ZefixBranchUid = uid,
            QrIban = qrIban,
        };

        Assert.Equal(expected, new SwissBranchCompliance().Validate(branch)?.Code);
    }

    /// <summary>Each broken Italian rule reports its code.</summary>
    /// <param name="province">The province.</param>
    /// <param name="unit">The unit number.</param>
    /// <param name="country">The country.</param>
    /// <param name="language">The language.</param>
    /// <param name="expected">The code.</param>
    [Theory]
    [InlineData(null, "1", "IT", "it", "rea_province_required")]
    [InlineData("XX", "1", "IT", "it", "rea_province_invalid")]
    [InlineData("MI", null, "IT", "it", "rea_unit_required")]
    [InlineData("MI", "1a", "IT", "it", "rea_unit_invalid")]
    [InlineData("MI", "1", "CH", "it", "country_not_italian")]
    [InlineData("MI", "1", "IT", "es", "language_invalid")]
    [InlineData("MI", "12345678", "IT", "de", null)]
    public void Italian_ReportsTheBrokenRule(string? province, string? unit, string country, string language, string? expected)
    {
        var branch = new Branch("B", "Branch", BranchType.RegisteredBranch)
        {
            ReaOfficeProvince = province,
            ReaLocalUnitNumber = unit,
            AddressCountry = country,
            DefaultLanguage = language,
        };

        Assert.Equal(expected, new ItalianBranchCompliance().Validate(branch)?.Code);
    }

    /// <summary>The default letterheads are built from the registry data and escaped.</summary>
    [Fact]
    public void Letterheads_UseTheRegistryData()
    {
        var italian = new Branch("B", "A & B", BranchType.RetailStore) { ReaOfficeProvince = "MI", ReaLocalUnitNumber = "7", AddressStreet = "Via 1", AddressCity = "Milano" };
        var swiss = new Branch("B", "Branch", BranchType.RetailStore) { CantonCode = "GE", DefaultLanguage = "it", ZefixBranchUid = "CHE-123.456.789", BurReeEstablishmentId = "1" };
        var custom = new Branch("B", "Branch", BranchType.RetailStore) { LetterheadHeaderHtml = " <h1>x</h1> ", LetterheadFooterHtml = "<p>y</p>" };

        var it = new ItalianBranchCompliance().Letterhead(italian);
        var ch = new SwissBranchCompliance().Letterhead(swiss);
        var own = new SwissBranchCompliance().Letterhead(custom);

        Assert.Equal("<strong>A &amp; B</strong><br>Via 1 Milano", it.HeaderHtml);
        Assert.Equal("REA MI-7", it.FooterHtml);
        Assert.Equal("fr", ch.Language);
        Assert.Contains("CHE-123.456.789", ch.FooterHtml, StringComparison.Ordinal);
        Assert.Equal("<h1>x</h1>", own.HeaderHtml);
        Assert.Equal("<p>y</p>", own.FooterHtml);
        Assert.Equal("de", own.Language);
    }
}
