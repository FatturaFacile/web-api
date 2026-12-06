// <copyright file="SalesManagerGuardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Documents;

public sealed class SalesManagerGuardTests
{
    private readonly InMemoryRepository<TenantMembership> _memberships = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly Guid _userId = Guid.NewGuid();

    [Theory]
    [InlineData("owner")]
    [InlineData("admin")]
    [InlineData("sales_manager")]
    public async Task IsManagerAsync_AcceptsTheManagerRoles(string role)
    {
        var guard = Guard(role);

        Assert.True(await guard.IsManagerAsync(CancellationToken.None));
        await guard.EnsureManagerAsync(CancellationToken.None);
    }

    [Fact]
    public async Task IsManagerAsync_RefusesAnotherRole()
    {
        var guard = Guard("viewer");

        Assert.False(await guard.IsManagerAsync(CancellationToken.None));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => guard.EnsureManagerAsync(CancellationToken.None));
    }

    [Fact]
    public async Task IsManagerAsync_RefusesAUserWithoutMembership()
    {
        _user.SetupGet(u => u.UserId).Returns(_userId);
        _tenants.SetupGet(t => t.TenantId).Returns(_tenantId);

        Assert.False(await Create().IsManagerAsync(CancellationToken.None));
    }

    [Fact]
    public async Task IsManagerAsync_IgnoresTheMembershipOfAnotherTenant()
    {
        _memberships.Items.Add(new TenantMembership(Guid.NewGuid(), _userId, "owner"));
        _user.SetupGet(u => u.UserId).Returns(_userId);
        _tenants.SetupGet(t => t.TenantId).Returns(_tenantId);

        Assert.False(await Create().IsManagerAsync(CancellationToken.None));
    }

    [Fact]
    public async Task IsManagerAsync_RefusesAnAnonymousCallerOrMissingTenant()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(_tenantId);
        Assert.False(await Create().IsManagerAsync(CancellationToken.None));

        _user.SetupGet(u => u.UserId).Returns(_userId);
        _tenants.SetupGet(t => t.TenantId).Returns((Guid?)null);
        Assert.False(await Create().IsManagerAsync(CancellationToken.None));
    }

    private SalesManagerGuard Guard(string role)
    {
        _memberships.Items.Add(new TenantMembership(_tenantId, _userId, role));
        _user.SetupGet(u => u.UserId).Returns(_userId);
        _tenants.SetupGet(t => t.TenantId).Returns(_tenantId);
        return Create();
    }

    private SalesManagerGuard Create() => new(_memberships, _user.Object, _tenants.Object);
}
