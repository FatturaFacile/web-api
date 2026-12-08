// <copyright file="SdiChannelSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sdi.Channels;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sdi;

public sealed class SdiChannelSettingsTests
{
    [Theory]
    [InlineData(TenantRoles.Owner)]
    [InlineData(TenantRoles.Admin)]
    public async Task Show_PresentsAnUnconfiguredChannelToItsManagers(string role)
    {
        var harness = new SdiSettingsHarness(role);

        var channel = await ShowAsync(harness);

        Assert.Null(channel.Channel);
        Assert.Equal(SdiEnvironments.Production, channel.Environment);
        Assert.False(channel.PecPasswordSet);
        Assert.Empty(channel.CredentialsSet);
        Assert.Null(channel.ZeroRateNature);
        Assert.Null(channel.WebhookPath);
    }

    [Fact]
    public async Task Show_IsRefusedToOtherRoles()
    {
        var harness = new SdiSettingsHarness(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => ShowAsync(harness));
    }

    [Fact]
    public async Task Show_ReportsAnUnreadableCredentialStoreAsEmpty()
    {
        var harness = new SdiSettingsHarness();
        harness.Tenant.ChooseSdiChannel(SdiChannels.Openapi);
        harness.Tenant.SetSdiProviderSecrets("lost-key", "lost-key");

        var channel = await ShowAsync(harness);

        Assert.Empty(channel.CredentialsSet);
        Assert.Equal($"/api/v1/webhooks/sdi/gateways/{harness.Tenant.Id}", channel.WebhookPath);
    }

    [Fact]
    public async Task Update_StoresTheMailboxEncrypted_AndGeneratesAWebhookSecret()
    {
        var harness = new SdiSettingsHarness();
        var command = new UpdateSdiChannelCommand
        {
            Channel = SdiChannels.Pec,
            Environment = new Optional<string?>(SdiEnvironments.Sandbox),
            PecEmail = "company@pec.it",
            PecSmtpHost = "smtp.pec.it",
            PecSmtpPort = 465,
            PecImapHost = "imap.pec.it",
            PecImapPort = 993,
            PecUsername = "user",
            PecPassword = "secret",
            PecAddress = "SDI24@pec.fatturapa.it",
            SignOutgoing = new Optional<bool?>(true),
            ZeroRateNature = new Optional<string?>("N2.2"),
            AdeTelematicAddressRegistered = new Optional<bool?>(true),
            AdeConservationAgreementAt = new DateOnly(2026, 1, 2),
        };

        var channel = await UpdateAsync(harness, command);

        Assert.Equal("enc:secret", harness.Tenant.SdiPecPassword);
        Assert.Equal("sdi24@pec.fatturapa.it", channel.PecAddress);
        Assert.Equal("company@pec.it", channel.PecEmail);
        Assert.Equal(465, channel.PecSmtpPort);
        Assert.Equal("imap.pec.it", channel.PecImapHost);
        Assert.Equal("user", channel.PecUsername);
        Assert.Equal(SdiEnvironments.Sandbox, channel.Environment);
        Assert.True(channel.SignOutgoing);
        Assert.True(channel.AdeTelematicAddressRegistered);
        Assert.Equal(new DateOnly(2026, 1, 2), channel.AdeConservationAgreementAt);
        Assert.Equal("N2.2", channel.ZeroRateNature);
        Assert.Equal(SdiSettingsHarness.Prefix.Length + 40, harness.Tenant.SdiWebhookSecret!.Length);
    }

    [Fact]
    public async Task Update_KeepsWhatIsLeftOut_MergesCredentials_AndClearsExplicitNulls()
    {
        var harness = new SdiSettingsHarness();
        _ = await UpdateAsync(harness, new UpdateSdiChannelCommand
        {
            Channel = SdiChannels.Acube,
            PecUsername = "user",
            PecPassword = "secret",
            WebhookSecret = "0123456789abcdef",
            Credentials = new Dictionary<string, string?>(StringComparer.Ordinal) { ["email"] = "a@b.it", ["password"] = "p", ["other"] = "dropped" },
            SignOutgoing = new Optional<bool?>(true),
            ZeroRateNature = new Optional<string?>("N4"),
        });

        var channel = await UpdateAsync(harness, new UpdateSdiChannelCommand
        {
            Channel = SdiChannels.Invoicetronic,
            Credentials = new Dictionary<string, string?>(StringComparer.Ordinal) { ["api_key"] = "k", ["email"] = string.Empty },
            SignOutgoing = new Optional<bool?>(value: null),
            ZeroRateNature = new Optional<string?>(value: null),
        });

        Assert.Equal(["email", "password", "api_key"], channel.CredentialsSet);
        Assert.Equal("user", channel.PecUsername);
        Assert.True(channel.PecPasswordSet);
        Assert.False(channel.SignOutgoing);
        Assert.Null(channel.ZeroRateNature);
        Assert.Equal("enc:0123456789abcdef", harness.Tenant.SdiWebhookSecret);
        Assert.Equal(JsonValueKind.Null, harness.Tenant.Settings![SdiChannelPresenter.ZeroRateNatureSetting].ValueKind);
    }

    [Theory]
    [InlineData(SdiChannels.Manual, false, true)]
    [InlineData(SdiChannels.Local, false, true)]
    [InlineData(SdiChannels.Local, true, false)]
    [InlineData(SdiChannels.Pec, false, false)]
    [InlineData(null, false, false)]
    public async Task Poll_RecordsTheReadOfAnOfflineChannelOnly(string? channel, bool maintenance, bool recorded)
    {
        var harness = new SdiSettingsHarness();
        harness.Tenant.ChooseSdiChannel(channel);
        harness.Tenant.SetMaintenance(maintenance);
        var handler = new PollSdiChannelCommandHandler(harness.Tenants, harness.Memberships, harness.TenantProvider.Object, harness.CurrentUser.Object, harness.Poller);

        _ = await handler.Handle(new PollSdiChannelCommand(), CancellationToken.None);

        Assert.Equal(recorded ? SdiSettingsHarness.Now : null, harness.Tenant.SdiLastPollAt);
    }

