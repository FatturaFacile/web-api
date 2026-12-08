// <copyright file="SwissEbillValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissEbill.Participants;
using FatturaFacile.Application.SwissEbill.Settings;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissEbill;

public sealed class SwissEbillValidationTests
{
    [Fact]
    public async Task Settings_AcceptAnEmptyChange() =>
        Assert.Empty(await ErrorsAsync(new SwissEbillHarness(), new SaveEbillSettingCommand()));

    [Fact]
    public async Task Settings_RejectEveryInvalidField()
    {
        var errors = await ErrorsAsync(new SwissEbillHarness(), new SaveEbillSettingCommand
        {
            EbillEnabled = new Optional<bool?>(value: null),
            AutoSendOnInvoiceIssue = new Optional<bool?>(value: null),
            AttachCourtesyPdf = new Optional<bool?>(value: null),
            IssuerName = Text(new string('x', 121)),
            BillerId = Text("123"),
            Provider = Text("other"),
            ChannelProtocol = Text(value: null),
            ApiBaseUrl = Text("http://gw.example"),
            ClientId = Text(new string('x', 191)),
            ClientSecret = new string('x', 2001),
            SigningCertificatePem = "none",
            PrivateKeyPem = "none",
            WebhookSecret = "short",
            WebhookAuthMode = Text("none"),
            WebhookMtlsFingerprint = Text("zz"),
            DefaultEbinterfaceVersion = Text("4.0"),
        });

        Assert.Equal(
            [
                "api_base_url", "attach_courtesy_pdf", "auto_send_on_invoice_issue", "biller_id", "channel_protocol", "client_id", "client_secret",
                "default_ebinterface_version", "ebill_enabled", "issuer_name", "private_key_pem", "provider", "signing_certificate_pem",
                "webhook_auth_mode", "webhook_mtls_fingerprint", "webhook_secret",
            ],
            errors.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Settings_AcceptValidValues() =>
        Assert.Empty(await ErrorsAsync(new SwissEbillHarness(), new SaveEbillSettingCommand
        {
            EbillEnabled = new Optional<bool?>(value: true),
            BillerId = Text("41000000000000004"),
            Provider = Text(EbillProviders.SixPaynetDirect),
            ApiBaseUrl = Text("https://gw.example/ebill"),
            SigningCertificatePem = "-----BEGIN CERTIFICATE-----",
            PrivateKeyPem = "-----BEGIN RSA PRIVATE KEY-----",
            WebhookSecret = "0123456789abcdef",
            WebhookMtlsFingerprint = Text("AA:BB cc"),
        }));

    [Theory]
    [InlineData(EbillProviders.SandboxSimulator, false)]
    [InlineData(EbillProviders.PostFinanceEbill, true)]
    public async Task Settings_NeedAnAddressForARealStoredProvider(string stored, bool required)
    {
        var harness = new SwissEbillHarness();
        var main = harness.AddSetting(provider: stored);
        var change = new SaveEbillSettingCommand { EbillEnabled = new Optional<bool?>(value: true), BillerId = Text("41000000000000004") };

        var byDefault = await ErrorsAsync(harness, change);
        var byId = await ErrorsAsync(harness, change with { IssuerId = main.Id });
        var created = await ErrorsAsync(harness, change with { NewIssuer = true });

        Assert.Equal(required, byDefault.Contains("api_base_url", StringComparer.Ordinal));
        Assert.Equal(required, byId.Contains("api_base_url", StringComparer.Ordinal));
        Assert.Empty(created);
    }

    [Fact]
    public async Task Settings_NeedABillerIdWhenEnabled() =>
        Assert.Equal(["biller_id"], await ErrorsAsync(new SwissEbillHarness(), new SaveEbillSettingCommand { EbillEnabled = new Optional<bool?>(value: true) }));

    [Theory]
    [InlineData("uid", "CHE-116.281.710")]
    [InlineData("email", "a@b.ch")]
    [InlineData("iban", "ch93 0076 2011 6238 5295 7")]
    [InlineData("participant_id", "anything")]
    public void Lookup_AcceptsAWellFormedIdentifier(string type, string value) =>
        Assert.True(new LookupEbillParticipantQueryValidator().Validate(new LookupEbillParticipantQuery { LookupType = type, LookupValue = value }).IsValid);

    [Theory]
    [InlineData(null, "x", "lookup_type")]
    [InlineData("name", "x", "lookup_type")]
    [InlineData("participant_id", null, "lookup_value")]
    [InlineData("uid", "CHE-116.281.711", "lookup_value")]
    [InlineData("email", "a@b", "lookup_value")]
    [InlineData("iban", "CH93", "lookup_value")]
    public void Lookup_RejectsABadIdentifier(string? type, string? value, string field)
    {
        var result = new LookupEbillParticipantQueryValidator().Validate(new LookupEbillParticipantQuery { LookupType = type, LookupValue = value });

        Assert.Equal(field, Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void Lookup_LimitsTheLengthOfTheIdentifier()
    {
        var result = new LookupEbillParticipantQueryValidator().Validate(new LookupEbillParticipantQuery { LookupType = "participant_id", LookupValue = new string('1', 121) });

        Assert.Equal("lookup_value", Assert.Single(result.Errors).PropertyName);
    }

    private static Optional<string?> Text(string? value) => new(value);

    private static async Task<IReadOnlyList<string>> ErrorsAsync(SwissEbillHarness harness, SaveEbillSettingCommand command)
    {
        var result = await new SaveEbillSettingCommandValidator(harness.Settings).ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
