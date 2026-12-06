// <copyright file="ScimSettingsHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class ScimSettingsHandlerTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly InMemoryRepository<ScimToken> _tokens = new();
    private readonly InMemoryRepository<ScimGroupMapping> _mappings = new();
    private readonly InMemoryRepository<ScimProvisioningLog> _logs = new();
    private readonly InMemoryRepository<TenantMembership> _memberships = new();

    public ScimSettingsHandlerTests()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Rotate_StoresOnlyTheHashRevokesThePreviousTokenAndAudits()
    {
        var previous = Token("old", "oldhint1");
        _tokens.Items.Add(previous);

        var secret = await Rotate().Handle(new RotateScimTokenCommand(30), CancellationToken.None);

        var stored = Assert.Single(_tokens.Added);
        Assert.Equal(OpaqueToken.Hash(secret.Token), stored.TokenHash);
        Assert.NotEqual(secret.Token, stored.TokenHash);
        Assert.Equal(secret.Token[^RotateScimTokenCommandHandler.HintLength..], secret.TokenHint);
        Assert.Equal(Now.AddDays(30), secret.ExpiresAt);
        Assert.Equal(_tenant, stored.TenantId);
        Assert.Equal(Now, previous.RevokedAt);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.ScimTokenRotated), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Rotate_WithoutLifetimeIssuesATokenThatNeverExpires()
    {
        var secret = await Rotate().Handle(new RotateScimTokenCommand(null), CancellationToken.None);

        Assert.Null(secret.ExpiresAt);
    }

    [Fact]
    public async Task Rotate_RequiresATenant()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => Rotate().Handle(new RotateScimTokenCommand(null), CancellationToken.None));
    }

    [Fact]
    public void Rotate_ValidatorBoundsTheLifetime()
    {
        var validator = new RotateScimTokenCommandValidator();

        Assert.True(validator.Validate(new RotateScimTokenCommand(null)).IsValid);
        Assert.True(validator.Validate(new RotateScimTokenCommand(730)).IsValid);
        Assert.Equal(["expires_in_days"], validator.Validate(new RotateScimTokenCommand(0)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["expires_in_days"], validator.Validate(new RotateScimTokenCommand(731)).Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Revoke_RevokesTheActiveTokensAndAuditsOnlyWhenThereWasOne()
    {
        var active = Token("a", "ahint123");
        _tokens.Items.Add(active);
        var handler = new RevokeScimTokenCommandHandler(_tokens, _tenantProvider.Object, _audit.Object, _clock.Object, _unitOfWork.Object);

        var first = await handler.Handle(new RevokeScimTokenCommand(), CancellationToken.None);
        var second = await handler.Handle(new RevokeScimTokenCommand(), CancellationToken.None);

        Assert.Equal(1, first);
        Assert.Equal(0, second);
        Assert.Equal(Now, active.RevokedAt);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.ScimTokenRevoked), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Revoke_RequiresATenant()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        var handler = new RevokeScimTokenCommandHandler(_tokens, _tenantProvider.Object, _audit.Object, _clock.Object, _unitOfWork.Object);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new RevokeScimTokenCommand(), CancellationToken.None));
    }

    [Fact]
    public async Task Status_ReportsTheActiveTokenAndTheSyncSummary()
    {
        var active = Token("a", "ahint123");
        var revoked = Token("b", "bhint123");
        revoked.Revoke(Now);
        var foreign = new ScimToken("c", "chint123", null);
        foreign.AssignTenant(Guid.NewGuid());
        _tokens.Items.Add(revoked);
        _tokens.Items.Add(active);
        _tokens.Items.Add(foreign);
        _logs.Items.Add(Log("user", "create", "success"));
        _logs.Items.Add(Log("group", "delete", "failure"));
        var handler = new GetScimStatusQueryHandler(_tokens, _logs, _tenantProvider.Object, _clock.Object);

        var status = await handler.Handle(new GetScimStatusQuery(), CancellationToken.None);

        Assert.True(status.Configured);
        Assert.Equal("ahint123", status.TokenHint);
        Assert.Equal(new ScimSyncSummaryDto(2, 1, 1, null), status.Sync);
    }

    [Fact]
    public async Task Status_WithoutAnyTokenIsNotConfigured()
    {
        var expired = new ScimToken("e", "ehint123", Now.AddDays(-1));
        expired.AssignTenant(_tenant);
        _tokens.Items.Add(expired);
        var handler = new GetScimStatusQueryHandler(_tokens, _logs, _tenantProvider.Object, _clock.Object);

        var status = await handler.Handle(new GetScimStatusQuery(), CancellationToken.None);

        Assert.False(status.Configured);
        Assert.Null(status.TokenHint);
        Assert.Equal(0, status.Sync.Total);
    }

    [Fact]
    public async Task Status_RequiresATenant()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        var handler = new GetScimStatusQueryHandler(_tokens, _logs, _tenantProvider.Object, _clock.Object);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new GetScimStatusQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task Mappings_AreListedByNameWithTheirMemberCount()
    {
        _mappings.Items.Add(Mapping("Zebra", "member"));
        _mappings.Items.Add(Mapping("accountants", "accountant"));
        _memberships.Items.Add(new TenantMembership(_tenant, Guid.NewGuid(), "accountant"));
        _memberships.Items.Add(new TenantMembership(_tenant, Guid.NewGuid(), "accountant"));
        _memberships.Items.Add(new TenantMembership(Guid.NewGuid(), Guid.NewGuid(), "accountant"));
        var handler = new ListScimGroupMappingsQueryHandler(_mappings, _memberships, _tenantProvider.Object);

        var rows = await handler.Handle(new ListScimGroupMappingsQuery(), CancellationToken.None);

        Assert.Equal(["accountants", "Zebra"], rows.Select(r => r.GroupName));
        Assert.Equal([2, 0], rows.Select(r => r.MemberCount));
    }

    [Fact]
    public async Task Mappings_RequireATenant()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        var handler = new ListScimGroupMappingsQueryHandler(_mappings, _memberships, _tenantProvider.Object);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new ListScimGroupMappingsQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task Upsert_CreatesThenUpdatesIgnoringCase()
    {
        var handler = new UpsertScimGroupMappingCommandHandler(_mappings, _memberships, _tenantProvider.Object, _unitOfWork.Object);

        var created = await handler.Handle(new UpsertScimGroupMappingCommand("  Finance ", "accountant"), CancellationToken.None);
        var updated = await handler.Handle(new UpsertScimGroupMappingCommand("FINANCE", "admin"), CancellationToken.None);

        Assert.True(created.Created);
        Assert.Equal("Finance", created.Mapping.GroupName);
        Assert.False(updated.Created);
        Assert.Equal("admin", updated.Mapping.Role);
        Assert.Single(_mappings.Items);
    }

    [Fact]
    public async Task Upsert_RequiresATenant()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        var handler = new UpsertScimGroupMappingCommandHandler(_mappings, _memberships, _tenantProvider.Object, _unitOfWork.Object);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new UpsertScimGroupMappingCommand("g", "member"), CancellationToken.None));
    }

    [Fact]
    public void Upsert_ValidatorRequiresAProvisionableRole()
    {
        var validator = new UpsertScimGroupMappingCommandValidator();

        var empty = validator.Validate(new UpsertScimGroupMappingCommand(null, null));
        var owner = validator.Validate(new UpsertScimGroupMappingCommand("g", "owner"));
        var tooLong = validator.Validate(new UpsertScimGroupMappingCommand(new string('x', 256), "member"));

        Assert.Contains("group_name", empty.Errors.Select(e => e.PropertyName));
        Assert.Contains("role", empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["role"], owner.Errors.Select(e => e.PropertyName));
        Assert.Equal(["group_name"], tooLong.Errors.Select(e => e.PropertyName));
        Assert.True(validator.Validate(new UpsertScimGroupMappingCommand("g", "member")).IsValid);
    }

    [Fact]
    public async Task Delete_RemovesTheMappingOrReportsItMissing()
    {
        var mapping = Mapping("g", "member");
        _mappings.Items.Add(mapping);
        var handler = new DeleteScimGroupMappingCommandHandler(_mappings, _unitOfWork.Object);

        var result = await handler.Handle(new DeleteScimGroupMappingCommand(mapping.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Empty(_mappings.Items);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteScimGroupMappingCommand(mapping.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Logs_FilterByResourceStatusAndOperationAndPage()
    {
        _logs.Items.Add(Log("user", "create", "success"));
        _logs.Items.Add(Log("user", "delete", "failure"));
        _logs.Items.Add(Log("group", "create", "success"));
        var foreign = new ScimProvisioningLog("user", "create", "success");
        foreign.AssignTenant(Guid.NewGuid());
        _logs.Items.Add(foreign);
        var handler = new ListScimLogsQueryHandler(_logs, new FakeQueryExecutor(), _tenantProvider.Object);

        var all = await handler.Handle(new ListScimLogsQuery(null, null, null), CancellationToken.None);
        var users = await handler.Handle(new ListScimLogsQuery("user", null, null), CancellationToken.None);
        var failures = await handler.Handle(new ListScimLogsQuery(null, "failure", null), CancellationToken.None);
        var creates = await handler.Handle(new ListScimLogsQuery(null, null, "create", 2, 5), CancellationToken.None);

        Assert.Equal(3, all.Total);
        Assert.Equal(2, users.Total);
        Assert.Equal("delete", Assert.Single(failures.Items).Operation);
        Assert.Equal(2, creates.Total);
        Assert.Empty(creates.Items);
        Assert.Equal(1, creates.LastPage);
    }

    [Fact]
    public async Task Logs_RequireATenant()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        var handler = new ListScimLogsQueryHandler(_logs, new FakeQueryExecutor(), _tenantProvider.Object);

        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new ListScimLogsQuery(null, null, null), CancellationToken.None));
    }

    [Fact]
    public void Logs_ValidatorRejectsUnknownFiltersAndPageSizes()
    {
        var validator = new ListScimLogsQueryValidator();

        var invalid = validator.Validate(new ListScimLogsQuery("x", "y", "z", 0, 4));

        Assert.Equal(["resource", "status", "operation", "page", "per_page"], invalid.Errors.Select(e => e.PropertyName));
        Assert.True(validator.Validate(new ListScimLogsQuery("group", "success", "patch")).IsValid);
    }

    [Fact]
    public void ProvisionableRoles_ExcludeTheOwner()
    {
        Assert.False(ProvisionableRoles.IsProvisionable(TenantRoles.Owner));
        Assert.False(ProvisionableRoles.IsProvisionable(null));
        Assert.True(ProvisionableRoles.IsProvisionable(ProvisionableRoles.Default));
    }

    private ScimToken Token(string hash, string hint)
    {
        var token = new ScimToken(hash, hint, null);
        token.AssignTenant(_tenant);
        return token;
    }

    private ScimGroupMapping Mapping(string name, string role)
    {
        var mapping = new ScimGroupMapping(name, role);
        mapping.AssignTenant(_tenant);
        return mapping;
    }

    private ScimProvisioningLog Log(string resource, string operation, string status)
    {
        var log = new ScimProvisioningLog(resource, operation, status);
        log.AssignTenant(_tenant);
        return log;
    }

    private RotateScimTokenCommandHandler Rotate() =>
        new(_tokens, _tenantProvider.Object, _audit.Object, _clock.Object, _unitOfWork.Object);
}
