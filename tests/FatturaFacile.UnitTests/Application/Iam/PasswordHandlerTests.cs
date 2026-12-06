// <copyright file="PasswordHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Passwords;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class PasswordHandlerTests
{
    private static readonly DateTime Now = IamFixtures.Now;

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IAccountGateway> _accounts = new();
    private readonly Mock<ITwoFactorGateway> _twoFactor = new();
    private readonly Mock<ISecurityPolicyProvider> _policies = new();
    private readonly Mock<IBreachedPasswordChecker> _breached = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IAuthMailer> _mailer = new();
    private readonly Mock<IClientInfo> _client = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly InMemoryRepository<PasswordResetToken> _tokens = new();

    public PasswordHandlerTests()
    {
        _user.SetupGet(u => u.UserId).Returns(_userId);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _client.SetupGet(c => c.IpAddress).Returns("10.0.0.1");
        _client.SetupGet(c => c.UserAgent).Returns("agent");
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(_userId));
        _ = _accounts.Setup(a => a.CheckPasswordAsync(_userId, It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = _accounts
            .Setup(a => a.SetPasswordAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(PasswordSetResult.Success);
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Change_UpdatesThePasswordAndAudits()
    {
        var result = await Change().Handle(ChangeCommand(), CancellationToken.None);

        Assert.True(result);
        _accounts.Verify(a => a.SetPasswordAsync(_userId, IamFixtures.StrongPassword, false, 0, It.IsAny<CancellationToken>()), Times.Once);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.PasswordChanged), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Change_RequiresAnAuthenticatedKnownAccount()
    {
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync((AccountInfo?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Change().Handle(ChangeCommand(), CancellationToken.None));

        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Change().Handle(ChangeCommand(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Change().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Change_RejectsAWrongCurrentPassword()
    {
        _ = _accounts.Setup(a => a.CheckPasswordAsync(_userId, It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Change().Handle(ChangeCommand(), CancellationToken.None));

        Assert.Contains("current_password", error.Errors.Keys);
    }

    [Fact]
    public async Task Change_ChecksTheSecondFactorWhenEnrolled()
    {
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(_userId, twoFactor: true));
        _ = _twoFactor.Setup(t => t.VerifyAsync(_userId, "111111", null, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var wrong = await Assert.ThrowsAsync<RequestValidationException>(() => Change().Handle(ChangeCommand() with { Code = "000000" }, CancellationToken.None));
        var accepted = await Change().Handle(ChangeCommand() with { Code = "111111" }, CancellationToken.None);

        Assert.Contains("code", wrong.Errors.Keys);
        Assert.True(accepted);
    }

    [Fact]
    public async Task Change_RejectsAPasswordThatBreaksThePolicy()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Change().Handle(ChangeCommand() with { Password = "short" }, CancellationToken.None));

        Assert.Contains("password", error.Errors.Keys);
    }

    [Fact]
    public async Task Change_ReportsTheFirstErrorOfTheIdentityStore()
    {
        _ = _accounts
            .SetupSequence(a => a.SetPasswordAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(PasswordSetResult.Failure(["Store says no."]))
            .ReturnsAsync(PasswordSetResult.Failure([]));

        var first = await Assert.ThrowsAsync<RequestValidationException>(() => Change().Handle(ChangeCommand(), CancellationToken.None));
        var second = await Assert.ThrowsAsync<RequestValidationException>(() => Change().Handle(ChangeCommand(), CancellationToken.None));

        Assert.Equal("Store says no.", first.Errors["password"][0]);
        Assert.Equal("The password is not valid.", second.Errors["password"][0]);
    }

    [Fact]
    public async Task RequestReset_IssuesAHashedTokenAndMailsIt()
    {
        var account = IamFixtures.Account(_userId, tenantId: Guid.NewGuid());
        var previous = new PasswordResetToken(_userId, "old", Now.AddMinutes(5));
        _tokens.Items.Add(previous);
        _ = _accounts.Setup(a => a.FindByEmailAsync("jane@example.test", It.IsAny<CancellationToken>())).ReturnsAsync(account);
        AuthMail? sent = null;
        _ = _mailer.Setup(m => m.SendAsync(It.IsAny<AuthMail>(), It.IsAny<CancellationToken>())).Callback<AuthMail, CancellationToken>((m, _) => sent = m).Returns(Task.CompletedTask);

        var result = await RequestReset().Handle(new RequestPasswordResetCommand(" jane@example.test "), CancellationToken.None);

        Assert.True(result);
        Assert.True(previous.IsUsed());
        var stored = Assert.Single(_tokens.Added);
        Assert.NotNull(sent);
        Assert.Equal(AuthMailKind.PasswordReset, sent.Kind);
        Assert.Equal(OpaqueToken.Hash(sent.Token), stored.TokenHash);
        Assert.NotEqual(sent.Token, stored.TokenHash);
        Assert.Equal(Now.Add(RequestPasswordResetCommandHandler.TokenLifetime), stored.ExpiresAt);
        Assert.Equal("10.0.0.1", stored.CreatedIp);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.PasswordResetRequested && r.TenantId == account.PreferredTenantId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RequestReset_AnswersTrueWithoutLeakingUnknownOrInactiveAccounts()
    {
        _ = _accounts.Setup(a => a.FindByEmailAsync("gone@example.test", It.IsAny<CancellationToken>())).ReturnsAsync((AccountInfo?)null);
        _ = _accounts.Setup(a => a.FindByEmailAsync("off@example.test", It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(active: false));

        var unknown = await RequestReset().Handle(new RequestPasswordResetCommand("gone@example.test"), CancellationToken.None);
        var inactive = await RequestReset().Handle(new RequestPasswordResetCommand("off@example.test"), CancellationToken.None);

        Assert.True(unknown);
        Assert.True(inactive);
        Assert.Empty(_tokens.Added);
        _mailer.Verify(m => m.SendAsync(It.IsAny<AuthMail>(), It.IsAny<CancellationToken>()), Times.Never);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => RequestReset().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Reset_SetsThePasswordAndConsumesTheToken()
    {
        var token = Token("secret", Now.AddMinutes(10));

        var result = await Reset().Handle(new ResetPasswordCommand("secret", IamFixtures.StrongPassword, IamFixtures.StrongPassword), CancellationToken.None);

        Assert.True(result);
        Assert.True(token.IsUsed());
        _accounts.Verify(a => a.SetPasswordAsync(_userId, IamFixtures.StrongPassword, true, 0, It.IsAny<CancellationToken>()), Times.Once);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.PasswordReset), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Reset_RejectsUnknownUsedExpiredTokensAndInactiveAccounts()
    {
        var used = Token("used", Now.AddMinutes(10));
        used.MarkUsed(Now);
        _ = Token("expired", Now.AddMinutes(-1));
        var orphan = Token("orphan", Now.AddMinutes(10));
        _ = _accounts.Setup(a => a.FindByIdAsync(orphan.UserId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(orphan.UserId, active: false));

        var unknown = await Assert.ThrowsAsync<BadRequestException>(() => Reset().Handle(Reset("nope"), CancellationToken.None));
        var consumed = await Assert.ThrowsAsync<BadRequestException>(() => Reset().Handle(Reset("used"), CancellationToken.None));
        var expired = await Assert.ThrowsAsync<GoneException>(() => Reset().Handle(Reset("expired"), CancellationToken.None));
        var inactive = await Assert.ThrowsAsync<BadRequestException>(() => Reset().Handle(Reset("orphan"), CancellationToken.None));

        Assert.Equal(PasswordResetTokenGuard.InvalidCode, unknown.Code);
        Assert.Equal(PasswordResetTokenGuard.InvalidCode, consumed.Code);
        Assert.Equal(PasswordResetTokenGuard.ExpiredCode, expired.Code);
        Assert.Equal(PasswordResetTokenGuard.InvalidCode, inactive.Code);
    }

    [Fact]
    public async Task Reset_RejectsAWeakPasswordAndStoreFailures()
    {
        var token = Token("secret", Now.AddMinutes(10));

        var weak = await Assert.ThrowsAsync<RequestValidationException>(() => Reset().Handle(Reset("secret", "weak"), CancellationToken.None));
        _ = _accounts
            .SetupSequence(a => a.SetPasswordAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(PasswordSetResult.Failure(["Nope."]))
            .ReturnsAsync(PasswordSetResult.Failure([]));
        var first = await Assert.ThrowsAsync<RequestValidationException>(() => Reset().Handle(Reset("secret"), CancellationToken.None));
        var second = await Assert.ThrowsAsync<RequestValidationException>(() => Reset().Handle(Reset("secret"), CancellationToken.None));

        Assert.Contains("password", weak.Errors.Keys);
        Assert.Equal("Nope.", first.Errors["password"][0]);
        Assert.Equal("The password is not valid.", second.Errors["password"][0]);
        Assert.False(token.IsUsed());
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Reset().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ValidateToken_AcceptsUsableTokensOnly()
    {
        _ = Token("fresh", Now.AddMinutes(10));
        var handler = new ValidateResetTokenQueryHandler(Guard());

        var ok = await handler.Handle(new ValidateResetTokenQuery("fresh"), CancellationToken.None);

        Assert.True(ok);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new ValidateResetTokenQuery("nope"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Guard().RequireUsableAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Acceptance_RejectsReusedAndBreachedPasswords()
    {
        var account = IamFixtures.Account(_userId);
        var guard = Acceptance();
        var checkBreached = SecurityPolicyValues.Default with { PasswordCheckBreached = true };
        _ = _accounts.Setup(a => a.WasUsedBeforeAsync(_userId, "Used-Passw0rd!!", It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = _breached.Setup(b => b.IsBreachedAsync("Breached-Passw0rd!", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var reused = await Assert.ThrowsAsync<RequestValidationException>(() => guard.EnsureAcceptableAsync(account, "Used-Passw0rd!!", SecurityPolicyValues.Default, CancellationToken.None));
        var leaked = await Assert.ThrowsAsync<RequestValidationException>(() => guard.EnsureAcceptableAsync(account, "Breached-Passw0rd!", checkBreached, CancellationToken.None));
        await guard.EnsureAcceptableAsync(account, "Breached-Passw0rd!", SecurityPolicyValues.Default, CancellationToken.None);
        await guard.EnsureAcceptableAsync(account, IamFixtures.StrongPassword, checkBreached, CancellationToken.None);

        Assert.Contains("reused", reused.Errors["password"][0], StringComparison.Ordinal);
        Assert.Contains("breach", leaked.Errors["password"][0], StringComparison.Ordinal);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => guard.PolicyOfAsync(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => guard.EnsureAcceptableAsync(null!, "x", SecurityPolicyValues.Default, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => guard.EnsureAcceptableAsync(account, null!, SecurityPolicyValues.Default, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => guard.EnsureAcceptableAsync(account, "x", null!, CancellationToken.None));
    }

    [Fact]
    public async Task Check_EvaluatesAgainstTheTenantPolicy()
    {
        var handler = new CheckPasswordPolicyQueryHandler(_policies.Object);

        var weak = await handler.Handle(new CheckPasswordPolicyQuery("abc", Guid.NewGuid(), null), CancellationToken.None);
        var strong = await handler.Handle(new CheckPasswordPolicyQuery(IamFixtures.StrongPassword, null, "jane@example.test"), CancellationToken.None);

        Assert.False(weak.Valid);
        Assert.True(strong.Valid);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task GetPolicy_ResolvesTheTenantFromTheContextOrTheAccount()
    {
        var tenant = Guid.NewGuid();
        var preferred = Guid.NewGuid();
        var handler = new GetPasswordPolicyQueryHandler(_policies.Object, _tenantProvider.Object, _user.Object, _accounts.Object);
        _tenantProvider.SetupGet(p => p.TenantId).Returns(tenant);

        var fromContext = await handler.Handle(new GetPasswordPolicyQuery(), CancellationToken.None);
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(_userId, tenantId: preferred));
        var fromAccount = await handler.Handle(new GetPasswordPolicyQuery(), CancellationToken.None);
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        var anonymous = await handler.Handle(new GetPasswordPolicyQuery(), CancellationToken.None);

        Assert.Equal(SecurityPolicyValues.Default.PasswordMinLength, fromContext.MinLength);
        Assert.Equal(SecurityPolicyValues.Default.PasswordMinLength, fromAccount.MinLength);
        Assert.Equal(SecurityPolicyValues.Default.PasswordMinLength, anonymous.MinLength);
        _policies.Verify(p => p.ForTenantAsync(tenant, It.IsAny<CancellationToken>()), Times.Once);
        _policies.Verify(p => p.ForTenantAsync(preferred, It.IsAny<CancellationToken>()), Times.Once);
        _policies.Verify(p => p.ForTenantAsync(null, It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task GetRules_ReturnsThePolicyOfTheRequestedTenant()
    {
        var tenant = Guid.NewGuid();
        var handler = new GetPasswordRulesQueryHandler(_policies.Object);

        var rules = await handler.Handle(new GetPasswordRulesQuery(tenant), CancellationToken.None);

        Assert.Equal(SecurityPolicyValues.Default.PasswordMinLength, rules.MinLength);
        _policies.Verify(p => p.ForTenantAsync(tenant, It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Validators_EnforceTheRequestShape()
    {
        var change = new ChangePasswordCommandValidator();
        var request = new RequestPasswordResetCommandValidator();
        var reset = new ResetPasswordCommandValidator();
        var validate = new ValidateResetTokenQueryValidator();
        var check = new CheckPasswordPolicyQueryValidator();

        Assert.True(change.Validate(ChangeCommand()).IsValid);
        Assert.Contains("current_password", change.Validate(new ChangePasswordCommand(null, "x", "x", null, null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("password", change.Validate(ChangeCommand() with { PasswordConfirmation = "other" }).Errors.Select(e => e.PropertyName));
        Assert.Contains("password", change.Validate(ChangeCommand() with { CurrentPassword = IamFixtures.StrongPassword }).Errors.Select(e => e.PropertyName));
        Assert.Contains("code", change.Validate(ChangeCommand() with { Code = new string('1', 17) }).Errors.Select(e => e.PropertyName));
        Assert.Contains("recovery_code", change.Validate(ChangeCommand() with { RecoveryCode = new string('1', 33) }).Errors.Select(e => e.PropertyName));

        Assert.True(request.Validate(new RequestPasswordResetCommand("a@b.test")).IsValid);
        Assert.False(request.Validate(new RequestPasswordResetCommand("nope")).IsValid);
        Assert.False(request.Validate(new RequestPasswordResetCommand(string.Empty)).IsValid);

        Assert.True(reset.Validate(Reset("tok")).IsValid);
        Assert.False(reset.Validate(new ResetPasswordCommand(null, "p", "p")).IsValid);
        Assert.False(reset.Validate(new ResetPasswordCommand("t", "p", "q")).IsValid);

        Assert.True(validate.Validate(new ValidateResetTokenQuery("t")).IsValid);
        Assert.False(validate.Validate(new ValidateResetTokenQuery(null)).IsValid);

        Assert.True(check.Validate(new CheckPasswordPolicyQuery("p", null, null)).IsValid);
        Assert.True(check.Validate(new CheckPasswordPolicyQuery("p", null, "a@b.test")).IsValid);
        Assert.False(check.Validate(new CheckPasswordPolicyQuery("p", null, "nope")).IsValid);
        Assert.False(check.Validate(new CheckPasswordPolicyQuery(new string('x', 257), null, null)).IsValid);
    }

    private static ChangePasswordCommand ChangeCommand() =>
        new("Current-Passw0rd!", IamFixtures.StrongPassword, IamFixtures.StrongPassword, null, null);

    private static ResetPasswordCommand Reset(string token, string password = IamFixtures.StrongPassword) => new(token, password, password);

    private PasswordResetToken Token(string value, DateTime expiresAt)
    {
        var token = new PasswordResetToken(_userId, OpaqueToken.Hash(value), expiresAt);
        _tokens.Items.Add(token);
        return token;
    }

    private PasswordResetTokenGuard Guard() => new(_tokens, _clock.Object);

    private PasswordAcceptanceGuard Acceptance() => new(_policies.Object, _accounts.Object, _breached.Object);

    private ChangePasswordCommandHandler Change() =>
        new(_user.Object, _accounts.Object, _twoFactor.Object, Acceptance(), _audit.Object, _unitOfWork.Object);

    private RequestPasswordResetCommandHandler RequestReset() =>
        new(_accounts.Object, _tokens, _mailer.Object, _audit.Object, _client.Object, _clock.Object, _unitOfWork.Object);

    private ResetPasswordCommandHandler Reset() =>
        new(Guard(), Acceptance(), _accounts.Object, _audit.Object, _unitOfWork.Object);
}
