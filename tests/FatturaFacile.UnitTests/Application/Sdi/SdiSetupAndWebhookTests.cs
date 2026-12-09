// <copyright file="SdiSetupAndWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sdi.Setup;
using FatturaFacile.Application.Sdi.Webhooks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sdi;

public sealed class SdiSetupAndWebhookTests
{
    private const string Secret = "0123456789abcdef";

    [Fact]
    public async Task Configuration_ReadsTheDefaultsWithoutStoringARow()
    {
        var harness = new SdiSettingsHarness();

        var settings = await GetAsync(harness);

        Assert.Equal("IT", settings.TransmitterCountryCode);
        Assert.Equal("0000000", settings.DefaultCodiceDestinatario);
        Assert.Equal("none", settings.SignatureMode);
        Assert.False(settings.HasCertificate);
        Assert.False(settings.HasCredentials);
        Assert.Empty(harness.Configurations.Items);
    }

    [Fact]
    public async Task Configuration_CreatesThenChangesOnlyTheFieldsSent()
    {
        var harness = new SdiSettingsHarness();
        _ = await UpdateAsync(harness, new UpdateSdiConfigurationCommand
        {
            TransmitterCountryCode = new Optional<string?>("ch"),
            TransmitterFiscalCode = new Optional<string?>("CODE"),
            ChannelType = new Optional<string?>(SdiChannelTypes.Pec),
            DefaultCodiceDestinatario = new Optional<string?>("ABC1234"),
            PecAddress = new Optional<string?>("a@pec.it"),
            SignatureMode = new Optional<string?>(SdiSignatureModes.LocalPkcs12),
            CertificateReference = new Optional<string?>("ref"),
            AutoSignOnSend = new Optional<bool?>(true),
            LegalArchivingEnabled = new Optional<bool?>(true),
            SandboxSimulatorEnabled = new Optional<bool?>(true),
            Certificate = new ReadOnlyMemory<byte>([1, 2, 3]),
            CertificatePassword = "pw",
        });

        var changed = await UpdateAsync(harness, new UpdateSdiConfigurationCommand
        {
            TransmitterFiscalCode = new Optional<string?>(value: null),
            AutoSignOnSend = new Optional<bool?>(value: null),
        });
        var read = await GetAsync(harness);

        var stored = Assert.Single(harness.Configurations.Items);
        Assert.Equal(harness.Tenant.Id, stored.TenantId);
        Assert.Equal("""enc:{"pkcs12":"AQID","password":"pw"}""", stored.EncryptedCertificate);
        Assert.Equal("CH", changed.TransmitterCountryCode);
        Assert.Null(changed.TransmitterFiscalCode);
        Assert.Equal(SdiChannelTypes.Pec, changed.ChannelType);
        Assert.Equal("ABC1234", changed.DefaultCodiceDestinatario);
        Assert.Equal("a@pec.it", changed.PecAddress);
        Assert.Equal(SdiSignatureModes.LocalPkcs12, changed.SignatureMode);
        Assert.Equal("ref", changed.CertificateReference);
        Assert.False(changed.AutoSignOnSend);
        Assert.True(changed.LegalArchivingEnabled);
        Assert.True(changed.SandboxSimulatorEnabled);
        Assert.True(changed.HasCertificate);
        Assert.Equal(changed, read);
    }

