// <copyright file="SecurityPolicyHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class SecurityPolicyHandlerTests
{
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ITwoFactorGateway> _twoFactor = new();
    private readonly Mock<IClientInfo> _client = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ISecurityPolicyProvider> _provider = new();
    private readonly InMemoryRepository<TenantSecurityPolicy> _policies = new();
    private readonly InMemoryRepository<TenantMembership> _memberships = new();
    private readonly InMemoryRepository<SsoProvider> _sso = new();
    private readonly InMemoryRepository<SamlProvider> _saml = new();

    public SecurityPolicyHandlerTests()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _user.SetupGet(u => u.UserId).Returns(_userId);
        _client.SetupGet(c => c.IpAddress).Returns("10.0.0.5");
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _ = _twoFactor.Setup(t => t.GetStateAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(new TwoFactorState(Enabled: true, SetupPending: false, null, 3));
        _ = _provider.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
    }

    [Fact]
    public async Task Update_CreatesAPolicyFromTheSuppliedFields()
    {
        var command = new UpdateSecurityPolicyCommand
        {
            PasswordMinLength = Opt.I(14),
            PasswordRequireMixedCase = Opt.B(false),
            PasswordRequireNumbers = Opt.B(false),
            PasswordRequireSymbols = Opt.B(false),
            PasswordHistoryCount = Opt.I(4),
            PasswordMaxAgeDays = Opt.I(60),
            PasswordCheckBreached = Opt.B(true),
            LockoutMaxAttempts = Opt.I(5),
            LockoutMinutes = Opt.I(20),
            LockoutBackoff = Opt.B(true),
            LockoutMaxMinutes = Opt.I(120),
            SessionIdleTimeoutMinutes = Opt.I(30),
            SessionMaxConcurrentSessions = Opt.I(2),
            SessionAbsoluteTimeoutHours = Opt.I(8),
            TwoFactorAllowedMethods = Opt.L("totp"),
            TwoFactorGracePeriodHours = Opt.I(24),
            AllowedCountries = Opt.L("ch", "it"),
            AllowedIps = Opt.L("10.0.0.0/24"),
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_policies.Added);
        Assert.Equal(_tenant, stored.TenantId);
        Assert.Equal(14, dto.Password.MinLength);
        Assert.False(dto.Password.RequireMixedCase);
        Assert.Equal(4, dto.Password.HistoryCount);
        Assert.Equal(60, dto.Password.MaxAgeDays);
        Assert.True(dto.Password.CheckBreached);
        Assert.Equal(5, dto.Lockout.MaxAttempts);
        Assert.Equal(20, dto.Lockout.Minutes);
        Assert.True(dto.Lockout.Backoff);
        Assert.Equal(120, dto.Lockout.MaxMinutes);
        Assert.Equal(30, dto.Session.IdleTimeoutMinutes);
        Assert.Equal(2, dto.Session.MaxConcurrentSessions);
        Assert.Equal(8, dto.Session.AbsoluteTimeoutHours);
        Assert.Equal(["totp"], dto.TwoFactor.AllowedMethods);
        Assert.Equal(24, dto.TwoFactor.GracePeriodHours);
        Assert.Equal(["CH", "IT"], dto.ConditionalAccess.AllowedCountries);
        Assert.Equal(["10.0.0.0/24"], dto.ConditionalAccess.AllowedIps);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.PolicyUpdated), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_KeepsUntouchedValuesAndClearsNullableOnes()
    {
        var existing = Policy(SecurityPolicyValues.Default with { PasswordMinLength = 16, PasswordMaxAgeDays = 90, SessionIdleTimeoutMinutes = 15, MaxConcurrentSessions = 3, SessionAbsoluteTimeoutHours = 10 });
        var command = new UpdateSecurityPolicyCommand
        {
            PasswordMinLength = Opt.I(null),
            PasswordMaxAgeDays = Opt.I(null),
            SessionIdleTimeoutMinutes = Opt.I(null),
            SessionMaxConcurrentSessions = Opt.I(null),
            SessionAbsoluteTimeoutHours = Opt.I(null),
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        Assert.Empty(_policies.Added);
        Assert.Same(existing, _policies.Items[0]);
        Assert.Equal(16, dto.Password.MinLength);
        Assert.Null(dto.Password.MaxAgeDays);
        Assert.Null(dto.Session.IdleTimeoutMinutes);
        Assert.Null(dto.Session.MaxConcurrentSessions);
        Assert.Null(dto.Session.AbsoluteTimeoutHours);
    }

    [Fact]
    public async Task Update_AppliesTheTwoFactorModes()
    {
        _ = Policy(SecurityPolicyValues.Default with { TwoFactorRoles = ["admin", "*"] });

        var roles = await Handler().Handle(new UpdateSecurityPolicyCommand { TwoFactorRequireFor = Opt.S("roles") }, CancellationToken.None);
        var rolesGiven = await Handler().Handle(new UpdateSecurityPolicyCommand { TwoFactorRequireFor = Opt.S("roles"), TwoFactorRoles = Opt.L("owner") }, CancellationToken.None);
        var everyone = await Handler().Handle(new UpdateSecurityPolicyCommand { TwoFactorRequireFor = Opt.S("all") }, CancellationToken.None);
        var onlyRoles = await Handler().Handle(new UpdateSecurityPolicyCommand { TwoFactorRoles = Opt.L("member") }, CancellationToken.None);
        var untouched = await Handler().Handle(new UpdateSecurityPolicyCommand { PasswordMinLength = Opt.I(12) }, CancellationToken.None);
        var none = await Handler().Handle(new UpdateSecurityPolicyCommand { TwoFactorRequireFor = Opt.S("none") }, CancellationToken.None);

        Assert.Equal("roles", roles.TwoFactor.RequireFor);
        Assert.Equal(["admin"], roles.TwoFactor.Roles);
        Assert.Equal(["owner"], rolesGiven.TwoFactor.Roles);
        Assert.Equal("all", everyone.TwoFactor.RequireFor);
        Assert.Equal(["member"], onlyRoles.TwoFactor.Roles);
        Assert.Equal("roles", untouched.TwoFactor.RequireFor);
        Assert.Equal("none", none.TwoFactor.RequireFor);
    }

    [Fact]
    public async Task Update_RefusesSelfLockoutByTwoFactor()
    {
        _ = _twoFactor.Setup(t => t.GetStateAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(new TwoFactorState(Enabled: false, SetupPending: false, null, 0));
        _memberships.Items.Add(new TenantMembership(_tenant, _userId, "admin"));

        var everyone = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(new UpdateSecurityPolicyCommand { TwoFactorRequireFor = Opt.S("all") }, CancellationToken.None));
        var byRole = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(new UpdateSecurityPolicyCommand { TwoFactorRequireFor = Opt.S("roles"), TwoFactorRoles = Opt.L("admin") }, CancellationToken.None));
        var otherRole = await Handler().Handle(new UpdateSecurityPolicyCommand { TwoFactorRequireFor = Opt.S("roles"), TwoFactorRoles = Opt.L("owner") }, CancellationToken.None);
        _user.SetupGet(u => u.IsPlatformAdmin).Returns(true);
        var platform = await Handler().Handle(new UpdateSecurityPolicyCommand { TwoFactorRequireFor = Opt.S("all") }, CancellationToken.None);

        Assert.Contains("two_factor.require_for", everyone.Errors.Keys);
        Assert.Contains("two_factor.require_for", byRole.Errors.Keys);
        Assert.Equal("roles", otherRole.TwoFactor.RequireFor);
        Assert.Equal("all", platform.TwoFactor.RequireFor);
    }

    [Fact]
    public async Task Update_RefusesAnAllowListThatExcludesTheCaller()
    {
        var excluded = new UpdateSecurityPolicyCommand { AllowedIps = Opt.L("192.168.0.0/16") };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(excluded, CancellationToken.None));
        var included = await Handler().Handle(new UpdateSecurityPolicyCommand { AllowedIps = Opt.L("192.168.0.0/16", "10.0.0.0/8") }, CancellationToken.None);
        _user.SetupGet(u => u.IsPlatformAdmin).Returns(true);
        var platform = await Handler().Handle(excluded, CancellationToken.None);

        Assert.Contains("conditional_access.allowed_ips", error.Errors.Keys);
        Assert.Equal(2, included.ConditionalAccess.AllowedIps.Count);
        Assert.Single(platform.ConditionalAccess.AllowedIps);
    }

    [Fact]
    public async Task Update_RequiresAnEnabledProviderForSsoOnly()
    {
        var command = new UpdateSecurityPolicyCommand { SsoOnly = Opt.B(true) };
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(command, CancellationToken.None));

        var sso = new SsoProvider("n", "i", "r", "c");
        sso.AssignTenant(_tenant);
        sso.Configure([], null, null, null, syncRoleOnLogin: false, jitProvisioning: false, enabled: true);
        _sso.Items.Add(sso);
        var withSso = await Handler().Handle(command, CancellationToken.None);

        _sso.Items.Clear();
        var saml = new SamlProvider("n", "e", "u");
        saml.AssignTenant(_tenant);
        saml.Allow([], enabled: true);
        _saml.Items.Add(saml);
        var withSaml = await Handler().Handle(command, CancellationToken.None);

        Assert.Contains("sso_only", error.Errors.Keys);
        Assert.True(withSso.SsoOnly);
        Assert.True(withSaml.SsoOnly);
    }

    [Fact]
    public async Task Update_RequiresATenantAndAUser()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => Handler().Handle(new UpdateSecurityPolicyCommand(), CancellationToken.None));
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Handler().Handle(new UpdateSecurityPolicyCommand(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Validator_AcceptsInRangeValuesAndRejectsTheRest()
    {
        var validator = new UpdateSecurityPolicyCommandValidator();

        Assert.True(validator.Validate(new UpdateSecurityPolicyCommand()).IsValid);
        Assert.True(validator.Validate(new UpdateSecurityPolicyCommand
        {
            PasswordMinLength = Opt.I(12),
            PasswordHistoryCount = Opt.I(5),
            PasswordMaxAgeDays = Opt.I(null),
            LockoutMaxAttempts = Opt.I(0),
            LockoutMinutes = Opt.I(15),
            LockoutMaxMinutes = Opt.I(60),
            SessionIdleTimeoutMinutes = Opt.I(null),
            SessionMaxConcurrentSessions = Opt.I(3),
            SessionAbsoluteTimeoutHours = Opt.I(8),
            TwoFactorGracePeriodHours = Opt.I(0),
            TwoFactorRequireFor = Opt.S("roles"),
            TwoFactorRoles = Opt.L("admin"),
            TwoFactorAllowedMethods = Opt.L("totp", "sms"),
            AllowedCountries = Opt.L("CH", "it"),
            AllowedIps = Opt.L("10.0.0.0/8", "::1"),
        }).IsValid);
        Assert.True(validator.Validate(new UpdateSecurityPolicyCommand { TwoFactorRoles = Opt.L(null) }).IsValid);

        Assert.Contains("password.min_length", Failed(new UpdateSecurityPolicyCommand { PasswordMinLength = Opt.I(7) }));
        Assert.Contains("password.min_length", Failed(new UpdateSecurityPolicyCommand { PasswordMinLength = Opt.I(null) }));
        Assert.Contains("password.history_count", Failed(new UpdateSecurityPolicyCommand { PasswordHistoryCount = Opt.I(25) }));
        Assert.Contains("password.max_age_days", Failed(new UpdateSecurityPolicyCommand { PasswordMaxAgeDays = Opt.I(0) }));
        Assert.Contains("lockout.minutes", Failed(new UpdateSecurityPolicyCommand { LockoutMinutes = Opt.I(0) }));
        Assert.Contains("lockout.max_minutes", Failed(new UpdateSecurityPolicyCommand { LockoutMaxMinutes = Opt.I(10081) }));
        Assert.Contains("session.idle_timeout_minutes", Failed(new UpdateSecurityPolicyCommand { SessionIdleTimeoutMinutes = Opt.I(4) }));
        Assert.Contains("session.max_concurrent_sessions", Failed(new UpdateSecurityPolicyCommand { SessionMaxConcurrentSessions = Opt.I(51) }));
        Assert.Contains("session.absolute_timeout_hours", Failed(new UpdateSecurityPolicyCommand { SessionAbsoluteTimeoutHours = Opt.I(721) }));
        Assert.Contains("two_factor.grace_period_hours", Failed(new UpdateSecurityPolicyCommand { TwoFactorGracePeriodHours = Opt.I(-1) }));
        Assert.Contains("lockout.max_attempts", Failed(new UpdateSecurityPolicyCommand { LockoutMaxAttempts = Opt.I(2) }));
        Assert.Contains("lockout.max_attempts", Failed(new UpdateSecurityPolicyCommand { LockoutMaxAttempts = Opt.I(21) }));
        Assert.Contains("two_factor.require_for", Failed(new UpdateSecurityPolicyCommand { TwoFactorRequireFor = Opt.S("nobody") }));
        Assert.Contains("two_factor.roles", Failed(new UpdateSecurityPolicyCommand { TwoFactorRoles = Opt.L("Bad Role") }));
        Assert.Contains("two_factor.roles", Failed(new UpdateSecurityPolicyCommand { TwoFactorRoles = Opt.L("admin", "ADMIN") }));
        Assert.Contains("two_factor.allowed_methods", Failed(new UpdateSecurityPolicyCommand { TwoFactorAllowedMethods = Opt.L("pigeon") }));
        Assert.Contains("conditional_access.allowed_countries", Failed(new UpdateSecurityPolicyCommand { AllowedCountries = Opt.L("CHE") }));
        Assert.Contains("conditional_access.allowed_ips", Failed(new UpdateSecurityPolicyCommand { AllowedIps = Opt.L("nope") }));
        Assert.Contains("conditional_access.allowed_ips", Failed(new UpdateSecurityPolicyCommand { AllowedIps = Opt.L([.. Enumerable.Range(0, 101).Select(i => string.Create(CultureInfo.InvariantCulture, $"10.0.{i / 250}.{i}"))]) }));
    }

    [Fact]
    public async Task TwoFactorPolicy_ToggleRequiresTheCallersOwnFactor()
    {
        var handler = new UpdateTwoFactorPolicyCommandHandler(_policies, _user.Object, _tenantProvider.Object, _twoFactor.Object, _audit.Object, _unitOfWork.Object);

        var on = await handler.Handle(new UpdateTwoFactorPolicyCommand(true), CancellationToken.None);
        var off = await handler.Handle(new UpdateTwoFactorPolicyCommand(false), CancellationToken.None);
        var unset = await handler.Handle(new UpdateTwoFactorPolicyCommand(null), CancellationToken.None);

        Assert.True(on.RequireTwoFactor);
        Assert.False(off.RequireTwoFactor);
        Assert.False(unset.RequireTwoFactor);
        Assert.Single(_policies.Added);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.TwoFactorPolicyUpdated), It.IsAny<CancellationToken>()), Times.Exactly(3));

        _ = _twoFactor.Setup(t => t.GetStateAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(new TwoFactorState(Enabled: false, SetupPending: false, null, 0));
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new UpdateTwoFactorPolicyCommand(true), CancellationToken.None));
        Assert.Contains("require_two_factor", error.Errors.Keys);

        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new UpdateTwoFactorPolicyCommand(false), CancellationToken.None));
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new UpdateTwoFactorPolicyCommand(false), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void TwoFactorPolicyValidator_RequiresTheFlag()
    {
        var validator = new UpdateTwoFactorPolicyCommandValidator();

        Assert.True(validator.Validate(new UpdateTwoFactorPolicyCommand(false)).IsValid);
        Assert.False(validator.Validate(new UpdateTwoFactorPolicyCommand(null)).IsValid);
    }

    [Fact]
    public async Task Queries_ReturnThePolicyOfTheTenant()
    {
        _ = _provider.Setup(p => p.ForTenantAsync(_tenant, It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { PasswordMinLength = 18, TwoFactorRoles = ["*"], SsoOnly = true });
        var policy = new GetSecurityPolicyQueryHandler(_provider.Object, _tenantProvider.Object);
        var twoFactor = new GetTwoFactorPolicyQueryHandler(_provider.Object, _tenantProvider.Object);

        var full = await policy.Handle(new GetSecurityPolicyQuery(), CancellationToken.None);
        var tf = await twoFactor.Handle(new GetTwoFactorPolicyQuery(), CancellationToken.None);

        Assert.Equal(18, full.Password.MinLength);
        Assert.True(full.SsoOnly);
        Assert.Equal("all", full.TwoFactor.RequireFor);
        Assert.Empty(full.TwoFactor.Roles);
        Assert.True(tf.RequireTwoFactor);
        Assert.Empty(tf.Roles);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => policy.Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => twoFactor.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Dto_ReportsTheTwoFactorModeOfThePolicy()
    {
        var none = SecurityPolicyDto.From(SecurityPolicyValues.Default);
        var roles = SecurityPolicyDto.From(SecurityPolicyValues.Default with { TwoFactorRoles = ["admin"] });
        var tf = TwoFactorPolicyDto.From(SecurityPolicyValues.Default with { TwoFactorRoles = ["admin"] });

        Assert.Equal(TwoFactorModes.None, none.TwoFactor.RequireFor);
        Assert.Equal(TwoFactorModes.Roles, roles.TwoFactor.RequireFor);
        Assert.False(tf.RequireTwoFactor);
        Assert.Equal(["admin"], tf.Roles);
        _ = Assert.Throws<ArgumentNullException>(() => SecurityPolicyDto.From(null!));
        _ = Assert.Throws<ArgumentNullException>(() => TwoFactorPolicyDto.From(null!));
    }

    [Theory]
    [InlineData("10.0.0.0/8", "10.200.1.1", true)]
    [InlineData("10.0.0.0/8", "11.0.0.1", false)]
    [InlineData("192.168.16.0/20", "192.168.31.255", true)]
    [InlineData("192.168.16.0/20", "192.168.32.1", false)]
    [InlineData("0.0.0.0/0", "8.8.8.8", true)]
    [InlineData("10.0.0.1", "10.0.0.1", true)]
    [InlineData("10.0.0.1", "10.0.0.2", false)]
    [InlineData("10.0.0.0/8", "::ffff:10.1.1.1", true)]
    [InlineData("2001:db8::/32", "2001:db8:1::1", true)]
    [InlineData("2001:db8::/32", "2001:db9::1", false)]
    [InlineData("10.0.0.0/8", "2001:db8::1", false)]
    [InlineData("nope", "10.0.0.1", false)]
    [InlineData("10.0.0.0/8", "nope", false)]
    [InlineData("10.0.0.0/8", null, false)]
    public void Cidr_MatchesAddressesAgainstRanges(string range, string? address, bool expected)
        => Assert.Equal(expected, Cidr.Contains(range, address));

    [Theory]
    [InlineData("10.0.0.0/8", true)]
    [InlineData("10.0.0.1", true)]
    [InlineData(" 2001:db8::/64 ", true)]
    [InlineData("10.0.0.0/33", false)]
    [InlineData("10.0.0.0/x", false)]
    [InlineData("10.0.0.0/-1", false)]
    [InlineData("::1/129", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("not-an-ip", false)]
    public void Cidr_ValidatesRanges(string? value, bool expected)
        => Assert.Equal(expected, Cidr.IsValid(value));

    [Fact]
    public void Cidr_RejectsANullRange()
        => _ = Assert.Throws<ArgumentNullException>(() => Cidr.Contains(null!, "10.0.0.1"));

    private static IEnumerable<string> Failed(UpdateSecurityPolicyCommand command) =>
        new UpdateSecurityPolicyCommandValidator().Validate(command).Errors.Select(e => e.PropertyName);

    private TenantSecurityPolicy Policy(SecurityPolicyValues values)
    {
        var policy = new TenantSecurityPolicy();
        policy.AssignTenant(_tenant);
        policy.Apply(values);
        _policies.Items.Add(policy);
        return policy;
    }

    private UpdateSecurityPolicyCommandHandler Handler() =>
        new(_policies, _memberships, _sso, _saml, _user.Object, _tenantProvider.Object, _twoFactor.Object, _client.Object, _audit.Object, _unitOfWork.Object);
}
