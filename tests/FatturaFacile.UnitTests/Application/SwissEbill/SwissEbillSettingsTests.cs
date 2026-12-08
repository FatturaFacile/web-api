// <copyright file="SwissEbillSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Settings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissEbill;

public sealed class SwissEbillSettingsTests
{
    private const string BillerId = "41000000000000004";

    [Fact]
    public async Task Get_CreatesTheDefaultIssuerOnce()
    {
        var harness = new SwissEbillHarness();
        var handler = new GetEbillSettingsQueryHandler(harness.Store);

        var first = await handler.Handle(new GetEbillSettingsQuery(), default);
        var again = await handler.Handle(new GetEbillSettingsQuery(), default);

        Assert.True(first.IsDefault);
        Assert.False(first.HasWebhookSecret);
        Assert.Equal(first.Id, again.Id);
        var stored = Assert.Single(harness.Settings.Items);
        Assert.Equal(40, stored.WebhookSlug.Length);
        Assert.Equal(EbillSettingPresenter.WebhookPrefix + stored.WebhookSlug, first.WebhookPath);
    }

    [Fact]
    public async Task ListAndShow_ReturnTheDefaultIssuerFirst()
    {
        var harness = new SwissEbillHarness();
        var other = harness.AddSetting(isDefault: false);
        var main = harness.AddSetting();

        var list = await new ListEbillIssuersQueryHandler(harness.Store).Handle(new ListEbillIssuersQuery(), default);
        var shown = await new GetEbillIssuerQueryHandler(harness.Store).Handle(new GetEbillIssuerQuery(other.Id), default);

        Assert.Equal([main.Id, other.Id], list.Select(i => i.Id));
        Assert.Equal(other.Id, shown.Id);
    }