    [Fact]
    public async Task Quarantine_ListsOnlyTheQuarantinedMessagesOfTheTenant()
    {
        var harness = new SdiSettingsHarness();
        var kept = Log(harness.Tenant.Id, SdiInboundStatuses.Quarantined);
        kept.KeepOriginal("uid:1", "AAAA", "bad", signatureVerified: false, payload: null);
        harness.Logs.Items.Add(kept);
        harness.Logs.Items.Add(Log(harness.Tenant.Id, SdiInboundStatuses.Processed));
        harness.Logs.Items.Add(Log(Guid.CreateVersion7(), SdiInboundStatuses.Quarantined));
        var handler = new ListSdiQuarantineQueryHandler(
            harness.Tenants, harness.Memberships, harness.TenantProvider.Object, harness.CurrentUser.Object, harness.Logs, new FakeQueryExecutor(), SdiSettingsHarness.Mapper());

        var logs = await handler.Handle(new ListSdiQuarantineQuery(), CancellationToken.None);

        var log = Assert.Single(logs);
        Assert.Equal(kept.Id, log.Id);
        Assert.Equal("bad", log.Error);
        Assert.Equal("uid:1", log.SourceReference);
        Assert.False(log.SignatureVerified);
    }

    [Fact]
    public async Task Retry_RefusesAQuarantinedMessage_AndDoesNotKnowTheOthers()
    {
        var harness = new SdiSettingsHarness();
        var quarantined = Log(harness.Tenant.Id, SdiInboundStatuses.Quarantined);
        var processed = Log(harness.Tenant.Id, SdiInboundStatuses.Processed);
        var foreign = Log(Guid.CreateVersion7(), SdiInboundStatuses.Quarantined);
        foreach (var log in new[] { quarantined, processed, foreign })
        {
            harness.Logs.Items.Add(log);
        }

        var handler = new RetrySdiQuarantineCommandHandler(harness.Tenants, harness.Memberships, harness.TenantProvider.Object, harness.CurrentUser.Object, harness.Logs);

        var refused = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new RetrySdiQuarantineCommand(quarantined.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RetrySdiQuarantineCommand(processed.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RetrySdiQuarantineCommand(foreign.Id), CancellationToken.None));

        Assert.Contains("log", refused.Errors.Keys);
    }

    [Fact]
    public async Task Validator_RequiresTheMailboxOfCertifiedMail()
    {
        var result = await Validator(allowed: true).ValidateAsync(new UpdateSdiChannelCommand { Channel = SdiChannels.Pec });

        Assert.Equal(["pec_email", "pec_smtp_host", "pec_imap_host", "pec_username"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Validator_ReportsEveryInvalidField()
    {
        var command = new UpdateSdiChannelCommand
        {
            Channel = "fax",
            Environment = new Optional<string?>(value: null),
            PecEmail = "nope",
            PecSmtpHost = "internal",
            PecImapHost = new string('h', 256),
            PecSmtpPort = 26,
            PecImapPort = 25,
            PecUsername = new string('u', 256),
            PecPassword = new string('p', 256),
            PecAddress = "someone@pec.it",
            Credentials = new Dictionary<string, string?>(StringComparer.Ordinal) { ["email"] = "nope" },
            WebhookSecret = "short",
            ZeroRateNature = new Optional<string?>("N9"),
        };

        var result = await Validator(allowed: false).ValidateAsync(command);

        Assert.Equal(
            ["channel", "credentials.email", "environment", "pec_address", "pec_email", "pec_imap_host", "pec_imap_port", "pec_password", "pec_smtp_host", "pec_smtp_port", "pec_username", "webhook_secret", "zero_rate_nature"],
            result.Errors.Select(e => e.PropertyName).Distinct().Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validator_AcceptsAFullSetOfSettings()
    {
        var command = new UpdateSdiChannelCommand
        {
            Channel = SdiChannels.Openapi,
            Environment = new Optional<string?>(SdiEnvironments.Production),
            PecSmtpHost = "smtp.example.com",
            PecAddress = "sdi1@PEC.fatturapa.it",
            ZeroRateNature = new Optional<string?>("N3.6"),
        };

        var result = await Validator(allowed: true).ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    private static UpdateSdiChannelCommandValidator Validator(bool allowed)
    {
        var hosts = new Mock<IPublicHostChecker>();
        _ = hosts.Setup(h => h.IsAllowedAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(allowed);
        return new UpdateSdiChannelCommandValidator(hosts.Object);
    }

    private static SdiInboundLog Log(Guid tenant, string status)
    {
        var log = new SdiInboundLog("pec", "QUARANTINED", Guid.NewGuid().ToString("N"), status);
        log.AssignTenant(tenant);
        return log;
    }

    private static Task<SdiChannelDto> ShowAsync(SdiSettingsHarness harness) =>
        new GetSdiChannelQueryHandler(harness.Tenants, harness.Memberships, harness.TenantProvider.Object, harness.CurrentUser.Object, harness.Secrets.Object)
            .Handle(new GetSdiChannelQuery(), CancellationToken.None);

    private static Task<SdiChannelDto> UpdateAsync(SdiSettingsHarness harness, UpdateSdiChannelCommand command) =>
        new UpdateSdiChannelCommandHandler(harness.Tenants, harness.Memberships, harness.TenantProvider.Object, harness.CurrentUser.Object, harness.Secrets.Object)
            .Handle(command, CancellationToken.None);
}
