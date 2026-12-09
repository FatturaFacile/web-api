// <copyright file="TenantProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class TenantProfileTests
{
    private const string QrIban = "CH4431999123000889012";

    [Fact]
    public void NewTenant_HasTheQrBillDefaultsAndNoProfile()
    {
        var tenant = new Tenant("Acme", "Acme SA", "CH", "CHF");

        Assert.Equal("QRR", tenant.DefaultReferenceType);
        Assert.Equal("DASHED_LINE_WITH_SCISSORS", tenant.QrBillPerforation);
        Assert.Null(tenant.Iban);
        Assert.Null(tenant.QrIban);
        Assert.Null(tenant.Settings);
        Assert.Equal(["preferences", "security", "privacy"], Tenant.ReservedSettingsKeys);
    }

    [Fact]
    public void ChangeCountry_AcceptsSupportedCountriesOnly()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.ChangeCountry("FR");

        Assert.Equal("FR", tenant.Country);
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeCountry("fr"));
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeCountry("ZZ"));
        Assert.Equal("FR", tenant.Country);
    }

    [Fact]
    public void ChangeDefaultCurrency_NeedsThreeCharacters()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.ChangeDefaultCurrency(" usd ");

        Assert.Equal("usd", tenant.DefaultCurrency);
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeDefaultCurrency("EURO"));
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeDefaultCurrency(null!));
    }

    [Fact]
    public void Iban_IsTrimmedClearedAndLimited()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.ChangeIban(" CH9300762011623852957 ");
        var set = tenant.Iban;
        tenant.ChangeIban("  ");

        Assert.Equal("CH9300762011623852957", set);
        Assert.Null(tenant.Iban);
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeIban(new string('1', Tenant.IbanMaxLength + 1)));
    }

    [Fact]
    public void QrIban_MustBeAValidQrIban()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.ChangeQrIban(QrIban);
        var set = tenant.QrIban;
        tenant.ChangeQrIban(null);

        Assert.Equal(QrIban, set);
        Assert.Null(tenant.QrIban);
        Assert.Throws<ArgumentException>(() => tenant.ChangeQrIban("CH9300762011623852957"));
    }

    [Fact]
    public void QrrPrefix_IsOneToSixDigits()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.ChangeQrrPrefix("123456");
        var set = tenant.QrrPrefix;
        tenant.ChangeQrrPrefix(null);

        Assert.Equal("123456", set);
        Assert.Null(tenant.QrrPrefix);
        Assert.Throws<ArgumentException>(() => tenant.ChangeQrrPrefix("1234567"));
        Assert.Throws<ArgumentException>(() => tenant.ChangeQrrPrefix("12a"));
    }

    [Fact]
    public void ReferenceTypeAndPerforation_AcceptTheirOwnListsOnly()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.ChangeDefaultReferenceType("SCOR");
        tenant.ChangeQrBillPerforation("NONE");

        Assert.Equal("SCOR", tenant.DefaultReferenceType);
        Assert.Equal("NONE", tenant.QrBillPerforation);
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeDefaultReferenceType("qrr"));
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeQrBillPerforation("DASHED"));
        Assert.True(QrReferenceTypes.IsValid("NON"));
        Assert.False(QrReferenceTypes.IsValid(null));
        Assert.True(QrBillPerforations.IsValid("DASHED_LINE"));
        Assert.False(QrBillPerforations.IsValid(null));
    }

    [Fact]
    public void SdiCode_HasSevenCharacters()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.ChangeSdiCode("ABCDEFG");
        var set = tenant.SdiCode;
        tenant.ChangeSdiCode(string.Empty);

        Assert.Equal("ABCDEFG", set);
        Assert.Null(tenant.SdiCode);
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeSdiCode("ABC"));
    }

    [Fact]
    public void PecEmail_MustLookLikeAnEmail()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.ChangePecEmail("acme@pec.it");
        var set = tenant.PecEmail;
        tenant.ChangePecEmail(null);

        Assert.Equal("acme@pec.it", set);
        Assert.Null(tenant.PecEmail);
        Assert.Throws<ArgumentException>(() => tenant.ChangePecEmail("not-an-email"));
    }

    [Fact]
    public void ExporterNumbers_AreLimitedAndClearable()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.ChangeCustomsApprovedExporterNumber("CUS-1");
        tenant.ChangeRexExporterNumber("REX-1");
        var set = (tenant.CustomsApprovedExporterNumber, tenant.RexExporterNumber);
        tenant.ChangeCustomsApprovedExporterNumber(null);
        tenant.ChangeRexExporterNumber(null);

        Assert.Equal(("CUS-1", "REX-1"), set);
        Assert.Null(tenant.CustomsApprovedExporterNumber);
        Assert.Null(tenant.RexExporterNumber);
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeCustomsApprovedExporterNumber(new string('x', Tenant.ExporterNumberMaxLength + 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeRexExporterNumber(new string('x', Tenant.ExporterNumberMaxLength + 1)));
    }

    [Fact]
    public void EoriNumber_MustBeFormallyValid()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.ChangeEoriNumber("IT12345678901");
        var set = tenant.EoriNumber;
        tenant.ChangeEoriNumber(null);

        Assert.Equal("IT12345678901", set);
        Assert.Null(tenant.EoriNumber);
        Assert.Throws<ArgumentException>(() => tenant.ChangeEoriNumber("XX"));
        Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChangeEoriNumber(new string('A', Tenant.EoriMaxLength + 1)));
    }

    [Fact]
    public void MergeSettings_MergesKeysAndNeverTouchesTheReservedOnes()
    {
        var tenant = new Tenant("Acme", "Acme SA");

        tenant.MergeSettings(Map(/*lang=json,strict*/ """{ "regime_fiscale": "RF01", "preferences": { "x": 1 }, "security": { "two_factor": true } }"""));
        var first = tenant.Settings!.Keys.Order(StringComparer.Ordinal).ToArray();
        tenant.MergeSettings(Map(/*lang=json,strict*/ """{ "regime_fiscale": "RF02", "extra": [1, 2] }"""));

        Assert.Equal(["regime_fiscale"], first);
        Assert.Equal("RF02", tenant.Settings["regime_fiscale"].GetString());
        Assert.Equal(2, tenant.Settings["extra"].GetArrayLength());
        Assert.False(tenant.Settings.ContainsKey("preferences"));
        Assert.Throws<ArgumentNullException>(() => tenant.MergeSettings(null!));
    }

    [Fact]
    public void MergeSettings_KeepsTheReservedKeysAlreadyStored()
    {
        var tenant = new Tenant("Acme", "Acme SA");
        typeof(Tenant).GetProperty(nameof(Tenant.Settings))!.SetValue(tenant, Map(/*lang=json,strict*/ """{ "preferences": { "kept": true } }"""));

        tenant.MergeSettings(Map(/*lang=json,strict*/ """{ "preferences": { "replaced": true }, "other": 1 }"""));

        Assert.True(tenant.Settings!["preferences"].GetProperty("kept").GetBoolean());
        Assert.Equal(1, tenant.Settings["other"].GetInt32());
    }

    [Fact]
    public void OptionLists_AreCaseSensitive()
    {
        Assert.True(SupportedCountries.IsSupported("US"));
        Assert.False(SupportedCountries.IsSupported("us"));
        Assert.False(SupportedCountries.IsSupported(null));
        Assert.Equal(["IT", "CH", "FR", "ES", "DE", "US"], SupportedCountries.Codes);
        Assert.Equal("CHF", SupportedCountries.DefaultCurrency("CH"));
        Assert.Equal("USD", SupportedCountries.DefaultCurrency("US"));
        Assert.Equal("EUR", SupportedCountries.DefaultCurrency("IT"));
        Assert.Equal("EUR", SupportedCountries.DefaultCurrency(null));
        Assert.True(TaxRegimes.IsValid("RF19"));
        Assert.False(TaxRegimes.IsValid("RF03"));
        Assert.False(TaxRegimes.IsValid(null));
        Assert.Equal(19, TaxRegimes.All.Count);
        Assert.True(EnasarcoAgentTypes.IsValid("multi_mandate"));
        Assert.False(EnasarcoAgentTypes.IsValid("x"));
        Assert.False(EnasarcoAgentTypes.IsValid(null));
    }

    private static Dictionary<string, JsonElement> Map(string json) =>
        JsonElement.Parse(json).Deserialize<Dictionary<string, JsonElement>>() ?? [];
}
