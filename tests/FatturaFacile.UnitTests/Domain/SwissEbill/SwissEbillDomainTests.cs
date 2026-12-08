// <copyright file="SwissEbillDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.UnitTests.Domain.SwissEbill;

public sealed class SwissEbillDomainTests
{
    private static readonly DateTime Now = new(2026, 3, 5, 12, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData("41000000000000004", true)]
    [InlineData("41 0000.0000-000000 4", true)]
    [InlineData("41000000000000005", false)]
    [InlineData("42000000000000003", false)]
    [InlineData("4100000000000004", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void BillerId_IsSeventeenDigitsWithALuhnCheckDigit(string? value, bool valid) =>
        Assert.Equal(valid, BillerIdValidator.IsValid(value));

    [Fact]
    public void BillerId_CompletesSixteenDigitsAndDropsSeparators()
    {
        Assert.Equal(4, BillerIdValidator.CheckDigit("4100000000000000"));
        Assert.Equal("41000000000000004", BillerIdValidator.Normalize("41 000.000-00000000 4"));
    }

    [Theory]
    [InlineData("CHE-116.281.710", "CHE-116.281.710")]
    [InlineData("che116281710 mwst", "CHE-116.281.710")]
    [InlineData("CHE-116.281.711", null)]
    [InlineData("116.281.710", null)]
    [InlineData(null, null)]
    public void Uid_IsWrittenInItsCanonicalForm(string? value, string? expected) => Assert.Equal(expected, EbillUid.Normalize(value));

    [Fact]
    public void NewIssuer_HasTheDefaultsOfLaravel()
    {
        var setting = new EbillSetting("slug");

        Assert.Equal(
            (EbillProviders.SandboxSimulator, EbillProtocols.RestJsonXml, EbillWebhookAuthModes.HmacSha256, EbillDocumentVersions.SixEbillXml, EbillConnectionStatuses.Untested),
            (setting.Provider, setting.ChannelProtocol, setting.WebhookAuthMode, setting.DefaultEbinterfaceVersion, setting.ConnectionStatus));
        Assert.True(setting.AttachCourtesyPdf);
        Assert.False(setting.EbillEnabled);
        Assert.False(setting.IsDefault);
        Assert.Equal("slug", setting.WebhookSlug);
        _ = Assert.Throws<ArgumentException>(() => new EbillSetting(" "));
    }

    [Fact]
    public void Issuer_KeepsACredentialThatIsNotReplaced()
    {
        var setting = new EbillSetting("slug");
        setting.StoreCredentials("a", "b", "c");

        setting.StoreCredentials(clientSecret: null, certificate: "d", privateKey: null);
        setting.StoreWebhookSecret("w");

        Assert.Equal(("a", "d", "c", "w"), (setting.ClientSecret, setting.SigningCertificatePem, setting.PrivateKeyPem, setting.WebhookSecret));
    }

    [Fact]
    public void Issuer_RecordsAndForgetsAConnectionTest()
    {
        var setting = new EbillSetting("slug");

        setting.RecordConnectionTest(Now, connected: false, 5, "down");
        Assert.Equal(EbillConnectionStatuses.Failed, setting.ConnectionStatus);
        setting.RecordConnectionTest(Now, connected: true, 7, "up");
        Assert.Equal((EbillConnectionStatuses.Connected, 7, "up"), (setting.ConnectionStatus, setting.LastConnectionLatencyMs, setting.LastConnectionMessage));

        setting.InvalidateConnectionTest();

        Assert.Equal((EbillConnectionStatuses.Untested, null, null, Now), (setting.ConnectionStatus, setting.LastConnectionLatencyMs, setting.LastConnectionMessage, setting.LastConnectionTestedAt));
    }

    [Fact]
    public void Lookup_IsFreshUntilItExpires()
    {
        var lookup = new EbillParticipantLookup(EbillLookupTypes.Email, "hash");
        var tenant = Guid.CreateVersion7();
        lookup.AssignTenant(tenant);
        var result = new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["participant_id"] = JsonSerializer.SerializeToElement("1") };

        lookup.Record(result, Now, Now.AddHours(1));

        Assert.True(lookup.Found);
        Assert.Same(result, lookup.Result);
        Assert.True(lookup.IsFresh(Now));
        Assert.False(lookup.IsFresh(Now.AddHours(1)));
        Assert.Equal((EbillLookupTypes.Email, "hash", Now, tenant), (lookup.LookupType, lookup.LookupKeyHash, lookup.FetchedAt, lookup.TenantId));
        lookup.Record(result: null, Now, Now.AddHours(1));
        Assert.False(lookup.Found);
    }

    [Fact]
    public void Transmission_StartsAsADraft()
    {
        var invoice = Guid.CreateVersion7();
        var issuer = Guid.CreateVersion7();
        var tenant = Guid.CreateVersion7();

        var transmission = new EbillTransmission(invoice, issuer, "key", "41000000000000004", "recipient", 12.5m, "CHF");
        transmission.AssignTenant(tenant);

        Assert.Equal((invoice, issuer, tenant, EbillTransmissionStatuses.Draft), (transmission.InvoiceId, transmission.IssuerSettingId, transmission.TenantId, transmission.Status));
        Assert.Equal(("key", "41000000000000004", "recipient", 12.5m, "CHF"), (transmission.IdempotencyKey, transmission.BillerId, transmission.RecipientId, transmission.InvoiceAmount, transmission.Currency));
    }

    [Fact]
    public void Values_AreThoseOfLaravel()
    {
        Assert.Equal(["six_paynet_direct", "postfinance_ebill", "sandbox_simulator"], EbillProviders.All);
        Assert.Equal(["rest_json_xml", "soap_ebinterface"], EbillProtocols.All);
        Assert.Equal(["untested", "connected", "failed"], EbillConnectionStatuses.All);
        Assert.Equal(["hmac_sha256", "jws_hs256", "mutual_tls"], EbillWebhookAuthModes.All);
        Assert.Equal(["ebInterface 6.1", "SIX eBill XML"], EbillDocumentVersions.All);
        Assert.Equal(["unknown", "enrolled", "not_enrolled", "pending_opt_in", "suspended"], EbillParticipantStatuses.All);
        Assert.Equal(["b2b_enterprise", "b2c_private"], EbillChannelTypes.All);
        Assert.Equal(["uid", "participant_id", "iban", "email"], EbillLookupTypes.All);
        Assert.Equal(["draft", "queued", "transmitted", "delivered_to_ebanking", "approved_by_debtor", "rejected_by_debtor", "failed_technical", "paid_reconciled", "cancelled"], EbillTransmissionStatuses.All);
    }
}
