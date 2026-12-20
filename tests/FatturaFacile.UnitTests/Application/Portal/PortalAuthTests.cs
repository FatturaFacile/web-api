// <copyright file="PortalAuthTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Portal.Auth;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Portal;

public sealed class PortalAuthTests
{
    [Fact]
    public async Task RequestLink_ValidatesEmail_AndSendsMailOnlyForKnownContact()
    {
        var validator = new RequestPortalLinkCommandValidator();
        Assert.False((await validator.ValidateAsync(new RequestPortalLinkCommand("not-an-email", null, null))).IsValid);
        Assert.True((await validator.ValidateAsync(new RequestPortalLinkCommand("client@example.test", null, null))).IsValid);

        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant("Acme", "CH");
        var contact = harness.SeedContact(tenant.Id, "Client", "client@example.test");
        var setting = new PortalSetting();
        setting.AssignTenant(tenant.Id);
        setting.SetAddress("acme", null);
        harness.Settings.Items.Add(setting);

        var handler = new RequestPortalLinkCommandHandler(
            harness.BrandingResolver,
            harness.Tenants.Object,
            harness.Contacts,
            harness.TokenService,
            harness.Mailer,
            harness.Time);

        _ = await handler.Handle(new RequestPortalLinkCommand("CLIENT@EXAMPLE.TEST", "localhost", "acme", "https://app.test"), CancellationToken.None);
        Assert.Single(harness.Mailer.MagicLinks);
        Assert.Equal(contact.Email, harness.Mailer.MagicLinks[0].RecipientEmail);
        Assert.Contains("portal=acme", harness.Mailer.MagicLinks[0].VerifyUrl, StringComparison.Ordinal);

        // Unknown email or unknown portal -> silently succeeds without sending
        _ = await handler.Handle(new RequestPortalLinkCommand("unknown@example.test", "localhost", "acme", "https://app.test"), CancellationToken.None);
        _ = await handler.Handle(new RequestPortalLinkCommand("client@example.test", "localhost", "missing-slug", "https://app.test"), CancellationToken.None);
        Assert.Single(harness.Mailer.MagicLinks);
    }

    [Fact]
    public async Task Verify_WithoutOtp_AuthenticatesAndRecordsConsent()
    {
        var validator = new VerifyPortalLinkCommandValidator();
        Assert.False((await validator.ValidateAsync(new VerifyPortalLinkCommand("short", null, false))).IsValid);
        Assert.False((await validator.ValidateAsync(new VerifyPortalLinkCommand(new string('a', 64), "12", false))).IsValid);
        Assert.True((await validator.ValidateAsync(new VerifyPortalLinkCommand(new string('a', 64), "123456", true))).IsValid);

        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var (loginToken, loginEntity) = harness.SeedToken(contact, PortalAccessToken.LoginTokenType, isSingleUse: true);

        var handler = new VerifyPortalLinkCommandHandler(
            harness.TokenService,
            harness.Contacts,
            harness.Settings,
            harness.Companies,
            harness.Mailer,
            harness.Time,
            harness.UnitOfWork.Object);

        var result = await handler.Handle(new VerifyPortalLinkCommand(loginToken, null, AcceptPrivacy: true), CancellationToken.None);

        Assert.Equal("authenticated", result.Status);
        Assert.Equal("Bearer", result.TokenType);
        Assert.NotNull(result.Token);
        Assert.NotNull(loginEntity.UsedAt);
        Assert.NotNull(contact.PortalConsentAt);

        // Second use of single-use link -> 410 Gone
        _ = await Assert.ThrowsAsync<GoneException>(() => handler.Handle(new VerifyPortalLinkCommand(loginToken, null, false), CancellationToken.None));
    }

    [Fact]
    public async Task Verify_WithOtpRequired_ChallengesChecksAndLocksAfterMaxAttempts()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var setting = new PortalSetting();
        setting.AssignTenant(tenant.Id);
        setting.SetBehavior(requireOtp: true, allowPartialPayments: false);
        harness.Settings.Items.Add(setting);

        var (loginToken, loginEntity) = harness.SeedToken(contact, PortalAccessToken.LoginTokenType, isSingleUse: true);

        var handler = new VerifyPortalLinkCommandHandler(
            harness.TokenService,
            harness.Contacts,
            harness.Settings,
            harness.Companies,
            harness.Mailer,
            harness.Time,
            harness.UnitOfWork.Object);

        // First call issues OTP
        var challenge = await handler.Handle(new VerifyPortalLinkCommand(loginToken, null, false), CancellationToken.None);
        Assert.Equal("otp_required", challenge.Status);
        var otp = Assert.Single(harness.Mailer.Otps).Code;

        // Wrong OTP fails with 422
        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new VerifyPortalLinkCommand(loginToken, "000000", false), CancellationToken.None));
        Assert.Equal(1, loginEntity.OtpAttempts);

        // Correct OTP authenticates
        var auth = await handler.Handle(new VerifyPortalLinkCommand(loginToken, otp, false), CancellationToken.None);
        Assert.Equal("authenticated", auth.Status);

        // Lockout after 5 failed attempts
        var (lockedToken, lockedEntity) = harness.SeedToken(contact, PortalAccessToken.LoginTokenType, isSingleUse: true);
        _ = await handler.Handle(new VerifyPortalLinkCommand(lockedToken, null, false), CancellationToken.None);
        for (var i = 0; i < VerifyPortalLinkCommandHandler.OtpMaxAttempts; i++)
        {
            _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new VerifyPortalLinkCommand(lockedToken, "999999", false), CancellationToken.None));
        }

        _ = await Assert.ThrowsAsync<TooManyRequestsException>(() => handler.Handle(new VerifyPortalLinkCommand(lockedToken, "999999", false), CancellationToken.None));
        Assert.NotNull(lockedEntity.RevokedAt);
    }

    [Fact]
    public async Task Logout_RevokesSession_AndRejectsMissingBearer()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var (sessionToken, sessionEntity) = harness.SeedToken(contact, PortalAccessToken.SessionTokenType);

        var handler = new LogoutPortalSessionCommandHandler(harness.TokenService, harness.Time, harness.UnitOfWork.Object);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new LogoutPortalSessionCommand(null), CancellationToken.None));

        _ = await handler.Handle(new LogoutPortalSessionCommand(sessionToken), CancellationToken.None);
        Assert.NotNull(sessionEntity.RevokedAt);
        Assert.Single(harness.ActivityLogs.Added);
    }
}