    [Fact]
    public void ConfigurationValidator_AcceptsNothingAndReportsEveryInvalidField()
    {
        var validator = new UpdateSdiConfigurationCommandValidator();
        var command = new UpdateSdiConfigurationCommand
        {
            TransmitterCountryCode = new Optional<string?>("ITA"),
            TransmitterFiscalCode = new Optional<string?>(new string('c', 29)),
            ChannelType = new Optional<string?>("fax"),
            DefaultCodiceDestinatario = new Optional<string?>(value: null),
            PecAddress = new Optional<string?>("a@b@c"),
            SignatureMode = new Optional<string?>("wax"),
            CertificateReference = new Optional<string?>(new string('r', 256)),
            Certificate = new ReadOnlyMemory<byte>(new byte[UpdateSdiConfigurationCommandValidator.CertificateMaxBytes + 1]),
        };

        var result = validator.Validate(command);

        Assert.True(validator.Validate(new UpdateSdiConfigurationCommand()).IsValid);
        Assert.Equal(
            ["transmitter_country_code", "transmitter_fiscal_code", "channel_type", "default_codice_destinatario", "pec_address", "signature_mode", "certificate_reference", "certificate", "certificate_password"],
            result.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData(SdiChannels.Openapi, Secret, null, true)]
    [InlineData(SdiChannels.Openapi, "wrong", null, false)]
    [InlineData(SdiChannels.Openapi, null, Secret, false)]
    [InlineData(SdiChannels.Acube, null, Secret, true)]
    [InlineData(SdiChannels.Acube, Secret, null, false)]
    [InlineData(SdiChannels.Aruba, Secret, Secret, false)]
    public void Verifier_ComparesTheSecretWhereTheProviderPutsIt(string channel, string? token, string? bearer, bool expected) =>
        Assert.Equal(expected, SdiWebhookVerifier.IsGenuine(channel, Secret, new SdiWebhookCall(token, bearer, null, default), SdiSettingsHarness.Now));

    [Fact]
    public void Verifier_RefusesATenantWithoutSecret() =>
        Assert.False(SdiWebhookVerifier.IsGenuine(SdiChannels.Openapi, string.Empty, new SdiWebhookCall(string.Empty, null, null, default), SdiSettingsHarness.Now));

    [Theory]
    [InlineData(0, true)]
    [InlineData(-300, true)]
    [InlineData(-301, false)]
    [InlineData(301, false)]
    public void Verifier_ChecksTheInvoicetronicSignatureAndItsAge(int offset, bool expected)
    {
        var call = Signed(/*lang=json,strict*/ "{\"a\":1}", offset);

        Assert.Equal(expected, SdiWebhookVerifier.IsGenuine(SdiChannels.Invoicetronic, Secret, call, SdiSettingsHarness.Now));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("v1=abc")]
    [InlineData("t=1")]
    [InlineData("t=abc,v1=abc")]
    [InlineData("garbage")]
    public void Verifier_RefusesAnIncompleteSignatureHeader(string? header) =>
        Assert.False(SdiWebhookVerifier.IsGenuine(SdiChannels.Invoicetronic, Secret, new SdiWebhookCall(null, null, header, default), SdiSettingsHarness.Now));

    [Fact]
    public void Verifier_RefusesAChangedBody()
    {
        var call = Signed("{}", 0) with { Body = Encoding.UTF8.GetBytes("{ }") };

        Assert.False(SdiWebhookVerifier.IsGenuine(SdiChannels.Invoicetronic, Secret, call, SdiSettingsHarness.Now));
    }

    [Fact]
    public async Task Webhook_AcceptsAVerifiedCall_AndRefusesTheOthers()
    {
        var harness = new SdiSettingsHarness();
        var handler = new ReceiveSdiGatewayWebhookCommandHandler(harness.Tenants, harness.Gateway.Object, harness.Secrets.Object, harness.Poller, harness.Clock.Object);
        var call = new SdiWebhookCall(Secret, null, null, default);
        var command = new ReceiveSdiGatewayWebhookCommand(harness.Tenant.Id, call);

        harness.Tenant.ChooseSdiChannel(SdiChannels.Manual);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(command, CancellationToken.None));
        harness.Tenant.ChooseSdiChannel(SdiChannels.Openapi);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(command, CancellationToken.None));
        harness.Tenant.SetSdiProviderSecrets(null, SdiSettingsHarness.Prefix + Secret);
        _ = await handler.Handle(command, CancellationToken.None);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(command with { TenantId = Guid.CreateVersion7() }, CancellationToken.None));

        Assert.Null(harness.Tenant.SdiLastPollAt);
    }

    [Fact]
    public void Domain_GuardsTheEnvironmentAndTheConfiguration()
    {
        var tenant = new Tenant("Acme", "Acme SA");
        var configuration = new SdiConfiguration();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => tenant.ChooseSdiEnvironment("staging"));
        _ = Assert.Throws<ArgumentException>(() => configuration.SetRouting(null, " ", null));
        _ = Assert.Throws<ArgumentException>(() => configuration.SetSignature(" ", null, autoSignOnSend: false, legalArchivingEnabled: false));
        _ = Assert.Throws<ArgumentException>(() => configuration.StoreCertificate(" "));
        _ = Assert.Throws<ArgumentException>(() => new SdiInboundLog(" ", "X", "f", "received"));
        Assert.False(SdiChannels.IsApiProvider(null));
        Assert.All(new[] { SdiChannels.Openapi, SdiChannels.Acube, SdiChannels.Invoicetronic, SdiChannels.Aruba }, c => Assert.True(SdiChannels.IsApiProvider(c)));
    }

    [Fact]
    public void Domain_KeepsTheOriginalOfAQuarantinedMessage()
    {
        var log = new SdiInboundLog("pec", "QUARANTINED", "f", SdiInboundStatuses.Quarantined);
        var payload = new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["a"] = JsonSerializer.SerializeToElement(1) };

        log.KeepOriginal("uid:2", "AAAA", "bad", signatureVerified: true, payload);

        Assert.Equal("AAAA", log.RawContent);
        Assert.Same(payload, log.Payload);
        Assert.True(log.SignatureVerified);
    }

    private static SdiWebhookCall Signed(string body, int offset)
    {
        var timestamp = new DateTimeOffset(SdiSettingsHarness.Now).ToUnixTimeSeconds() + offset;
        var hash = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{timestamp}.{body}"))));
        return new SdiWebhookCall(null, null, string.Create(CultureInfo.InvariantCulture, $"t={timestamp},v1={hash}"), Encoding.UTF8.GetBytes(body));
    }

    private static Task<SdiConfigurationDto> GetAsync(SdiSettingsHarness harness) =>
        new GetSdiConfigurationQueryHandler(harness.Configurations, harness.Tenants, harness.TenantProvider.Object)
            .Handle(new GetSdiConfigurationQuery(), CancellationToken.None);

    private static Task<SdiConfigurationDto> UpdateAsync(SdiSettingsHarness harness, UpdateSdiConfigurationCommand command) =>
        new UpdateSdiConfigurationCommandHandler(harness.Configurations, harness.Tenants, harness.TenantProvider.Object, harness.Secrets.Object)
            .Handle(command, CancellationToken.None);
}
