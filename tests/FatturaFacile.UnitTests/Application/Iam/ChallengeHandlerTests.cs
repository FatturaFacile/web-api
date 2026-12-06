// <copyright file="ChallengeHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Challenge;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class ChallengeHandlerTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly Mock<IAccountGateway> _accounts = new();
    private readonly Mock<IFactorAccountGateway> _factors = new();
    private readonly Mock<ISecurityPolicyProvider> _policies = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IClientInfo> _client = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<IFactorVerifier> _totp = new();
    private readonly InMemoryRepository<TrustedDevice> _devices = new();
    private readonly InMemoryChallengeStore _store = new();

    public ChallengeHandlerTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
        _ = _accounts.Setup(a => a.CheckPasswordAsync(_userId, "right", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = _factors.Setup(f => f.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(() => Profile());
        _ = _factors.Setup(f => f.FindByEmailAsync("a@x.test", It.IsAny<CancellationToken>())).ReturnsAsync(() => Profile());
        _totp.SetupGet(v => v.Method).Returns(FactorMethods.Totp);
        _ = _totp.Setup(v => v.VerifyAsync(_userId, "123456", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _client.SetupGet(c => c.UserAgent).Returns("agent");
        _client.SetupGet(c => c.IpAddress).Returns("203.0.113.1");
    }

    [Fact]
    public async Task Login_OpensAChallengeForAnAccountWithASecondFactor()
    {
        var result = await Login().Handle(new BeginLoginChallengeCommand(" a@x.test ", "right", UseCookies: true, TrustedDeviceToken: null), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(64, result.ChallengeToken.Length);
        Assert.Equal(["totp"], result.Methods);
        Assert.Equal("cookie", result.TokenMode);
        Assert.Equal(300, result.ExpiresIn);
        var stored = _store.Saved[OpaqueToken.Hash(result.ChallengeToken)];
        Assert.Equal(_userId, stored.UserId);
        Assert.True(stored.UseCookies);
        _tenantProvider.Verify(t => t.SetTenant(_tenantId), Times.Once);
    }

    [Fact]
    public async Task Login_UsesBearerModeByDefault()
    {
        var result = await Login().Handle(new BeginLoginChallengeCommand("a@x.test", "right", UseCookies: false, TrustedDeviceToken: null), CancellationToken.None);

        Assert.Equal("bearer", result!.TokenMode);
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("wrong")]
    [InlineData("inactive")]
    [InlineData("unverified")]
    [InlineData("locked")]
    [InlineData("nofactor")]
    public async Task Login_LeavesTheRegularSignInToIdentity(string scenario)
    {
        var password = "right";
        var email = "a@x.test";
        switch (scenario)
        {
            case "unknown":
                email = "nobody@x.test";
                _ = _factors.Setup(f => f.FindByEmailAsync(email, It.IsAny<CancellationToken>())).ReturnsAsync((FactorProfile?)null);
                break;
            case "wrong":
                password = "nope";
                break;
            case "inactive":
                _ = _factors.Setup(f => f.FindByEmailAsync(email, It.IsAny<CancellationToken>())).ReturnsAsync(() => Profile() with { IsActive = false });
                break;
            case "unverified":
                _ = _factors.Setup(f => f.FindByEmailAsync(email, It.IsAny<CancellationToken>())).ReturnsAsync(() => Profile() with { EmailConfirmed = false });
                break;
            case "locked":
                _ = _factors.Setup(f => f.FindByEmailAsync(email, It.IsAny<CancellationToken>())).ReturnsAsync(() => Profile() with { IsLockedOut = true });
                break;
            default:
                _ = _factors.Setup(f => f.FindByEmailAsync(email, It.IsAny<CancellationToken>())).ReturnsAsync(() => Profile() with { TotpEnabled = false });
                break;
        }

        var result = await Login().Handle(new BeginLoginChallengeCommand(email, password, UseCookies: false, TrustedDeviceToken: null), CancellationToken.None);

        Assert.Null(result);
        Assert.Empty(_store.Saved);
    }

    [Fact]
    public async Task Login_SkipsTheChallengeForAValidTrustedDevice()
    {
        var token = OpaqueToken.Generate();
        var device = new TrustedDevice(_userId, OpaqueToken.Hash(token), Now.AddDays(5));
        _devices.Items.Add(device);

        var result = await Login().Handle(new BeginLoginChallengeCommand("a@x.test", "right", UseCookies: false, TrustedDeviceToken: token), CancellationToken.None);

        Assert.Null(result);
        Assert.Equal(Now, device.LastUsedAt);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Login_IgnoresAnExpiredOrUnknownTrustedDevice(bool known)
    {
        var token = OpaqueToken.Generate();
        if (known)
        {
            _devices.Items.Add(new TrustedDevice(_userId, OpaqueToken.Hash(token), Now.AddDays(-1)));
        }

        var result = await Login().Handle(new BeginLoginChallengeCommand("a@x.test", "right", UseCookies: false, TrustedDeviceToken: token), CancellationToken.None);

        Assert.NotNull(result);
    }

    [Fact]
    public async Task Login_FiltersTheMethodsByThePolicy()
    {
        _ = _factors.Setup(f => f.FindByEmailAsync("a@x.test", It.IsAny<CancellationToken>())).ReturnsAsync(() => Profile() with { EmailFactorEnabled = true });
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { AllowedMfaMethods = ["email"] });

        var allowed = await Login().Handle(new BeginLoginChallengeCommand("a@x.test", "right", UseCookies: false, TrustedDeviceToken: null), CancellationToken.None);
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { AllowedMfaMethods = ["sms"] });
        var none = await Login().Handle(new BeginLoginChallengeCommand("a@x.test", "right", UseCookies: false, TrustedDeviceToken: null), CancellationToken.None);

        Assert.Equal(["email"], allowed!.Methods);
        Assert.Null(none);
    }

    [Fact]
    public void LoginValidator_RequiresCredentials()
    {
        var validator = new BeginLoginChallengeCommandValidator();

        var empty = validator.Validate(new BeginLoginChallengeCommand(string.Empty, string.Empty, UseCookies: false, TrustedDeviceToken: new string('x', 65)));
        var valid = validator.Validate(new BeginLoginChallengeCommand("a@x.test", "right", UseCookies: false, TrustedDeviceToken: null));

        Assert.Equal(["email", "password", "trusted_device_token"], empty.Errors.Select(e => e.PropertyName));
        Assert.True(valid.IsValid);
    }

    [Fact]
    public async Task Verify_SignsTheUserInRemembersTheDeviceAndAudits()
    {
        var token = SaveChallenge();

        var outcome = await Verify().Handle(Answer(token, code: "123456", deviceName: "Laptop"), CancellationToken.None);

        Assert.Equal(_userId, outcome.UserId);
        Assert.NotNull(outcome.TrustedDeviceToken);
        Assert.Single(_devices.Added);
        Assert.Equal("Laptop", _devices.Added[0].Label);
        Assert.Equal(OpaqueToken.Hash(outcome.TrustedDeviceToken), _devices.Added[0].TokenHash);
        Assert.Empty(_store.Saved);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.TwoFactorChallengePassed && r.MfaMethod == "totp" && r.TenantId == _tenantId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Verify_DoesNotRememberTheDeviceUnlessAsked()
    {
        var token = SaveChallenge();

        var outcome = await Verify().Handle(Answer(token, code: "123456"), CancellationToken.None);

        Assert.Null(outcome.TrustedDeviceToken);
        Assert.Empty(_devices.Added);
    }

    [Fact]
    public async Task Verify_AcceptsARecoveryCodeEvenWhenTheMethodIsNotListed()
    {
        var token = SaveChallenge();
        var recovery = new Mock<IFactorVerifier>();
        recovery.SetupGet(v => v.Method).Returns(FactorMethods.Recovery);
        _ = recovery.Setup(v => v.VerifyAsync(_userId, "rec-1", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var outcome = await Verify(recovery.Object).Handle(Answer(token, recoveryCode: "rec-1"), CancellationToken.None);

        Assert.Equal(_userId, outcome.UserId);
    }

    [Fact]
    public async Task Verify_RejectsAnUnknownOrExpiredChallenge()
    {
        var unknown = await Assert.ThrowsAsync<RequestValidationException>(() => Verify().Handle(Answer(OpaqueToken.Generate(), code: "123456"), CancellationToken.None));
        var token = SaveChallenge(expiresAt: Now.AddSeconds(-1));
        var expired = await Assert.ThrowsAsync<RequestValidationException>(() => Verify().Handle(Answer(token, code: "123456"), CancellationToken.None));

        Assert.Contains("challenge_token", unknown.Errors.Keys);
        Assert.Contains("challenge_token", expired.Errors.Keys);
    }

    [Fact]
    public async Task Verify_ForgetsTheChallengeOfAnInactiveAccount()
    {
        var token = SaveChallenge();
        _ = _factors.Setup(f => f.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(() => Profile() with { IsActive = false });

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Verify().Handle(Answer(token, code: "123456"), CancellationToken.None));

        Assert.Contains("challenge_token", error.Errors.Keys);
        Assert.Empty(_store.Saved);
    }

    [Fact]
    public async Task Verify_RequiresAnAnswer()
    {
        var token = SaveChallenge();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Verify().Handle(Answer(token), CancellationToken.None));

        Assert.Contains("code", error.Errors.Keys);
    }

    [Theory]
    [InlineData("email_code", "email_code")]
    [InlineData("sms_code", "sms_code")]
    [InlineData("push", "push.request_id")]
    public async Task Verify_RejectsAMethodTheChallengeDoesNotOffer(string field, string expected)
    {
        var token = SaveChallenge();
        var command = field switch
        {
            "email_code" => Answer(token, emailCode: "111111"),
            "sms_code" => Answer(token, smsCode: "111111"),
            _ => Answer(token, push: Guid.NewGuid().ToString()),
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Verify().Handle(command, CancellationToken.None));

        Assert.Contains(expected, error.Errors.Keys);
    }

    [Fact]
    public async Task Verify_RefusesAMethodTheTenantPolicyDoesNotAllow()
    {
        var token = SaveChallenge();
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { AllowedMfaMethods = ["sms"] });

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Verify().Handle(Answer(token, code: "123456"), CancellationToken.None));

        Assert.Equal(VerifyTwoFactorChallengeCommandHandler.MethodNotAllowedCode, error.Code);
    }

    [Fact]
    public async Task Verify_ReportsAMethodWithoutVerifier()
    {
        var token = SaveChallenge(methods: ["totp", "sms"]);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Verify().Handle(Answer(token, smsCode: "111111"), CancellationToken.None));

        Assert.Contains("sms_code", error.Errors.Keys);
    }

    [Fact]
    public async Task Verify_CountsWrongAnswersAndExhaustsTheChallenge()
    {
        var token = SaveChallenge();
        var handler = Verify();

        for (var i = 1; i < VerifyTwoFactorChallengeCommandHandler.MaxFailedAttempts; i++)
        {
            var wrong = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(Answer(token, code: "000000"), CancellationToken.None));
            Assert.Contains("code", wrong.Errors.Keys);
        }

        var exhausted = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(Answer(token, code: "000000"), CancellationToken.None));
        var gone = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(Answer(token, code: "123456"), CancellationToken.None));

        Assert.Equal(VerifyTwoFactorChallengeCommandHandler.ExhaustedCode, exhausted.Code);
        Assert.Contains("challenge_token", gone.Errors.Keys);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.TwoFactorChallengeFailed && !r.Success), It.IsAny<CancellationToken>()), Times.Exactly(VerifyTwoFactorChallengeCommandHandler.MaxFailedAttempts));
    }

    [Fact]
    public void VerifyValidator_AppliesTheRequestRules()
    {
        var validator = new VerifyTwoFactorChallengeCommandValidator();
        var token = OpaqueToken.Generate();

        var empty = validator.Validate(Answer(string.Empty));
        var tooLong = validator.Validate(new VerifyTwoFactorChallengeCommand(token, new string('1', 17), new string('r', 33), new string('1', 17), new string('1', 17), "not-a-uuid", false, new string('d', 121)));
        var valid = validator.Validate(Answer(token, code: "123456"));
        var push = validator.Validate(Answer(token, push: Guid.NewGuid().ToString()));

        Assert.Contains("challenge_token", empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["code", "recovery_code", "email_code", "sms_code", "push.request_id", "device_name"], tooLong.Errors.Select(e => e.PropertyName));
        Assert.True(valid.IsValid);
        Assert.True(push.IsValid);
    }

    [Fact]
    public async Task SendCode_DeliversThroughTheChallengeChannel()
    {
        var token = SaveChallenge(methods: ["totp", "email"]);
        var codes = new Mock<IOneTimeCodeStore>();
        _ = codes.Setup(c => c.IssueAsync(_userId, "email", FactorCodeDispatcher.CodeLifetime, It.IsAny<CancellationToken>())).ReturnsAsync("424242");
        var mailer = new Mock<IAuthMailer>();

        var sent = await Send(codes.Object, mailer.Object).Handle(new SendChallengeCodeCommand(token, FactorMethods.Email), CancellationToken.None);

        Assert.True(sent);
        mailer.Verify(m => m.SendAsync(It.Is<AuthMail>(x => x.Kind == AuthMailKind.TwoFactorCode && x.Token == "424242" && x.ToEmail == "a@x.test"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SendCode_RefusesAChannelOutsideTheChallengeAndAnInactiveAccount()
    {
        var token = SaveChallenge();

        var channel = await Assert.ThrowsAsync<RequestValidationException>(() => Send(new Mock<IOneTimeCodeStore>().Object, new Mock<IAuthMailer>().Object).Handle(new SendChallengeCodeCommand(token, FactorMethods.Sms), CancellationToken.None));
        var emailToken = SaveChallenge(methods: ["email"]);
        _ = _factors.Setup(f => f.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync((FactorProfile?)null);
        var inactive = await Assert.ThrowsAsync<RequestValidationException>(() => Send(new Mock<IOneTimeCodeStore>().Object, new Mock<IAuthMailer>().Object).Handle(new SendChallengeCodeCommand(emailToken, FactorMethods.Email), CancellationToken.None));

        Assert.Contains("method", channel.Errors.Keys);
        Assert.Contains("challenge_token", inactive.Errors.Keys);
    }

    [Fact]
    public void SendValidator_RequiresATokenAndACodeChannel()
    {
        var validator = new SendChallengeCodeCommandValidator();

        var invalid = validator.Validate(new SendChallengeCodeCommand("short", FactorMethods.Totp));
        var valid = validator.Validate(new SendChallengeCodeCommand(OpaqueToken.Generate(), FactorMethods.Sms));

        Assert.Equal(["challenge_token", "method"], invalid.Errors.Select(e => e.PropertyName));
        Assert.True(valid.IsValid);
    }

    [Fact]
    public void ChallengeAnswer_SelectsTheFirstFilledField()
    {
        Assert.Equal(FactorMethods.Totp, new ChallengeAnswer("1", "2", "3", "4", "5").Method);
        Assert.Equal(FactorMethods.Recovery, new ChallengeAnswer(null, "2", "3", "4", "5").Method);
        Assert.Equal(FactorMethods.Email, new ChallengeAnswer(null, null, "3", "4", "5").Method);
        Assert.Equal(FactorMethods.Sms, new ChallengeAnswer(null, " ", null, "4", "5").Method);
        Assert.Equal(FactorMethods.Push, new ChallengeAnswer(null, null, null, null, "5").Method);
        Assert.Equal("5", new ChallengeAnswer(null, null, null, null, "5").Secret);
        Assert.Null(new ChallengeAnswer(null, null, null, null, null).Method);
        Assert.Equal(string.Empty, new ChallengeAnswer(null, null, null, null, null).Secret);
    }

    private static VerifyTwoFactorChallengeCommand Answer(string token, string? code = null, string? recoveryCode = null, string? emailCode = null, string? smsCode = null, string? push = null, string? deviceName = null) =>
        new(token, code, recoveryCode, emailCode, smsCode, push, deviceName is not null, deviceName);

    private FactorProfile Profile() => new()
    {
        Id = _userId,
        Email = "a@x.test",
        Name = "Alice",
        Locale = "en",
        IsActive = true,
        EmailConfirmed = true,
        TotpEnabled = true,
        PreferredTenantId = _tenantId,
    };

    private string SaveChallenge(IReadOnlyList<string>? methods = null, DateTime? expiresAt = null)
    {
        var token = OpaqueToken.Generate();
        _store.Saved[OpaqueToken.Hash(token)] = new TwoFactorChallenge(_userId, _tenantId, methods ?? ["totp"], UseCookies: false, expiresAt ?? Now.AddMinutes(5));
        return token;
    }

    private BeginLoginChallengeCommandHandler Login() =>
        new(_accounts.Object, _factors.Object, _policies.Object, _store, _devices, _clock.Object, _unitOfWork.Object, _tenantProvider.Object);

    private VerifyTwoFactorChallengeCommandHandler Verify(params IFactorVerifier[] extra) =>
        new(new ChallengeResolver(_store, _clock.Object), _store, [_totp.Object, .. extra], _factors.Object, _policies.Object, _devices, _audit.Object, _client.Object, _clock.Object, _unitOfWork.Object, _tenantProvider.Object);

    private SendChallengeCodeCommandHandler Send(IOneTimeCodeStore codes, IAuthMailer mailer) =>
        new(new ChallengeResolver(_store, _clock.Object), _factors.Object, new FactorCodeDispatcher(codes, mailer, new Mock<ISmsSender>().Object, _clock.Object));
}
