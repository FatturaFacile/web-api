// <copyright file="SessionHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Sessions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class SessionHandlerTests
{
    private static readonly DateTime Now = IamFixtures.Now;

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IAccountGateway> _accounts = new();
    private readonly Mock<ISecurityPolicyProvider> _policies = new();
    private readonly Mock<IClientInfo> _client = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly InMemoryRepository<UserSession> _sessions = new();

    public SessionHandlerTests()
    {
        _user.SetupGet(u => u.UserId).Returns(_userId);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _client.SetupGet(c => c.IpAddress).Returns("10.0.0.1");
        _client.SetupGet(c => c.UserAgent).Returns("agent");
        _ = _accounts.Setup(a => a.CheckPasswordAsync(_userId, "pw", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Theory]
    [InlineData(true, "session")]
    [InlineData(false, "token")]
    public async Task Open_CreatesASessionOfTheRightKind(bool cookies, string kind)
    {
        var tenant = Guid.NewGuid();
        _client.SetupGet(c => c.UsesCookies).Returns(cookies);

        var id = await Registry().OpenAsync(_userId, tenant, CancellationToken.None);

        var session = Assert.Single(_sessions.Added);
        Assert.Equal(id, session.Id);
        Assert.Equal(kind, session.Kind);
        Assert.Equal(tenant, session.TenantId);
        Assert.Equal("10.0.0.1", session.IpAddress);
    }

    [Fact]
    public async Task Open_ReusesTheSessionOfTheSameClient()
    {
        var existing = Session(Now.AddMinutes(-30));
        existing.Describe("password", "10.0.0.1", "agent");

        var id = await Registry().OpenAsync(_userId, null, CancellationToken.None);

        Assert.Equal(existing.Id, id);
        Assert.Empty(_sessions.Added);
        Assert.Equal(Now, existing.LastActivityAt);
    }

    [Fact]
    public async Task Open_RevokesTheOldestSessionsBeyondTheConcurrencyLimit()
    {
        var oldest = Session(Now.AddHours(-3));
        var recent = Session(Now.AddHours(-1));
        oldest.Describe("password", "10.0.0.2", "a");
        recent.Describe("password", "10.0.0.3", "b");
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { MaxConcurrentSessions = 2 });

        _ = await Registry().OpenAsync(_userId, null, CancellationToken.None);

        Assert.True(oldest.IsRevoked);
        Assert.False(recent.IsRevoked);
        Assert.Single(_sessions.Added);
    }

    [Fact]
    public async Task Open_KeepsEverySessionWhenThereIsRoom()
    {
        var other = Session(Now.AddHours(-1));
        other.Describe("password", "10.0.0.2", "a");
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { MaxConcurrentSessions = 5 });

        _ = await Registry().OpenAsync(_userId, null, CancellationToken.None);

        Assert.False(other.IsRevoked);
    }

    [Fact]
    public async Task Validate_RejectsMissingForeignAndRevokedSessions()
    {
        var revoked = Session(Now.AddHours(-1));
        revoked.Revoke(Now);
        var live = Session(Now);

        Assert.Equal(SessionValidation.Revoked, await Registry().ValidateAsync(Guid.NewGuid(), _userId, CancellationToken.None));
        Assert.Equal(SessionValidation.Revoked, await Registry().ValidateAsync(revoked.Id, _userId, CancellationToken.None));
        Assert.Equal(SessionValidation.Revoked, await Registry().ValidateAsync(live.Id, Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task Validate_ExpiresIdleAndOldSessions()
    {
        var idle = Session(Now.AddHours(-1));
        idle.Touch(Now.AddMinutes(-30));
        var old = Session(Now.AddHours(-5));
        old.Touch(Now);
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { SessionIdleTimeoutMinutes = 10, SessionAbsoluteTimeoutHours = 4 });

        var idleVerdict = await Registry().ValidateAsync(idle.Id, _userId, CancellationToken.None);
        var oldVerdict = await Registry().ValidateAsync(old.Id, _userId, CancellationToken.None);

        Assert.Equal(SessionValidation.Expired, idleVerdict);
        Assert.Equal(SessionValidation.Expired, oldVerdict);
        Assert.True(idle.IsRevoked);
        Assert.True(old.IsRevoked);
    }

    [Fact]
    public async Task Validate_TouchesTheSessionOncePerGranularity()
    {
        var stale = Session(Now.AddHours(-1));
        stale.Touch(Now.AddMinutes(-5));
        var fresh = Session(Now.AddHours(-1));
        fresh.Touch(Now.AddSeconds(-10));
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { SessionIdleTimeoutMinutes = 60 });

        var staleVerdict = await Registry().ValidateAsync(stale.Id, _userId, CancellationToken.None);
        var freshVerdict = await Registry().ValidateAsync(fresh.Id, _userId, CancellationToken.None);

        Assert.Equal(SessionValidation.Valid, staleVerdict);
        Assert.Equal(SessionValidation.Valid, freshVerdict);
        Assert.Equal(Now, stale.LastActivityAt);
        Assert.Equal(Now.AddSeconds(-10), fresh.LastActivityAt);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task List_ReturnsTheActiveSessionsOfTheUserAndFlagsTheCurrentOne()
    {
        var older = Session(Now.AddHours(-3));
        older.Touch(Now.AddHours(-2));
        var current = Session(Now.AddHours(-2));
        current.Touch(Now);
        var revoked = Session(Now.AddHours(-1));
        revoked.Revoke(Now);
        _sessions.Items.Add(new UserSession(Guid.NewGuid(), SessionKinds.Token, Now));
        _client.SetupGet(c => c.CurrentSessionId).Returns(current.Id);
        var handler = new ListSessionsQueryHandler(_user.Object, _sessions, _client.Object, TestMapper.Create());

        var rows = await handler.Handle(new ListSessionsQuery(), CancellationToken.None);

        Assert.Equal([current.Id, older.Id], rows.Select(r => r.Id));
        Assert.True(rows[0].Current);
        Assert.False(rows[1].Current);
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new ListSessionsQuery(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task RevokeOthers_KeepsTheCurrentSession()
    {
        var current = Session(Now);
        var other = Session(Now);
        var foreign = new UserSession(Guid.NewGuid(), SessionKinds.Token, Now);
        _sessions.Items.Add(foreign);
        _client.SetupGet(c => c.CurrentSessionId).Returns(current.Id);
        var handler = RevokeOthers();

        var count = await handler.Handle(new RevokeOtherSessionsCommand("pw"), CancellationToken.None);

        Assert.Equal(1, count);
        Assert.False(current.IsRevoked);
        Assert.True(other.IsRevoked);
        Assert.False(foreign.IsRevoked);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.SessionsRevoked), It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new RevokeOtherSessionsCommand("bad"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Revoke_EndsAnOwnedActiveSession()
    {
        var session = Session(Now);
        var handler = Revoke();

        var result = await handler.Handle(new RevokeSessionCommand(session.Id, SessionKinds.Token), CancellationToken.None);

        Assert.True(result);
        Assert.True(session.IsRevoked);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.SessionRevoked), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Revoke_AcceptsAnyKindWhenNoneIsGiven()
    {
        var session = Session(Now);

        var result = await Revoke().Handle(new RevokeSessionCommand(session.Id, null), CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public async Task Revoke_HidesForeignRevokedUnknownAndWrongKindSessions()
    {
        var foreign = new UserSession(Guid.NewGuid(), SessionKinds.Token, Now);
        var revoked = Session(Now);
        revoked.Revoke(Now);
        var token = Session(Now);
        _sessions.Items.Add(foreign);
        var handler = Revoke();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RevokeSessionCommand(foreign.Id, null), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RevokeSessionCommand(revoked.Id, null), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RevokeSessionCommand(Guid.NewGuid(), null), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RevokeSessionCommand(token.Id, SessionKinds.Session), CancellationToken.None));
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new RevokeSessionCommand(token.Id, null), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Validator_RequiresTheCurrentPassword()
    {
        var validator = new RevokeOtherSessionsCommandValidator();

        Assert.True(validator.Validate(new RevokeOtherSessionsCommand("pw")).IsValid);
        Assert.False(validator.Validate(new RevokeOtherSessionsCommand(null)).IsValid);
        Assert.False(validator.Validate(new RevokeOtherSessionsCommand(new string('x', 256))).IsValid);
    }

    private UserSession Session(DateTime startedAt)
    {
        var session = new UserSession(_userId, SessionKinds.Token, startedAt);
        _sessions.Items.Add(session);
        return session;
    }

    private UserSessionRegistry Registry() => new(_sessions, _policies.Object, _client.Object, _clock.Object, _unitOfWork.Object);

    private RevokeOtherSessionsCommandHandler RevokeOthers() =>
        new(new PasswordConfirmationGuard(_user.Object, _accounts.Object), _sessions, _client.Object, _audit.Object, _clock.Object, _unitOfWork.Object);

    private RevokeSessionCommandHandler Revoke() => new(_user.Object, _sessions, _audit.Object, _clock.Object, _unitOfWork.Object);
}
