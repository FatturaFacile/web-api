// <copyright file="DelegationHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Delegations;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class DelegationHandlerTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _owner = Guid.NewGuid();
    private readonly Guid _member = Guid.NewGuid();
    private readonly Guid _other = Guid.NewGuid();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IMfaDirectory> _directory = new();
    private readonly InMemoryRepository<AccessDelegation> _delegations = new();
    private readonly InMemoryRepository<TenantMembership> _memberships;
    private readonly InMemoryRepository<ModulePermission> _modules;

    public DelegationHandlerTests()
    {
        _memberships = new InMemoryRepository<TenantMembership>(
            new TenantMembership(_tenant, _owner, TenantRoles.Owner),
            new TenantMembership(_tenant, _member, TenantRoles.Member),
            new TenantMembership(_tenant, _other, TenantRoles.Member));
        _modules = new InMemoryRepository<ModulePermission>(
            new ModulePermission("crm", ModuleAccessLevel.Read, [TenantRoles.Owner]),
            new ModulePermission("sales", ModuleAccessLevel.Read, [TenantRoles.Owner]));
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _directory
            .Setup(d => d.ListAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<Guid> ids, CancellationToken _) => [.. ids.Select(id => new MfaAccount(id, "User " + id.ToString("N")[..4], id.ToString("N")[..4] + "@x.test", true, false, false, null))]);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Create_StoresTheDelegationOfTheCurrentUser()
    {
        _user.SetupGet(u => u.UserId).Returns(_owner);

        var dto = await Create().Handle(Command(_member, modules: ["CRM"]), CancellationToken.None);

        Assert.Single(_delegations.Added);
        Assert.Equal("active", dto.Status);
        Assert.Equal(["crm"], dto.Modules);
        Assert.Equal(TenantRoles.Owner, dto.Role);
        Assert.Equal(_owner, dto.Delegator!.Id);
        Assert.Equal(_member, dto.Delegate!.Id);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.DelegationCreated), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_AllowsAnAdministratorToDelegateForSomebodyElse()
    {
        _user.SetupGet(u => u.UserId).Returns(_owner);

        var dto = await Create().Handle(Command(_member) with { DelegatorId = _other }, CancellationToken.None);

        Assert.Equal(_other, dto.Delegator!.Id);
    }

    [Fact]
    public async Task Create_RefusesAMemberDelegatingForSomebodyElse()
    {
        _user.SetupGet(u => u.UserId).Returns(_member);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Create().Handle(Command(_owner) with { DelegatorId = _other }, CancellationToken.None));
    }

    [Fact]
    public async Task Create_RejectsAnUnknownDelegator()
    {
        _user.SetupGet(u => u.UserId).Returns(_owner);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create().Handle(Command(_member) with { DelegatorId = Guid.NewGuid() }, CancellationToken.None));

        Assert.Contains("delegator_id", error.Errors.Keys);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownDelegate()
    {
        _user.SetupGet(u => u.UserId).Returns(_owner);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create().Handle(Command(Guid.NewGuid()), CancellationToken.None));

        Assert.Contains("delegate_id", error.Errors.Keys);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownModule()
    {
        _user.SetupGet(u => u.UserId).Returns(_owner);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create().Handle(Command(_member, modules: ["crm", "nope"]), CancellationToken.None));

        Assert.Contains("modules.1", error.Errors.Keys);
    }

    [Fact]
    public async Task Create_RequiresATenantAndAUser()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => Create().Handle(Command(_member), CancellationToken.None));

        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Create().Handle(Command(_member), CancellationToken.None));
    }

    [Fact]
    public async Task List_ReturnsTheLatestStartFirst()
    {
        var older = new AccessDelegation(_owner, _member, "owner", Now.AddDays(-10), Now.AddDays(-5));
        var newer = new AccessDelegation(_owner, _other, "owner", Now.AddDays(-1), Now.AddDays(5));
        _delegations.Items.Add(older);
        _delegations.Items.Add(newer);
        var handler = new ListDelegationsQueryHandler(_delegations, Assembler());

        var rows = await handler.Handle(new ListDelegationsQuery(), CancellationToken.None);

        Assert.Equal([newer.Id, older.Id], rows.Select(r => r.Id));
        Assert.Equal(["active", "expired"], rows.Select(r => r.Status));
    }

    [Fact]
    public async Task Revoke_LetsTheDelegatorRevokeAndAuditsIt()
    {
        var delegation = new AccessDelegation(_member, _other, "member", Now.AddDays(-1), Now.AddDays(5));
        _delegations.Items.Add(delegation);
        _user.SetupGet(u => u.UserId).Returns(_member);

        var result = await Revoke().Handle(new RevokeDelegationCommand(delegation.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(Now, delegation.RevokedAt);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.DelegationRevoked), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Revoke_LetsAnAdministratorRevokeSomebodyElsesDelegation()
    {
        var delegation = new AccessDelegation(_member, _other, "member", Now.AddDays(-1), Now.AddDays(5));
        _delegations.Items.Add(delegation);
        _user.SetupGet(u => u.UserId).Returns(_owner);

        _ = await Revoke().Handle(new RevokeDelegationCommand(delegation.Id), CancellationToken.None);

        Assert.NotNull(delegation.RevokedAt);
    }

    [Fact]
    public async Task Revoke_RefusesAPlainMember()
    {
        var delegation = new AccessDelegation(_member, _owner, "member", Now.AddDays(-1), Now.AddDays(5));
        _delegations.Items.Add(delegation);
        _user.SetupGet(u => u.UserId).Returns(_other);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Revoke().Handle(new RevokeDelegationCommand(delegation.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Revoke_ReportsAnUnknownDelegation()
    {
        _user.SetupGet(u => u.UserId).Returns(_owner);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Revoke().Handle(new RevokeDelegationCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Revoke_RequiresATenantAndAUser()
    {
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<BadRequestException>(() => Revoke().Handle(new RevokeDelegationCommand(Guid.NewGuid()), CancellationToken.None));

        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Revoke().Handle(new RevokeDelegationCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Assembler_LeavesUnknownPartiesEmpty()
    {
        _directory
            .Setup(d => d.ListAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var delegation = new AccessDelegation(_owner, _member, "owner", Now.AddDays(-1), Now.AddDays(1));

        var rows = await Assembler().AssembleAsync([delegation], CancellationToken.None);

        Assert.Null(rows[0].Delegator);
        Assert.Null(rows[0].Delegate);
    }

    [Fact]
    public void Validator_RequiresDelegateAndPeriodAndOrderedDates()
    {
        var validator = new CreateDelegationCommandValidator();

        var empty = validator.Validate(new CreateDelegationCommand());
        var reversed = validator.Validate(new CreateDelegationCommand { DelegateId = _member, StartsAt = Now, EndsAt = Now.AddDays(-1) });
        var tooLong = validator.Validate(new CreateDelegationCommand { DelegateId = _member, StartsAt = Now, EndsAt = Now.AddDays(1), Reason = new string('x', 501) });
        var valid = validator.Validate(new CreateDelegationCommand { DelegateId = _member, StartsAt = Now, EndsAt = Now.AddDays(1) });

        Assert.Equal(["delegate_id", "starts_at", "ends_at"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["ends_at"], reversed.Errors.Select(e => e.PropertyName));
        Assert.Equal(["reason"], tooLong.Errors.Select(e => e.PropertyName));
        Assert.True(valid.IsValid);
    }

    private static CreateDelegationCommand Command(Guid delegateId, IReadOnlyList<string>? modules = null) =>
        new() { DelegateId = delegateId, StartsAt = Now.AddDays(-1), EndsAt = Now.AddDays(6), Modules = modules, Reason = "Holiday" };

    private DelegationAssembler Assembler() => new(_directory.Object, _clock.Object);

    private CreateDelegationCommandHandler Create() =>
        new(_delegations, _memberships, _modules, _user.Object, _tenantProvider.Object, Assembler(), _audit.Object, _unitOfWork.Object);

    private RevokeDelegationCommandHandler Revoke() =>
        new(_delegations, _memberships, _user.Object, _tenantProvider.Object, _audit.Object, _clock.Object, _unitOfWork.Object);
}
