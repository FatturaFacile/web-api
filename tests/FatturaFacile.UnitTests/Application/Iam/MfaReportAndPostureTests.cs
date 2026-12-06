// <copyright file="MfaReportAndPostureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class MfaReportAndPostureTests
{
    private static readonly DateTime Now = IamFixtures.Now;

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _admin = Guid.NewGuid();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IMfaDirectory> _directory = new();
    private readonly Mock<ISecurityPolicyProvider> _policies = new();
    private readonly Mock<ITwoFactorGateway> _twoFactor = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly InMemoryRepository<TenantMembership> _memberships = new();
    private readonly InMemoryRepository<SsoProvider> _sso = new();
    private readonly InMemoryRepository<SamlProvider> _saml = new();
    private readonly InMemoryRepository<TrustedDevice> _devices = new();
    private readonly InMemoryRepository<UserSession> _sessions = new();
    private readonly List<MfaAccount> _accounts = [];

    public MfaReportAndPostureTests()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _user.SetupGet(u => u.UserId).Returns(_admin);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _ = _directory
            .Setup(d => d.ListAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<Guid> ids, CancellationToken _) => [.. _accounts.Where(a => ids.Contains(a.Id))]);
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Reader_JoinsMembershipsWithAccountsOrderedByName()
    {
        var zed = Member("Zed", "z@x.test", enrolled: true);
        var amy = Member("Amy", "a@x.test", enrolled: false, role: "admin");
        _memberships.Items.Add(new TenantMembership(_tenant, Guid.NewGuid(), "member"));
        _memberships.Items.Add(new TenantMembership(Guid.NewGuid(), zed, "member"));

        var rows = await new MfaMemberReader(_memberships, _directory.Object).ListAsync(_tenant, CancellationToken.None);

        Assert.Equal([amy, zed], rows.Select(r => r.UserId));
        Assert.Equal(MfaMemberReader.NotEnrolled, rows[0].Status);
        Assert.Equal(MfaMemberReader.Enrolled, rows[1].Status);
        Assert.Equal("admin", rows[0].Role);
    }

    [Fact]
    public async Task Report_FiltersByStatusRoleAndSearchAndPaginates()
    {
        _ = Member("Amy Adams", "amy@x.test", enrolled: true, role: "admin");
        _ = Member("Bob Brown", "bob@x.test", enrolled: false);
        _ = Member("Cy Clark", "cy@x.test", enrolled: true, suspended: true);
        var handler = new GetMfaReportQueryHandler(Reader(), _tenantProvider.Object);

        var all = await handler.Handle(new GetMfaReportQuery(null, null, null), CancellationToken.None);
        var enrolled = await handler.Handle(new GetMfaReportQuery(MfaMemberReader.Enrolled, null, null), CancellationToken.None);
        var admins = await handler.Handle(new GetMfaReportQuery(null, "admin", null), CancellationToken.None);
        var searchedByName = await handler.Handle(new GetMfaReportQuery(null, " ", "BROWN"), CancellationToken.None);
        var searchedByEmail = await handler.Handle(new GetMfaReportQuery(null, null, "cy@"), CancellationToken.None);
        var paged = await handler.Handle(new GetMfaReportQuery(null, null, null, 2, 2), CancellationToken.None);

        Assert.Equal(3, all.Total);
        Assert.Equal(2, all.Members);
        Assert.Equal(1, all.Enrolled);
        Assert.Equal(50, all.CoveragePercent);
        Assert.Equal(2, enrolled.Total);
        Assert.Equal("Amy Adams", Assert.Single(admins.Items).Name);
        Assert.Equal("Bob Brown", Assert.Single(searchedByName.Items).Name);
        Assert.Equal("Cy Clark", Assert.Single(searchedByEmail.Items).Name);
        Assert.Single(paged.Items);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new GetMfaReportQuery(null, null, null), CancellationToken.None));
    }

    [Fact]
    public void ReportResult_HasFullCoverageWithoutMembers()
    {
        Assert.Equal(100, new MfaReportResult([], 0, 1, 1, 0, 0).CoveragePercent);
        Assert.Equal(67, new MfaReportResult([], 0, 1, 1, 3, 2).CoveragePercent);
    }

    [Fact]
    public void ReportValidator_EnforcesFiltersAndPaging()
    {
        var validator = new GetMfaReportQueryValidator();
        var valid = new GetMfaReportQuery("enrolled", "admin", "amy", 1, 25);

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Status = null }).IsValid);
        Assert.Contains("status", validator.Validate(valid with { Status = "maybe" }).Errors.Select(e => e.PropertyName));
        Assert.Contains("role", validator.Validate(valid with { Role = new string('r', 65) }).Errors.Select(e => e.PropertyName));
        Assert.Contains("search", validator.Validate(valid with { Search = new string('s', 121) }).Errors.Select(e => e.PropertyName));
        Assert.Contains("page", validator.Validate(valid with { Page = 0 }).Errors.Select(e => e.PropertyName));
        Assert.Contains("per_page", validator.Validate(valid with { PerPage = 4 }).Errors.Select(e => e.PropertyName));
        Assert.True(validator.Validate(valid with { Status = "not_enrolled" }).IsValid);
    }

    [Fact]
    public async Task Posture_GradesAFullyHardenedTenantA()
    {
        EnableSso();
        AddMembers(total: 5, enrolled: 4);

        var posture = await PostureAsync(Hardened());

        Assert.Equal(100, posture.Score);
        Assert.Equal("A", posture.Grade);
        Assert.All(posture.Checks, c => Assert.True(c.Passed));
        Assert.Equal(80, posture.Mfa.CoveragePercent);
        Assert.Equal(5, posture.Mfa.Members);
        Assert.Equal(4, posture.Mfa.Enrolled);
    }

    [Fact]
    public async Task Posture_GradesBCAndDByTheMissingControls()
    {
        EnableSso();
        AddMembers(total: 1, enrolled: 1);

        var b = await PostureAsync(Hardened() with { TwoFactorRoles = [] });
        var c = await PostureAsync(Hardened() with { TwoFactorRoles = [], LockoutMaxAttempts = 0 });
        var d = await PostureAsync(Hardened() with { TwoFactorRoles = [], LockoutMaxAttempts = 0, PasswordMinLength = 10, SessionIdleTimeoutMinutes = null });

        Assert.Equal((80, "B"), (b.Score, b.Grade));
        Assert.Equal((65, "C"), (c.Score, c.Grade));
        Assert.Equal((40, "D"), (d.Score, d.Grade));
    }

    [Fact]
    public async Task Posture_GradesAnUnconfiguredTenantEAndSkipsSuspendedMembers()
    {
        AddMembers(total: 0, enrolled: 0);
        _ = Member("Suspended", "s@x.test", enrolled: false, suspended: true);

        var posture = await PostureAsync(SecurityPolicyValues.Default);

        Assert.Equal("E", posture.Grade);
        Assert.Equal(0, posture.Mfa.Members);
        Assert.Equal(100, posture.Mfa.CoveragePercent);
        Assert.False(posture.Checks.Single(c => string.Equals(c.Key, "single_sign_on", StringComparison.Ordinal)).Passed);
    }

    [Fact]
    public async Task Posture_CountsAnEnabledSamlProviderAsSingleSignOn()
    {
        var saml = new SamlProvider("n", "e", "u");
        saml.AssignTenant(_tenant);
        saml.Allow([], enabled: true);
        _saml.Items.Add(saml);
        var disabledSso = new SsoProvider("n", "i", "r", "c");
        disabledSso.AssignTenant(_tenant);
        _sso.Items.Add(disabledSso);

        var posture = await PostureAsync(SecurityPolicyValues.Default);

        Assert.True(posture.Checks.Single(c => string.Equals(c.Key, "single_sign_on", StringComparison.Ordinal)).Passed);
    }

    [Fact]
    public async Task Posture_RequiresATenantAndLowCoverageFails()
    {
        AddMembers(total: 5, enrolled: 3);
        var posture = await PostureAsync(Hardened());
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        var handler = PostureHandler();

        Assert.False(posture.Checks.Single(c => string.Equals(c.Key, "mfa_coverage", StringComparison.Ordinal)).Passed);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new GetSecurityPostureQuery(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ResetMember_DisablesTheFactorAndClearsDevicesAndSessions()
    {
        var member = Member("Mia", "m@x.test", enrolled: true);
        var device = new TrustedDevice(member, "h", Now.AddDays(1));
        var other = new TrustedDevice(Guid.NewGuid(), "h2", Now.AddDays(1));
        var session = new UserSession(member, SessionKinds.Token, Now);
        _devices.Items.Add(device);
        _devices.Items.Add(other);
        _sessions.Items.Add(session);

        var result = await ResetHandler().Handle(new ResetMemberTwoFactorCommand(member), CancellationToken.None);

        Assert.True(result);
        _twoFactor.Verify(t => t.DisableAsync(member, It.IsAny<CancellationToken>()), Times.Once);
        Assert.DoesNotContain(device, _devices.Items);
        Assert.Contains(other, _devices.Items);
        Assert.True(session.IsRevoked);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.TwoFactorMemberReset && r.SubjectUserId == member), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResetMember_RefusesUnknownSelfPlatformAndMultiTenantMembers()
    {
        var foreign = Guid.NewGuid();
        _memberships.Items.Add(new TenantMembership(Guid.NewGuid(), foreign, "member"));
        var ghost = Guid.NewGuid();
        _memberships.Items.Add(new TenantMembership(_tenant, ghost, "member"));
        var self = Member("Self", "self@x.test", enrolled: true, id: _admin);
        var platform = Member("Platform", "p@x.test", enrolled: true, platformAdmin: true);
        var shared = Member("Shared", "sh@x.test", enrolled: true);
        _memberships.Items.Add(new TenantMembership(Guid.NewGuid(), shared, "member"));
        var handler = ResetHandler();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ResetMemberTwoFactorCommand(foreign), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ResetMemberTwoFactorCommand(ghost), CancellationToken.None));
        var bySelf = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new ResetMemberTwoFactorCommand(self), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new ResetMemberTwoFactorCommand(platform), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new ResetMemberTwoFactorCommand(shared), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.Equal(ResetMemberTwoFactorCommandHandler.NotResettableCode, bySelf.Code);
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new ResetMemberTwoFactorCommand(shared), CancellationToken.None));
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new ResetMemberTwoFactorCommand(shared), CancellationToken.None));
    }

    private static SecurityPolicyValues Hardened() => SecurityPolicyValues.Default with
    {
        PasswordMinLength = 12,
        PasswordHistoryCount = 5,
        PasswordMaxAgeDays = 90,
        LockoutMaxAttempts = 5,
        SessionIdleTimeoutMinutes = 30,
        TwoFactorRoles = ["*"],
    };

    private Guid Member(string name, string email, bool enrolled, string role = "member", bool suspended = false, bool platformAdmin = false, Guid? id = null)
    {
        var userId = id ?? Guid.NewGuid();
        var membership = new TenantMembership(_tenant, userId, role);
        if (suspended)
        {
            membership.Suspend(Now);
        }

        _memberships.Items.Add(membership);
        _accounts.Add(new MfaAccount(userId, name, email, true, platformAdmin, enrolled, enrolled ? Now : null));
        return userId;
    }

    private void AddMembers(int total, int enrolled)
    {
        for (var i = 0; i < total; i++)
        {
            _ = Member("User " + i.ToString(CultureInfo.InvariantCulture), string.Create(CultureInfo.InvariantCulture, $"u{i}@x.test"), enrolled: i < enrolled);
        }
    }

    private void EnableSso()
    {
        var provider = new SsoProvider("n", "i", "r", "c");
        provider.AssignTenant(_tenant);
        provider.Configure([], null, null, null, syncRoleOnLogin: false, jitProvisioning: false, enabled: true);
        _sso.Items.Add(provider);
    }

    private MfaMemberReader Reader() => new(_memberships, _directory.Object);

    private GetSecurityPostureQueryHandler PostureHandler() => new(_policies.Object, Reader(), _sso, _saml, _tenantProvider.Object);

    private Task<SecurityPostureDto> PostureAsync(SecurityPolicyValues policy)
    {
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(policy);
        return PostureHandler().Handle(new GetSecurityPostureQuery(), CancellationToken.None);
    }

    private ResetMemberTwoFactorCommandHandler ResetHandler() =>
        new(_memberships, _directory.Object, _twoFactor.Object, _devices, _sessions, _user.Object, _tenantProvider.Object, _audit.Object, _clock.Object, _unitOfWork.Object);
}
