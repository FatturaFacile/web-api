// <copyright file="SwitchTenantCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Platform.Session;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Session;

public sealed class SwitchTenantCommandHandlerTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Mock<ICurrentUserService> _currentUser = new();
    private readonly Mock<IUserDirectory> _users = new();
    private readonly InMemoryRepository<Tenant> _tenants = new();
    private readonly InMemoryRepository<TenantMembership> _memberships = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();

    public SwitchTenantCommandHandlerTests()
    {
        _currentUser.SetupGet(u => u.UserId).Returns(_userId);
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Handle_Anonymous_ThrowsUnauthenticated()
    {
        _currentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        return Assert.ThrowsAsync<UnauthenticatedException>(() => CreateHandler().Handle(new SwitchTenantCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_NullTenant_ClearsPreferenceAndContext()
    {
        var result = await CreateHandler().Handle(new SwitchTenantCommand(TenantId: null), CancellationToken.None);

        Assert.Null(result);
        _users.Verify(u => u.SetPreferredTenantAsync(_userId, null, It.IsAny<CancellationToken>()), Times.Once);
        _tenantProvider.Verify(t => t.SetTenant(null), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownTenant_ThrowsValidationError()
    {
        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => CreateHandler().Handle(new SwitchTenantCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.True(exception.Errors.ContainsKey("tenant_id"));
    }

    [Fact]
    public async Task Handle_NotAMember_IsForbidden()
    {
        var tenant = AddTenant();
        _memberships.Items.Add(new TenantMembership(tenant.Id, Guid.NewGuid()));

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => CreateHandler().Handle(new SwitchTenantCommand(tenant.Id), CancellationToken.None));

        Assert.Equal(AccessCodes.TenantAccessDenied, exception.Code);
    }

    [Fact]
    public async Task Handle_SuspendedMembership_IsForbidden()
    {
        var tenant = AddTenant();
        var membership = new TenantMembership(tenant.Id, _userId);
        membership.Suspend(DateTime.UtcNow);
        _memberships.Items.Add(membership);

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => CreateHandler().Handle(new SwitchTenantCommand(tenant.Id), CancellationToken.None));

        Assert.Equal(AccessCodes.TenantAccessDenied, exception.Code);
    }

    [Fact]
    public async Task Handle_SuspendedTenant_IsForbidden()
    {
        var tenant = AddTenant();
        tenant.Suspend();
        _memberships.Items.Add(new TenantMembership(tenant.Id, _userId));

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => CreateHandler().Handle(new SwitchTenantCommand(tenant.Id), CancellationToken.None));

        Assert.Equal(AccessCodes.TenantSuspended, exception.Code);
        _users.Verify(u => u.SetPreferredTenantAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Member_SwitchesTenantAndStoresPreference()
    {
        var tenant = AddTenant();
        _memberships.Items.Add(new TenantMembership(tenant.Id, _userId, TenantRoles.Accountant));

        var result = await CreateHandler().Handle(new SwitchTenantCommand(tenant.Id), CancellationToken.None);

        Assert.Equal(new SwitchTenantResult(tenant.Id, "Acme", "CH", TenantRoles.Accountant), result);
        _users.Verify(u => u.SetPreferredTenantAsync(_userId, tenant.Id, It.IsAny<CancellationToken>()), Times.Once);
        _tenantProvider.Verify(t => t.SetTenant(tenant.Id), Times.Once);
    }

    private Tenant AddTenant()
    {
        var tenant = new Tenant("Acme", "Acme SA", "CH", "CHF");
        _tenants.Items.Add(tenant);
        return tenant;
    }

    private SwitchTenantCommandHandler CreateHandler() =>
        new(_currentUser.Object, _users.Object, _tenants, _memberships, _tenantProvider.Object);
}
