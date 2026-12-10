// <copyright file="MobileAuthTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable SA1202, SA1204 // Tests read top-down after the shared helpers.

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Challenge;
using FatturaFacile.Application.Mobile.Auth;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobileAuthTests
{
    private const string Verifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";

    private readonly MobileHarness _h = new();
    private readonly Mock<ISender> _sender = new();
    private readonly Mock<IMobileCredentialGateway> _credentials = new();
    private readonly Mock<IMobileTokenIssuer> _issuer = new();
    private readonly InMemoryPkceCodeStore _store = new();

    public MobileAuthTests()
    {
        _sender.Setup(s => s.Send(It.IsAny<IRequest<LoginChallengeResult?>>(), It.IsAny<CancellationToken>())).ReturnsAsync((LoginChallengeResult?)null);
    }

    private static AuthorizePkceCommand Authorize(string? trusted = null) =>
        new("user@example.test", "secret", PkceChallenge.For(Verifier), "S256", trusted);

    private static ExchangePkceCodeCommand Exchange(string code, string verifier = Verifier) =>
        new(code, verifier, "device-1", "Pixel", MobilePlatforms.Android, "1.0.0", true, "push", null);

    private AuthorizePkceCommandHandler AuthorizeHandler() => new(_sender.Object, _credentials.Object, _store, _h.Options);

    private ExchangePkceCodeCommandHandler ExchangeHandler() =>
        new(_store, _h.Users.Object, _issuer.Object, _h.DeviceSessions, _h.TenantProvider.Object, _h.UnitOfWork.Object);

    [Fact]
    public async Task Authorize_ReturnsTheSecondFactorChallengeInsteadOfACode()
    {
        var challenge = new LoginChallengeResult("token", ["totp"], 300, "bearer");
        _sender.Setup(s => s.Send(It.IsAny<IRequest<LoginChallengeResult?>>(), It.IsAny<CancellationToken>())).ReturnsAsync(challenge);

        var result = await AuthorizeHandler().Handle(Authorize(trusted: "trusted"), default);

        Assert.True(result.IsChallenge);
        Assert.Same(challenge, result.Challenge);
        Assert.Null(result.Code);
        Assert.Equal(120, result.ExpiresIn);
        Assert.Empty(_store.Codes);
        _credentials.Verify(c => c.VerifyAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _sender.Verify(s => s.Send(It.Is<IRequest<LoginChallengeResult?>>(r => r is BeginLoginChallengeCommand && ((BeginLoginChallengeCommand)r).TrustedDeviceToken == "trusted" && !((BeginLoginChallengeCommand)r).UseCookies), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Authorize_IssuesASingleUseCodeBoundToTheChallenge()
    {
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();
        _credentials.Setup(c => c.VerifyAsync("user@example.test", "secret", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MobileCredentialResult(MobileCredentialStatus.Verified, user, tenant));

        var result = await AuthorizeHandler().Handle(Authorize(), default);

        Assert.False(result.IsChallenge);
        Assert.Equal(120, result.ExpiresIn);
        Assert.False(string.IsNullOrEmpty(result.Code));
        var (grant, lifetime) = Assert.Single(_store.Codes).Value;
        Assert.Equal(TimeSpan.FromSeconds(120), lifetime);
        Assert.Equal(new PkceGrant(user, tenant, PkceChallenge.For(Verifier)), grant);
        Assert.Contains(PkceChallenge.HashCode(result.Code), _store.Codes.Keys);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => AuthorizeHandler().Handle(null!, default));
    }

    [Theory]
    [InlineData(MobileCredentialStatus.Invalid, AuthorizePkceCommandHandler.InvalidCredentialsCode)]
    [InlineData(MobileCredentialStatus.LockedOut, AuthorizePkceCommandHandler.AccountLockedCode)]
    [InlineData(MobileCredentialStatus.NotAllowed, AuthorizePkceCommandHandler.AccountNotAllowedCode)]
    public async Task Authorize_RefusesCredentialsThatAreNotAccepted(MobileCredentialStatus status, string code)
    {
        _credentials.Setup(c => c.VerifyAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new MobileCredentialResult(status));

        var error = await Assert.ThrowsAsync<UnauthenticatedException>(() => AuthorizeHandler().Handle(Authorize(), default));

        Assert.Equal(code, error.Code);
        Assert.Empty(_store.Codes);
    }

    [Fact]
    public async Task Exchange_RegistersTheDeviceAndIssuesTheTokens()
    {
        var tenant = _h.TenantId;
        var session = Guid.NewGuid();
        var code = await IssueCodeAsync(_h.UserId, tenant);
        _issuer.Setup(i => i.IssueAsync(_h.UserId, It.IsAny<CancellationToken>())).ReturnsAsync(new MobileAccessToken("access", "refresh", MobileHarness.Now.AddHours(1), session));

        var token = await ExchangeHandler().Handle(Exchange(code), default);

        var device = Assert.Single(_h.Devices.Added);
        Assert.Equal("access", token.AccessToken);
        Assert.Equal("Bearer", token.TokenType);
        Assert.Equal("refresh", token.RefreshToken);
        Assert.Equal(MobileHarness.Now.AddHours(1), token.ExpiresAt);
        Assert.Equal(tenant, token.TenantId);
        Assert.Equal(device.Id, token.DeviceSessionId);
        Assert.Equal(session, device.UserSessionId);
        Assert.Equal("push", device.PushToken);
        Assert.Equal(1, _h.Saves);
        _h.TenantProvider.Verify(t => t.SetTenant(tenant), Times.Once);
        Assert.Empty(_store.Codes);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => ExchangeHandler().Handle(null!, default));
    }

    [Fact]
    public async Task Exchange_AcceptsACodeOnlyOnce()
    {
        var code = await IssueCodeAsync(_h.UserId, _h.TenantId);
        _issuer.Setup(i => i.IssueAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(new MobileAccessToken("a", "r", MobileHarness.Now, null));

        _ = await ExchangeHandler().Handle(Exchange(code), default);
        var replay = await Assert.ThrowsAsync<BadRequestException>(() => ExchangeHandler().Handle(Exchange(code), default));

        Assert.Equal(ExchangePkceCodeCommandHandler.InvalidGrantCode, replay.Code);
    }

    [Fact]
    public async Task Exchange_BurnsTheCodeWhenTheVerifierDoesNotMatch()
    {
        var code = await IssueCodeAsync(_h.UserId, _h.TenantId);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => ExchangeHandler().Handle(Exchange(code, new string('x', 50)), default));
        _ = await Assert.ThrowsAsync<BadRequestException>(() => ExchangeHandler().Handle(Exchange(code), default));

        _issuer.Verify(i => i.IssueAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.Empty(_h.Devices.Added);
    }

    [Fact]
    public async Task Exchange_RefusesAnUnknownCode()
    {
        var error = await Assert.ThrowsAsync<BadRequestException>(() => ExchangeHandler().Handle(Exchange("unknown"), default));

        Assert.Equal(ExchangePkceCodeCommandHandler.InvalidGrantCode, error.Code);
    }

    [Fact]
    public async Task Exchange_RefusesAGrantWithoutACompany()
    {
        var code = await IssueCodeAsync(_h.UserId, null);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => ExchangeHandler().Handle(Exchange(code), default));
    }

    [Fact]
    public async Task Exchange_RefusesAnAccountThatWasDeactivatedOrRemoved()
    {
        var inactive = _h.AddUser("Dora Deactivated", isActive: false);
        var inactiveCode = await IssueCodeAsync(inactive.Id, _h.TenantId);
        var removedCode = await IssueCodeAsync(Guid.NewGuid(), _h.TenantId);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => ExchangeHandler().Handle(Exchange(inactiveCode), default));
        _ = await Assert.ThrowsAsync<BadRequestException>(() => ExchangeHandler().Handle(Exchange(removedCode), default));
    }

    [Fact]
    public async Task Exchange_RefusesWhenTheTokensCannotBeIssued()
    {
        var code = await IssueCodeAsync(_h.UserId, _h.TenantId);
        _issuer.Setup(i => i.IssueAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((MobileAccessToken?)null);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => ExchangeHandler().Handle(Exchange(code), default));

        Assert.Empty(_h.Devices.Added);
    }

    private async Task<string> IssueCodeAsync(Guid user, Guid? tenant)
    {
        const string code = "the-code";
        await _store.SaveAsync(PkceChallenge.HashCode(code), new PkceGrant(user, tenant, PkceChallenge.For(Verifier)), TimeSpan.FromMinutes(2), default);
        return code;
    }
}
