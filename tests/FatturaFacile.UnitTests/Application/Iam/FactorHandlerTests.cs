// <copyright file="FactorHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class FactorHandlerTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IAccountGateway> _accounts = new();
    private readonly Mock<IFactorAccountGateway> _factors = new();
    private readonly Mock<IOneTimeCodeStore> _codes = new();
    private readonly Mock<IAuthMailer> _mailer = new();
    private readonly Mock<ISmsSender> _sms = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<ISecurityPolicyProvider> _policies = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private FactorProfile _profile;

    public FactorHandlerTests()
    {
        _profile = Profile();
        _user.SetupGet(u => u.UserId).Returns(_userId);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _ = _factors.Setup(f => f.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(() => _profile);
        _ = _accounts.Setup(a => a.CheckPasswordAsync(_userId, "pw", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = _codes.Setup(c => c.IssueAsync(_userId, It.IsAny<string>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>())).ReturnsAsync("424242");
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
    }

    [Fact]
    public async Task Enable_SendsAnEmailCode()
    {
        var dto = await Begin().Handle(new BeginFactorEnrolmentCommand(FactorMethods.Email, "pw", Phone: null), CancellationToken.None);

        Assert.True(dto.Pending);
        Assert.False(dto.Enabled);
        Assert.Equal("a***@x.test", dto.Destination);
        _mailer.Verify(m => m.SendAsync(It.Is<AuthMail>(x => x.Kind == AuthMailKind.TwoFactorCode && x.Token == "424242"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Enable_StoresThePhoneAndSendsAnSmsCode()
    {
        var dto = await Begin().Handle(new BeginFactorEnrolmentCommand(FactorMethods.Sms, "pw", " +41791234567 "), CancellationToken.None);

        Assert.Equal("+41*******67", dto.Destination);
        _factors.Verify(f => f.StartSmsEnrolmentAsync(_userId, "+41791234567", It.IsAny<CancellationToken>()), Times.Once);
        _sms.Verify(s => s.SendAsync("+41791234567", It.Is<string>(m => m.Contains("424242", StringComparison.Ordinal)), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Enable_RefusesAWrongPasswordAndAnEnabledFactor()
    {
        var wrong = await Assert.ThrowsAsync<RequestValidationException>(() => Begin().Handle(new BeginFactorEnrolmentCommand(FactorMethods.Email, "bad", Phone: null), CancellationToken.None));
        _profile = Profile() with { EmailFactorEnabled = true };
        var enabled = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Begin().Handle(new BeginFactorEnrolmentCommand(FactorMethods.Email, "pw", Phone: null), CancellationToken.None));

        Assert.Contains("current_password", wrong.Errors.Keys);
        Assert.Equal(BeginFactorEnrolmentCommandHandler.AlreadyEnabledCode, enabled.Code);
    }

    [Fact]
    public async Task Enable_RequiresAnAuthenticatedKnownAccount()
    {
        _ = _factors.Setup(f => f.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync((FactorProfile?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Begin().Handle(new BeginFactorEnrolmentCommand(FactorMethods.Email, "pw", Phone: null), CancellationToken.None));
    }

    [Fact]
    public void EnableValidator_ChecksMethodPasswordAndPhone()
    {
        var validator = new BeginFactorEnrolmentCommandValidator();

        var invalid = validator.Validate(new BeginFactorEnrolmentCommand("totp", string.Empty, Phone: null));
        var badPhone = validator.Validate(new BeginFactorEnrolmentCommand(FactorMethods.Sms, "pw", "0791234567"));
        var longPhone = validator.Validate(new BeginFactorEnrolmentCommand(FactorMethods.Sms, "pw", "+4179123456789012"));
        var missingPhone = validator.Validate(new BeginFactorEnrolmentCommand(FactorMethods.Sms, "pw", Phone: null));
        var letters = validator.Validate(new BeginFactorEnrolmentCommand(FactorMethods.Sms, "pw", "+41abc123456"));
        var valid = validator.Validate(new BeginFactorEnrolmentCommand(FactorMethods.Sms, "pw", "+41791234567"));
        var email = validator.Validate(new BeginFactorEnrolmentCommand(FactorMethods.Email, "pw", Phone: null));

        Assert.Equal(["method", "current_password"], invalid.Errors.Select(e => e.PropertyName));
        Assert.False(badPhone.IsValid);
        Assert.False(longPhone.IsValid);
        Assert.False(missingPhone.IsValid);
        Assert.False(letters.IsValid);
        Assert.True(valid.IsValid);
        Assert.True(email.IsValid);
    }

    [Fact]
    public async Task Send_DeliversACodeToAnEnabledOrPendingFactor()
    {
        _profile = Profile() with { SmsPhone = "+41791234567" };
        var sms = await Send().Handle(new SendFactorCodeCommand(FactorMethods.Sms), CancellationToken.None);
        var email = await Send().Handle(new SendFactorCodeCommand(FactorMethods.Email), CancellationToken.None);

        Assert.True(sms.Pending);
        Assert.Equal("+41*******67", sms.Destination);
        Assert.Equal("a***@x.test", email.Destination);
        _sms.Verify(s => s.SendAsync("+41791234567", It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Send_RefusesSmsWithoutAPhoneAndAnAnonymousCaller()
    {
        var notConfigured = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Send().Handle(new SendFactorCodeCommand(FactorMethods.Sms), CancellationToken.None));
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);

        Assert.Equal(SendFactorCodeCommandHandler.NotConfiguredCode, notConfigured.Code);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Send().Handle(new SendFactorCodeCommand(FactorMethods.Email), CancellationToken.None));
    }

    [Fact]
    public void SendAndConfirmValidators_CheckTheMethodAndTheCode()
    {
        var send = new SendFactorCodeCommandValidator();
        var confirm = new ConfirmFactorEnrolmentCommandValidator();

        Assert.False(send.Validate(new SendFactorCodeCommand("totp")).IsValid);
        Assert.True(send.Validate(new SendFactorCodeCommand("sms")).IsValid);
        Assert.Equal(["method", "code"], confirm.Validate(new ConfirmFactorEnrolmentCommand("push", string.Empty)).Errors.Select(e => e.PropertyName));
        Assert.False(confirm.Validate(new ConfirmFactorEnrolmentCommand("email", new string('1', 17))).IsValid);
        Assert.True(confirm.Validate(new ConfirmFactorEnrolmentCommand("email", "123456")).IsValid);
    }

    [Fact]
    public async Task Confirm_EnablesTheFactorWithTheRightCodeAndAudits()
    {
        _ = _codes.Setup(c => c.ConsumeAsync(_userId, "email", "424242", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var dto = await Confirm().Handle(new ConfirmFactorEnrolmentCommand(FactorMethods.Email, "424242"), CancellationToken.None);

        Assert.True(dto.Enabled);
        _factors.Verify(f => f.ConfirmAsync(_userId, "email", It.IsAny<CancellationToken>()), Times.Once);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.TwoFactorMethodEnabled && r.MfaMethod == "email"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Confirm_RejectsWrongCodesEnabledFactorsAndMissingPhones()
    {
        var wrong = await Assert.ThrowsAsync<RequestValidationException>(() => Confirm().Handle(new ConfirmFactorEnrolmentCommand(FactorMethods.Email, "000000"), CancellationToken.None));
        var noPhone = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Confirm().Handle(new ConfirmFactorEnrolmentCommand(FactorMethods.Sms, "424242"), CancellationToken.None));
        _profile = Profile() with { EmailFactorEnabled = true };
        var enabled = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Confirm().Handle(new ConfirmFactorEnrolmentCommand(FactorMethods.Email, "424242"), CancellationToken.None));
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);

        Assert.Contains("code", wrong.Errors.Keys);
        Assert.Equal(SendFactorCodeCommandHandler.NotConfiguredCode, noPhone.Code);
        Assert.Equal(BeginFactorEnrolmentCommandHandler.AlreadyEnabledCode, enabled.Code);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Confirm().Handle(new ConfirmFactorEnrolmentCommand(FactorMethods.Email, "424242"), CancellationToken.None));
    }

    [Fact]
    public async Task Remove_DisablesTheFactorWhenAnotherFactorProvesPossession()
    {
        _profile = Profile() with { EmailFactorEnabled = true };
        var totp = new Mock<IFactorVerifier>();
        totp.SetupGet(v => v.Method).Returns(FactorMethods.Totp);
        _ = totp.Setup(v => v.VerifyAsync(_userId, "123456", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var dto = await Remove(totp.Object).Handle(new RemoveFactorCommand(FactorMethods.Email, "123456", null, null, null), CancellationToken.None);

        Assert.False(dto.Enabled);
        _factors.Verify(f => f.RemoveAsync(_userId, "email", It.IsAny<CancellationToken>()), Times.Once);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.TwoFactorMethodDisabled), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Remove_RefusesAnInvalidAnswerAnUnknownFactorAndAMandatoryLastFactor()
    {
        _profile = Profile() with { EmailFactorEnabled = true };
        var totp = new Mock<IFactorVerifier>();
        totp.SetupGet(v => v.Method).Returns(FactorMethods.Totp);
        var invalid = await Assert.ThrowsAsync<RequestValidationException>(() => Remove(totp.Object).Handle(new RemoveFactorCommand(FactorMethods.Email, "000000", null, null, null), CancellationToken.None));
        var unanswered = await Assert.ThrowsAsync<RequestValidationException>(() => Remove(totp.Object).Handle(new RemoveFactorCommand(FactorMethods.Email, null, null, null, null), CancellationToken.None));
        var notEnabled = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Remove(totp.Object).Handle(new RemoveFactorCommand(FactorMethods.Sms, "123456", null, null, null), CancellationToken.None));
        _profile = Profile() with { TotpEnabled = false, EmailFactorEnabled = true };
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { TwoFactorRoles = ["*"] });
        _tenantProvider.SetupGet(t => t.TenantId).Returns(Guid.NewGuid());
        var mandatory = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Remove(totp.Object).Handle(new RemoveFactorCommand(FactorMethods.Email, "123456", null, null, null), CancellationToken.None));
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);

        Assert.Contains("code", invalid.Errors.Keys);
        Assert.Contains("code", unanswered.Errors.Keys);
        Assert.Equal(RemoveFactorCommandHandler.NotEnabledCode, notEnabled.Code);
        Assert.Equal(DisableTwoFactorCommandHandler.RequiredCode, mandatory.Code);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Remove(totp.Object).Handle(new RemoveFactorCommand(FactorMethods.Email, "123456", null, null, null), CancellationToken.None));
    }

    [Fact]
    public void RemoveValidator_RequiresAnAnswer()
    {
        var validator = new RemoveFactorCommandValidator();

        var invalid = validator.Validate(new RemoveFactorCommand("push", null, null, null, null));
        var tooLong = validator.Validate(new RemoveFactorCommand("sms", new string('1', 17), new string('r', 33), new string('1', 17), new string('1', 17)));

        Assert.Equal(["method", "code"], invalid.Errors.Select(e => e.PropertyName));
        Assert.Equal(["code", "recovery_code", "email_code", "sms_code"], tooLong.Errors.Select(e => e.PropertyName));
        Assert.True(validator.Validate(new RemoveFactorCommand("sms", null, "rec", null, null)).IsValid);
    }

    [Fact]
    public async Task Verifiers_DelegateToTheirBackend()
    {
        var twoFactor = new Mock<ITwoFactorGateway>();
        _ = twoFactor.Setup(t => t.VerifyAsync(_userId, "123456", null, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = twoFactor.Setup(t => t.VerifyAsync(_userId, null, "rec-1", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = _codes.Setup(c => c.ConsumeAsync(_userId, "email", "111111", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = _codes.Setup(c => c.ConsumeAsync(_userId, "sms", "222222", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var push = new Mock<IPushChallengeGateway>();
        var approved = Guid.NewGuid();
        _ = push.Setup(p => p.IsApprovedAsync(_userId, approved, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        Assert.True(await new TotpFactorVerifier(twoFactor.Object).VerifyAsync(_userId, "123456", CancellationToken.None));
        Assert.True(await new RecoveryCodeFactorVerifier(twoFactor.Object).VerifyAsync(_userId, "rec-1", CancellationToken.None));
        Assert.True(await new EmailFactorVerifier(_codes.Object).VerifyAsync(_userId, "111111", CancellationToken.None));
        Assert.False(await new EmailFactorVerifier(_codes.Object).VerifyAsync(_userId, "999999", CancellationToken.None));
        Assert.True(await new SmsFactorVerifier(_codes.Object).VerifyAsync(_userId, "222222", CancellationToken.None));
        Assert.True(await new PushFactorVerifier(push.Object).VerifyAsync(_userId, approved.ToString(), CancellationToken.None));
        Assert.False(await new PushFactorVerifier(push.Object).VerifyAsync(_userId, "not-a-guid", CancellationToken.None));
        Assert.Equal(["totp", "recovery_code", "email", "sms", "push"], new IFactorVerifier[] { new TotpFactorVerifier(twoFactor.Object), new RecoveryCodeFactorVerifier(twoFactor.Object), new EmailFactorVerifier(_codes.Object), new SmsFactorVerifier(_codes.Object), new PushFactorVerifier(push.Object) }.Select(v => v.Method));
    }

    [Fact]
    public async Task Dispatcher_RejectsOtherChannels()
    {
        var dispatcher = new FactorCodeDispatcher(_codes.Object, _mailer.Object, _sms.Object, _clock.Object);

        _ = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => dispatcher.SendAsync(_profile, FactorMethods.Totp, phoneOverride: null, CancellationToken.None));
    }

    [Fact]
    public void Profile_ListsTheEnrolledMethodsAndMasksTheDestinations()
    {
        var all = Profile() with { EmailFactorEnabled = true, SmsFactorEnabled = true, SmsPhone = "+41791234567" };

        Assert.Equal(["totp", "email", "sms"], all.EnrolledMethods());
        Assert.True(all.Has("sms"));
        Assert.False(Profile().Has("sms"));
        Assert.Equal("***", FactorDestination.MaskEmail("@x.test"));
        Assert.Equal("***", FactorDestination.MaskPhone("+4179"));
        Assert.Null(FactorDestination.Of(Profile(), FactorMethods.Sms));
        Assert.Null(FactorDestination.Of(Profile(), FactorMethods.Totp));
        Assert.Equal("+41*******67", FactorDestination.Of(all, FactorMethods.Sms));
        Assert.True(FactorMethods.IsCodeChannel("email"));
        Assert.False(FactorMethods.IsCodeChannel(null));
    }

    private FactorProfile Profile() => new()
    {
        Id = _userId,
        Email = "a@x.test",
        Name = "Alice",
        Locale = "en",
        IsActive = true,
        EmailConfirmed = true,
        TotpEnabled = true,
    };

    private FactorCodeDispatcher Dispatcher() => new(_codes.Object, _mailer.Object, _sms.Object, _clock.Object);

    private BeginFactorEnrolmentCommandHandler Begin() =>
        new(new PasswordConfirmationGuard(_user.Object, _accounts.Object), _factors.Object, Dispatcher());

    private SendFactorCodeCommandHandler Send() => new(_user.Object, _factors.Object, Dispatcher());

    private ConfirmFactorEnrolmentCommandHandler Confirm() => new(_user.Object, _factors.Object, _codes.Object, _audit.Object, _unitOfWork.Object);

    private RemoveFactorCommandHandler Remove(IFactorVerifier verifier) =>
        new(_user.Object, _factors.Object, [verifier], new TwoFactorRequirement(_policies.Object, new InMemoryRepository<TenantMembership>(), _tenantProvider.Object), _audit.Object, _unitOfWork.Object);
}