    [Fact]
    public async Task Show_RefusesAnUnknownIssuer()
    {
        var handler = new GetEbillIssuerQueryHandler(new SwissEbillHarness().Store);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetEbillIssuerQuery(Guid.CreateVersion7()), default));

        Assert.Equal(EbillErrors.IssuerNotFound, error.Code);
    }

    [Fact]
    public async Task Save_StoresTheSecretsEncryptedAndNormalizesTheBillerId()
    {
        var harness = new SwissEbillHarness();

        var saved = await SaveAsync(harness, new SaveEbillSettingCommand
        {
            EbillEnabled = Flag(value: true),
            IssuerName = Text("Main"),
            BillerId = Text("41 000.000-00000000 4"),
            Provider = Text(EbillProviders.SixPaynetDirect),
            ChannelProtocol = Text(EbillProtocols.SoapEbinterface),
            ApiBaseUrl = Text("https://gw.example"),
            ClientId = Text("client"),
            ClientSecret = "secret",
            SigningCertificatePem = "certificate",
            PrivateKeyPem = "key",
            WebhookAuthMode = Text(EbillWebhookAuthModes.MutualTls),
            WebhookMtlsFingerprint = Text("AA:BB"),
            AutoSendOnInvoiceIssue = Flag(value: true),
            AttachCourtesyPdf = Flag(value: false),
            DefaultEbinterfaceVersion = Text(EbillDocumentVersions.EbInterface61),
        });

        var stored = Assert.Single(harness.Settings.Items);
        Assert.Equal(("enc:secret", "enc:certificate", "enc:key"), (stored.ClientSecret, stored.SigningCertificatePem, stored.PrivateKeyPem));
        Assert.Equal(EbillWebhookSecrets.Length + SwissEbillHarness.Prefix.Length, stored.WebhookSecret!.Length);
        Assert.Equal((BillerId, "Main", true, true, false), (saved.BillerId, saved.IssuerName, saved.EbillEnabled, saved.AutoSendOnInvoiceIssue, saved.AttachCourtesyPdf));
        Assert.Equal((EbillProviders.SixPaynetDirect, EbillProtocols.SoapEbinterface, "https://gw.example", "client"), (saved.Provider, saved.ChannelProtocol, saved.ApiBaseUrl, saved.ClientId));
        Assert.Equal((EbillWebhookAuthModes.MutualTls, "AA:BB", EbillDocumentVersions.EbInterface61), (saved.WebhookAuthMode, saved.WebhookMtlsFingerprint, saved.DefaultEbinterfaceVersion));
        Assert.True(saved is { HasClientSecret: true, HasSigningCertificate: true, HasPrivateKey: true, HasWebhookSecret: true, WebhookSecret: null });
    }

    [Fact]
    public async Task Save_KeepsWhatIsLeftOutAndClearsWhatIsSentEmpty()
    {
        var harness = new SwissEbillHarness();
        var setting = harness.AddSetting(enabled: true);
        setting.SetIssuer("Main", BillerId);
        setting.StoreCredentials("enc:old", certificate: null, privateKey: null);
        setting.StoreWebhookSecret("enc:hook");

        var kept = await SaveAsync(harness, new SaveEbillSettingCommand { ClientSecret = string.Empty });
        var cleared = await SaveAsync(harness, new SaveEbillSettingCommand { IssuerName = Text(value: null), BillerId = Text(value: null) });

        Assert.Equal(("Main", BillerId, true), (kept.IssuerName, kept.BillerId, kept.EbillEnabled));
        Assert.Equal(("enc:old", "enc:hook"), (setting.ClientSecret, setting.WebhookSecret));
        Assert.Null(cleared.IssuerName);
        Assert.Null(cleared.BillerId);
    }

    [Theory]
    [InlineData("biller_id")]
    [InlineData("provider")]
    [InlineData("channel_protocol")]
    [InlineData("api_base_url")]
    [InlineData("client_id")]
    [InlineData("client_secret")]
    [InlineData("signing_certificate_pem")]
    [InlineData("private_key_pem")]
    public async Task Save_ForgetsTheConnectionTest_WhenTheConnectionChanges(string field)
    {
        var harness = new SwissEbillHarness();
        var setting = harness.AddSetting();
        setting.RecordConnectionTest(harness.Now, connected: true, 3, "ok");
        var command = field switch
        {
            "biller_id" => new SaveEbillSettingCommand { BillerId = Text(BillerId) },
            "provider" => new SaveEbillSettingCommand { Provider = Text(EbillProviders.PostFinanceEbill) },
            "channel_protocol" => new SaveEbillSettingCommand { ChannelProtocol = Text(EbillProtocols.SoapEbinterface) },
            "api_base_url" => new SaveEbillSettingCommand { ApiBaseUrl = Text("https://gw.example") },
            "client_id" => new SaveEbillSettingCommand { ClientId = Text("new") },
            "client_secret" => new SaveEbillSettingCommand { ClientSecret = "new" },
            "signing_certificate_pem" => new SaveEbillSettingCommand { SigningCertificatePem = "new" },
            _ => new SaveEbillSettingCommand { PrivateKeyPem = "new" },
        };

        var saved = await SaveAsync(harness, command);

        Assert.Equal(EbillConnectionStatuses.Untested, saved.ConnectionStatus);
        Assert.Null(saved.LastConnectionMessage);
    }

    [Fact]
    public async Task Save_KeepsTheConnectionTest_WhenOnlyOtherSettingsChange()
    {
        var harness = new SwissEbillHarness();
        var setting = harness.AddSetting();
        setting.RecordConnectionTest(harness.Now, connected: true, 3, "ok");

        var saved = await SaveAsync(harness, new SaveEbillSettingCommand
        {
            IssuerName = Text("Renamed"),
            WebhookSecret = "0123456789abcdef",
            Provider = Text(EbillProviders.SandboxSimulator),
        });

        Assert.Equal(EbillConnectionStatuses.Connected, saved.ConnectionStatus);
        Assert.Equal("enc:0123456789abcdef", setting.WebhookSecret);
    }

    [Fact]
    public async Task Save_AddsAnIssuerThatIsNotTheDefault_OrChangesTheNamedOne()
    {
        var harness = new SwissEbillHarness();
        var main = harness.AddSetting();

        var added = await SaveAsync(harness, new SaveEbillSettingCommand { NewIssuer = true, IssuerName = Text("Second") });
        var changed = await SaveAsync(harness, new SaveEbillSettingCommand { IssuerId = added.Id, IssuerName = Text("Renamed") });

        Assert.False(added.IsDefault);
        Assert.Equal(added.Id, changed.Id);
        Assert.Equal("Renamed", changed.IssuerName);
        Assert.Null(main.IssuerName);
        Assert.Equal(2, harness.Settings.Items.Count);
    }

    [Fact]
    public async Task MakeDefault_LeavesOneDefaultIssuer()
    {
        var harness = new SwissEbillHarness();
        var main = harness.AddSetting();
        var other = harness.AddSetting(isDefault: false);
        var handler = new MakeDefaultEbillIssuerCommandHandler(harness.Store);

        var result = await handler.Handle(new MakeDefaultEbillIssuerCommand(other.Id), default);

        Assert.True(result.IsDefault);
        Assert.False(main.IsDefault);
    }

    [Fact]
    public async Task Delete_RemovesAnUnusedIssuer()
    {
        var harness = new SwissEbillHarness();
        _ = harness.AddSetting();
        var other = harness.AddSetting(isDefault: false);

        _ = await DeleteAsync(harness, other.Id);

        Assert.DoesNotContain(other, harness.Settings.Items);
    }

    [Fact]
    public async Task Delete_ProtectsTheDefaultAndTheUsedIssuers()
    {
        var harness = new SwissEbillHarness();
        var main = harness.AddSetting();
        var used = harness.AddSetting(isDefault: false);
        harness.Transmissions.Items.Add(new EbillTransmission(Guid.CreateVersion7(), used.Id, "key", BillerId, "recipient", 1m, "CHF"));

        var isDefault = await Assert.ThrowsAsync<ConflictException>(() => DeleteAsync(harness, main.Id));
        var inUse = await Assert.ThrowsAsync<ConflictException>(() => DeleteAsync(harness, used.Id));

        Assert.Equal((EbillErrors.IssuerIsDefault, EbillErrors.IssuerInUse), (isDefault.Code, inUse.Code));
        Assert.Equal(2, harness.Settings.Items.Count);
    }

    [Fact]
    public async Task Rotate_ReturnsTheNewSecretOnce()
    {
        var harness = new SwissEbillHarness();
        var handler = new RotateEbillWebhookSecretCommandHandler(harness.Store, harness.Secrets.Object);

        var first = await handler.Handle(new RotateEbillWebhookSecretCommand(), default);
        var named = await handler.Handle(new RotateEbillWebhookSecretCommand(first.Id), default);

        Assert.Equal(EbillWebhookSecrets.Length, first.WebhookSecret!.Length);
        Assert.NotEqual(first.WebhookSecret, named.WebhookSecret);
        Assert.Equal(SwissEbillHarness.Prefix + named.WebhookSecret, Assert.Single(harness.Settings.Items).WebhookSecret);
    }

    [Fact]
    public async Task TestConnection_RecordsTheOutcomeWithATruncatedMessage()
    {
        var harness = new SwissEbillHarness();
        var setting = harness.AddSetting();
        setting.StoreCredentials("enc:secret", certificate: null, privateKey: null);
        EbillGatewayTarget? target = null;
        _ = harness.Gateway.Setup(g => g.TestConnectionAsync(It.IsAny<EbillGatewayTarget>(), It.IsAny<CancellationToken>()))
            .Callback((EbillGatewayTarget value, CancellationToken _) => target = value)
            .ReturnsAsync(new EbillConnectionResult(Reachable: true, Authenticated: true, 8, new string('x', 300), "test"));

        var test = await TestAsync(harness, new TestEbillConnectionCommand());

        Assert.Equal("secret", target!.ClientSecret);
        Assert.DoesNotContain("secret", target.ToString(), StringComparison.Ordinal);
        Assert.Equal((EbillConnectionStatuses.Connected, 8, harness.Now), (test.Settings.ConnectionStatus, test.Settings.LastConnectionLatencyMs, test.Settings.LastConnectionTestedAt));
        Assert.Equal(250, test.Settings.LastConnectionMessage!.Length);
        harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task TestConnection_OfANamedIssuer_RecordsAFailure()
    {
        var harness = new SwissEbillHarness();
        var setting = harness.AddSetting(isDefault: false);
        _ = harness.Gateway.Setup(g => g.TestConnectionAsync(It.IsAny<EbillGatewayTarget>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EbillConnectionResult(Reachable: true, Authenticated: false, 1, "refused"));

        var test = await TestAsync(harness, new TestEbillConnectionCommand(setting.Id));

        Assert.False(test.Result.IsConnected());
        Assert.Equal((EbillConnectionStatuses.Failed, "refused"), (test.Settings.ConnectionStatus, test.Settings.LastConnectionMessage));
    }

    [Fact]
    public async Task TestConnection_NeedsASetting()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => TestAsync(new SwissEbillHarness(), new TestEbillConnectionCommand()));

        Assert.Equal(EbillErrors.NotConfigured, error.Code);
    }

    private static Optional<string?> Text(string? value) => new(value);

    private static Optional<bool?> Flag(bool? value) => new(value);

    private static Task<EbillSettingDto> SaveAsync(SwissEbillHarness harness, SaveEbillSettingCommand command) =>
        new SaveEbillSettingCommandHandler(harness.Store, harness.Secrets.Object).Handle(command, default);

    private static Task<MediatR.Unit> DeleteAsync(SwissEbillHarness harness, Guid id) =>
        new DeleteEbillIssuerCommandHandler(harness.Store, harness.Transmissions).Handle(new DeleteEbillIssuerCommand(id), default);

    private static Task<EbillConnectionTestDto> TestAsync(SwissEbillHarness harness, TestEbillConnectionCommand command) =>
        new TestEbillConnectionCommandHandler(harness.Store, harness.Resolver.Object, harness.Secrets.Object, harness.Clock.Object, harness.UnitOfWork.Object)
            .Handle(command, default);
}
