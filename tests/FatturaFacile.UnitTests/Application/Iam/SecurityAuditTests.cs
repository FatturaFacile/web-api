// <copyright file="SecurityAuditTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Domain.Iam;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class SecurityAuditTests
{
    private static readonly DateTime Now = IamFixtures.Now;

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _actor = Guid.NewGuid();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IClientInfo> _client = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IMfaDirectory> _directory = new();
    private readonly InMemoryRepository<SecurityAuditEntry> _entries = new();

    public SecurityAuditTests()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _user.SetupGet(u => u.UserId).Returns(_actor);
        _client.SetupGet(c => c.IpAddress).Returns("10.0.0.1");
        _client.SetupGet(c => c.UserAgent).Returns("agent");
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _ = _directory
            .Setup(d => d.ListAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<Guid> ids, CancellationToken _) => [.. ids.Select(id => new MfaAccount(id, "User", "user@example.test", true, false, false, null))]);
    }

    [Fact]
    public async Task Writer_ChainsTheEntriesOfATenant()
    {
        var writer = Writer();

        await writer.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.PolicyUpdated }, CancellationToken.None);
        await writer.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.PasswordChanged, Success = false, AuthMethod = "password", MfaMethod = "totp", Reason = "why" }, CancellationToken.None);

        var first = _entries.Added[0];
        var second = _entries.Added[1];
        Assert.Equal(1, first.Sequence);
        Assert.Equal(SecurityAuditEntry.GenesisHash, first.PreviousHash);
        Assert.Equal(2, second.Sequence);
        Assert.Equal(first.CurrentHash, second.PreviousHash);
        Assert.Equal("success", first.Status);
        Assert.Equal("failure", second.Status);
        Assert.Equal(_tenant, second.TenantId);
        Assert.Equal(_actor, second.SubjectUserId);
        Assert.Equal("10.0.0.1", second.IpAddress);
        Assert.Equal("password", second.AuthMethod);
        Assert.True(second.VerifyHash());
    }

    [Fact]
    public async Task Writer_UsesTheRecordedTenantAndSubjectAndSurvivesAGap()
    {
        var other = Guid.NewGuid();
        var subject = Guid.NewGuid();
        var orphan = new SecurityAuditEntry("e", "success", Now);
        orphan.AssignTenant(other);
        orphan.Chain(5, SecurityAuditEntry.GenesisHash);
        _entries.Items.Add(orphan);

        await Writer().RecordAsync(new SecurityAuditRecord { EventType = "e", TenantId = other, SubjectUserId = subject }, CancellationToken.None);

        var added = Assert.Single(_entries.Added);
        Assert.Equal(other, added.TenantId);
        Assert.Equal(subject, added.SubjectUserId);
        Assert.Equal(2, added.Sequence);
        Assert.Equal(SecurityAuditEntry.GenesisHash, added.PreviousHash);
    }

    [Fact]
    public async Task Writer_WithoutATenantStartsANewChain()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);

        await Writer().RecordAsync(new SecurityAuditRecord { EventType = "e" }, CancellationToken.None);

        Assert.Equal(1, Assert.Single(_entries.Added).Sequence);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().RecordAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_FiltersPagesAndResolvesTheUsers()
    {
        var subject = Guid.NewGuid();
        Add("auth.password.changed", "success", Now.AddDays(-1), subject, "password");
        Add("auth.session.revoked", "failure", Now.AddDays(-2), null, "sso");
        Add("security.policy.updated", "success", Now.AddDays(-3), subject, null);
        var handler = new ListSecurityAuditQueryHandler(_entries, _directory.Object, new FakeQueryExecutor());

        var all = await handler.Handle(new ListSecurityAuditQuery(null, null, null, null, null, null), CancellationToken.None);
        var filtered = await handler.Handle(
            new ListSecurityAuditQuery(Now.AddDays(-2.5), Now, subject, "auth.password.changed, auth.session.revoked", "success", "password", 1, 5),
            CancellationToken.None);
        var second = await handler.Handle(new ListSecurityAuditQuery(null, null, null, null, null, null, 2, 2), CancellationToken.None);

        Assert.Equal(3, all.Total);
        Assert.Equal("auth.password.changed", all.Items[0].EventType);
        Assert.Equal("auth", all.Items[0].Category);
        Assert.Equal("security_audit.events.auth.password.changed", all.Items[0].TranslationKey);
        Assert.Equal("User", all.Items[0].User!.Name);
        Assert.Null(all.Items[1].User);
        var only = Assert.Single(filtered.Items);
        Assert.Equal("auth.password.changed", only.EventType);
        Assert.Single(second.Items);
        Assert.Equal(2, second.LastPage);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task EventTypes_ListsEveryKnownEvent()
    {
        var handler = new ListSecurityAuditEventTypesQueryHandler();

        var types = await handler.Handle(new ListSecurityAuditEventTypesQuery(), CancellationToken.None);

        Assert.Equal(SecurityAuditEvents.All.Count, types.Count);
        Assert.All(types, t => Assert.Equal("security_audit.events." + t.EventType, t.TranslationKey));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Events_ResolveTheirCategoryAndPageCountsRoundUp()
    {
        Assert.Equal("auth", SecurityAuditEvents.CategoryOf("auth.x.y"));
        Assert.Equal("plain", SecurityAuditEvents.CategoryOf("plain"));
        Assert.Equal(".dot", SecurityAuditEvents.CategoryOf(".dot"));
        _ = Assert.Throws<ArgumentNullException>(() => SecurityAuditEvents.CategoryOf(null!));
        Assert.Equal(1, new SecurityAuditPage([], 0, 1, 25).LastPage);
        Assert.Equal(3, new SecurityAuditPage([], 51, 1, 25).LastPage);
    }

    [Fact]
    public void Validator_EnforcesFiltersAndPaging()
    {
        var validator = new ListSecurityAuditQueryValidator();
        var valid = new ListSecurityAuditQuery(Now.AddDays(-1), Now, null, "a", "success", "passkey", 1, 5);

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Status = "failure", AuthMethod = null }).IsValid);
        Assert.Contains("to", validator.Validate(valid with { To = Now.AddDays(-2) }).Errors.Select(e => e.PropertyName));
        Assert.Contains("event_type", validator.Validate(valid with { EventType = new string('x', 2001) }).Errors.Select(e => e.PropertyName));
        Assert.Contains("status", validator.Validate(valid with { Status = "maybe" }).Errors.Select(e => e.PropertyName));
        Assert.Contains("auth_method", validator.Validate(valid with { AuthMethod = "pigeon" }).Errors.Select(e => e.PropertyName));
        Assert.Contains("page", validator.Validate(valid with { Page = 0 }).Errors.Select(e => e.PropertyName));
        Assert.Contains("per_page", validator.Validate(valid with { PerPage = 4 }).Errors.Select(e => e.PropertyName));
        Assert.Contains("per_page", validator.Validate(valid with { PerPage = 101 }).Errors.Select(e => e.PropertyName));
    }

    private SecurityAuditWriter Writer() =>
        new(_entries, new InMemoryCrossTenantReader<SecurityAuditEntry>(_entries), _tenantProvider.Object, _user.Object, _client.Object, _clock.Object);

    private void Add(string type, string status, DateTime at, Guid? subject, string? method)
    {
        var entry = new SecurityAuditEntry(type, status, at);
        entry.Describe(subject, null, method, null, null, null, null);
        entry.Chain(_entries.Items.Count + 1L, SecurityAuditEntry.GenesisHash);
        _entries.Items.Add(entry);
    }
}
