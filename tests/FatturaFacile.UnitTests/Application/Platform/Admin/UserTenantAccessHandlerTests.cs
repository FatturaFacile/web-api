// <copyright file="UserTenantAccessHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Admin;

public sealed class UserTenantAccessHandlerTests
{
    private readonly AdminHarness _harness = new();

    [Fact]
    public async Task Save_CreatesAMemberWithTheDefaultRole()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();

        var access = await Save().Handle(new SaveUserTenantAccessCommand(user.Id, tenant.Id), CancellationToken.None);

        var membership = Assert.Single(_harness.Memberships.Added);
        Assert.Equal(TenantRoles.Member, membership.Role);
        Assert.Empty(membership.Permissions);
        Assert.Equal(tenant.Id, Assert.Single(access).TenantId);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_CreatesAMemberWithRoleAndModuleLevels()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();

        var access = await Save().Handle(
            new SaveUserTenantAccessCommand(user.Id, tenant.Id) { Role = new Optional<string?>(" accountant "), Modules = Levels(("crm", "write"), ("sales", "blocked")) },
            CancellationToken.None);

        var membership = Assert.Single(_harness.Memberships.Added);
        Assert.Equal("accountant", membership.Role);
        Assert.Equal(["crm.read", "crm.write", "deny:sales"], membership.Permissions);
        Assert.Equal("write", access[0].Modules["crm"]);
        Assert.Equal("blocked", access[0].Modules["sales"]);
    }

    [Fact]
    public async Task Save_UpdatesAnExistingMembershipKeepingWhatIsNotSent()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();
        var owner = _harness.AddMembership(tenant.Id, Guid.NewGuid(), TenantRoles.Owner);
        var membership = _harness.AddMembership(tenant.Id, user.Id, TenantRoles.Admin, false, "crm.read", "keep.me");

        _ = await Save().Handle(new SaveUserTenantAccessCommand(user.Id, tenant.Id) { Modules = Levels(("crm", "write")) }, CancellationToken.None);

        Assert.Equal(TenantRoles.Admin, membership.Role);
        Assert.Equal(["keep.me", "crm.read", "crm.write"], membership.Permissions);
        Assert.Contains(membership, _harness.Memberships.Updated);
        Assert.Empty(_harness.Memberships.Added);
        Assert.Equal(TenantRoles.Owner, owner.Role);
    }

    [Fact]
    public async Task Save_AcceptsAnEmptyModuleMapAndDetachingTheCustomRole()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();
        var membership = _harness.AddMembership(tenant.Id, user.Id, TenantRoles.Admin, false, "crm.read");

        _ = await Save().Handle(
            new SaveUserTenantAccessCommand(user.Id, tenant.Id) { Modules = Levels(), CustomRoleId = new Optional<Guid?>(null), Role = new Optional<string?>("secretary") },
            CancellationToken.None);

        Assert.Equal("secretary", membership.Role);
        Assert.Equal(["crm.read"], membership.Permissions);
    }

    [Fact]
    public async Task Save_ReportsUnknownModulesAndLevels()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Save().Handle(
            new SaveUserTenantAccessCommand(user.Id, tenant.Id) { Modules = Levels(("ghost", "read"), ("crm", "superuser"), ("sales", null), ("sales ", "read")) },
            CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("modules.ghost"));
        Assert.True(error.Errors.ContainsKey("modules.crm"));
        Assert.True(error.Errors.ContainsKey("modules.sales"));
        Assert.True(error.Errors.ContainsKey("modules.sales "));
        Assert.Empty(_harness.Memberships.Added);
    }

    [Fact]
    public async Task Save_ADemotedLastOwnerIsAConflict()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();
        _ = _harness.AddMembership(tenant.Id, user.Id, TenantRoles.Owner);

        var error = await Assert.ThrowsAsync<ConflictException>(() => Save().Handle(
            new SaveUserTenantAccessCommand(user.Id, tenant.Id) { Role = new Optional<string?>("member") },
            CancellationToken.None));

        Assert.Equal(AdminErrors.LastOwner, error.Code);
    }

    [Fact]
    public async Task Save_AnOwnerCanBeDemotedWhenAnotherOneExistsAndStaysOwnerOtherwise()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();
        var membership = _harness.AddMembership(tenant.Id, user.Id, TenantRoles.Owner);
        _ = _harness.AddMembership(tenant.Id, Guid.NewGuid(), TenantRoles.Owner);

        _ = await Save().Handle(new SaveUserTenantAccessCommand(user.Id, tenant.Id) { Role = new Optional<string?>("owner") }, CancellationToken.None);
        Assert.Equal(TenantRoles.Owner, membership.Role);
        _ = await Save().Handle(new SaveUserTenantAccessCommand(user.Id, tenant.Id) { Role = new Optional<string?>("member") }, CancellationToken.None);

        Assert.Equal(TenantRoles.Member, membership.Role);
    }

    [Fact]
    public async Task Save_OfUnknownUserOrTenant_IsNotFound()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();

        var missingUser = await Assert.ThrowsAsync<EntityNotFoundException>(() => Save().Handle(new SaveUserTenantAccessCommand(Guid.NewGuid(), tenant.Id), CancellationToken.None));
        var missingTenant = await Assert.ThrowsAsync<EntityNotFoundException>(() => Save().Handle(new SaveUserTenantAccessCommand(user.Id, Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(AdminErrors.UserNotFound, missingUser.Code);
        Assert.Equal(AdminErrors.TenantNotFound, missingTenant.Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Save().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Remove_DeletesTheMembershipAndReturnsTheRemainingAccess()
    {
        var user = _harness.AddAccount();
        var first = _harness.AddTenant("First");
        var second = _harness.AddTenant("Second");
        var membership = _harness.AddMembership(first.Id, user.Id);
        _ = _harness.AddMembership(second.Id, user.Id);

        var access = await Remove().Handle(new RemoveUserTenantAccessCommand(user.Id, first.Id), CancellationToken.None);

        Assert.DoesNotContain(membership, _harness.Memberships.Items);
        Assert.Single(access);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Remove_WithoutMembership_ChangesNothing()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();

        var access = await Remove().Handle(new RemoveUserTenantAccessCommand(user.Id, tenant.Id), CancellationToken.None);

        Assert.Empty(access);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Remove_TheLastOwnerIsAConflictButAnotherOwnerCanGo()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();
        var membership = _harness.AddMembership(tenant.Id, user.Id, TenantRoles.Owner);

        var error = await Assert.ThrowsAsync<ConflictException>(() => Remove().Handle(new RemoveUserTenantAccessCommand(user.Id, tenant.Id), CancellationToken.None));
        _ = _harness.AddMembership(tenant.Id, Guid.NewGuid(), TenantRoles.Owner);
        _ = await Remove().Handle(new RemoveUserTenantAccessCommand(user.Id, tenant.Id), CancellationToken.None);

        Assert.Equal(AdminErrors.LastOwner, error.Code);
        Assert.DoesNotContain(membership, _harness.Memberships.Items);
    }

    [Fact]
    public async Task Remove_OfUnknownUserOrTenant_IsNotFound()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Remove().Handle(new RemoveUserTenantAccessCommand(Guid.NewGuid(), tenant.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Remove().Handle(new RemoveUserTenantAccessCommand(user.Id, Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Remove().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void SaveValidator_ChecksRoleCustomRoleAndModules()
    {
        var validator = new SaveUserTenantAccessCommandValidator();
        var user = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        Assert.True(validator.Validate(new SaveUserTenantAccessCommand(user, tenant)).IsValid);
        Assert.True(validator.Validate(new SaveUserTenantAccessCommand(user, tenant) { Role = new Optional<string?>("admin"), CustomRoleId = new Optional<Guid?>(null), Modules = Levels() }).IsValid);
        Assert.False(validator.Validate(new SaveUserTenantAccessCommand(user, tenant) { Role = new Optional<string?>("god") }).IsValid);
        Assert.False(validator.Validate(new SaveUserTenantAccessCommand(user, tenant) { Role = new Optional<string?>(value: null) }).IsValid);
        Assert.False(validator.Validate(new SaveUserTenantAccessCommand(user, tenant) { CustomRoleId = new Optional<Guid?>(Guid.NewGuid()) }).IsValid);
        Assert.False(validator.Validate(new SaveUserTenantAccessCommand(user, tenant) { Modules = new Optional<IReadOnlyDictionary<string, string?>?>(value: null) }).IsValid);
    }

    private static Optional<IReadOnlyDictionary<string, string?>?> Levels(params (string Module, string? Level)[] entries) =>
        new(entries.ToDictionary(l => l.Module, l => l.Level, StringComparer.Ordinal));

    private SaveUserTenantAccessCommandHandler Save() =>
        new(_harness.Directory.Object, _harness.Tenants, _harness.Memberships, _harness.Modules, _harness.Reader(), _harness.UnitOfWork.Object, GovernanceSodFixtures.Create());

    private RemoveUserTenantAccessCommandHandler Remove() =>
        new(_harness.Directory.Object, _harness.Tenants, _harness.Memberships, _harness.Reader(), _harness.UnitOfWork.Object);
}
