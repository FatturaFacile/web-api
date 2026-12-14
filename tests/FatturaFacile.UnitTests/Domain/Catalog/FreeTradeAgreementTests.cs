// <copyright file="FreeTradeAgreementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class FreeTradeAgreementTests
{
    [Fact]
    public void Constructor_TrimsTheCodeAndStartsEmpty()
    {
        var agreement = new FreeTradeAgreement(" EU-CH ");

        Assert.Equal("EU-CH", agreement.Code);
        Assert.Null(agreement.TenantId);
        Assert.Empty(agreement.Name);
        Assert.Empty(agreement.PartnerCountries);
        Assert.Empty(agreement.ProofTypes);
        Assert.Empty(agreement.DeclarationTemplates);
        Assert.Empty(agreement.DeclarationTemplatesNoAuth);
        Assert.Null(agreement.ValueThresholdEur);
        Assert.Null(agreement.ValueThresholdChf);
        Assert.False(agreement.SupportsApprovedExporter);
        Assert.False(agreement.SupportsRex);
        Assert.Null(agreement.Notes);
        Assert.True(agreement.IsActive);
    }

    [Fact]
    public void Constructor_BlankCode_Throws() =>
        Assert.Throws<ArgumentException>(() => new FreeTradeAgreement(" "));

    [Fact]
    public void Recode_NormalizesTheCode()
    {
        var agreement = new FreeTradeAgreement("A");

        agreement.Recode(" B ");

        Assert.Equal("B", agreement.Code);
        Assert.Throws<ArgumentOutOfRangeException>(() => agreement.Recode(new string('c', FreeTradeAgreement.CodeMaxLength + 1)));
    }

    [Fact]
    public void Rename_ReplacesTheNamesDroppingNullsAndIgnoringCase()
    {
        var agreement = new FreeTradeAgreement("A");
        agreement.Rename(new Dictionary<string, string?> { ["old"] = "Old" });

        agreement.Rename(new Dictionary<string, string?> { ["EN"] = "English", ["it"] = null });

        Assert.Equal("English", agreement.Name["en"]);
        Assert.Single(agreement.Name);
    }

    [Fact]
    public void Rename_NullDictionary_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new FreeTradeAgreement("A").Rename(null!));

    [Fact]
    public void SetPartnerCountries_ReplacesTheCountries()
    {
        var agreement = new FreeTradeAgreement("A");
        agreement.SetPartnerCountries(["IT", "FR"]);

        agreement.SetPartnerCountries(["CH", "DE", "AT"]);

        Assert.Equal(["CH", "DE", "AT"], agreement.PartnerCountries);
    }

    [Fact]
    public void SetPartnerCountries_Null_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new FreeTradeAgreement("A").SetPartnerCountries(null!));

    [Fact]
    public void SetPartnerCountries_TooFew_Throws() =>
        Assert.Throws<ArgumentException>(() => new FreeTradeAgreement("A").SetPartnerCountries(["IT"]));

    [Theory]
    [InlineData("it")]
    [InlineData("ITA")]
    [InlineData("I")]
    [InlineData("I1")]
    [InlineData(null)]
    public void SetPartnerCountries_MalformedCode_Throws(string? bad) =>
        Assert.Throws<ArgumentException>(() => new FreeTradeAgreement("A").SetPartnerCountries(["IT", bad!]));

    [Fact]
    public void SetThresholds_StoresTheValues()
    {
        var agreement = new FreeTradeAgreement("A");

        agreement.SetThresholds(6000m, 0m);

        Assert.Equal(6000m, agreement.ValueThresholdEur);
        Assert.Equal(0m, agreement.ValueThresholdChf);

        agreement.SetThresholds(null, null);
        Assert.Null(agreement.ValueThresholdEur);
        Assert.Null(agreement.ValueThresholdChf);
    }

    [Theory]
    [InlineData(-1.0, null)]
    [InlineData(null, -1.0)]
    [InlineData(1.0, -1.0)]
    public void SetThresholds_Negative_Throws(double? eur, double? chf) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new FreeTradeAgreement("A").SetThresholds((decimal?)eur, (decimal?)chf));

    [Fact]
    public void SetProofTypes_TrimsAndReplaces()
    {
        var agreement = new FreeTradeAgreement("A");
        agreement.SetProofTypes(["EUR1"]);

        agreement.SetProofTypes([" EUR.1 ", "ATR"]);

        Assert.Equal(["EUR.1", "ATR"], agreement.ProofTypes);
    }

    [Fact]
    public void SetProofTypes_Null_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new FreeTradeAgreement("A").SetProofTypes(null!));

    [Fact]
    public void SetProofTypes_Empty_Throws() =>
        Assert.Throws<ArgumentException>(() => new FreeTradeAgreement("A").SetProofTypes([]));

    [Fact]
    public void SetProofTypes_BlankItem_Throws() =>
        Assert.Throws<ArgumentException>(() => new FreeTradeAgreement("A").SetProofTypes([" "]));

    [Fact]
    public void SetProofTypes_TooLongItem_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new FreeTradeAgreement("A").SetProofTypes([new string('p', FreeTradeAgreement.ProofTypeMaxLength + 1)]));

    [Fact]
    public void SetExporterSupport_StoresTheFlags()
    {
        var agreement = new FreeTradeAgreement("A");

        agreement.SetExporterSupport(true, true);

        Assert.True(agreement.SupportsApprovedExporter);
        Assert.True(agreement.SupportsRex);
    }

    [Fact]
    public void SetDeclarationTemplates_ReplacesBothTextSets()
    {
        var agreement = new FreeTradeAgreement("A");

        agreement.SetDeclarationTemplates(new Dictionary<string, string?> { ["en"] = "With", ["fr"] = null });
        agreement.SetDeclarationTemplatesNoAuth(new Dictionary<string, string?> { ["en"] = "Without" });

        Assert.Equal("With", agreement.DeclarationTemplates["EN"]);
        Assert.Single(agreement.DeclarationTemplates);
        Assert.Equal("Without", agreement.DeclarationTemplatesNoAuth["en"]);
    }

    [Fact]
    public void SetDeclarationTemplates_Null_Throws()
    {
        var agreement = new FreeTradeAgreement("A");

        Assert.Throws<ArgumentNullException>(() => agreement.SetDeclarationTemplates(null!));
        Assert.Throws<ArgumentNullException>(() => agreement.SetDeclarationTemplatesNoAuth(null!));
    }

    [Fact]
    public void SetNotes_TrimsAndClears()
    {
        var agreement = new FreeTradeAgreement("A");

        agreement.SetNotes(" note ");
        Assert.Equal("note", agreement.Notes);

        agreement.SetNotes(null);
        Assert.Null(agreement.Notes);
    }

    [Fact]
    public void SetActive_TogglesTheFlag()
    {
        var agreement = new FreeTradeAgreement("A");

        agreement.SetActive(false);

        Assert.False(agreement.IsActive);
    }
}
