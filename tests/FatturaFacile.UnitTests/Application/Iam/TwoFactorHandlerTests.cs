// <copyright file="TwoFactorHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class TwoFactorHandlerTests
{
    private static readonly DateTime Now = IamFixtures.Now;

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IAccountGateway> _accounts = new();
    private readonly Mock<ITwoFactorGateway> _twoFactor = new();
    private readonly Mock<ISecurityPolicyProvider> _policies = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly InMemoryRepository<TrustedDevice> _devices = new();
    private readonly InMemoryRepository<TenantMembership> _memberships = new();

    public TwoFactorHandlerTests()
    {
        _user.SetupGet(u => u.UserId).Returns(_userId);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _ = _accounts.Setup(a => a.CheckPasswordAsync(_userId, "pw", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        SetState(new TwoFactorState(Enabled: false, SetupPending: false, null, 0));
    }

    [Fact]
    public async Task Begin_ReturnsTheSecretAndTheUri()
    {
        _ = _twoFactor.Setup(t => t.BeginTotpSetupAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(new TotpSetup("SECRET", "otpauth://totp/x"));

        var dto = await Begin().Handle(new BeginTwoFactorSetupCommand("pw"), CancellationToken.None);

        Assert.Equal("SECRET", dto.Secret);
        Assert.Equal("otpauth://totp/x", dto.OtpauthUrl);
    }

    [Fact]
    public async Task Begin_RefusesAnEnrolledAccountAndAWrongPassword()
    {
        SetState(new TwoFactorState(Enabled: true, SetupPending: false, Now, 10));

        var enabled = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Begin().Handle(new BeginTwoFactorSetupCommand("pw"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Begin().Handle(new BeginTwoFactorSetupCommand("bad"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Begin().Handle(null!, CancellationToken.None));

        Assert.Equal(BeginTwoFactorSetupCommandHandler.AlreadyEnabledCode, enabled.Code);
    }

    [Fact]
    public async Task Confirm_ReturnsTheRecoveryCodesAndAudits()
    {
        SetState(new TwoFactorState(Enabled: false, SetupPending: true, null, 0));
        _ = _twoFactor.Setup(t => t.ConfirmTotpAsync(_userId, "123456", It.IsAny<CancellationToken>())).ReturnsAsync(["r1", "r2"]);

        var dto = await Confirm().Handle(new ConfirmTwoFactorCommand("123456"), CancellationToken.None);

        Assert.Equal(["r1", "r2"], dto.RecoveryCodes);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.TwoFactorEnabled && r.MfaMethod == "totp"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Confirm_RejectsNothingPendingAlreadyEnabledAndWrongCodes()
    {
        var notPending = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Confirm().Handle(new ConfirmTwoFactorCommand("1"), CancellationToken.None));
        SetState(new TwoFactorState(Enabled: true, SetupPending: true, Now, 3));
        var enabled = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Confirm().Handle(new ConfirmTwoFactorCommand("1"), CancellationToken.None));
        SetState(new TwoFactorState(Enabled: false, SetupPending: true, null, 0));
        _ = _twoFactor.Setup(t => t.ConfirmTotpAsync(_userId, "bad", It.IsAny<CancellationToken>())).ReturnsAsync((IReadOnlyList<string>?)null);
        var wrong = await Assert.ThrowsAsync<RequestValidationException>(() => Confirm().Handle(new ConfirmTwoFactorCommand("bad"), CancellationToken.None));
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);

        Assert.Equal(ConfirmTwoFactorCommandHandler.NotPendingCode, notPending.Code);
        Assert.Equal(ConfirmTwoFactorCommandHandler.NotPendingCode, enabled.Code);
        Assert.Contains("code", wrong.Errors.Keys);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Confirm().Handle(new ConfirmTwoFactorCommand("1"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Confirm().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Disable_TurnsTheFactorOffAfterVerification()
    {
        SetState(new TwoFactorState(Enabled: true, SetupPending: false, Now, 5));
        _ = _twoFactor.Setup(t => t.VerifyAsync(_userId, "123456", null, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var status = await Disable().Handle(new DisableTwoFactorCommand("123456", null), CancellationToken.None);

        Assert.NotNull(status);
        _twoFactor.Verify(t => t.DisableAsync(_userId, It.IsAny<CancellationToken>()), Times.Once);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.TwoFactorDisabled), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Disable_RefusesWhenNotEnabledRequiredOrWrongCode()
    {
        var notEnabled = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Disable().Handle(new DisableTwoFactorCommand("1", null), CancellationToken.None));
        SetState(new TwoFactorState(Enabled: true, SetupPending: false, Now, 5));
        var wrong = await Assert.ThrowsAsync<RequestValidationException>(() => Disable().Handle(new DisableTwoFactorCommand("0", null), CancellationToken.None));
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _ = _policies.Setup(p => p.ForTenantAsync(_tenant, It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { TwoFactorRoles = ["*"] });
        var required = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Disable().Handle(new DisableTwoFactorCommand("1", null), CancellationToken.None));
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);

        Assert.Equal(DisableTwoFactorCommandHandler.NotEnabledCode, notEnabled.Code);
        Assert.Contains("code", wrong.Errors.Keys);
        Assert.Equal(DisableTwoFactorCommandHandler.RequiredCode, required.Code);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Disable().Handle(new DisableTwoFactorCommand("1", null), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Disable().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Status_ReportsEnrolmentDevicesAndPolicy()
    {
        SetState(new TwoFactorState(Enabled: true, SetupPending: false, Now, 7));
        _devices.Items.Add(Device(Now.AddDays(1)));
        _devices.Items.Add(Device(Now.AddDays(-1)));
        _devices.Items.Add(new TrustedDevice(Guid.NewGuid(), "other", Now.AddDays(1)));
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _ = _policies.Setup(p => p.ForTenantAsync(_tenant, It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { TwoFactorRoles = ["admin"] });
        _memberships.Items.Add(new TenantMembership(_tenant, _userId, "admin"));
        var handler = new GetTwoFactorStatusQueryHandler(_user.Object, Reader());

        var status = await handler.Handle(new GetTwoFactorStatusQuery(), CancellationToken.None);

        Assert.True(status.Enabled);
        Assert.Equal(["totp"], status.Methods);
        Assert.Equal(7, status.RecoveryCodesRemaining);
        Assert.Equal(1, status.TrustedDevices);
        Assert.True(status.RequiredByPolicy);
        Assert.Equal(Now, status.ConfirmedAt);
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new GetTwoFactorStatusQuery(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Status_OfAnUnenrolledAccountHasNoMethods()
    {
        var status = await Reader().ReadAsync(_userId, CancellationToken.None);

        Assert.False(status.Enabled);
        Assert.Empty(status.Methods);
        Assert.False(status.RequiredByPolicy);
    }

    [Fact]
    public async Task Requirement_CoversNoTenantNoRolesEveryoneAndRoleMatches()
    {
        var requirement = Requirement();
        _memberships.Items.Add(new TenantMembership(_tenant, _userId, "member"));
        Assert.False(await requirement.IsRequiredAsync(_userId, CancellationToken.None));

        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        Assert.False(await requirement.IsRequiredAsync(_userId, CancellationToken.None));

        _ = _policies.Setup(p => p.ForTenantAsync(_tenant, It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { TwoFactorRoles = ["*"] });
        Assert.True(await requirement.IsRequiredAsync(Guid.NewGuid(), CancellationToken.None));

        _ = _policies.Setup(p => p.ForTenantAsync(_tenant, It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { TwoFactorRoles = ["admin"] });
        Assert.False(await requirement.IsRequiredAsync(_userId, CancellationToken.None));

        _ = _policies.Setup(p => p.ForTenantAsync(_tenant, It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { TwoFactorRoles = ["member"] });
        Assert.True(await requirement.IsRequiredAsync(_userId, CancellationToken.None));
    }

    [Fact]
    public async Task Regenerate_ReturnsFreshCodesOnlyWhenEnrolled()
    {
        var handler = new RegenerateRecoveryCodesCommandHandler(Confirmation(), _twoFactor.Object, _audit.Object, _unitOfWork.Object);
        var notEnabled = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new RegenerateRecoveryCodesCommand("pw"), CancellationToken.None));
        SetState(new TwoFactorState(Enabled: true, SetupPending: false, Now, 1));
        _ = _twoFactor.Setup(t => t.RegenerateRecoveryCodesAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(["n1"]);

        var dto = await handler.Handle(new RegenerateRecoveryCodesCommand("pw"), CancellationToken.None);

        Assert.Equal(DisableTwoFactorCommandHandler.NotEnabledCode, notEnabled.Code);
        Assert.Equal(["n1"], dto.RecoveryCodes);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.RecoveryCodesRegenerated), It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new RegenerateRecoveryCodesCommand("bad"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ListDevices_ReturnsTheLiveOnesOfTheUserNewestFirst()
    {
        var older = Device(Now.AddDays(5));
        older.StampCreated(Now.AddDays(-2), null);
        var newer = Device(Now.AddDays(5));
        newer.StampCreated(Now.AddDays(-1), null);
        _devices.Items.Add(older);
        _devices.Items.Add(newer);
        _devices.Items.Add(Device(Now.AddDays(-1)));
        _devices.Items.Add(new TrustedDevice(Guid.NewGuid(), "other", Now.AddDays(5)));
        var handler = new ListTrustedDevicesQueryHandler(_user.Object, _devices, _clock.Object, TestMapper.Create());

        var rows = await handler.Handle(new ListTrustedDevicesQuery(), CancellationToken.None);

        Assert.Equal([newer.Id, older.Id], rows.Select(r => r.Id));
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new ListTrustedDevicesQuery(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task RevokeAll_RemovesOnlyTheDevicesOfTheUser()
    {
        _devices.Items.Add(Device(Now.AddDays(1)));
        _devices.Items.Add(Device(Now.AddDays(1)));
        _devices.Items.Add(new TrustedDevice(Guid.NewGuid(), "other", Now.AddDays(1)));
        var handler = new RevokeAllTrustedDevicesCommandHandler(_user.Object, _devices, _audit.Object, _unitOfWork.Object);

        var count = await handler.Handle(new RevokeAllTrustedDevicesCommand(), CancellationToken.None);

        Assert.Equal(2, count);
        Assert.Single(_devices.Items);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.TrustedDevicesRevoked), It.IsAny<CancellationToken>()), Times.Once);
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new RevokeAllTrustedDevicesCommand(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task RevokeOne_RemovesTheDeviceOfTheUserAndHidesForeignOnes()
    {
        var mine = Device(Now.AddDays(1));
        var foreign = new TrustedDevice(Guid.NewGuid(), "other", Now.AddDays(1));
        _devices.Items.Add(mine);
        _devices.Items.Add(foreign);
        var handler = new RevokeTrustedDeviceCommandHandler(_user.Object, _devices, _audit.Object, _unitOfWork.Object);

        var result = await handler.Handle(new RevokeTrustedDeviceCommand(mine.Id), CancellationToken.None);

        Assert.True(result);
        Assert.DoesNotContain(mine, _devices.Items);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RevokeTrustedDeviceCommand(foreign.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RevokeTrustedDeviceCommand(Guid.NewGuid()), CancellationToken.None));
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new RevokeTrustedDeviceCommand(foreign.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Validators_EnforceTheRequestShape()
    {
        Assert.True(new BeginTwoFactorSetupCommandValidator().Validate(new BeginTwoFactorSetupCommand("pw")).IsValid);
        Assert.False(new BeginTwoFactorSetupCommandValidator().Validate(new BeginTwoFactorSetupCommand(null)).IsValid);
        Assert.True(new RegenerateRecoveryCodesCommandValidator().Validate(new RegenerateRecoveryCodesCommand("pw")).IsValid);
        Assert.False(new RegenerateRecoveryCodesCommandValidator().Validate(new RegenerateRecoveryCodesCommand(new string('x', 256))).IsValid);
        Assert.True(new ConfirmTwoFactorCommandValidator().Validate(new ConfirmTwoFactorCommand("123456")).IsValid);
        Assert.False(new ConfirmTwoFactorCommandValidator().Validate(new ConfirmTwoFactorCommand(null)).IsValid);
        Assert.False(new ConfirmTwoFactorCommandValidator().Validate(new ConfirmTwoFactorCommand(new string('1', 17))).IsValid);

        var disable = new DisableTwoFactorCommandValidator();
        Assert.True(disable.Validate(new DisableTwoFactorCommand("123456", null)).IsValid);
        Assert.True(disable.Validate(new DisableTwoFactorCommand(null, "recovery")).IsValid);
        Assert.False(disable.Validate(new DisableTwoFactorCommand(null, null)).IsValid);
        Assert.False(disable.Validate(new DisableTwoFactorCommand(new string('1', 17), null)).IsValid);
        Assert.False(disable.Validate(new DisableTwoFactorCommand("1", new string('r', 33))).IsValid);
    }

    private void SetState(TwoFactorState state) =>
        _ = _twoFactor.Setup(t => t.GetStateAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(state);

    private TrustedDevice Device(DateTime expiresAt) => new(_userId, Guid.NewGuid().ToString("N"), expiresAt);

    private PasswordConfirmationGuard Confirmation() => new(_user.Object, _accounts.Object);

    private TwoFactorRequirement Requirement() => new(_policies.Object, _memberships, _tenantProvider.Object);

    private TwoFactorStatusReader Reader() => new(_twoFactor.Object, _devices, Requirement(), _clock.Object);

    private BeginTwoFactorSetupCommandHandler Begin() => new(Confirmation(), _twoFactor.Object);

    private ConfirmTwoFactorCommandHandler Confirm() => new(_user.Object, _twoFactor.Object, _audit.Object, _unitOfWork.Object);

    private DisableTwoFactorCommandHandler Disable() =>
        new(_user.Object, _twoFactor.Object, Requirement(), Reader(), _audit.Object, _unitOfWork.Object);
}
