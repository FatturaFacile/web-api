// <copyright file="PiiAndLogoutHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Impersonation;
using FatturaFacile.Application.Iam.Pii;
using FatturaFacile.Application.Iam.Sessions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class PiiAndLogoutHandlerTests
{
    private static readonly DateTime Now = IamFixtures.Now;

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Mock<IPiiFieldReader> _reader = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IClientInfo> _client = new();
    private readonly InMemoryRepository<UserSession> _sessions = new();

    public PiiAndLogoutHandlerTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _ = _reader.SetupGet(r => r.EntityTypes).Returns(["contact"]);
        _user.SetupGet(u => u.UserId).Returns(_userId);
    }

    [Fact]
    public async Task Unmask_ReturnsTheValueAndAuditsTheJustificationWithoutIt()
    {
        _ = _reader.Setup(r => r.ReadAsync("contact", "42", "tax_id", It.IsAny<CancellationToken>())).ReturnsAsync("CHE-123");
        SecurityAuditRecord? recorded = null;
        _ = _audit.Setup(a => a.RecordAsync(It.IsAny<SecurityAuditRecord>(), It.IsAny<CancellationToken>())).Callback<SecurityAuditRecord, CancellationToken>((r, _) => recorded = r).Returns(Task.CompletedTask);
        var handler = new UnmaskPiiCommandHandler(_reader.Object, _audit.Object, _unitOfWork.Object);

        var result = await handler.Handle(new UnmaskPiiCommand("contact", "42", "tax_id", "Customer asked for a copy"), CancellationToken.None);

        Assert.Equal("CHE-123", result.Value);
        Assert.NotNull(recorded);
        Assert.Equal(SecurityAuditEvents.PiiUnmasked, recorded.EventType);
        Assert.Equal("contact/42/tax_id: Customer asked for a copy", recorded.Reason);
        Assert.DoesNotContain("CHE-123", recorded.Reason, StringComparison.Ordinal);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Unmask_ReportsAnUnknownRecordOrField()
    {
        _ = _reader.Setup(r => r.ReadAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);
        var handler = new UnmaskPiiCommandHandler(_reader.Object, _audit.Object, _unitOfWork.Object);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new UnmaskPiiCommand("contact", "42", "tax_id", "Customer asked for a copy"), CancellationToken.None));

        _audit.Verify(a => a.RecordAsync(It.IsAny<SecurityAuditRecord>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public void UnmaskValidator_ChecksTheEntityTypeCatalogAndTheLengths()
    {
        var validator = new UnmaskPiiCommandValidator(_reader.Object);

        Assert.True(validator.Validate(new UnmaskPiiCommand("contact", "42", "tax_id", "A valid justification")).IsValid);
        Assert.Equal(["entity_type"], validator.Validate(new UnmaskPiiCommand("invoice", "42", "tax_id", "A valid justification")).Errors.Select(e => e.PropertyName).Distinct());
        Assert.Equal(["justification"], validator.Validate(new UnmaskPiiCommand("contact", "42", "tax_id", "too short")).Errors.Select(e => e.PropertyName));
        Assert.Equal(["entity_id", "field"], validator.Validate(new UnmaskPiiCommand("contact", new string('x', 65), new string('y', 65), "A valid justification")).Errors.Select(e => e.PropertyName));
        Assert.Contains("entity_type", validator.Validate(new UnmaskPiiCommand(null, null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Throws<ArgumentNullException>(() => new UnmaskPiiCommandValidator(null!));
    }

    [Fact]
    public async Task LogoutRevokesTheSessionOfTheRequest()
    {
        var session = new UserSession(_userId, SessionKinds.Token, Now.AddHours(-1));
        _sessions.Items.Add(session);
        _client.SetupGet(c => c.CurrentSessionId).Returns(session.Id);

        var revoked = await Handler().Handle(new RevokeCurrentSessionCommand(), CancellationToken.None);

        Assert.True(revoked);
        Assert.Equal(Now, session.RevokedAt);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.SessionRevoked && r.Reason == "logout"), It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task LogoutOfAnImpersonation_IsAuditedAsItsEnd()
    {
        var session = new UserSession(_userId, SessionKinds.Token, Now.AddMinutes(-5));
        session.Describe(ImpersonationSessions.MethodFor(Guid.NewGuid()), ipAddress: null, userAgent: null);
        _sessions.Items.Add(session);
        _client.SetupGet(c => c.CurrentSessionId).Returns(session.Id);

        Assert.True(await Handler().Handle(new RevokeCurrentSessionCommand(), CancellationToken.None));

        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.ImpersonationEnded && r.SubjectUserId == _userId), It.IsAny<CancellationToken>()), Times.Once);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.SessionRevoked), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Logout_IsANoOpWithoutAUsableSession()
    {
        var foreign = new UserSession(Guid.NewGuid(), SessionKinds.Session, Now);
        var done = new UserSession(_userId, SessionKinds.Session, Now);
        done.Revoke(Now);
        _sessions.Items.Add(foreign);
        _sessions.Items.Add(done);

        _client.SetupGet(c => c.CurrentSessionId).Returns((Guid?)null);
        var withoutClaim = await Handler().Handle(new RevokeCurrentSessionCommand(), CancellationToken.None);
        _client.SetupGet(c => c.CurrentSessionId).Returns(Guid.NewGuid());
        var unknown = await Handler().Handle(new RevokeCurrentSessionCommand(), CancellationToken.None);
        _client.SetupGet(c => c.CurrentSessionId).Returns(foreign.Id);
        var ofSomebodyElse = await Handler().Handle(new RevokeCurrentSessionCommand(), CancellationToken.None);
        _client.SetupGet(c => c.CurrentSessionId).Returns(done.Id);
        var alreadyRevoked = await Handler().Handle(new RevokeCurrentSessionCommand(), CancellationToken.None);

        Assert.False(withoutClaim);
        Assert.False(unknown);
        Assert.False(ofSomebodyElse);
        Assert.False(alreadyRevoked);
        Assert.Null(foreign.RevokedAt);
        _audit.Verify(a => a.RecordAsync(It.IsAny<SecurityAuditRecord>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Logout_RequiresAnAuthenticatedUser()
    {
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Handler().Handle(new RevokeCurrentSessionCommand(), CancellationToken.None));
    }

    private RevokeCurrentSessionCommandHandler Handler() =>
        new(_user.Object, _client.Object, _sessions, _audit.Object, _clock.Object, _unitOfWork.Object);
}
