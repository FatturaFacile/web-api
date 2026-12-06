// <copyright file="GetProfileQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Platform.Session;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Session;

public sealed class GetProfileQueryHandlerTests
{
    private static readonly DateTime Origin = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Mock<ICurrentUserService> _currentUser = new();
    private readonly Mock<IUserDirectory> _users = new();
    private readonly InMemoryRepository<TenantMembership> _memberships = new();
    private readonly InMemoryRepository<Tenant> _tenants = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();

    public GetProfileQueryHandlerTests()
    {
        _currentUser.SetupGet(u => u.UserId).Returns(_userId);
    }

    [Fact]
    public async Task Handle_Anonymous_ThrowsUnauthenticated()
    {
        _currentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        await Assert.ThrowsAsync<UnauthenticatedException>(() => CreateHandler().Handle(new GetProfileQuery(), CancellationToken.None));
        _users.Verify(u => u.FindAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public Task Handle_UnknownUser_ThrowsUnauthenticated()
    {
        _users.Setup(u => u.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync((UserInfo?)null);

        return Assert.ThrowsAsync<UnauthenticatedException>(() => CreateHandler().Handle(new GetProfileQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_NoMemberships_ReturnsProfileWithoutTenant()
    {
        SetupUser(preferredTenantId: null);

        var profile = await CreateHandler().Handle(new GetProfileQuery(), CancellationToken.None);

        Assert.Equal(_userId, profile.Id);
        Assert.Equal("Mario Rossi", profile.Name);
        Assert.Equal("mario@example.com", profile.Email);
        Assert.Equal("+41 91 000 00 00", profile.Phone);
        Assert.Equal("it-CH", profile.Locale);
        Assert.True(profile.IsActive);
        Assert.True(profile.IsPlatformAdmin);
        Assert.Empty(profile.Permissions);
        Assert.Null(profile.ActiveTenant);
        Assert.Empty(profile.Tenants);
    }

    [Fact]
    public async Task Handle_Memberships_ListsKnownTenantsInMembershipOrderAndPicksOldestByDefault()
    {
        SetupUser(preferredTenantId: null);
        var (newer, _) = AddMembership("Newer", Origin.AddDays(1), TenantRoles.Member, "sales.read");
        var (older, olderMembership) = AddMembership("Older", Origin, TenantRoles.Admin, "invoices.write");
        var orphan = new TenantMembership(Guid.NewGuid(), _userId);
        _memberships.Items.Add(orphan);
        var (suspended, suspendedMembership) = AddMembership("Suspended", Origin.AddDays(-1), TenantRoles.Owner);
        suspendedMembership.Suspend(Origin);

        var profile = await CreateHandler().Handle(new GetProfileQuery(), CancellationToken.None);

        Assert.Equal([older.Id, newer.Id], profile.Tenants.Select(t => t.Id));
        Assert.Equal("Older", profile.Tenants[0].Name);
        Assert.Equal(TenantRoles.Admin, profile.Tenants[0].Role);
        Assert.Equal(["invoices.write"], profile.Tenants[0].Permissions);
        Assert.NotNull(profile.ActiveTenant);
        Assert.Equal(older.Id, profile.ActiveTenant.Id);
        Assert.Equal("Older", profile.ActiveTenant.Name);
        Assert.Equal("CH", profile.ActiveTenant.Country);
        Assert.Equal(TenantRoles.Admin, profile.ActiveTenant.Role);
        Assert.Equal(olderMembership.Permissions, profile.Permissions);
        Assert.DoesNotContain(profile.Tenants, t => t.Id == suspended.Id);
    }

    [Fact]
    public async Task Handle_PreferredTenant_IsActiveWhenNoRequestTenant()
    {
        AddMembership("Older", Origin, TenantRoles.Admin);
        var (preferred, _) = AddMembership("Preferred", Origin.AddDays(1), TenantRoles.Member, "x");
        SetupUser(preferred.Id);

        var profile = await CreateHandler().Handle(new GetProfileQuery(), CancellationToken.None);

        Assert.Equal(preferred.Id, profile.ActiveTenant!.Id);
        Assert.Equal(["x"], profile.Permissions);
    }

    [Fact]
    public async Task Handle_RequestTenant_TakesPrecedenceOverPreferredTenant()
    {
        var (preferred, _) = AddMembership("Preferred", Origin, TenantRoles.Admin);
        var (current, _) = AddMembership("Current", Origin.AddDays(1), TenantRoles.Member);
        SetupUser(preferred.Id);
        _tenantProvider.SetupGet(t => t.TenantId).Returns(current.Id);

        var profile = await CreateHandler().Handle(new GetProfileQuery(), CancellationToken.None);

        Assert.Equal(current.Id, profile.ActiveTenant!.Id);
        Assert.Equal(TenantRoles.Member, profile.ActiveTenant.Role);
    }

    private void SetupUser(Guid? preferredTenantId) =>
        _users.Setup(u => u.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(new UserInfo
        {
            Id = _userId,
            Name = "Mario Rossi",
            Email = "mario@example.com",
            Phone = "+41 91 000 00 00",
            Locale = "it-CH",
            IsActive = true,
            IsPlatformAdmin = true,
            PreferredTenantId = preferredTenantId,
        });

    private (Tenant Tenant, TenantMembership Membership) AddMembership(string name, DateTime createdAt, string role, params string[] permissions)
    {
        var tenant = new Tenant(name, name + " SA", "CH", "CHF");
        var membership = new TenantMembership(tenant.Id, _userId, role);
        membership.ReplacePermissions(permissions);
        membership.StampCreated(createdAt, by: null);
        _tenants.Items.Add(tenant);
        _memberships.Items.Add(membership);
        return (tenant, membership);
    }

    private GetProfileQueryHandler CreateHandler() =>
        new(_currentUser.Object, _users.Object, _memberships, _tenants, _tenantProvider.Object);
}
